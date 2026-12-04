using NodeAgent.Screens;
using NodeAgent.UI;
using NodeAgent.UI.Components;

public class Program
{
    public static async Task Main(string[] args)
    {
        var ui = new ConsoleUI();
        var logger = Logger.Shared;
        using var cts = new CancellationTokenSource();

        Console.CancelKeyPress += (_, e) =>
        {
            e.Cancel = true; // Programı anında öldürme, temiz kapanışa izin ver
            logger.Warning("Shutdown requested (Ctrl+C)...");
            cts.Cancel();
        };

        AppDomain.CurrentDomain.ProcessExit += (_, _) => cts.Cancel();

        try
        {
            ConfigurationManager.Load();
            var configuration = ConfigurationManager.Config;
            if (configuration is null)
            {
                logger.Error("Configuration could not be loaded.");
                return;
            }

            var dashboard = new Dashboard(ui);
            MessageManager.Init();
            ConnectionManager.Start(cts.Token);
            NodeManager.StartNodeAgent();

            if (args.Contains("--interactive", StringComparer.OrdinalIgnoreCase))
            {
                dashboard.Render(configuration, interactive: true);
                await Task.Delay(Timeout.Infinite, cts.Token);
            }
            else
            {
                var consoleHandler = new ConsoleHandler(() => cts.Cancel());
                await dashboard.RunLiveAsync(configuration, consoleHandler, cts.Token);
            }
        }
        catch (OperationCanceledException) when (cts.IsCancellationRequested)
        {
            logger.Info("NodeAgent stopped cleanly.");
        }
        catch (Exception ex)
        {
            logger.Error($"Error loading configuration: {ex.Message}");
        }
    }
}
