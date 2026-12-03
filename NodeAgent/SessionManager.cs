using System.Collections.Concurrent;

public static class SessionManager
{
    private static readonly ConcurrentDictionary<string, Session> activeSessions = new();

    

    public static ConcurrentDictionary<string, Session> GetSessions() => activeSessions;

    public static int GetCount() => activeSessions.Count;

    public static void AddSession(string InstanceId, Session session)
    {
        if (session == null)
        {
            //Logger.errorslog("[SessionManager] Hata: session null!");
            return;
        }

       
        activeSessions[InstanceId] = session;
    }

    public static void RemoveSession(string InstanceId)
    {
        activeSessions.TryRemove(InstanceId, out _);
    }

    public static Session? GetSession(string InstanceId)
    {
        activeSessions.TryGetValue(InstanceId, out var session);
        return session;
    }

    public static bool IsOnline(string InstanceId)
    {
        return activeSessions.ContainsKey(InstanceId);
    }

    public static int Count() => activeSessions.Count;

    
}