using System;
using System.Collections.Generic;

namespace WinFormsApp1.Models
{
    public class CurrencyRateRow
    {
        public string Code { get; set; } = string.Empty;
        public string CurrencyName { get; set; } = string.Empty;
        public decimal RatePerUsd { get; set; }

        private static readonly Dictionary<string, string> ArabicNames =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "USD", "دولار أمريكي" },
                { "ILS", "شيكل" },
                { "JOD", "دينار أردني" },
                { "EGP", "جنيه مصري" },
                { "SAR", "ريال سعودي" },
                { "AED", "درهم إماراتي" },
                { "KWD", "دينار كويتي" },
                { "QAR", "ريال قطري" },
                { "BHD", "دينار بحريني" },
                { "OMR", "ريال عماني" },
                { "TRY", "ليرة تركية" }
            };

        public static string GetArabicName(string code)
        {
            return ArabicNames.TryGetValue(code, out string? name) ? name : code;
        }
    }
}

