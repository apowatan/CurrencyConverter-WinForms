using System;
using System.Collections.Generic;
using System.Linq;

namespace WinFormsApp1.Models
{
    public class DailyExchangeRates : BaseRecord
    {
        private string _baseCurrency = "USD";
        private readonly Dictionary<string, decimal> _rates;

        public string BaseCurrency
        {
            get => _baseCurrency;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("العملة المرجعية غير صالحة.");
                _baseCurrency = value.Trim().ToUpperInvariant();
            }
        }

        public IReadOnlyDictionary<string, decimal> Rates => _rates;

        public DailyExchangeRates(DateTime date, string baseCurrency, Dictionary<string, decimal> rates)
            : base(date)
        {
            BaseCurrency = baseCurrency;
            _rates = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

            if (rates != null)
            {
                foreach (var item in rates)
                {
                    if (!string.IsNullOrWhiteSpace(item.Key))
                    {
                        _rates[item.Key.Trim().ToUpperInvariant()] = item.Value;
                    }
                }
            }

            Validate();
        }

        public override void Validate()
        {
            if (!string.Equals(BaseCurrency, "USD", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("يجب أن تكون العملة المرجعية في الملف هي USD.");

            if (_rates == null || _rates.Count == 0)
                throw new InvalidOperationException("الملف لا يحتوي على أي أسعار عملات.");

            if (!_rates.ContainsKey("USD") || _rates["USD"] != 1m)
                throw new InvalidOperationException("يجب أن يحتوي الملف على USD بسعر يساوي 1.");

            if (_rates.Values.Any(rate => rate <= 0m))
                throw new InvalidOperationException("جميع أسعار الصرف يجب أن تكون قيماً موجبة أكبر من صفر.");
        }

        public override string GetSummary()
        {
            return $"{base.GetSummary()} | عدد العملات: {_rates.Count}";
        }
    }
}
