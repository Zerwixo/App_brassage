using System.Text.Json;

namespace MonApp;

public static class Data
{
    private static readonly string SavePath = Path.Combine(FileSystem.AppDataDirectory, "brassage_data.json");

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        IncludeFields = true
    };

    public static ListeRecette RecuperationData()
    {
        try
        {
            if (!File.Exists(SavePath))
            {
                return new ListeRecette();
            }

            string json = File.ReadAllText(SavePath);
            ListeRecette? data = JsonSerializer.Deserialize<ListeRecette>(json, JsonOptions);

            return data ?? new ListeRecette();
        }
        catch
        {
            return new ListeRecette();
        }
    }

    public static void SauvegardeData(ListeRecette data)
    {
        string json = JsonSerializer.Serialize(data, JsonOptions);
        File.WriteAllText(SavePath, json);
    }
}