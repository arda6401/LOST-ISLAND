namespace NodeAgent.Network;

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class PacketHandlerAttribute : Attribute
{
    public MessageType Type { get; }

    public PacketHandlerAttribute(MessageType type)
    {
        Type = type;
    }
}
