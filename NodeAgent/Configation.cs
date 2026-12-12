using System.Text.Json;


public class Configuration
{
    public string? ServerName { get; set; }
    public int Port { get; set; }
    public string? ServerIp { get; set; }
    public int MainServerPort { get; set; }
    public int MaxNodes { get; set; }
    public string? ServerPath { get; set; }
    public string? NodeId { get; set; }
    public bool DebugMode { get; set; }


}
public static class ConfigurationManager
{
    private const string ConfigFilePath = "config.json";
    public static Configuration? Config { get; private set; }

    public static void Load()
    {
        if (!File.Exists(ConfigFilePath))
        {
            throw new FileNotFoundException($"Configuration file '{ConfigFilePath}' not found.");
        }
        try
        {
            string json = File.ReadAllText(ConfigFilePath);
            Config = JsonSerializer.Deserialize<Configuration>(json);
        }
        catch (Exception ex)
        {
            throw new Exception($"Error reading configuration file: {ex.Message}");
        }
    }

    /* public static void Save()
     {
         if (Config == null)
         {
             throw new InvalidOperationException("Configuration is not loaded.");
         }
         try
         {
             string json = JsonSerializer.Serialize(Config, new JsonSerializerOptions { WriteIndented = true });
             File.WriteAllText(ConfigFilePath, json);
         }
         catch (Exception ex)
         {
             throw new Exception($"Error writing configuration file: {ex.Message}");
         }
     }*/

}