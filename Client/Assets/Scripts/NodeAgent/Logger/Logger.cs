using System;
using System.Collections.Concurrent;
using System.Text;
using NodeAgent.Network;
using UnityEngine;

namespace NodeAgent.Logger
{
    public static class NodeLogger
    {
        public enum LogLevel
        {
            OK,
            INFO,
            WARN,
            ERROR,
            DEBUG
        }

        private const int MaxQueuedLogs = 256;
        private static readonly ConcurrentQueue<(LogLevel Level, string Message)> PendingLogs = new();
        private static readonly object HookLock = new();
        private static int _queuedLogCount;
        private static bool _forwarderInstalled;

        /// <summary>Forwards Unity Debug output to NodeAgent, including messages raised before IPC connects.</summary>
        public static void InstallUnityLogForwarder()
        {
            lock (HookLock)
            {
                if (_forwarderInstalled)
                    return;

                Application.logMessageReceivedThreaded += HandleUnityLog;
                NodeClient.OnConnectionChanged += HandleConnectionChanged;
                _forwarderInstalled = true;
            }
        }

        public static void Log(LogLevel logLevel, string message)
        {
            if (string.IsNullOrEmpty(message))
                return;

            if (!NodeClient.IsConnected)
            {
                Enqueue(logLevel, message);
                return;
            }

            _ = SendLogAsync(logLevel, message);
        }

        private static void HandleUnityLog(string condition, string stackTrace, LogType type)
        {
            LogLevel level = type switch
            {
                LogType.Warning => LogLevel.WARN,
                LogType.Error or LogType.Assert or LogType.Exception => LogLevel.ERROR,
                _ => LogLevel.INFO
            };

            string message = string.IsNullOrEmpty(stackTrace)
                ? condition
                : $"{condition}{Environment.NewLine}{stackTrace}";
            Log(level, message);
        }

        private static void HandleConnectionChanged(bool connected)
        {
            if (!connected)
                return;

            while (PendingLogs.TryDequeue(out var entry))
            {
                System.Threading.Interlocked.Decrement(ref _queuedLogCount);
                _ = SendLogAsync(entry.Level, entry.Message);
            }
        }

        private static void FlushPendingLogs()
        {
            while (NodeClient.IsConnected && PendingLogs.TryDequeue(out var entry))
            {
                System.Threading.Interlocked.Decrement(ref _queuedLogCount);
                _ = SendLogAsync(entry.Level, entry.Message);
            }
        }
        private static void Enqueue(LogLevel level, string message)
        {
            int count = System.Threading.Interlocked.Increment(ref _queuedLogCount);
            if (count > MaxQueuedLogs)
            {
                System.Threading.Interlocked.Decrement(ref _queuedLogCount);
                return;
            }

            PendingLogs.Enqueue((level, message));
        }

        private static async System.Threading.Tasks.Task SendLogAsync(LogLevel logLevel, string message)
        {
            byte[] payload;
            using (ByteBuffer buffer = ByteBufferPool.Get())
            {
                buffer.WriteByte((byte)MessageType.Log);
                buffer.WriteByte((byte)logLevel);
                buffer.WriteVarString(message);
                payload = buffer.ToArray();
            }

            if (!await NodeClient.SendAsync(payload))
            {
                // Keep transport failures visible in Unity's player log without recursing through Debug.Log.
                System.Diagnostics.Trace.WriteLine("NodeAgent log packet send failed.");
            }
        }
    }
}