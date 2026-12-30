using System.Text.Json;
using SubscriptionTracker.Models;

namespace SubscriptionTracker.Data
{
    /// <summary>
    /// Implementace úložiště předplatných pomocí souboru ve formátu JSON.
    /// </summary>
    public class JsonSubscriptionRepository : ISubscriptionRepository
    {
        private const string ApplicationFolderName = "SubscriptionTracker";
        private const string DataFileName = "subscriptions.json";

        private static readonly JsonSerializerOptions SerializerOptions = new()
        {
            WriteIndented = true
        };

        private readonly string _filePath;

        public string FilePath => _filePath;

        public JsonSubscriptionRepository(string? customFilePath = null)
        {
            _filePath = string.IsNullOrWhiteSpace(customFilePath)
                ? BuildDefaultFilePath()
                : customFilePath;
        }

        public List<Subscription> LoadAll()
        {
            if (!File.Exists(_filePath))
            {
                return [];
            }

            string json = File.ReadAllText(_filePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                return [];
            }

            return JsonSerializer.Deserialize<List<Subscription>>(json, SerializerOptions) ?? [];
        }

        public void SaveAll(IEnumerable<Subscription> subscriptions)
        {
            ArgumentNullException.ThrowIfNull(subscriptions);

            string? directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string json = JsonSerializer.Serialize(subscriptions, SerializerOptions);
            File.WriteAllText(_filePath, json);
        }

        private static string BuildDefaultFilePath()
        {
            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            return Path.Combine(localAppData, ApplicationFolderName, DataFileName);
        }
    }
}
