using System.Buffers.Binary;

namespace NodeAgent.Network;

/// <summary>Reads and writes length-prefixed <see cref="ByteBuffer"/> packets over a stream.</summary>
public static class PacketFramer
{
    public const int HeaderSize = 4;
    public const int MaxPacketSize = 64 * 1024;

    /// <summary>Writes a 4-byte little-endian length prefix followed by the buffer contents.</summary>
    public static async ValueTask SendAsync(Stream stream, ByteBuffer payload, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(stream);
        ArgumentNullException.ThrowIfNull(payload);

        int length = payload.Position;
        if (length <= 0 || length > MaxPacketSize)
            throw new ArgumentOutOfRangeException(nameof(payload), $"Packet length {length} must be between 1 and {MaxPacketSize} bytes.");

        byte[] header = new byte[HeaderSize];
        BinaryPrimitives.WriteInt32LittleEndian(header, length);

        await stream.WriteAsync(header, ct).ConfigureAwait(false);
        await stream.WriteAsync(payload.AsMemory(), ct).ConfigureAwait(false);
        await stream.FlushAsync(ct).ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the next framed packet into a pooled <see cref="ByteBuffer"/>.
    /// Returns <c>null</c> when the remote side closes the stream cleanly before the header.
    /// </summary>
    public static async ValueTask<ByteBuffer?> ReceiveAsync(Stream stream, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(stream);

        byte[] header = new byte[HeaderSize];
        int bytesRead = await ReadAtMostAsync(stream, header, ct).ConfigureAwait(false);
        if (bytesRead == 0)
            return null;

        if (bytesRead < HeaderSize)
            await stream.ReadExactlyAsync(header.AsMemory(bytesRead, HeaderSize - bytesRead), ct).ConfigureAwait(false);

        int length = BinaryPrimitives.ReadInt32LittleEndian(header);
        if (length <= 0 || length > MaxPacketSize)
            throw new InvalidDataException($"Invalid IPC packet length: {length}.");

        ByteBuffer buffer = ByteBufferPool.Get();
        try
        {
            Memory<byte> target = buffer.GetWritableMemory(length);
            await stream.ReadExactlyAsync(target, ct).ConfigureAwait(false);
            buffer.SetLengthAndRewind(length);
            return buffer;
        }
        catch
        {
            buffer.Dispose();
            throw;
        }
    }

    private static async ValueTask<int> ReadAtMostAsync(Stream stream, byte[] buffer, CancellationToken ct)
    {
        int total = 0;
        while (total < buffer.Length)
        {
            int read = await stream.ReadAsync(buffer.AsMemory(total, buffer.Length - total), ct).ConfigureAwait(false);
            if (read == 0)
                return total;
            total += read;
        }
        return total;
    }
}
