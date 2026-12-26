namespace WinFormsApp1;

partial class FrmFavorites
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
        grid = new DataGridView();
        btnOpen = new Button();
        btnRemove = new Button();
        colFrom = new DataGridViewTextBoxColumn();
        colTo = new DataGridViewTextBoxColumn();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        SuspendLayout();
        colFrom.Name = "colFrom";
        colFrom.HeaderText = "من عملة";
        colFrom.ReadOnly = true;
        colTo.Name = "colTo";
        colTo.HeaderText = "إلى عملة";
        colTo.ReadOnly = true;
        // lblTitle
        lblTitle.Name = "lblTitle";
        lblTitle.Location = new Point(30, 15);
        lblTitle.Size = new Size(730, 60);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "المفضلة";
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        lblTitle.Font = new Font("Tahoma", 17F, FontStyle.Bold);
        lblTitle.ForeColor = SystemColors.Highlight;
        // lblDate
        lblDate.Name = "lblDate";
        lblDate.Location = new Point(30, 80);
        lblDate.Size = new Size(730, 44);
        lblDate.TabIndex = 1;
        lblDate.Text = "أزواج العملات المحفوظة";
        lblDate.TextAlign = ContentAlignment.MiddleLeft;
        // grid
        grid.Name = "grid";
        grid.Location = new Point(30, 140);
        grid.Size = new Size(730, 325);
        grid.TabIndex = 2;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.RowHeadersVisible = false;
        grid.MultiSelect = false;
        grid.BackgroundColor = Color.White;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.ColumnHeadersHeight = 37;
        grid.RowTemplate.Height = 33;
        grid.Columns.AddRange(new DataGridViewColumn[] { colFrom, colTo });
        // btnOpen
        btnOpen.Name = "btnOpen";
        btnOpen.Location = new Point(30, 495);
        btnOpen.Size = new Size(350, 44);
        btnOpen.TabIndex = 3;
        btnOpen.Text = "فتح في التحويل";
        btnOpen.BackColor = SystemColors.Highlight;
        btnOpen.FlatStyle = FlatStyle.Flat;
        btnOpen.ForeColor = Color.White;
        btnOpen.UseVisualStyleBackColor = false;
        // btnRemove
        btnRemove.Name = "btnRemove";
        btnRemove.Location = new Point(410, 495);
        btnRemove.Size = new Size(350, 44);
        btnRemove.TabIndex = 4;
        btnRemove.Text = "حذف من المفضلة";
        btnRemove.BackColor = SystemColors.Highlight;
        btnRemove.FlatStyle = FlatStyle.Flat;
        btnRemove.ForeColor = Color.White;
        btnRemove.UseVisualStyleBackColor = false;
        AutoScaleDimensions = new SizeF(120F, 120F);
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScroll = true;
        BackColor = SystemColors.Control;
        ClientSize = new Size(790, 574);
        Controls.Add(lblTitle);
        Controls.Add(lblDate);
        Controls.Add(grid);
        Controls.Add(btnOpen);
        Controls.Add(btnRemove);
        Font = new Font("Tahoma", 10.2F);
        Name = "FrmFavorites";
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        Text = "المفضلة";
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
    #endregion

    private Label lblTitle;
    private Label lblDate;
    private DataGridView grid;
    private Button btnOpen;
    private Button btnRemove;
    private DataGridViewTextBoxColumn colFrom;
    private DataGridViewTextBoxColumn colTo;
}
