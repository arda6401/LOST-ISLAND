using System;
using UnityEngine;
using System.Collections.Generic;
using System.Reflection;
using System.Linq;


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
      Debug.Log($"yeni bir paket geldi: {type}");
      switch (type)
      {
       case MessageType.ConnectResponse:
        default:
          Debug.LogWarning($"[MessageManager] Paket tipi için switch-case tanımlı değil: {type}");
          break;
      }
    }
  }

}

