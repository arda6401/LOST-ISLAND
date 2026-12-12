using NodeAgent.Logger;
using UnityEngine;
using NodeAgent.Network;


[DefaultExecutionOrder(-50)]
public static class MessageManager
{
  public static void HandleMessage(byte[] data)
  {
    using (ByteBuffer buffer = ByteBufferPool.Get())
    {
      buffer.WriteBytes(data, true);
      MessageType type = (MessageType)buffer.ReadVarInt();
      byte[] payload = buffer.GetReadableSpan().ToArray();
      NodeLogger.Log(NodeLogger.LogLevel.DEBUG, $"yeni bir paket geldi: {type}");
      switch (type)
      {
        case MessageType.ConnectResponse:
        default:
          NodeLogger.Log(NodeLogger.LogLevel.WARN, $"[MessageManager] Paket tipi için switch-case tanımlı değil: {type}");
          break;
      }
    }
  }

}

