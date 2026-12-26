using System;
using WinFormsApp1.Interfaces;
using WinFormsApp1.Models;

namespace WinFormsApp1.Services
{
    public class CurrencyConverterService : ICurrencyConverter
    {
        public decimal Convert(decimal amount, string fromCurrency, string toCurrency, DailyExchangeRates dailyRates)
        {
            if (amount < 0m)
                throw new ArgumentException("يجب إدخال مبلغ غير سالب.");

            decimal unitRate = GetUnitRate(fromCurrency, toCurrency, dailyRates);
            return amount * unitRate;
        }

        public decimal GetUnitRate(string fromCurrency, string toCurrency, DailyExchangeRates dailyRates)
        {
            if (dailyRates == null)
                throw new ArgumentNullException(nameof(dailyRates), "لا توجد أسعار متاحة للتحويل.");

            if (!dailyRates.Rates.TryGetValue(fromCurrency, out decimal fromRate))
                throw new ArgumentException($"العملة المصدر ({fromCurrency}) غير موجودة.");

            if (!dailyRates.Rates.TryGetValue(toCurrency, out decimal toRate))
                throw new ArgumentException($"العملة الهدف ({toCurrency}) غير موجودة.");

            return toRate / fromRate;
        }
    }
}
