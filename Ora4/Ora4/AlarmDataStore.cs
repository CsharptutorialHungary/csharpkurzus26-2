using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

namespace Ora4
{
    public sealed class AlarmDataStore
    {
        private readonly string _filePath;
        private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

        public AlarmDataStore(string? filePath = null)
        {
            _filePath = filePath ?? Path.Combine(AppContext.BaseDirectory, "alarm.json");
        }

        public AlarmData Load()
        {
            if (!File.Exists(_filePath))
                return new AlarmData(null, false);

            try
            {
                string json = File.ReadAllText(_filePath);
                return JsonSerializer.Deserialize<AlarmData>(json, JsonOptions)
                       ?? new AlarmData(null, false);
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Hiba az ébresztő JSON adatainak feldolgozásakor: {ex.Message}");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Hiba az ébresztőfájl olvasásakor: {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"Nincs jogosultság az ébresztőfájl olvasásához: {ex.Message}");
            }

            return new AlarmData(null, false);
        }

        public void Save(AlarmData data)
        {
            try
            {
                string? directory = Path.GetDirectoryName(_filePath);
                if (!string.IsNullOrEmpty(directory))
                    Directory.CreateDirectory(directory);

                string json = JsonSerializer.Serialize(data, JsonOptions);
                File.WriteAllText(_filePath, json);
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Hiba az ébresztő JSON adatainak előállításakor: {ex.Message}");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Hiba az ébresztőfájl mentésekor: {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"Nincs jogosultság az ébresztőfájl mentéséhez: {ex.Message}");
            }
        }
    }

}
