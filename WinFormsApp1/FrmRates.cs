using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp1.Interfaces;
using WinFormsApp1.Models;
using WinFormsApp1.Services;

namespace WinFormsApp1
{
    public partial class FrmRates : Form
    {
        private readonly IRateRepository _repository;
        private bool _isLoadingDates;

        private static readonly Dictionary<string, string> CurrencyArabicNames =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["USD"] = "دولار أمريكي",
                ["ILS"] = "شيكل",
                ["JOD"] = "دينار أردني",
                ["EGP"] = "جنيه مصري",
                ["KWD"] = "دينار كويتي",
                ["TRY"] = "ليرة تركية",
                ["EUR"] = "يورو",
                ["GBP"] = "جنيه إسترليني",
                ["SAR"] = "ريال سعودي",
                ["AED"] = "درهم إماراتي",
                ["QAR"] = "ريال قطري",
                ["BHD"] = "دينار بحريني",
                ["OMR"] = "ريال عماني",
                ["CAD"] = "دولار كندي",
                ["AUD"] = "دولار أسترالي",
                ["CHF"] = "فرنك سويسري",
                ["JPY"] = "ين ياباني"
            };

        private sealed class DateItem
        {
            public DateTime Date { get; }
            public DateItem(DateTime date) => Date = date.Date;
            public override string ToString() => Date.ToString("dd-MM-yyyy");
        }

        public FrmRates() : this(null)
        {
        }

        public FrmRates(IRateRepository? repository)
        {
            InitializeComponent();
            _repository = repository ?? new JsonRateRepository();

            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                ConfigureGrid();
                LoadDatesToComboBox();
            }
        }

        private void ConfigureGrid()
        {
            dgvRates.AutoGenerateColumns = false;
            dgvRates.AllowUserToAddRows = false;
            dgvRates.AllowUserToDeleteRows = false;
            dgvRates.AllowUserToResizeRows = false;
            dgvRates.ReadOnly = true;
            dgvRates.MultiSelect = false;
            dgvRates.RowHeadersVisible = false;
            dgvRates.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRates.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRates.BackgroundColor = Color.White;
            dgvRates.BorderStyle = BorderStyle.FixedSingle;
            dgvRates.EnableHeadersVisualStyles = false;

            dgvRates.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 58, 95);
            dgvRates.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvRates.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvRates.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvRates.ColumnHeadersHeight = 36;

            dgvRates.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgvRates.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvRates.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(243, 246, 250);
            dgvRates.RowTemplate.Height = 32;

            colRate.DefaultCellStyle.Format = "0.0000";
        }

        public void LoadDatesToComboBox(DateTime? preferredDate = null)
        {
            _isLoadingDates = true;
            try
            {
                cmbDates.Items.Clear();

                var dates = _repository.Archive.Keys
                    .OrderByDescending(d => d)
                    .ToList();

                foreach (DateTime date in dates)
                {
                    cmbDates.Items.Add(new DateItem(date));
                }

                if (cmbDates.Items.Count == 0)
                {
                    dgvRates.Rows.Clear();
                    lblCount.Text = "عدد العملات: 0";
                    lblSelectedDate.Text = "تاريخ البيانات: -";
                    return;
                }

                int indexToSelect = 0;
                if (preferredDate.HasValue)
                {
                    int found = dates.FindIndex(d => d.Date == preferredDate.Value.Date);
                    if (found >= 0)
                        indexToSelect = found;
                }

                cmbDates.SelectedIndex = indexToSelect;
            }
            finally
            {
                _isLoadingDates = false;
            }

            if (cmbDates.SelectedItem is DateItem selected)
            {
                DisplayRatesForDate(selected.Date);
            }
        }

        private void DisplayRatesForDate(DateTime date)
        {
            dgvRates.Rows.Clear();

            DailyExchangeRates? dailyRates = _repository.GetByDate(date);
            if (dailyRates == null)
            {
                lblCount.Text = "عدد العملات: 0";
                lblSelectedDate.Text = "تاريخ البيانات: -";
                return;
            }

            foreach (var entry in dailyRates.Rates)
            {
                string code = entry.Key.ToUpperInvariant();
                string arabicName = CurrencyArabicNames.TryGetValue(code, out string? name)
                    ? name
                    : code;

                dgvRates.Rows.Add(code, arabicName, entry.Value);
            }

            lblCount.Text = $"عدد العملات: {dailyRates.Rates.Count}";
            lblSelectedDate.Text = $"تاريخ البيانات: {dailyRates.Date:dd-MM-yyyy}";
        }

        private void cmbDates_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoadingDates)
                return;

            if (cmbDates.SelectedItem is DateItem selected)
            {
                DisplayRatesForDate(selected.Date);
            }
        }

        private void btnImportJson_Click(object sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Title = "استيراد ملفات أسعار العملات (JSON)",
                Filter = "JSON Files (*.json)|*.json|All Files (*.*)|*.*",
                Multiselect = true
            };

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            int importedCount = _repository.ImportFiles(dialog.FileNames, out List<string> errors);
            LoadDatesToComboBox();

            if (errors.Count == 0)
            {
                MessageBox.Show(
                    $"تم استيراد {importedCount} ملف/ملفات بنجاح وتحديث الأرشيف.",
                    "نجاح الاستيراد",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                string errorDetails = string.Join(Environment.NewLine, errors);
                MessageBox.Show(
                    $"تم استيراد {importedCount} ملف/ملفات، وفشلت الملفات التالية:{Environment.NewLine}{Environment.NewLine}{errorDetails}",
                    "تنبيه أثناء الاستيراد",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void FrmRates_Load(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void dgvRates_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void lblDateText_Click(object sender, EventArgs e) { }
        private void lblCount_Click(object sender, EventArgs e) { }
        private void lblSelectedDate_Click(object sender, EventArgs e) { }

        private void dgvRates_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

