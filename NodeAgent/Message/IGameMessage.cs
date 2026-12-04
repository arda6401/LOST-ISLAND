using NodeAgent.Network;

public interface IGameMessage
{
    void Handle(Session session, ByteBuffer buffer);
}