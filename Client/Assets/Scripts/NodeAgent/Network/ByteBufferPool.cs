using System.Collections.Concurrent;


namespace NodeAgent.Network
{
    public static class ByteBufferPool
    {
        private static readonly ConcurrentBag<ByteBuffer> _pool = new();

        public static ByteBuffer Get()
        {
            if (_pool.TryTake(out ByteBuffer? buffer))
            {
                buffer.Reset();
                return buffer;
            }

            return new ByteBuffer();
        }

        public static void Return(ByteBuffer buffer)
        {
            buffer.Reset();
            buffer._returnGuard = 0;
            _pool.Add(buffer);
        }
    }
}