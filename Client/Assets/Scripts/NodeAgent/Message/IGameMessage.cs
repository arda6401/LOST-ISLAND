
using NodeAgent.Network;

public interface IGameMessage
{
    void Handle(ByteBuffer buffer);
}