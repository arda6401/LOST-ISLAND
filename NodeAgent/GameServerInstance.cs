using System.Diagnostics;
using NodeAgent.UI.Components;

public sealed class GameServerInstance : IAsyncDisposable
{
    private readonly object gate = new();
    private readonly Logger _logger = Logger.Shared;
    private readonly string serverExecutablePath = ConfigurationManager.Config?.ServerPath ?? throw new InvalidOperationException("Server path is not configured.");
    private int _ipcPort;
    private Process? process;

    public GameServerState State { get; }
    public Session session { get; set; }

    public event Action<GameServerState, GameServerState>? StatusChanged;

    public GameServerInstance(GameServerState serverState, int ipcPort)
    {
        _ipcPort = ipcPort;
        State = serverState;
    }


    public Task StartAsync(CancellationToken ct)
    {
        lock (gate)
        {
            if (process is { HasExited: false })
            {
                _logger.Warning($"[{State.InstanceID}] Server process is already running (PID: {process.Id}).");
                return Task.CompletedTask;
            }

            if (!File.Exists(serverExecutablePath))
            {
                State.Status = GameServerState.ServerStatus.Failed;
                State.ErrorMessage = $"Server executable not found at path: {serverExecutablePath}";
                _logger.Error($"[{State.InstanceID}] {State.ErrorMessage}");
                throw new FileNotFoundException(State.ErrorMessage);
            }
            State.Status = GameServerState.ServerStatus.Starting;
            State.StartedAt = DateTime.UtcNow;
            State.StoppedAt = null;
            State.ExitCode = null;
            State.logFilePath ??= Path.Combine("logs", $"server-{State.InstanceID}.log");


            var startInfo = new ProcessStartInfo
            {
                FileName = serverExecutablePath,
                UseShellExecute = false,
                CreateNoWindow = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
            };

            startInfo.ArgumentList.Add("-batchmode");
            startInfo.ArgumentList.Add("-nographics");
            startInfo.ArgumentList.Add("-ipcPort");
            startInfo.ArgumentList.Add(_ipcPort.ToString());
            startInfo.ArgumentList.Add("-gamePort");
            startInfo.ArgumentList.Add(State.Port.ToString());
            startInfo.ArgumentList.Add("-instanceId");
            startInfo.ArgumentList.Add(State.InstanceID);

            if (State.MatchID is int matchId && matchId != 0)
            {
                startInfo.ArgumentList.Add("-matchId");
                startInfo.ArgumentList.Add(matchId.ToString());
            }

            process = new Process
            {
                StartInfo = startInfo,
                EnableRaisingEvents = true
            };

            process.Exited += OnProcessExited;
            process.OutputDataReceived += (_, e) =>
            {
                if (string.IsNullOrWhiteSpace(e.Data)) return;
                _logger.Debug($"[{State.InstanceID}] {e.Data}");
                if (!string.IsNullOrEmpty(State.logFilePath))
                    _logger.WriteToFile(State.logFilePath, "OUT", e.Data);
            };
            process.ErrorDataReceived += (_, e) =>
            {
                if (string.IsNullOrWhiteSpace(e.Data)) return;
                _logger.Error($"[{State.InstanceID}] {e.Data}");
                if (!string.IsNullOrEmpty(State.logFilePath))
                    _logger.WriteToFile(State.logFilePath, "ERR", e.Data);
            };

            if (!process.Start())
            {
                State.Status = GameServerState.ServerStatus.Failed;
                State.ErrorMessage = "Failed to start the server process.";
                _logger.Error($"[{State.InstanceID}] {State.ErrorMessage}");
                throw new InvalidOperationException(State.ErrorMessage);
            }

            process.BeginOutputReadLine();
            process.BeginErrorReadLine();

            State.ProccesID = process.Id;
            State.Status = GameServerState.ServerStatus.Connecting;
            _logger.Info($"[{State.InstanceID}] Process started (PID: {process.Id}, Status: {State.Status}).");

        }
        return Task.CompletedTask;
    }
    private void OnProcessExited(object? sender, EventArgs e)
    {
        lock (gate)
        {
            if (process is null)
                return;


            State.StoppedAt = DateTime.UtcNow;
            State.ExitCode = process.ExitCode;

            if (State.Status != GameServerState.ServerStatus.Stopping)
            {
                State.Status = process.ExitCode == 0
                ? GameServerState.ServerStatus.Stopped
                : GameServerState.ServerStatus.Failed;

            }
            else
            {
                State.Status = GameServerState.ServerStatus.Stopped;
            }

            if (State.Status == GameServerState.ServerStatus.Failed)
                _logger.Error($"[{State.InstanceID}] Process exited unexpectedly with code {State.ExitCode}.");
            else
                _logger.Info($"[{State.InstanceID}] Process exited with code {State.ExitCode}.");

            process.Exited -= OnProcessExited;
            process.Dispose();
            process = null;
        }
    }
    // public Task StopAsync(TimeSpan gracePeriod, CancellationToken ct);
    //   public Task RestartAsync(CancellationToken ct);

    public async ValueTask DisposeAsync()
    {
        // await StopAsync(TimeSpan.FromSeconds(5), CancellationToken.None);
    }


}