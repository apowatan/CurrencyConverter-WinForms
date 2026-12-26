using WinFormsApp1.Interfaces;

namespace WinFormsApp1;

public partial class FrmAnalysis : Form
{
    private readonly List<(DateTime Date, decimal Price)> points = new();
    public FrmAnalysis() => InitializeComponent();

    public FrmAnalysis(IRateRepository repo) : this()
    {
        var codes = repo.Archive.Values.SelectMany(d => d.Rates.Keys)
            .Distinct().Where(c => c != "USD").Order().ToArray();
        if (codes.Length == 0)
        {
            lblStats.Text = "لا توجد أسعار للتحليل";
            draw.Enabled = false;
            return;
        }
        start.Value = repo.Archive.Keys.First();
        end.Value = repo.Archive.Keys.Last();
        cmbCurrency.Items.AddRange(codes);
        chart.Paint += DrawPrices;
        void RefreshPrices()
        {
            points.Clear();
            chart.Invalidate();
            if (start.Value.Date > end.Value.Date)
            {
                lblStats.Text = "يجب أن يسبق تاريخ البداية تاريخ النهاية أو يساويه";
                return;
            }
            foreach (var day in repo.Archive.Values)
                if (day.Date >= start.Value.Date && day.Date <= end.Value.Date &&
                    day.Rates.TryGetValue(cmbCurrency.Text, out decimal price))
                    points.Add((day.Date,price));
            if (points.Count == 0)
            {
                lblStats.Text = "لا توجد بيانات ضمن الفترة المختارة";
                return;
            }
            var prices = points.Select(p => p.Price).ToArray();
            lblStats.Text = $"عدد الأيام   {prices.Length}      أدنى سعر   {prices.Min()}      أعلى سعر   {prices.Max()}\n" +
                $"المتوسط الحسابي   {prices.Average():0.######}";
        }
        draw.Click += (_,_) => RefreshPrices();
        start.ValueChanged += (_,_) => RefreshPrices();
        end.ValueChanged += (_,_) => RefreshPrices();
        cmbCurrency.SelectedIndexChanged += (_,_) => RefreshPrices();
        cmbCurrency.SelectedItem = codes.Contains("ILS") ? "ILS" : codes[0];
    }

    private void DrawPrices(object? sender, PaintEventArgs e)
    {
        if (points.Count == 0) return;
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        float scale = chart.Width / 640f;
        g.ScaleTransform(scale, scale);
        using var font = new Font("Segoe UI", 13, GraphicsUnit.Pixel);
        using var pen = new Pen(Color.Teal, 2.5f);
        decimal low = points.Min(p => p.Price), high = points.Max(p => p.Price);
        int days = (points.Last().Date - points.First().Date).Days;
        for (int i = 0; i <= 4; i++)
        {
            float y = 18 + 41*i;
            g.DrawLine(Pens.Gainsboro, 85,y,603,y);
            if (low != high || i == 2)
                g.DrawString((high-(high-low)*(i/4m)).ToString("0.####"),font,Brushes.SlateGray,3,y-9);
        }
        PointF? previous = null;
        float lastLabel = -100;
        foreach (var point in points)
        {
            float x = days == 0 ? 344 : 85 + 518f*(point.Date-points[0].Date).Days/days;
            float y = low == high ? 100 : 182 - 164*(float)((point.Price-low)/(high-low));
            if (previous.HasValue) g.DrawLine(pen,previous.Value,new PointF(x,y));
            g.FillEllipse(Brushes.Teal,x-4,y-4,8,8);
            if (x-lastLabel > 65)
            {
                g.DrawString(point.Date.ToString("dd-MM"),font,Brushes.DarkSlateGray,x-19,191);
                lastLabel = x;
            }
            previous = new PointF(x,y);
        }
    }
}
