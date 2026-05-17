#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace диплом
{
    public static class TranslatorService
    {
        private static readonly HttpClient _client = new HttpClient();

        public static async Task<string> TranslateAsync(string text)
        {
            try
            {
                string url = $"https://api.mymemory.translated.net/get?q={Uri.EscapeDataString(text)}&langpair=en|uk";
                HttpResponseMessage response = await _client.GetAsync(url);
                response.EnsureSuccessStatusCode();

                string json = await response.Content.ReadAsStringAsync();
                using JsonDocument doc = JsonDocument.Parse(json);

                if (doc.RootElement.TryGetProperty("responseData", out JsonElement responseData) &&
                    responseData.TryGetProperty("translatedText", out JsonElement translated))
                {
                    return translated.GetString();
                }
                return "Переклад не знайдено";
            }
            catch (Exception ex)
            {
                return $"Помилка мережі: {ex.Message}";
            }
        }

        public static async Task<string> TranslateToEnglishAsync(string text)
        {
            try
            {
                string url = $"https://api.mymemory.translated.net/get?q={Uri.EscapeDataString(text)}&langpair=uk|en";
                HttpResponseMessage response = await _client.GetAsync(url);
                response.EnsureSuccessStatusCode();

                string json = await response.Content.ReadAsStringAsync();
                using JsonDocument doc = JsonDocument.Parse(json);

                if (doc.RootElement.TryGetProperty("responseData", out JsonElement responseData) &&
                    responseData.TryGetProperty("translatedText", out JsonElement translated))
                {
                    return translated.GetString();
                }
                return "Translation not found";
            }
            catch (Exception ex)
            {
                return $"Network error: {ex.Message}";
            }
        }
    }

    public static class HistoryManager
    {
        private static readonly string FilePath = Path.Combine(AppContext.BaseDirectory, "history.json");
        private static List<HistoryItem> _history = new List<HistoryItem>();

        public static void Load()
        {
            if (File.Exists(FilePath))
            {
                try
                {
                    string json = File.ReadAllText(FilePath);
                    _history = JsonSerializer.Deserialize<List<HistoryItem>>(json) ?? new List<HistoryItem>();
                }
                catch { _history = new List<HistoryItem>(); }
            }
        }

        public static void Add(string original, string translated, string direction)
        {
            _history.Add(new HistoryItem
            {
                DateTime = DateTime.Now,
                Original = original,
                Translated = translated,
                Direction = direction
            });
            Save();
        }

        public static List<HistoryItem> GetAll() => _history;

        public static void Clear()
        {
            _history.Clear();
            if (File.Exists(FilePath)) File.Delete(FilePath);
        }

        public static void ExportToFile(string path)
        {
            using StreamWriter sw = new StreamWriter(path);
            sw.WriteLine("=== ІСТОРІЯ ПЕРЕКЛАДІВ LINGUAFLOW ===");
            sw.WriteLine($"Дата експорту: {DateTime.Now}\n");
            foreach (var item in _history)
            {
                sw.WriteLine($"[{item.DateTime:dd.MM.yyyy HH:mm}] {item.Direction}");
                sw.WriteLine($"Оригінал: {item.Original}");
                sw.WriteLine($"Переклад: {item.Translated}");
                sw.WriteLine(new string('-', 40));
            }
        }

        private static void Save()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(FilePath, JsonSerializer.Serialize(_history, options));
        }

        public class HistoryItem
        {
            public DateTime DateTime { get; set; }
            public string Original { get; set; }
            public string Translated { get; set; }
            public string Direction { get; set; }
        }
    }

    public static class StatsManager
    {
        private static readonly string FilePath = Path.Combine(AppContext.BaseDirectory, "stats.json");
        public static int TotalTranslations { get; private set; }
        public static int WordsLearned { get; private set; }
        public static int CurrentStreak { get; private set; }
        private static DateTime _lastActivity;

        public static void Load()
        {
            if (File.Exists(FilePath))
            {
                try
                {
                    string json = File.ReadAllText(FilePath);
                    var data = JsonSerializer.Deserialize<StatsData>(json);
                    if (data != null)
                    {
                        TotalTranslations = data.TotalTranslations;
                        WordsLearned = data.WordsLearned;
                        CurrentStreak = data.CurrentStreak;
                        _lastActivity = data.LastActivity;
                    }
                }
                catch { Reset(); }
            }
            else Reset();
        }

        public static void AddTranslation()
        {
            TotalTranslations++;
            UpdateStreak();
            Save();
        }

        public static void AddLearnedWord()
        {
            WordsLearned++;
            UpdateStreak();
            Save();
        }

        private static void UpdateStreak()
        {
            if (_lastActivity.Date == DateTime.Now.Date) return;
            CurrentStreak = _lastActivity.Date == DateTime.Now.AddDays(-1).Date ? CurrentStreak + 1 : 1;
            _lastActivity = DateTime.Now;
        }

        private static void Reset()
        {
            TotalTranslations = 0;
            WordsLearned = 0;
            CurrentStreak = 0;
            _lastActivity = DateTime.Now;
        }

        private static void Save()
        {
            var data = new StatsData
            {
                TotalTranslations = TotalTranslations,
                WordsLearned = WordsLearned,
                CurrentStreak = CurrentStreak,
                LastActivity = _lastActivity
            };
            File.WriteAllText(FilePath, JsonSerializer.Serialize(data));
        }

        private class StatsData
        {
            public int TotalTranslations { get; set; }
            public int WordsLearned { get; set; }
            public int CurrentStreak { get; set; }
            public DateTime LastActivity { get; set; }
        }
    }
}