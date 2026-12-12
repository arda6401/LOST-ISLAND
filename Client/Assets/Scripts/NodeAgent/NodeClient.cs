using System;
using System.Collections.Concurrent;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using NodeAgent.Network;
using UnityEngine;

public static class NodeClient
{
    public static readonly ConcurrentQueue<string> IncomingMessages = new();

    // ── Opsiyonel: durum değişimleri (ana thread'de event tetikleme!) ──
    public static event Action<bool> OnConnectionChanged;   // true=bağlı
    public static event Action<string> OnError;
    public static string InstanceId = "";

    private static TcpClient? _client;
    private static NetworkStream? _stream;
    private static CancellationTokenSource? _cts;
    private static readonly object _lock = new();
    private static readonly SemaphoreSlim _sendLock = new(1, 1);

    public static bool IsConnected => _client?.Connected == true;

    // ── Bağlan (async, tek seferlik). Timeout kendi içinde. ──
    public static async Task<bool> ConnectAsync(int port, int timeoutMs = 5000)
    {
        lock (_lock)
        {
            if (_client != null) return true;
        }

        try
        {
            var client = new TcpClient();
            string host = "127.0.0.1";

            // NOT: netstandard2.1'de ConnectAsync(host, port, ct) YOK.
            // Timeout'u Task.WhenAny ile kendimiz uyguluyoruz.
            var connectTask = client.ConnectAsync(host, port);
            var timeoutTask = Task.Delay(timeoutMs);

            if (await Task.WhenAny(connectTask, timeoutTask) != connectTask)
            {
                client.Dispose();
                OnError?.Invoke($"Connect timeout ({timeoutMs} ms) → {host}:{port}");
                return false;
            }

            await connectTask;   // hatayı burada fırlatır (SocketException)

            lock (_lock)
            {
                _client = client;
                _stream = client.GetStream();
                _cts = new CancellationTokenSource();
            }
            
            if (!await SendConnectRequestAsync())
            {
                return false;
            }

            OnConnectionChanged?.Invoke(true);
            _ = ReadLoopAsync(_stream, _cts.Token);
            return true;
        }
        catch (Exception ex)
        {
            OnError?.Invoke($"Connect failed: {ex.Message}");
            return false;
        }
    }

    private const int MaxPacketSize = 64 * 1024;

    // ── Gönder: 4-byte little-endian uzunluk + payload (PacketFramer ile eşleşir) ──
    public static async Task<bool> SendAsync(byte[] data)
    {
        if (_stream == null || !IsConnected) return false;
        if (data == null || data.Length == 0 || data.Length > MaxPacketSize) return false;

        await _sendLock.WaitAsync();
        try
        {
            if (_stream == null || !IsConnected) return false;

            int len = data.Length;
            byte[] packet = new byte[4 + len];
            packet[0] = (byte)len;
            packet[1] = (byte)(len >> 8);
            packet[2] = (byte)(len >> 16);
            packet[3] = (byte)(len >> 24);
            Buffer.BlockCopy(data, 0, packet, 4, len);

            await _stream.WriteAsync(packet, 0, packet.Length);
            await _stream.FlushAsync();
            return true;
        }
        catch (Exception ex)
        {
            OnError?.Invoke($"Send failed: {ex.Message}");
            return false;
        }
        finally
        {
            _sendLock.Release();
        }
    }

    // ── Okuma döngüsü (async, Unity ana thread'ine döner) ──
    private static async Task ReadLoopAsync(NetworkStream stream, CancellationToken ct)
    {
        byte[] header = new byte[4];

        try
        {
            while (!ct.IsCancellationRequested)
            {
                if (!await ReadExactAsync(stream, header, 4, ct))
                {
                    Debug.LogWarning("[NetworkManager] Stream kapandı (0 byte okundu).");
                    break;
                }

                int length = header[0] | (header[1] << 8) | (header[2] << 16) | (header[3] << 24);
                if (length <= 0 || length > MaxPacketSize)
                {
                    Debug.LogError($"[NetworkManager] Geçersiz paket uzunluğu: {length}");
                    break;
                }

                byte[] payload = new byte[length];
                if (!await ReadExactAsync(stream, payload, length, ct))
                {
                    Debug.LogWarning("[NetworkManager] Stream paket okunurken kapandı.");
                    break;
                }

                MessageManager.HandleMessage(payload);
            }
        }
        catch (OperationCanceledException) { /* normal */ }
        catch (ObjectDisposedException) { /* normal */ }
        catch (Exception ex)
        {
            Debug.LogError("[NetworkManager] Dinleme hatası: " + ex);
            OnError?.Invoke($"Read loop: {ex.Message}");
        }
        finally
        {
            Disconnect();
            OnConnectionChanged?.Invoke(false);
        }
    }

    private static async Task<bool> SendConnectRequestAsync()
    {
        if (string.IsNullOrWhiteSpace(InstanceId))
        {
            Debug.Log("[NodeClient:ConnectReq] Instanceid henüz atanmamış");
            Disconnect();
            return false;
        }

        byte[] payload;
        using (ByteBuffer buffer = ByteBufferPool.Get())
        {
            buffer.WriteByte((byte)MessageType.ConnectRequest);
            buffer.WriteVarString(InstanceId);
            payload = buffer.ToArray();
        }

        return await SendAsync(payload);
    }

    private static async Task<bool> ReadExactAsync(NetworkStream s, byte[] buf, int count, CancellationToken ct)
    {
        int read = 0;
        while (read < count)
        {
            int n = await s.ReadAsync(buf, read, count - read, ct);
            if (n == 0) return false;   // karşı taraf kapattı
            read += n;
        }
        return true;
    }

    // ── Kapat ──
    public static void Disconnect()
    {
        lock (_lock)
        {
            try { _cts?.Cancel(); } catch { }
            try { _stream?.Close(); } catch { }
            try { _client?.Close(); } catch { }
            _cts?.Dispose();
            _cts = null;
            _stream = null;
            _client = null;
        }
    }
}