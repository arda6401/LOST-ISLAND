
namespace NodeAgent.Network
{
    /// <summary>IPC message identifiers exchanged between NodeAgent and Unity Dedicated Server.</summary>
    public enum MessageType : byte
    {
        ConnectRequest,
        ConnectResponse,
        Log,
        Heartbeat = 3,
        HeartbeatAck = 4,
        StatusChanged = 5,
        ShutdownRequest = 6,
        MatchEnded = 7
    }
}
