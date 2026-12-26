using System;
using System.Collections.Generic;
using System.Linq;

namespace WinFormsApp1.Services
{
    public class FavoritesService
    {
        private readonly List<Tuple<string, string>> _favorites = new List<Tuple<string, string>>();

        public IReadOnlyList<Tuple<string, string>> Items => _favorites;

        public bool Add(string fromCurrency, string toCurrency)
        {
            string from = fromCurrency.Trim().ToUpperInvariant();
            string to = toCurrency.Trim().ToUpperInvariant();

            bool exists = _favorites.Any(pair =>
                pair.Item1.Equals(from, StringComparison.OrdinalIgnoreCase) &&
                pair.Item2.Equals(to, StringComparison.OrdinalIgnoreCase));

            if (exists)
                return false;

            _favorites.Add(Tuple.Create(from, to));
            return true;
        }

        public bool Remove(string fromCurrency, string toCurrency)
        {
            var match = _favorites.FirstOrDefault(pair =>
                pair.Item1.Equals(fromCurrency, StringComparison.OrdinalIgnoreCase) &&
                pair.Item2.Equals(toCurrency, StringComparison.OrdinalIgnoreCase));

            if (match == null)
                return false;

            return _favorites.Remove(match);
        }

        public void Clear()
        {
            _favorites.Clear();
        }
    }
}
