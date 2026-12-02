using Spectre.Console;

namespace NodeAgent.UI.Components;

/// <summary>Provides terminal prompts and selection menus.</summary>
public sealed class Prompt
{
    private readonly IAnsiConsole _console;
    /// <summary>Creates a prompt component.</summary>
    public Prompt(ConsoleUI ui) => _console = ui.Console;

    /// <summary>Prompts for a non-empty line of text.</summary>
    public string Ask(string question, string? defaultValue = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(question);
        var prompt = new TextPrompt<string>(question).PromptStyle(new Style(Theme.Primary)).AllowEmpty();
        if (defaultValue is not null) prompt.DefaultValue(defaultValue);
        return _console.Prompt(prompt);
    }

    /// <summary>Asks the user to choose one of the supplied options.</summary>
    public T Select<T>(string question, IEnumerable<T> choices) where T : notnull
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(question);
        ArgumentNullException.ThrowIfNull(choices);
        var options = choices.ToArray();
        if (options.Length == 0) throw new ArgumentException("At least one choice is required.", nameof(choices));
        return _console.Prompt(new SelectionPrompt<T>().Title(question).PageSize(Math.Clamp(options.Length, 3, 10)).AddChoices(options));
    }

    /// <summary>Asks a yes/no question with the specified default.</summary>
    public bool Confirm(string question, bool defaultValue = true)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(question);
        return _console.Confirm(question, defaultValue);
    }
}
