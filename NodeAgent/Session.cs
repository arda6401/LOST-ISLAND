using System.Net.Sockets;
using NodeAgent.Network;
using NodeAgent.UI.Components;

public class Session : IDisposable
{
    private readonly TcpClient _client;
    private readonly NetworkStream _stream;
    private readonly Logger _logger = Logger.Shared;
    private bool _isClosed;
    public GameServerInstance GameServer{get;set;}

    public string ID { get; set; } = Guid.NewGuid().ToString("N")[..8];
    public bool IsConnected => _client.Connected;

    public Session(TcpClient client)
    {
        _client = client;
        _client.NoDelay = true;
        _stream = _client.GetStream();
    }

    public async Task StartAsync(CancellationToken ct = default)
    {
        try
        {
            while (!ct.IsCancellationRequested)
            {
                using ByteBuffer? buffer = await PacketFramer.ReceiveAsync(_stream, ct).ConfigureAwait(false);
                if (buffer is null)
                    break;

                MessageManager.HandleMessage(this, buffer);
            }
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            // Clean shutdown
        }
        catch (Exception ex)
        {
            _logger.Error($"[Session:{ID}] Okuma hatası: {ex.Message}");
        }
        finally
        {
            Close();
        }
    }

    public ValueTask SendAsync(ByteBuffer payload, CancellationToken ct = default)
    {
        if (!_client.Connected)
            return ValueTask.CompletedTask;

        return PacketFramer.SendAsync(_stream, payload, ct);
    }

    public void Send(byte[] buffer)
    {
        if (!_client.Connected)
            return;

        try
        {
            _stream.Write(buffer, 0, buffer.Length);
        }
        catch (Exception ex)
        {
            _logger.Error($"[Session:{ID}] Gönderme hatası: {ex.Message}");
        }
    }

    public void Close()
    {
        if (_isClosed)
            return;

        _isClosed = true;
        SessionManager.RemoveSession(ID);

        try
        {
            _stream.Close();
            _client.Close();
        }
        catch (Exception ex)
        {
            _logger.Error($"[Session:{ID}] Kapatma hatası: {ex.Message}");
        }
    }

    public void Dispose()
    {
        Close();
        GC.SuppressFinalize(this);
    }
}
