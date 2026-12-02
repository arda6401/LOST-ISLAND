using Spectre.Console;

namespace NodeAgent.UI.Components;

/// <summary>Displays a progress bar or spinner for terminal work.</summary>
public sealed class Progress
{
    private readonly IAnsiConsole _console;
    /// <summary>Creates a progress renderer.</summary>
    public Progress(ConsoleUI ui) => _console = ui.Console;

    /// <summary>Renders a non-animated progress bar for a known completion value.</summary>
    public void Render(string description, double value, double maximum = 100)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(description);
        if (!double.IsFinite(maximum) || maximum <= 0) throw new ArgumentOutOfRangeException(nameof(maximum));
        if (!double.IsFinite(value) || value < 0 || value > maximum) throw new ArgumentOutOfRangeException(nameof(value));
        var ratio = value / maximum;
        var width = Math.Clamp(_console.Profile.Width - 26, 10, 60);
        var filled = (int)Math.Round(width * ratio);
        _console.MarkupLine($"[{Theme.Text.ToMarkup()}]{Markup.Escape(description)}[/]");
        _console.MarkupLine($"[{Theme.Success.ToMarkup()}]{new string('#', filled)}[/][{Theme.Border.ToMarkup()}]{new string('-', width - filled)}[/] [{Theme.Muted.ToMarkup()}]{ratio:P0}[/]");
    }

    /// <summary>Runs asynchronous work while displaying Spectre.Console's terminal spinner.</summary>
    public Task RunAsync(string description, Func<Task> operation, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(description);
        ArgumentNullException.ThrowIfNull(operation);
        return _console.Status().Spinner(Spinner.Known.Dots).SpinnerStyle(new Style(Theme.Primary))
            .StartAsync(description, async _ => await operation().WaitAsync(cancellationToken).ConfigureAwait(false));
    }
}
