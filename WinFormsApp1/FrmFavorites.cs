using WinFormsApp1.Interfaces;
using WinFormsApp1.Services;
using System.Globalization;

namespace WinFormsApp1;

public partial class FrmFavorites : Form
{
    public FrmFavorites() => InitializeComponent();

    public FrmFavorites(IRateRepository repo, ICurrencyConverter converter, FavoritesService favorites,
        Action<string,string> open) : this()
    {
        var day = repo.GetLatest();
        bool Available() => day != null && grid.CurrentRow is { } r && r.Cells.Cast<DataGridViewCell>().All(c => c.Value is string key && day.Rates.ContainsKey(key));
        void RefreshRows()
        {
            grid.Rows.Clear();
            foreach (var (a,b) in favorites.Items)
            {
                grid.Rows.Add(a,b);
            }
            lblDate.Text = grid.Rows.Count == 0 ? "أضف زوجاً من شاشة التحويل ليظهر هنا" :
                $"تاريخ الأسعار   {day?.Date:yyyy-MM-dd}";
            btnRemove.Enabled = grid.Rows.Count > 0;
            btnOpen.Enabled = Available();
        }
        grid.SelectionChanged += (_,_) =>
            btnOpen.Enabled = Available();
        btnOpen.Click += (_,_) =>
        {
            if (grid.CurrentRow is { } row && row.Cells[0].Value is string a && row.Cells[1].Value is string b)
                open(a, b);
        };
        grid.CellDoubleClick += (_,e) => { if (e.RowIndex >= 0 && e.ColumnIndex >= 0) btnOpen.PerformClick(); };
        btnRemove.Click += (_,_) =>
        {
            if (grid.CurrentRow is not { } row || row.Cells[0].Value is not string a || row.Cells[1].Value is not string b) return;
            favorites.Remove(a, b);
            RefreshRows();
        };
        RefreshRows();
    }
}


