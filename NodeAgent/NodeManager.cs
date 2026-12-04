using System.Collections.Concurrent;
using NodeAgent.UI.Components;

public static class NodeManager
{
    public static int PortCounter { get; private set; } = 8082;

    private static readonly Logger _logger = Logger.Shared;
    private readonly static ConcurrentDictionary<string, GameServerInstance> gameServers = new();

    public static IReadOnlyList<GameServerState> GetServerStates()
        => gameServers.Values.Select(s => s.State).ToArray();


    public static void StartNodeAgent()
    {
        try
        {
            if (gameServers.Count == 0)
            {
                _logger.Info("No active game servers, starting initial instance...");
                _ = StartGameServer();
            }
        }
        catch (Exception ex)
        {
            _logger.Error($"Error starting node agent: {ex.Message}");
        }
    }



    public static async Task<GameServerInstance> StartGameServer(int? matchId = null, CancellationToken ct = default)
    {

        if (gameServers.Count >= ConfigurationManager.Config?.MaxNodes)
        {
            _logger.Warning($"MaxNodes limit ({ConfigurationManager.Config.MaxNodes}) reached.");
            throw new InvalidOperationException($"MaxNodes limit ({ConfigurationManager.Config.MaxNodes}) reached.");
        }

        if (!File.Exists(ConfigurationManager.Config?.ServerPath))
        {
            _logger.Error("ServerPath is not configured or file not found in config.json.");
            throw new InvalidOperationException("ServerPath is not configured in config.json.");
        }
        try
        {
            string instanceId = Guid.NewGuid().ToString("N")[..8];
            GameServerState serverState = new GameServerState
            {
                Port = PortCounter,
                Host = "127.0.0.1",
                InstanceID = instanceId,
                MatchID = matchId,
            };
            var gameServer = new GameServerInstance(serverState, ConfigurationManager.Config.Port);

            gameServers[instanceId] = gameServer;
            _logger.Info($"Launching game server '{instanceId}' on port {serverState.Port}...");
            await gameServer.StartAsync(ct);
            PortCounter++;

            _logger.Success($"Game server '{instanceId}' started (PID: {serverState.ProccesID}, Port: {serverState.Port}).");
            return gameServer;

        }
        catch (Exception ex)
        {
            _logger.Error($"Error starting game server: {ex.Message}");
            throw;
        }
    }

    public static bool OnConnectedToServer(Session session)
    {
        if (session == null) return false;

        var server = gameServers.Values.FirstOrDefault(g => g.State.InstanceID == session.ID);
        if (server == null) return false;
        server.session = session;
        session.GameServer = server;
        return true;

    }

}