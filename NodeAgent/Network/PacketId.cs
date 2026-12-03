namespace NodeAgent.Network;

/// <summary>IPC message identifiers exchanged between NodeAgent and Unity Dedicated Server.</summary>
public enum PacketId : byte
{
    Handshake = 1,
    HandshakeAck = 2,
    Heartbeat = 3,
    HeartbeatAck = 4,
    StatusChanged = 5,
    ShutdownRequest = 6,
    MatchEnded = 7
}
