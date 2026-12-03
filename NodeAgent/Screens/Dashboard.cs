using NodeAgent.UI;
using NodeAgent.UI.Components;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace NodeAgent.Screens;

/// <summary>Terminal dashboard demonstrating the NodeAgent console components.</summary>
public sealed class Dashboard
{
    private readonly ConsoleUI _ui;
    private readonly Banner _banner;
    private readonly Logger _logger;

    /// <summary>Creates the dashboard with its shared UI facade.</summary>
    public Dashboard(ConsoleUI ui)
    {
        _ui = ui ?? throw new ArgumentNullException(nameof(ui));
        _banner = new Banner(ui);
        _logger = Logger.Shared;
    }

    /// <summary>Runs a live-updating server table, scrolling log view, and bottom command prompt until cancellation.</summary>
    public async Task RunLiveAsync(Configuration configuration, ConsoleHandler consoleHandler, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentNullException.ThrowIfNull(consoleHandler);

        _logger.SetLiveMode(true);
        try
        {
            await _ui.Console.Live(BuildLiveView(configuration, consoleHandler.CurrentInput))
                .AutoClear(false)
                .Overflow(VerticalOverflow.Ellipsis)
                .StartAsync(async ctx =>
                {
                    while (!ct.IsCancellationRequested)
                    {
                        consoleHandler.PollInput();
                        ctx.UpdateTarget(BuildLiveView(configuration, consoleHandler.CurrentInput));
                        ctx.Refresh();
                        try
                        {
                            await Task.Delay(100, ct).ConfigureAwait(false);
                        }
                        catch (OperationCanceledException)
                        {
                            break;
                        }
                    }
                }).ConfigureAwait(false);
        }
        finally
        {
            _logger.SetLiveMode(false);
        }
    }

