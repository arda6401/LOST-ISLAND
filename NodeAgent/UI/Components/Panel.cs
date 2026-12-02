using Spectre.Console;

namespace NodeAgent.UI.Components;

/// <summary>Renders compact titled content panels with terminal-aware width.</summary>
public sealed class Panel
{
    private readonly IAnsiConsole _console;
    /// <summary>Creates a panel renderer.</summary>
    public Panel(ConsoleUI ui) => _console = ui.Console;

    /// <summary>Writes content inside a themed Spectre.Console panel.</summary>
    public void Render(string title, string content)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentNullException.ThrowIfNull(content);
        var panel = new Spectre.Console.Panel(new Text(content, new Style(Theme.Text)))
        {
            Header = new PanelHeader($" {Markup.Escape(title)} ", Justify.Left),
            Border = BoxBorder.Rounded,
            BorderStyle = new Style(Theme.Border),
            Padding = new Padding(1, 0)
        };
        _console.Write(panel);
    }
}
