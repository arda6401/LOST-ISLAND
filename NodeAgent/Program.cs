using Spectre.Console;
using NodeAgent.Screens;
using NodeAgent.UI;

public class Program
{
    public static void Main(string[] args)
    {
        var ui = new ConsoleUI();
        var logger = new NodeAgent.UI.Components.Logger(ui);
        try
        {
            ConfigurationManager.Load();
            if (ConfigurationManager.Config is null)
            {
                logger.Error("Configuration could not be loaded.");
                return;
            }

            new Dashboard(ui).Render(ConfigurationManager.Config, args.Contains("--interactive", StringComparer.OrdinalIgnoreCase));
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[{Theme.Error.ToMarkup()}]Error loading configuration: {Markup.Escape(ex.Message)}[/]");
        }
    }
}
