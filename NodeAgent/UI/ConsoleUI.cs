using Spectre.Console;

namespace NodeAgent.UI;

/// <summary>Entry point for shared console rendering and terminal capabilities.</summary>
public sealed class ConsoleUI
{
    /// <summary>Creates a UI facade over the selected Spectre.Console instance.</summary>
    public ConsoleUI(IAnsiConsole? console = null) => Console = console ?? AnsiConsole.Console;
    /// <summary>The console used by this UI instance.</summary>
    public IAnsiConsole Console { get; }
    /// <summary>Writes plain text using the application text color.</summary>
    public void Write(string text) => Console.MarkupLine($"[{Theme.Text.ToMarkup()}]{Markup.Escape(text)}[/]");
}
