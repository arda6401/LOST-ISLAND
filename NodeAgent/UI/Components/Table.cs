using Spectre.Console;

namespace NodeAgent.UI.Components;

/// <summary>Builds and renders a themed table of text rows.</summary>
public sealed class Table
{
    private readonly IAnsiConsole _console;
    private readonly Spectre.Console.Table _table = new();

    /// <summary>Creates a table with the supplied column headings.</summary>
    public Table(ConsoleUI ui, params string[] columns)
    {
        ArgumentNullException.ThrowIfNull(ui);
        ArgumentNullException.ThrowIfNull(columns);
        _console = ui.Console;
        _table.Border(TableBorder.Rounded).BorderColor(Theme.Border);
        foreach (var column in columns)
            _table.AddColumn(new TableColumn(new Text(column, new Style(Theme.Muted))));
    }

    /// <summary>Adds a row. Its cell count must match the table's columns.</summary>
    public Table AddRow(params string[] cells)
    {
        ArgumentNullException.ThrowIfNull(cells);
        _table.AddRow(cells.Select(cell => new Text(cell ?? string.Empty, new Style(Theme.Text))));
        return this;
    }

    /// <summary>Renders the table to the associated terminal.</summary>
    public void Render() => _console.Write(_table);
}

