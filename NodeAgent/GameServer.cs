public class GameServerState
{

    public enum ServerStatus
    {
        Stopped,
        Starting,
        Connecting,
        Ready,
        InMatch,
        Stopping,
        Failed
    }



    public string? InstanceID { get; set; }
    public int? MatchID { get; set; }
    



    public int Port { get; set; }
    public string? Host { get; set; } = "0.0.0.0";
    public ServerStatus Status { get; set; } = ServerStatus.Stopped;
    public int? ProccesID { get; set; }
    public int? ExitCode { get; set; }
    public string? ErrorMessage { get; set; }



    public DateTimeOffset? CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? StartedAt { get; set; }
    public DateTimeOffset? ReadyAt { get; set; }
    public DateTimeOffset? StoppedAt { get; set; }
    public  DateTimeOffset? LastHeartbeatAt { get; set; } 



    public int RestartCount { get; set; } = 0;
    public string? logFilePath { get; set; }


    public string? Endpoint => $"{Host}:{Port}";
    public TimeSpan? Uptime => StartedAt.HasValue ? DateTimeOffset.UtcNow - StartedAt.Value : null;


}