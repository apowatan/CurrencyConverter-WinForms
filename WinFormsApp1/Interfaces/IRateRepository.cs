using System;
using System.Collections.Generic;
using WinFormsApp1.Models;

namespace WinFormsApp1.Interfaces
{
    public interface IRateRepository
    {
        SortedList<DateTime, DailyExchangeRates> Archive { get; }
        int LoadDirectory(string folderPath, out List<string> errors);
        int ImportFiles(IEnumerable<string> filePaths, out List<string> errors);
        DailyExchangeRates? GetByDate(DateTime date);
        DailyExchangeRates? GetLatest();
    }
}
