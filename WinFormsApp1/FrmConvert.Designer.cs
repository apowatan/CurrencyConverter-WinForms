namespace WinFormsApp1;

partial class FrmConvert
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code
    private void InitializeComponent()
    {
        lblTitle = new Label();
        lblDate = new Label();
        lblAmount = new Label();
        txtAmount = new TextBox();
        lblFrom = new Label();
        lblTo = new Label();
        cmbFrom = new ComboBox();
        btnSwap = new Button();
        cmbTo = new ComboBox();
        btnConvert = new Button();
        btnAddFavorite = new Button();
        lblResult = new Label();
        lblUnitRate = new Label();
        SuspendLayout();
        // 
        // lblTitle
        // 
        lblTitle.Font = new Font("Tahoma", 17F, FontStyle.Bold);
        lblTitle.ForeColor = SystemColors.Highlight;
        lblTitle.Location = new Point(30, 15);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(730, 60);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "تحويل العملات";
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblDate
        // 
        lblDate.Location = new Point(30, 78);
        lblDate.Name = "lblDate";
        lblDate.Size = new Size(730, 44);
        lblDate.TabIndex = 1;
        lblDate.Text = "تاريخ الأسعار: —";
        lblDate.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblAmount
        // 
        lblAmount.Location = new Point(30, 142);
        lblAmount.Name = "lblAmount";
        lblAmount.Size = new Size(155, 44);
        lblAmount.TabIndex = 2;
        lblAmount.Text = "المبلغ";
        lblAmount.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtAmount
        // 
        txtAmount.Location = new Point(195, 148);
        txtAmount.Name = "txtAmount";
        txtAmount.Size = new Size(565, 28);
        txtAmount.TabIndex = 3;
        txtAmount.Text = "1";
        // 
        // lblFrom
        // 
        lblFrom.Location = new Point(30, 206);
        lblFrom.Name = "lblFrom";
        lblFrom.Size = new Size(290, 44);
        lblFrom.TabIndex = 4;
        lblFrom.Text = "من العملة";
        lblFrom.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblTo
        // 
        lblTo.Location = new Point(470, 206);
        lblTo.Name = "lblTo";
        lblTo.Size = new Size(290, 44);
        lblTo.TabIndex = 5;
        lblTo.Text = "إلى العملة";
        lblTo.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // cmbFrom
        // 
        cmbFrom.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFrom.Location = new Point(30, 253);
        cmbFrom.Name = "cmbFrom";
        cmbFrom.Size = new Size(290, 29);
        cmbFrom.TabIndex = 6;
        // 
        // btnSwap
        // 
        btnSwap.BackColor = SystemColors.Highlight;
        btnSwap.FlatStyle = FlatStyle.Flat;
        btnSwap.ForeColor = Color.White;
        btnSwap.Location = new Point(340, 247);
        btnSwap.Name = "btnSwap";
        btnSwap.Size = new Size(110, 44);
        btnSwap.TabIndex = 7;
        btnSwap.Text = "تبديل";
        btnSwap.UseVisualStyleBackColor = false;
        // 
        // cmbTo
        // 
        cmbTo.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTo.Location = new Point(470, 254);
        cmbTo.Name = "cmbTo";
        cmbTo.Size = new Size(290, 29);
        cmbTo.TabIndex = 8;
        // 
        // btnConvert
        // 
        btnConvert.BackColor = SystemColors.Highlight;
        btnConvert.FlatStyle = FlatStyle.Flat;
        btnConvert.ForeColor = Color.White;
        btnConvert.Location = new Point(30, 325);
        btnConvert.Name = "btnConvert";
        btnConvert.Size = new Size(350, 44);
        btnConvert.TabIndex = 9;
        btnConvert.Text = "تحويل";
        btnConvert.UseVisualStyleBackColor = false;
        // 
        // btnAddFavorite
        // 
        btnAddFavorite.BackColor = SystemColors.Highlight;
        btnAddFavorite.FlatStyle = FlatStyle.Flat;
        btnAddFavorite.ForeColor = Color.White;
        btnAddFavorite.Location = new Point(410, 325);
        btnAddFavorite.Name = "btnAddFavorite";
        btnAddFavorite.Size = new Size(350, 44);
        btnAddFavorite.TabIndex = 10;
        btnAddFavorite.Text = "إضافة إلى المفضلة ☆";
        btnAddFavorite.UseVisualStyleBackColor = false;
        // 
        // lblResult
        // 
        lblResult.BackColor = Color.White;
        lblResult.BorderStyle = BorderStyle.FixedSingle;
        lblResult.Font = new Font("Tahoma", 14F, FontStyle.Bold);
        lblResult.ForeColor = SystemColors.Highlight;
        lblResult.Location = new Point(30, 406);
        lblResult.Name = "lblResult";
        lblResult.RightToLeft = RightToLeft.No;
        lblResult.Size = new Size(730, 69);
        lblResult.TabIndex = 11;
        lblResult.Text = "نتيجة التحويل";
        lblResult.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblUnitRate
        // 
        lblUnitRate.Location = new Point(30, 485);
        lblUnitRate.Name = "lblUnitRate";
        lblUnitRate.Size = new Size(730, 44);
        lblUnitRate.TabIndex = 12;
        lblUnitRate.Text = "سعر الوحدة";
        lblUnitRate.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // FrmConvert
        // 
        AutoScaleDimensions = new SizeF(120F, 120F);
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScroll = true;
        BackColor = SystemColors.Control;
        ClientSize = new Size(790, 574);
        Controls.Add(lblTitle);
        Controls.Add(lblDate);
        Controls.Add(lblAmount);
        Controls.Add(txtAmount);
        Controls.Add(lblFrom);
        Controls.Add(lblTo);
        Controls.Add(cmbFrom);
        Controls.Add(btnSwap);
        Controls.Add(cmbTo);
        Controls.Add(btnConvert);
        Controls.Add(btnAddFavorite);
        Controls.Add(lblResult);
        Controls.Add(lblUnitRate);
        Font = new Font("Tahoma", 10.2F);
        Name = "FrmConvert";
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        Text = "تحويل العملات";
        ResumeLayout(false);
        PerformLayout();
    }
    #endregion

    private Label lblTitle;
    private Label lblDate;
    private Label lblAmount;
    private TextBox txtAmount;
    private Label lblFrom;
    private Label lblTo;
    private ComboBox cmbFrom;
    private Button btnSwap;
    private ComboBox cmbTo;
    private Button btnConvert;
    private Button btnAddFavorite;
    private Label lblResult;
    private Label lblUnitRate;
}
