namespace WinFormsApp1
{
    partial class FrmLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnLogin = new Button();
            lblUsername = new Label();
            lblPassword = new Label();
            lbiTitle = new Label();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            SuspendLayout();
            // 
            // btnLogin
            // 
            btnLogin.BackColor = SystemColors.MenuHighlight;
            btnLogin.Font = new Font("Tahoma", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLogin.Location = new Point(234, 331);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(308, 50);
            btnLogin.TabIndex = 0;
            btnLogin.Text = "تسجيل الدخول ";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Tahoma", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUsername.Location = new Point(131, 152);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(165, 28);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "اسم المستخدم";
            lblUsername.Click += la_Click;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Tahoma", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPassword.Location = new Point(131, 226);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(119, 28);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "كلمة المرور";
            // 
            // lbiTitle
            // 
            lbiTitle.AutoSize = true;
            lbiTitle.Font = new Font("Tahoma", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbiTitle.Location = new Point(268, 60);
            lbiTitle.Name = "lbiTitle";
            lbiTitle.Size = new Size(316, 36);
            lbiTitle.TabIndex = 3;
            lbiTitle.Text = "نظام تحويلات العملات";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(432, 156);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(215, 27);
            txtUsername.TabIndex = 4;
            txtUsername.TextChanged += textBox1_TextChanged;
            // 
            // txtPassword
            // 
            txtPassword.AcceptsTab = true;
            txtPassword.Location = new Point(432, 226);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.ShortcutsEnabled = false;
            txtPassword.Size = new Size(215, 27);
            txtPassword.TabIndex = 5;
            // 
            // FrmLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            Controls.Add(lbiTitle);
            Controls.Add(lblPassword);
            Controls.Add(lblUsername);
            Controls.Add(btnLogin);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmLogin";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "نظام تحويلات العملات ";
            Load += FrmLogin_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnLogin;
        private Label lblUsername;
        private Label lblPassword;
        private Label lbiTitle;
        private TextBox txtUsername;
        private TextBox txtPassword;
    }
}
