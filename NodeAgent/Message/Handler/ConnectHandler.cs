using NodeAgent.Network;
using NodeAgent.UI.Components;

[PacketHandler(MessageType.ConnectRequest)]
public class ConnectHandler : IGameMessage
{
    public void Handle(Session session, ByteBuffer buffer)
    {
        string instanceId = buffer.ReadVarString();


        if (!string.IsNullOrWhiteSpace(instanceId))
            session.ID = instanceId;
        if (NodeManager.OnConnectedToServer(session))
        {
            SessionManager.AddSession(session.ID, session);
            session.GameServer.State.Status = GameServerState.ServerStatus.Ready;
        }

        else
        {
            // todo
        }


        Logger.Shared.Success($"[ConnectHandler] GameServer bağlandı: {session.ID}");
    }
}