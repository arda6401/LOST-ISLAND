using System.Net;
using System.Net.Sockets;
using NodeAgent.UI.Components;

public static class ConnectionManager
{
    private static TcpListener? _listener;
    private static readonly Logger _logger = Logger.Shared;

    public static void Start(CancellationToken ct = default)
    {
        if (_listener != null)
            return;

        int port = ConfigurationManager.Config?.Port ?? throw new InvalidOperationException("Port is not configured.");
        _listener = new TcpListener(IPAddress.Any, port);
        _listener.Start();
        _logger.Info($"[ConnectionManager] IPC dinleniyor (Port: {port}).");

        _ = AcceptLoopAsync(ct);
    }

    public static void Stop()
    {
        _listener?.Stop();
        _listener = null;
    }

    private static async Task AcceptLoopAsync(CancellationToken ct)
    {
        try
        {
            while (!ct.IsCancellationRequested && _listener != null)
            {
                TcpClient client = await _listener.AcceptTcpClientAsync(ct).ConfigureAwait(false);
                var session = new Session(client);
                _logger.Info($"[ConnectionManager] Yeni istemci bağlandı (Session: {session.ID}).");
                _ = session.StartAsync(ct);
            }
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            // Clean shutdown
        }
        catch (ObjectDisposedException)
        {
            // Listener stopped
        }
        catch (Exception ex)
        {
            _logger.Error($"[ConnectionManager] Accept hatası: {ex.Message}");
        }
    }
}