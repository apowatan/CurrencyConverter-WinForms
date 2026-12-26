using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using WinFormsApp1.Interfaces;
using WinFormsApp1.Models;

namespace WinFormsApp1.Services
{
    public class JsonRateRepository : IRateRepository
    {
        public SortedList<DateTime, DailyExchangeRates> Archive { get; } =
            new SortedList<DateTime, DailyExchangeRates>();

        private class ExchangeRatesDto
        {
            [JsonPropertyName("date")]
            public string? Date { get; set; }

            [JsonPropertyName("base")]
            public string? Base { get; set; }

            [JsonPropertyName("rates")]
            public Dictionary<string, decimal>? Rates { get; set; }
        }

        public int LoadDirectory(string folderPath, out List<string> errors)
        {
            errors = new List<string>();
            if (!Directory.Exists(folderPath))
                return 0;

            string[] jsonFiles = Directory.GetFiles(folderPath, "*.json");
            return ImportFiles(jsonFiles, out errors);
        }

        public int ImportFiles(IEnumerable<string> filePaths, out List<string> errors)
        {
            errors = new List<string>();
            int loadedCount = 0;

            foreach (string path in filePaths)
            {
                try
                {
                    DailyExchangeRates dailyRates = ReadSingleFile(path);
                    Archive[dailyRates.Date] = dailyRates;
                    loadedCount++;
                }
                catch (Exception ex)
                {
                    errors.Add($"{Path.GetFileName(path)}: {ex.Message}");
                }
            }

            return loadedCount;
        }

        private DailyExchangeRates ReadSingleFile(string filePath)
        {
            string json = File.ReadAllText(filePath);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            ExchangeRatesDto? dto = JsonSerializer.Deserialize<ExchangeRatesDto>(json, options);

            if (dto == null)
                throw new InvalidDataException("ملف JSON فارغ أو غير صالح.");

            if (string.IsNullOrWhiteSpace(dto.Date) ||
                !DateTime.TryParseExact(dto.Date.Trim(), "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate))
            {
                throw new FormatException("صيغة التاريخ غير صحيحة (المطلوب yyyy-MM-dd).");
            }

            if (dto.Rates == null)
                throw new InvalidDataException("قسم الأسعار (rates) مفقود في الملف.");

            return new DailyExchangeRates(parsedDate, dto.Base ?? string.Empty, dto.Rates);
        }

        public DailyExchangeRates? GetByDate(DateTime date)
        {
            return Archive.TryGetValue(date.Date, out DailyExchangeRates? value) ? value : null;
        }

        public DailyExchangeRates? GetLatest()
        {
            if (Archive.Count == 0)
                return null;

            return Archive.Values[Archive.Count - 1];
        }
    }
}
