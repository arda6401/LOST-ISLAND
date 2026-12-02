using NodeAgent.UI;
using NodeAgent.UI.Components;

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
        _logger = new Logger(ui);
    }

    /// <summary>Shows the application banner, server details, and component demonstrations.</summary>
    public void Render(Configuration configuration, bool interactive = false)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        _banner.Render("NODE AGENT", "1.0.0");
        _logger.Info("Industrial Developer Console initialized");
        _logger.Success($"Configuration loaded for {configuration.ServerName ?? "unnamed server"}");

        new Panel(_ui).Render("SERVER STATUS", $"Name: {configuration.ServerName ?? "not set"}\nAddress: {configuration.ServerIp ?? "not set"}:{configuration.Port}\nMain server port: {configuration.MainServerPort}");

        var table = new NodeAgent.UI.Components.Table(_ui, "Setting", "Value")
            .AddRow("Server name", configuration.ServerName ?? "not set")
            .AddRow("Server IP", configuration.ServerIp ?? "not set")
            .AddRow("Port", configuration.Port.ToString())
            .AddRow("Main server port", configuration.MainServerPort.ToString())
            .AddRow("Maximum nodes", configuration.MaxNodes.ToString());
        table.Render();

        new Progress(_ui).Render("Configuration load", 100);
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

