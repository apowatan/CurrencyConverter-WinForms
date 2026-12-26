using WinFormsApp1.Models;

namespace WinFormsApp1.Interfaces
{
    public interface ICurrencyConverter
    {
        decimal Convert(decimal amount, string fromCurrency, string toCurrency, DailyExchangeRates dailyRates);
        decimal GetUnitRate(string fromCurrency, string toCurrency, DailyExchangeRates dailyRates);
    }
}
