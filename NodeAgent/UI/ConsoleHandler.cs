using System.Text;
using NodeAgent.UI.Components;

namespace NodeAgent.UI;

/// <summary>
/// Non-blocking console command reader and dispatcher designed for <c>AnsiConsole.Live</c>.
/// </summary>
public sealed class ConsoleHandler
{
    private readonly StringBuilder _buffer = new();
    private readonly List<string> _history = [];
    private readonly Logger _logger = Logger.Shared;
    private readonly Action _requestExit;
    private int _historyIndex = -1;

    public string CurrentInput => _buffer.ToString();

    public ConsoleHandler(Action requestExit)
    {
        _requestExit = requestExit ?? throw new ArgumentNullException(nameof(requestExit));
    }

    /// <summary>Reads any pending keystrokes without blocking the live render loop.</summary>
    public bool PollInput()
    {
        if (Console.IsInputRedirected)
            return false;

        bool changed = false;
        while (Console.KeyAvailable)
        {
            ConsoleKeyInfo key = Console.ReadKey(intercept: true);
            changed = true;

            switch (key.Key)
            {
                case ConsoleKey.Enter:
                {
                    string command = _buffer.ToString().Trim();
                    _buffer.Clear();
                    _historyIndex = -1;

                    if (!string.IsNullOrEmpty(command))
                    {
                        _history.Add(command);
                        HandleCommand(command);
                    }
                    break;
                }
                case ConsoleKey.Backspace:
                {
                    if (_buffer.Length > 0)
                        _buffer.Remove(_buffer.Length - 1, 1);
                    break;
                }
                case ConsoleKey.Escape:
                {
                    _buffer.Clear();
                    _historyIndex = -1;
                    break;
                }
                case ConsoleKey.UpArrow:
                {
                    if (_history.Count > 0)
                    {
                        _historyIndex = _historyIndex < 0
                            ? _history.Count - 1
                            : Math.Max(0, _historyIndex - 1);
                        _buffer.Clear();
                        _buffer.Append(_history[_historyIndex]);
                    }
                    break;
                }
                case ConsoleKey.DownArrow:
                {
                    if (_historyIndex >= 0)
                    {
                        _historyIndex++;
                        _buffer.Clear();
                        if (_historyIndex < _history.Count)
                            _buffer.Append(_history[_historyIndex]);
                        else
                            _historyIndex = -1;
                    }
                    break;
                }
                default:
                {
                    if (!char.IsControl(key.KeyChar))
                        _buffer.Append(key.KeyChar);
                    break;
                }
            }
        }

        return changed;
    }

    private void HandleCommand(string rawCommand)
    {
        string[] parts = rawCommand.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        string cmd = parts[0].ToLowerInvariant();

        switch (cmd)
        {
            case "help":
                _logger.Info("Commands: help | status | start [matchId] | exit");
                break;

            case "status":
            {
                var servers = NodeManager.GetServerStates();
                int active = servers.Count(s => s.Status is GameServerState.ServerStatus.Starting
                    or GameServerState.ServerStatus.Ready
                    or GameServerState.ServerStatus.InMatch);
                _logger.Info($"Servers: {active} active / {servers.Count} total.");
                break;
            }

            case "start":
            {
                int? matchId = parts.Length > 1 && int.TryParse(parts[1], out int parsed) ? parsed : null;
                _ = Task.Run(async () =>
                {
                    try
                    {
                        await NodeManager.StartGameServer(matchId).ConfigureAwait(false);
                    }
                    catch (Exception ex)
                    {
                        _logger.Error($"Failed to start server: {ex.Message}");
                    }
                });
                break;
            }

            case "exit":
            case "quit":
                _logger.Warning("Exit command received, shutting down...");
                _requestExit();
                break;

            default:
                _logger.Warning($"Unknown command '{cmd}'. Type 'help' for available commands.");
                break;
        }
    }
}
