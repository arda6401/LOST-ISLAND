using Spectre.Console;

namespace NodeAgent.UI.Components;

/// <summary>Represents a single formatted log entry for live UI and file sinks.</summary>
public readonly record struct LogEntry(DateTimeOffset Timestamp, string Level, Color Color, string Message);

/// <summary>Writes consistently styled, timestamped application log messages to console, ring buffer, and log file.</summary>
public sealed class Logger
{
    private const int MaxRecentEntries = 100;
    private static readonly Lazy<Logger> _shared = new(() => new Logger(new ConsoleUI(), Path.Combine("logs", "nodeagent.log")));
    public static Logger Shared => _shared.Value;

    private readonly IAnsiConsole _console;
    private readonly object _lock = new();
    private readonly Queue<LogEntry> _recent = new(MaxRecentEntries);
    private readonly string? _logFilePath;
    private bool _liveMode;

    /// <summary>Creates a logger that writes to the supplied console and optional log file.</summary>
    public Logger(ConsoleUI ui, string? logFilePath = null)
    {
        _console = ui.Console;
        _logFilePath = logFilePath;
        if (!string.IsNullOrWhiteSpace(_logFilePath))
        {
            var dir = Path.GetDirectoryName(_logFilePath);
            if (!string.IsNullOrEmpty(dir))
                Directory.CreateDirectory(dir);
        }
    }

    /// <summary>When enabled, suppresses direct console writes so <c>AnsiConsole.Live</c> can render logs cleanly.</summary>
    public void SetLiveMode(bool enabled)
    {
        lock (_lock)
        {
            _liveMode = enabled;
        }
    }

    /// <summary>Returns the most recent log entries up to <paramref name="count"/>.</summary>
    public LogEntry[] GetRecentLogs(int count = 15)
    {
        lock (_lock)
        {
            if (_recent.Count == 0 || count <= 0)
                return [];

            int skip = Math.Max(0, _recent.Count - count);
            return _recent.Skip(skip).ToArray();
        }
    }

    /// <summary>Appends a line to an arbitrary log file in a thread-safe manner.</summary>
    public void WriteToFile(string filePath, string level, string message)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            return;

        var line = $"{DateTimeOffset.Now:yyyy-MM-dd HH:mm:ss} [{level.Trim()}] {message}{Environment.NewLine}";
        lock (_lock)
        {
            var dir = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(dir))
                Directory.CreateDirectory(dir);
            File.AppendAllText(filePath, line);
        }
    }

    /// <summary>Writes an informational message.</summary>
    public void Info(string message) => Log("INFO", Theme.Primary, message);
    /// <summary>Writes a successful-operation message.</summary>
    public void Success(string message) => Log(" OK ", Theme.Success, message);
    /// <summary>Writes a warning message.</summary>
    public void Warning(string message) => Log("WARN", Theme.Warning, message);
    /// <summary>Writes an error message.</summary>
    public void Error(string message) => Log("ERR ", Theme.Error, message);
    /// <summary>Writes a diagnostic message.</summary>
    public void Debug(string message)
    {
        if (ConfigurationManager.Config.DebugMode)
            Log("DEBUG", Theme.Muted, message);
    }

    private void Log(string level, Color color, string message)
    {
        ArgumentNullException.ThrowIfNull(message);
        var now = DateTimeOffset.Now;
        var entry = new LogEntry(now, level, color, message);

        lock (_lock)
        {
            if (_recent.Count >= MaxRecentEntries)
                _recent.Dequeue();
            _recent.Enqueue(entry);

            if (!string.IsNullOrWhiteSpace(_logFilePath))
                File.AppendAllText(_logFilePath, $"{now:yyyy-MM-dd HH:mm:ss} [{level.Trim()}] {message}{Environment.NewLine}");

            if (!_liveMode)
                _console.MarkupLine($"[{Theme.Muted.ToMarkup()}]{now:HH:mm:ss}[/] [{color.ToMarkup()}]{level}[/]  {Markup.Escape(message)}");
        }
    }
}