using System.Reflection;
using NodeAgent.Network;
using NodeAgent.UI.Components;

public static class MessageManager
{
    public delegate void PacketHandlerDelegate(Session session, ByteBuffer buffer);

    private static readonly Dictionary<MessageType, PacketHandlerDelegate> _handlers = new();
    private static readonly Logger _logger = Logger.Shared;

    public static void Init()
    {
        _handlers.Clear();
        _logger.Info("[MessageManager] Handler'lar yükleniyor...");

        var handlerTypes = Assembly
            .GetExecutingAssembly()
            .GetTypes()
            .Where(t =>
                !t.IsAbstract
                && !t.IsInterface
                && t.GetCustomAttributes(typeof(PacketHandlerAttribute), false).Length > 0
                && typeof(IGameMessage).IsAssignableFrom(t)
            );

        foreach (var type in handlerTypes)
        {
            var attr = (PacketHandlerAttribute)
                type.GetCustomAttributes(typeof(PacketHandlerAttribute), false)[0];

            if (_handlers.ContainsKey(attr.Type))
            {
                _logger.Warning($"[MessageManager] {attr.Type} için birden fazla handler tanımlı: {type.Name}");
                continue;
            }

            if (Activator.CreateInstance(type) is IGameMessage instance)
            {
                _handlers.Add(attr.Type, instance.Handle);
            }
        }

        _logger.Info($"[MessageManager] Toplam {_handlers.Count} handler yüklendi.");
    }

    public static void HandleMessage(Session session, ByteBuffer buffer)
    {
        if (buffer.Length - buffer.Position < 1)
        {
            _logger.Warning($"[MessageManager] {session.ID} oturumundan boş paket alındı.");
            return;
        }

        var readable = buffer.GetReadableSpan();
        string hexPreview = BitConverter.ToString(readable.Slice(0, Math.Min(8, readable.Length)).ToArray());
        byte rawType = buffer.ReadByte();
        MessageType type = (MessageType)rawType;
        _logger.Info($"[MessageManager] Gelen paket: {type} ({rawType}), len={buffer.Length}, hex={hexPreview} [Session: {session.ID}]");

        if (_handlers.TryGetValue(type, out var handler))
        {
            try
            {
                handler(session, buffer);
            }
            catch (Exception ex)
            {
                var realEx = ex.InnerException ?? ex;
                _logger.Error($"[MessageManager] Handler hatası ({type}): {realEx.Message}");
            }
            return;
        }

        if (type != MessageType.Heartbeat)
            _logger.Warning($"[MessageManager] Handler bulunamadı: {type} ({rawType}) [Session: {session.ID}]");
    }
}