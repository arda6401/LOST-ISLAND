using NodeAgent.Network;
using NodeAgent.UI.Components;

[PacketHandler(MessageType.Log)]
public class LoggerHandler : IGameMessage
{
    private enum LogLevel
    {
        OK,
        INFO,
        WARN,
        ERROR,
        DEBUG
    }
    private readonly Logger logger = Logger.Shared;

    public void Handle(Session session, ByteBuffer buffer)
    {
        LogLevel logLevel = (LogLevel)buffer.ReadByte();
        string message = buffer.ReadVarString();

        string instanceId = session.GameServer?.State.InstanceID ?? session.ID;
        message = $"[{instanceId}] " + message;

        switch (logLevel)
        {
            case LogLevel.OK:
                logger.Success(message);
                break;
            case LogLevel.INFO:
                logger.Info(message);
                break;
            case LogLevel.WARN:
                logger.Warning(message);
                break;
            case LogLevel.ERROR:
                logger.Error(message);
                break;
            case LogLevel.DEBUG:
                logger.Debug(message);
                break;
        }


    }
}