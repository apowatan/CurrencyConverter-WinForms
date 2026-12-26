using WinFormsApp1.Interfaces;
using WinFormsApp1.Services;
using System.Globalization;

namespace WinFormsApp1;

public partial class FrmConvert : Form
{
    public FrmConvert() => InitializeComponent();

    public FrmConvert(IRateRepository repo, ICurrencyConverter converter, FavoritesService favorites,
        string from = "USD", string to = "ILS") : this()
    {
        var day = repo.GetLatest();
        if (day == null)
        {
            lblDate.Text = "استورد ملف أسعار أولاً من شاشة الأسعار";
            btnSwap.Enabled = btnConvert.Enabled = btnAddFavorite.Enabled = false;
            return;
        }
        lblDate.Text = $"تاريخ الأسعار   {day.Date:yyyy-MM-dd}";
        var codes = day.Rates.Keys.Order().ToArray();
        cmbFrom.Items.AddRange(codes);
        cmbTo.Items.AddRange(codes);
        cmbFrom.SelectedItem = codes.Contains(from) ? from : day.BaseCurrency;
        cmbTo.SelectedItem = codes.Contains(to) ? to : codes.FirstOrDefault(c => c != cmbFrom.Text) ?? from;

        void Calculate()
        {
            string a = cmbFrom.Text, b = cmbTo.Text;
            btnAddFavorite.Enabled = a != b;
            btnAddFavorite.Text = favorites.Items.Contains(Tuple.Create(a,b)) ? "محفوظ في المفضلة ★" : "إضافة إلى المفضلة ☆";
            lblUnitRate.Text = "";
            try
            {
                lblUnitRate.Text = $"\u200E1 {a} = {converter.GetUnitRate(a,b,day):0.########} {b}";
                string input = txtAmount.Text.Trim().Replace('٫','.').Replace(',','.');
                for (int i = 0; i < 10; i++)
                    input = input.Replace((char)('٠' + i), (char)('0' + i));
                if (!decimal.TryParse(input, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal amount))
                {
                    lblResult.Text = "أدخل مبلغاً غير سالب بدون فواصل الآلاف";
                    return;
                }
                lblResult.Text = $"\u200E{converter.Convert(amount,a,b,day):#,##0.00######} {b}";
            }
            catch (OverflowException) { lblResult.Text = "القيمة أكبر من النطاق المسموح"; }
        }

        btnConvert.Click += (_, _) => Calculate();
        txtAmount.TextChanged += (_, _) => Calculate();
        cmbFrom.SelectedIndexChanged += (_, _) => Calculate();
        cmbTo.SelectedIndexChanged += (_, _) => Calculate();
        btnSwap.Click += (_, _) =>
        {
            int old = cmbFrom.SelectedIndex;
            cmbFrom.SelectedIndex = cmbTo.SelectedIndex;
            cmbTo.SelectedIndex = old;
        };
        btnAddFavorite.Click += (_, _) =>
        {
            if (!favorites.Items.Contains(Tuple.Create(cmbFrom.Text,cmbTo.Text)))
                favorites.Add(cmbFrom.Text,cmbTo.Text);
            Calculate();
        };
        Calculate();
    }
}

