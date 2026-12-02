using Spectre.Console;

namespace NodeAgent.UI.Components;

/// <summary>Writes consistently styled, timestamped application log messages.</summary>
public sealed class Logger
{
    private readonly IAnsiConsole _console;
    /// <summary>Creates a logger that writes to the supplied console.</summary>
    public Logger(ConsoleUI ui) => _console = ui.Console;
    /// <summary>Writes an informational message.</summary>
    public void Info(string message) => Log("INFO", Theme.Primary, message);
    /// <summary>Writes a successful-operation message.</summary>
    public void Success(string message) => Log(" OK ", Theme.Success, message);
    /// <summary>Writes a warning message.</summary>
    public void Warning(string message) => Log("WARN", Theme.Warning, message);
    /// <summary>Writes an error message.</summary>
    public void Error(string message) => Log("ERR ", Theme.Error, message);
    /// <summary>Writes a diagnostic message.</summary>
    public void Debug(string message) => Log("DEBUG", Theme.Muted, message);
    private void Log(string level, Color color, string message)
    {
        ArgumentNullException.ThrowIfNull(message);
        _console.MarkupLine($"[{Theme.Muted.ToMarkup()}]{DateTimeOffset.Now:HH:mm:ss}[/] [{color.ToMarkup()}]{level}[/]  {Markup.Escape(message)}");
    }
}
