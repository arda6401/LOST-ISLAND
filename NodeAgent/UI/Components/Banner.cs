using Spectre.Console;

namespace NodeAgent.UI.Components;

/// <summary>Displays application identity and basic runtime information.</summary>
public sealed class Banner
{
    private readonly IAnsiConsole _console;
    /// <summary>Creates a banner renderer.</summary>
    public Banner(ConsoleUI ui) => _console = ui.Console;
    /// <summary>Renders the title, version, platform, and runtime.</summary>
    public void Render(string applicationName, string version)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(applicationName);
        ArgumentException.ThrowIfNullOrWhiteSpace(version);
        var rule = new string('=', Math.Clamp(_console.Profile.Width, 40, 100));
        _console.MarkupLine($"[{Theme.Border.ToMarkup()}]{rule}[/]");
        _console.MarkupLine($"[{Theme.Primary.ToMarkup()}]  {Markup.Escape(applicationName)}[/] [{Theme.Muted.ToMarkup()}]v{Markup.Escape(version)}[/]");
        var platform = OperatingSystem.IsWindows() ? "Windows" : Environment.OSVersion.Platform.ToString();
        _console.MarkupLine($"[{Theme.Muted.ToMarkup()}]  {Markup.Escape(platform)}  |  .NET {Environment.Version}  |  {DateTimeOffset.Now:yyyy-MM-dd HH:mm:ss zzz}[/]");
        _console.MarkupLine($"[{Theme.Border.ToMarkup()}]{rule}[/]");
    }
}
