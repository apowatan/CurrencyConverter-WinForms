namespace WinFormsApp1;

partial class FrmAnalysis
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
        lblHint = new Label();
        lblCurrency = new Label();
        lblStart = new Label();
        lblEnd = new Label();
        cmbCurrency = new ComboBox();
        start = new DateTimePicker();
        end = new DateTimePicker();
        draw = new Button();
        chart = new Panel();
        lblStats = new Label();

        SuspendLayout();

        // lblTitle
        lblTitle.Name = "lblTitle";
        lblTitle.Location = new Point(30, 15);
        lblTitle.Size = new Size(730, 60);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "التحليل التاريخي";
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        lblTitle.Font = new Font("Tahoma", 17F, FontStyle.Bold);
        lblTitle.ForeColor = SystemColors.Highlight;
        // lblHint
        lblHint.Name = "lblHint";
        lblHint.Location = new Point(30, 76);
        lblHint.Size = new Size(730, 44);
        lblHint.TabIndex = 1;
        lblHint.Text = "عدد وحدات العملة المختارة مقابل دولار أمريكي واحد";
        lblHint.TextAlign = ContentAlignment.MiddleLeft;
        // lblCurrency
        lblCurrency.Name = "lblCurrency";
        lblCurrency.Location = new Point(30, 122);
        lblCurrency.Size = new Size(125, 44);
        lblCurrency.TabIndex = 2;
        lblCurrency.Text = "العملة";
        lblCurrency.TextAlign = ContentAlignment.MiddleLeft;
        // lblStart
        lblStart.Name = "lblStart";
        lblStart.Location = new Point(170, 122);
        lblStart.Size = new Size(182, 44);
        lblStart.TabIndex = 3;
        lblStart.Text = "من تاريخ";
        lblStart.TextAlign = ContentAlignment.MiddleLeft;
        // lblEnd
        lblEnd.Name = "lblEnd";
        lblEnd.Location = new Point(370, 122);
        lblEnd.Size = new Size(182, 44);
        lblEnd.TabIndex = 4;
        lblEnd.Text = "إلى تاريخ";
        lblEnd.TextAlign = ContentAlignment.MiddleLeft;
        // cmbCurrency
        cmbCurrency.Name = "cmbCurrency";
        cmbCurrency.Location = new Point(30, 168);
        cmbCurrency.Size = new Size(125, 44);
        cmbCurrency.TabIndex = 5;
        cmbCurrency.DropDownStyle = ComboBoxStyle.DropDownList;
        // start
        start.Name = "start";
        start.Location = new Point(170, 168);
        start.Size = new Size(182, 44);
        start.TabIndex = 6;
        start.CustomFormat = "dd-MM-yyyy";
        start.Format = DateTimePickerFormat.Custom;
        // end
        end.Name = "end";
        end.Location = new Point(370, 168);
        end.Size = new Size(182, 44);
        end.TabIndex = 7;
        end.CustomFormat = "dd-MM-yyyy";
        end.Format = DateTimePickerFormat.Custom;
        // draw
        draw.Name = "draw";
        draw.Location = new Point(570, 160);
        draw.Size = new Size(190, 44);
        draw.TabIndex = 8;
        draw.Text = "عرض الرسم";
        draw.BackColor = SystemColors.Highlight;
        draw.FlatStyle = FlatStyle.Flat;
        draw.ForeColor = Color.White;
        draw.UseVisualStyleBackColor = false;
        // chart
        chart.Name = "chart";
        chart.Location = new Point(30, 225);
        chart.Size = new Size(730, 254);
        chart.TabIndex = 9;
        chart.BackColor = Color.White;
        chart.BorderStyle = BorderStyle.FixedSingle;
        chart.RightToLeft = RightToLeft.No;
        // lblStats
        lblStats.Name = "lblStats";
        lblStats.Location = new Point(30, 483);
        lblStats.Size = new Size(730, 85);
        lblStats.TabIndex = 10;
        lblStats.Text = "عدد الأيام     أدنى سعر     أعلى سعر     المتوسط الحسابي";
        lblStats.TextAlign = ContentAlignment.MiddleLeft;
        AutoScaleDimensions = new SizeF(120F, 120F);
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScroll = true;
        BackColor = SystemColors.Control;
        ClientSize = new Size(790, 574);
        Controls.Add(lblTitle);
        Controls.Add(lblHint);
        Controls.Add(lblCurrency);
        Controls.Add(lblStart);
        Controls.Add(lblEnd);
        Controls.Add(cmbCurrency);
        Controls.Add(start);
        Controls.Add(end);
        Controls.Add(draw);
        Controls.Add(chart);
        Controls.Add(lblStats);
        Font = new Font("Tahoma", 10.2F);
        Name = "FrmAnalysis";
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        Text = "التحليل التاريخي";

        ResumeLayout(false);
        PerformLayout();
    }
    #endregion

    private Label lblTitle;
    private Label lblHint;
    private Label lblCurrency;
    private Label lblStart;
    private Label lblEnd;
    private ComboBox cmbCurrency;
    private DateTimePicker start;
    private DateTimePicker end;
    private Button draw;
    private Panel chart;
    private Label lblStats;
}
