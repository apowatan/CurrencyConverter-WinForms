namespace WinFormsApp1
{
    partial class FrmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlSidebar = new Panel();
            btnToggleMenu = new Button();
            btnLogout = new Button();
            btnAnalysis = new Button();
            btnFavorites = new Button();
            btnConvert = new Button();
            btnRates = new Button();
            btnHome = new Button();
            pnlContent = new Panel();
            lblWelcome = new Label();
            pnlSidebar.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = SystemColors.Highlight;
            pnlSidebar.Controls.Add(btnToggleMenu);
            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Controls.Add(btnAnalysis);
            pnlSidebar.Controls.Add(btnFavorites);
            pnlSidebar.Controls.Add(btnConvert);
            pnlSidebar.Controls.Add(btnRates);
            pnlSidebar.Controls.Add(btnHome);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(264, 603);
            pnlSidebar.TabIndex = 0;
            pnlSidebar.Paint += pnLSidebar_Paint;
            // 
            // btnToggleMenu
            // 
            btnToggleMenu.BackColor = SystemColors.Highlight;
            btnToggleMenu.FlatStyle = FlatStyle.Flat;
            btnToggleMenu.ForeColor = Color.White;
            btnToggleMenu.Location = new Point(0, 52);
            btnToggleMenu.Name = "btnToggleMenu";
            btnToggleMenu.Size = new Size(264, 43);
            btnToggleMenu.TabIndex = 1;
            btnToggleMenu.Text = "القائمة ";
            btnToggleMenu.UseVisualStyleBackColor = false;
            btnToggleMenu.Click += btnToggleMenu_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = SystemColors.Highlight;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(-3, 346);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(264, 43);
            btnLogout.TabIndex = 1;
            btnLogout.Text = "تسجيل الخروج ";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnAnalysis
            // 
            btnAnalysis.BackColor = SystemColors.Highlight;
            btnAnalysis.FlatStyle = FlatStyle.Flat;
            btnAnalysis.ForeColor = Color.White;
            btnAnalysis.Location = new Point(-3, 297);
            btnAnalysis.Name = "btnAnalysis";
            btnAnalysis.Size = new Size(264, 43);
            btnAnalysis.TabIndex = 2;
            btnAnalysis.Text = "التحليل التاريخي ";
            btnAnalysis.UseVisualStyleBackColor = false;
            btnAnalysis.Click += btnAnalysis_Click;
            // 
            // btnFavorites
            // 
            btnFavorites.BackColor = SystemColors.Highlight;
            btnFavorites.FlatStyle = FlatStyle.Flat;
            btnFavorites.ForeColor = Color.White;
            btnFavorites.Location = new Point(0, 248);
            btnFavorites.Name = "btnFavorites";
            btnFavorites.Size = new Size(264, 43);
            btnFavorites.TabIndex = 3;
            btnFavorites.Text = "المفضلة ";
            btnFavorites.UseVisualStyleBackColor = false;
            btnFavorites.Click += btnFavorites_Click;
            // 
            // btnConvert
            // 
            btnConvert.BackColor = SystemColors.Highlight;
            btnConvert.FlatStyle = FlatStyle.Flat;
            btnConvert.ForeColor = Color.White;
            btnConvert.Location = new Point(0, 199);
            btnConvert.Name = "btnConvert";
            btnConvert.Size = new Size(264, 43);
            btnConvert.TabIndex = 4;
            btnConvert.Text = "تحويل العملات ";
            btnConvert.UseVisualStyleBackColor = false;
            btnConvert.Click += btnConvert_Click;
            // 
            // btnRates
            // 
            btnRates.BackColor = SystemColors.Highlight;
            btnRates.FlatStyle = FlatStyle.Flat;
            btnRates.ForeColor = Color.White;
            btnRates.Location = new Point(0, 150);
            btnRates.Name = "btnRates";
            btnRates.Size = new Size(264, 43);
            btnRates.TabIndex = 5;
            btnRates.Text = "أسعار العملات ";
            btnRates.UseVisualStyleBackColor = false;
            btnRates.Click += btnRates_Click;
            // 
            // btnHome
            // 
            btnHome.BackColor = SystemColors.Highlight;
            btnHome.FlatStyle = FlatStyle.Flat;
            btnHome.ForeColor = Color.White;
            btnHome.Location = new Point(-3, 101);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(264, 43);
            btnHome.TabIndex = 0;
            btnHome.Text = "الرئسية ";
            btnHome.UseVisualStyleBackColor = false;
            btnHome.Click += btnHome_Click;
            // 
            // pnlContent
            // 
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Dock = DockStyle.Fill;
            lblWelcome.Text = "أهلاً بك في نظام تحويل العملات";
            lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
            lblWelcome.Font = new Font("Tahoma", 18F, FontStyle.Bold);
            pnlContent.Controls.Add(lblWelcome);
            pnlContent.BackColor = SystemColors.ActiveCaption;
            pnlContent.BorderStyle = BorderStyle.Fixed3D;
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(264, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(818, 603);
            pnlContent.TabIndex = 1;
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1082, 603);
            Controls.Add(pnlContent);
            Controls.Add(pnlSidebar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmMain";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "نظام تحويل العملات ";
            pnlSidebar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Panel pnlContent;
        private Label lblWelcome;
        private Button btnLogout;
        private Button btnAnalysis;
        private Button btnFavorites;
        private Button btnConvert;
        private Button btnRates;
        private Button btnHome;
        private Button btnToggleMenu;
    }
}
