// Handles reading and writing game data to a JSON file
using CA2_Words.Properties;
using System.Text.Json;

public class JsonStorage
{
    private readonly string _fileName;

    public JsonStorage(string fileName)
    {
        _fileName = fileName;
    }

    // Load game data from file or return new data if file doesn't exist or fails
    public GameData LoadData()
    {
        if (File.Exists(_fileName))
        {
            try
            {
                string jsonText = File.ReadAllText(_fileName);
                return JsonSerializer.Deserialize<GameData>(jsonText) ?? new GameData();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{Resources.ErorLoadingData} {ex.Message}");
                return new GameData();
            }
        }
        return new GameData();
    }

    // Save game data to file
    public void SaveData(GameData data)
    {
        try
        {
            string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_fileName, json);
        }
        catch (Exception ex)
        {
            Console.WriteLine(Resources.SavingEror + ex.Message);
        }
    }
}
