using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using WinFormsApp1.Interfaces;
using WinFormsApp1.Services;

namespace WinFormsApp1
{
    public partial class FrmMain : Form
    {
        private readonly IRateRepository rateRepository;
        private readonly ICurrencyConverter currencyConverter;
        private readonly FavoritesService favoritesService;
        private Form? activeChildForm;
        private int sidebarExpandedWidth;
        private bool isSidebarExpanded = true;

        public bool IsLoggedOut { get; private set; }

        public FrmMain()
        {
            InitializeComponent();

            rateRepository = new JsonRateRepository();
            currencyConverter = new CurrencyConverterService();
            favoritesService = new FavoritesService();

            pnlSidebar.Dock = this.RightToLeftLayout ? DockStyle.Left : DockStyle.Right;

            if (pnlSidebar.Width < 180)
                pnlSidebar.Width = 200;

            pnlSidebar.SendToBack();
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.BringToFront();

            sidebarExpandedWidth = pnlSidebar.Width;

            foreach (Control ctrl in pnlSidebar.Controls)
            {
                if (ctrl is Button btn)
                {
                    btn.Tag = btn.Text;
                    btn.Left = 0;
                    btn.Width = pnlSidebar.Width;
                }
            }

            LoadInitialRates();
            ShowHomePage();
        }

        private void UpdateSidebarButtons(bool expanded)
        {
            foreach (Control ctrl in pnlSidebar.Controls)
            {
                if (ctrl is Button btn)
                {
                    string originalText = btn.Tag?.ToString() ?? btn.Text;
                    btn.Left = 0;
                    btn.Width = pnlSidebar.Width;
                    btn.TextAlign = ContentAlignment.MiddleCenter;
                    btn.Text = expanded ? originalText : GetButtonIcon(originalText);
                }
            }
        }

        private string GetButtonIcon(string text)
        {
            if (text.Contains("رئيس")) return "🏠";
            if (text.Contains("أسعار") || text.Contains("اسعار")) return "💲";
            if (text.Contains("تحويل")) return "🔄";
            if (text.Contains("مفضل")) return "★";
            if (text.Contains("تحليل")) return "📊";
            if (text.Contains("خروج")) return "🚪";
            return "☰";
        }

        private void LoadInitialRates()
        {
            string dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            if (Directory.Exists(dataFolder) && rateRepository is JsonRateRepository repo)
                repo.LoadDirectory(dataFolder, out _);
        }

        private void ShowHomePage()
        {
            if (activeChildForm != null)
            {
                activeChildForm.Close();
                activeChildForm = null;
            }

            pnlContent.Controls.Clear();

            pnlContent.Controls.Add(lblWelcome);
        }

        private void OpenChildForm(Form childForm)
        {
            if (activeChildForm != null)
                activeChildForm.Close();

            activeChildForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(childForm);
            pnlContent.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        private void pnLSidebar_Paint(object sender, PaintEventArgs e)
        {
        }

        private void btnToggleMenu_Click(object sender, EventArgs e)
        {
            if (isSidebarExpanded)
            {
                pnlSidebar.Width = 60;
                isSidebarExpanded = false;
            }
            else
            {
                pnlSidebar.Width = sidebarExpandedWidth;
                isSidebarExpanded = true;
            }

            UpdateSidebarButtons(isSidebarExpanded);
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            ShowHomePage();
        }

        private void btnRates_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmRates(rateRepository));
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmConvert(rateRepository, currencyConverter, favoritesService));
        }

        private void btnFavorites_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmFavorites(rateRepository, currencyConverter, favoritesService, (a,b) => OpenChildForm(new FrmConvert(rateRepository, currencyConverter, favoritesService, a,b))));
        }

        private void btnAnalysis_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmAnalysis(rateRepository));
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("هل تريد تسجيل الخروج؟", "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                IsLoggedOut = true;
                this.Close();
            }
        }
    }
}