    private IRenderable BuildLiveView(Configuration configuration, string currentInput)
    {
        var servers = NodeManager.GetServerStates();
        int activeCount = servers.Count(s => s.Status is GameServerState.ServerStatus.Starting
            or GameServerState.ServerStatus.Ready
            or GameServerState.ServerStatus.InMatch);

        var header = new Spectre.Console.Panel(new Markup(
            $"[{Theme.Primary.ToMarkup()}]NODE AGENT[/] [{Theme.Muted.ToMarkup()}]v1.0.0[/]  |  " +
            $"[{Theme.Text.ToMarkup()}]{Markup.Escape(configuration.ServerName ?? "unnamed")}[/]  |  " +
            $"[{Theme.Muted.ToMarkup()}]{Markup.Escape(configuration.ServerIp ?? "127.0.0.1")}:{configuration.Port}[/]  |  " +
            $"Active: [{Theme.Success.ToMarkup()}]{activeCount}[/]/{configuration.MaxNodes}"))
        {
            Border = BoxBorder.Rounded,
            BorderStyle = new Style(Theme.Border),
            Padding = new Padding(1, 0)
        };

        var serverTable = new Spectre.Console.Table()
            .Border(TableBorder.Rounded)
            .BorderColor(Theme.Border)
            .Expand();
        serverTable.AddColumn(new TableColumn(new Text("Instance", new Style(Theme.Muted))));
        serverTable.AddColumn(new TableColumn(new Text("Port", new Style(Theme.Muted))));
        serverTable.AddColumn(new TableColumn(new Text("PID", new Style(Theme.Muted))));
        serverTable.AddColumn(new TableColumn(new Text("Status", new Style(Theme.Muted))));
        serverTable.AddColumn(new TableColumn(new Text("Uptime", new Style(Theme.Muted))));
        serverTable.AddColumn(new TableColumn(new Text("Log File", new Style(Theme.Muted))));

        if (servers.Count == 0)
        {
            serverTable.AddRow(
                new Text("-", new Style(Theme.Muted)),
                new Text("-", new Style(Theme.Muted)),
                new Text("-", new Style(Theme.Muted)),
                new Text("No active instances", new Style(Theme.Muted)),
                new Text("-", new Style(Theme.Muted)),
                new Text("-", new Style(Theme.Muted)));
        }
        else
        {
            foreach (var s in servers)
            {
                var statusColor = s.Status switch
                {
                    GameServerState.ServerStatus.Ready or GameServerState.ServerStatus.InMatch => Theme.Success,
                    GameServerState.ServerStatus.Starting or GameServerState.ServerStatus.Stopping => Theme.Warning,
                    GameServerState.ServerStatus.Failed => Theme.Error,
                    _ => Theme.Muted
                };

                string uptime = s.Uptime is { } u ? $"{(int)u.TotalMinutes:D2}:{u.Seconds:D2}" : "-";
                serverTable.AddRow(
                    new Text(s.InstanceID ?? "-", new Style(Theme.Text)),
                    new Text(s.Port.ToString(), new Style(Theme.Text)),
                    new Text(s.ProccesID?.ToString() ?? "-", new Style(Theme.Text)),
                    new Text(s.Status.ToString(), new Style(statusColor)),
                    new Text(uptime, new Style(Theme.Muted)),
                    new Text(s.logFilePath ?? "-", new Style(Theme.Muted)));
            }
        }

        var logs = _logger.GetRecentLogs(12);
        string logMarkup = logs.Length == 0
            ? $"[{Theme.Muted.ToMarkup()}]Waiting for logs...[/]"
            : string.Join('\n', logs.Select(l =>
                $"[{Theme.Muted.ToMarkup()}]{l.Timestamp:HH:mm:ss}[/] [{l.Color.ToMarkup()}]{l.Level}[/]  {Markup.Escape(l.Message)}"));

        var logPanel = new Spectre.Console.Panel(new Markup(logMarkup))
        {
            Header = new PanelHeader(" RECENT LOGS ", Justify.Left),
            Border = BoxBorder.Rounded,
            BorderStyle = new Style(Theme.Border),
            Padding = new Padding(1, 0)
        }.Expand();

        var inputPanel = new Spectre.Console.Panel(new Markup(
            $"[{Theme.Primary.ToMarkup()}]>[/] [{Theme.Text.ToMarkup()}]{Markup.Escape(currentInput)}[/][{Theme.Primary.ToMarkup()}]_[/]"))
        {
            Header = new PanelHeader(" COMMAND (help | status | start | exit) ", Justify.Left),
            Border = BoxBorder.Rounded,
            BorderStyle = new Style(Theme.Primary),
            Padding = new Padding(1, 0)
        }.Expand();

        return new Rows(header, serverTable, logPanel, inputPanel);
    }

    /// <summary>Shows the application banner, server details, and component demonstrations.</summary>
    public void Render(Configuration configuration, bool interactive = false)
    {
        Console.Clear();
        ArgumentNullException.ThrowIfNull(configuration);
        _banner.Render("NODE AGENT", "1.0.0");
        _logger.Info("Industrial Developer Console initialized");
        _logger.Success($"Configuration loaded for {configuration.ServerName ?? "unnamed server"}");

        new NodeAgent.UI.Components.Panel(_ui).Render("SERVER STATUS", $"Name: {configuration.ServerName ?? "not set"}\nAddress: {configuration.ServerIp ?? "not set"}:{configuration.Port}\nMain server port: {configuration.MainServerPort}");

        var table = new NodeAgent.UI.Components.Table(_ui, "Setting", "Value")
            .AddRow("Server name", configuration.ServerName ?? "not set")
            .AddRow("Server IP", configuration.ServerIp ?? "not set")
            .AddRow("Port", configuration.Port.ToString())
            .AddRow("Main server port", configuration.MainServerPort.ToString())
            .AddRow("Maximum nodes", configuration.MaxNodes.ToString());
        table.Render();

        new NodeAgent.UI.Components.Progress(_ui).Render("Configuration load", 100);
        if (interactive)
        {
            var prompt = new Prompt(_ui);
            var action = prompt.Select("Choose a demo action", new[] { "Show server summary", "Exit demo" });
            if (action == "Show server summary")
                _logger.Info($"{configuration.ServerName ?? "Server"} accepts up to {configuration.MaxNodes} nodes.");
            else
                _logger.Info("Demo closed.");
        }
        else
        {
            _logger.Debug("Run with --interactive to try the selection prompt.");
        }
    }
}
