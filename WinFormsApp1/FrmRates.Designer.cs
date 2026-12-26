namespace WinFormsApp1;

partial class FrmRates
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
        lblDateText = new Label();
        cmbDates = new ComboBox();
        btnImportJson = new Button();
        dgvRates = new DataGridView();
        colCode = new DataGridViewTextBoxColumn();
        colName = new DataGridViewTextBoxColumn();
        colRate = new DataGridViewTextBoxColumn();
        lblCount = new Label();
        lblSelectedDate = new Label();
        ((System.ComponentModel.ISupportInitialize)dgvRates).BeginInit();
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
        lblTitle.Text = "أسعار العملات";
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblDateText
        // 
        lblDateText.Location = new Point(30, 98);
        lblDateText.Name = "lblDateText";
        lblDateText.Size = new Size(96, 44);
        lblDateText.TabIndex = 1;
        lblDateText.Text = "التاريخ";
        lblDateText.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // cmbDates
        // 
        cmbDates.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbDates.Location = new Point(140, 100);
        cmbDates.Name = "cmbDates";
        cmbDates.Size = new Size(290, 29);
        cmbDates.TabIndex = 2;
        cmbDates.SelectedIndexChanged += cmbDates_SelectedIndexChanged;
        // 
        // btnImportJson
        // 
        btnImportJson.BackColor = SystemColors.Highlight;
        btnImportJson.FlatStyle = FlatStyle.Flat;
        btnImportJson.ForeColor = Color.White;
        btnImportJson.Location = new Point(510, 93);
        btnImportJson.Name = "btnImportJson";
        btnImportJson.Size = new Size(250, 44);
        btnImportJson.TabIndex = 3;
        btnImportJson.Text = "استيراد JSON";
        btnImportJson.UseVisualStyleBackColor = false;
        btnImportJson.Click += btnImportJson_Click;
        // 
        // dgvRates
        // 
        dgvRates.AllowUserToAddRows = false;
        dgvRates.AllowUserToDeleteRows = false;
        dgvRates.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvRates.BackgroundColor = Color.White;
        dgvRates.ColumnHeadersHeight = 37;
        dgvRates.Columns.AddRange(new DataGridViewColumn[] { colCode, colName, colRate });
        dgvRates.Location = new Point(30, 160);
        dgvRates.MultiSelect = false;
        dgvRates.Name = "dgvRates";
        dgvRates.ReadOnly = true;
        dgvRates.RowHeadersVisible = false;
        dgvRates.RowHeadersWidth = 51;
        dgvRates.RowTemplate.Height = 33;
        dgvRates.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvRates.Size = new Size(730, 335);
        dgvRates.TabIndex = 4;
        dgvRates.CellContentClick += dgvRates_CellContentClick_1;
        // 
        // colCode
        // 
        colCode.HeaderText = "الرمز";
        colCode.MinimumWidth = 6;
        colCode.Name = "colCode";
        colCode.ReadOnly = true;
        // 
        // colName
        // 
        colName.HeaderText = "العملة";
        colName.MinimumWidth = 6;
        colName.Name = "colName";
        colName.ReadOnly = true;
        // 
        // colRate
        // 
        colRate.HeaderText = "لكل دولار";
        colRate.MinimumWidth = 6;
        colRate.Name = "colRate";
        colRate.ReadOnly = true;
        // 
        // lblCount
        // 
        lblCount.Location = new Point(30, 508);
        lblCount.Name = "lblCount";
        lblCount.Size = new Size(300, 44);
        lblCount.TabIndex = 5;
        lblCount.Text = "عدد العملات: 0";
        lblCount.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblSelectedDate
        // 
        lblSelectedDate.Location = new Point(390, 508);
        lblSelectedDate.Name = "lblSelectedDate";
        lblSelectedDate.Size = new Size(370, 44);
        lblSelectedDate.TabIndex = 6;
        lblSelectedDate.Text = "تاريخ البيانات: —";
        lblSelectedDate.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // FrmRates
        // 
        AutoScaleDimensions = new SizeF(120F, 120F);
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScroll = true;
        BackColor = SystemColors.Control;
        ClientSize = new Size(790, 574);
        Controls.Add(lblTitle);
        Controls.Add(lblDateText);
        Controls.Add(cmbDates);
        Controls.Add(btnImportJson);
        Controls.Add(dgvRates);
        Controls.Add(lblCount);
        Controls.Add(lblSelectedDate);
        Font = new Font("Tahoma", 10.2F);
        Name = "FrmRates";
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        Text = "أسعار العملات";
        ((System.ComponentModel.ISupportInitialize)dgvRates).EndInit();
        ResumeLayout(false);
    }
    #endregion

    private Label lblTitle;
    private Label lblDateText;
    private ComboBox cmbDates;
    private Button btnImportJson;
    private DataGridView dgvRates;
    private Label lblCount;
    private Label lblSelectedDate;
    private DataGridViewTextBoxColumn colCode;
    private DataGridViewTextBoxColumn colName;
    private DataGridViewTextBoxColumn colRate;
}
