namespace Assignment4_1_2;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    private Panel pnlHeader;
    private Label lblTitle;
    private Label lblSubtitle;

    private GroupBox grpCalculator;
    private Label lblNum1;
    private TextBox txtNum1;
    private Label lblNum2;
    private TextBox txtNum2;
    private Label lblResult;
    private TextBox txtResult;

    private Button btnAdd;
    private Button btnSubtract;
    private Button btnMultiply;
    private Button btnDivide;
    private Button btnClear;

    private GroupBox grpHistory;
    private ListBox lstHistory;

    private StatusStrip statusStrip;
    private ToolStripStatusLabel statusLabel;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        pnlHeader = new Panel();
        lblTitle = new Label();
        lblSubtitle = new Label();

        grpCalculator = new GroupBox();
        lblNum1 = new Label();
        txtNum1 = new TextBox();
        lblNum2 = new Label();
        txtNum2 = new TextBox();
        lblResult = new Label();
        txtResult = new TextBox();
        btnAdd = new Button();
        btnSubtract = new Button();
        btnMultiply = new Button();
        btnDivide = new Button();
        btnClear = new Button();

        grpHistory = new GroupBox();
        lstHistory = new ListBox();

        statusStrip = new StatusStrip();
        statusLabel = new ToolStripStatusLabel();

        pnlHeader.SuspendLayout();
        grpCalculator.SuspendLayout();
        grpHistory.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();

        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(30, 41, 59);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblSubtitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(760, 74);
        pnlHeader.TabIndex = 0;

        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(18, 12);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(320, 30);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Interface-Driven Calculator";

        // 
        // lblSubtitle
        // 
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI", 9.5F);
        lblSubtitle.ForeColor = Color.FromArgb(203, 213, 225);
        lblSubtitle.Location = new Point(20, 44);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(510, 17);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "20483 Assignment 4.1.2 — ICalculator Interface implemented by Math Class";

        // 
        // grpCalculator
        // 
        grpCalculator.Controls.Add(lblNum1);
        grpCalculator.Controls.Add(txtNum1);
        grpCalculator.Controls.Add(lblNum2);
        grpCalculator.Controls.Add(txtNum2);
        grpCalculator.Controls.Add(lblResult);
        grpCalculator.Controls.Add(txtResult);
        grpCalculator.Controls.Add(btnAdd);
        grpCalculator.Controls.Add(btnSubtract);
        grpCalculator.Controls.Add(btnMultiply);
        grpCalculator.Controls.Add(btnDivide);
        grpCalculator.Controls.Add(btnClear);
        grpCalculator.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpCalculator.ForeColor = Color.FromArgb(30, 41, 59);
        grpCalculator.Location = new Point(18, 88);
        grpCalculator.Name = "grpCalculator";
        grpCalculator.Size = new Size(380, 360);
        grpCalculator.TabIndex = 1;
        grpCalculator.TabStop = false;
        grpCalculator.Text = " Calculator Inputs & Operations ";

        // 
        // lblNum1
        // 
        lblNum1.AutoSize = true;
        lblNum1.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        lblNum1.Location = new Point(20, 34);
        lblNum1.Name = "lblNum1";
        lblNum1.Size = new Size(92, 17);
        lblNum1.TabIndex = 0;
        lblNum1.Text = "First Number:";

        // 
        // txtNum1
        // 
        txtNum1.Font = new Font("Segoe UI", 11F);
        txtNum1.Location = new Point(20, 54);
        txtNum1.Name = "txtNum1";
        txtNum1.PlaceholderText = "Enter first number";
        txtNum1.Size = new Size(340, 27);
        txtNum1.TabIndex = 1;

        // 
        // lblNum2
        // 
        lblNum2.AutoSize = true;
        lblNum2.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        lblNum2.Location = new Point(20, 92);
        lblNum2.Name = "lblNum2";
        lblNum2.Size = new Size(108, 17);
        lblNum2.TabIndex = 2;
        lblNum2.Text = "Second Number:";

        // 
        // txtNum2
        // 
        txtNum2.Font = new Font("Segoe UI", 11F);
        txtNum2.Location = new Point(20, 112);
        txtNum2.Name = "txtNum2";
        txtNum2.PlaceholderText = "Enter second number";
        txtNum2.Size = new Size(340, 27);
        txtNum2.TabIndex = 3;

        // 
        // btnAdd
        // 
        btnAdd.BackColor = Color.FromArgb(37, 99, 235);
        btnAdd.Cursor = Cursors.Hand;
        btnAdd.FlatAppearance.BorderSize = 0;
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnAdd.ForeColor = Color.White;
        btnAdd.Location = new Point(20, 158);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(164, 40);
        btnAdd.TabIndex = 4;
        btnAdd.Text = "+  Add";
        btnAdd.UseVisualStyleBackColor = false;
        btnAdd.Click += btnAdd_Click;

        // 
        // btnSubtract
        // 
        btnSubtract.BackColor = Color.FromArgb(14, 116, 144);
        btnSubtract.Cursor = Cursors.Hand;
        btnSubtract.FlatAppearance.BorderSize = 0;
        btnSubtract.FlatStyle = FlatStyle.Flat;
        btnSubtract.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnSubtract.ForeColor = Color.White;
        btnSubtract.Location = new Point(196, 158);
        btnSubtract.Name = "btnSubtract";
        btnSubtract.Size = new Size(164, 40);
        btnSubtract.TabIndex = 5;
        btnSubtract.Text = "-  Subtract";
        btnSubtract.UseVisualStyleBackColor = false;
        btnSubtract.Click += btnSubtract_Click;

        // 
        // btnMultiply
        // 
        btnMultiply.BackColor = Color.FromArgb(124, 58, 237);
        btnMultiply.Cursor = Cursors.Hand;
        btnMultiply.FlatAppearance.BorderSize = 0;
        btnMultiply.FlatStyle = FlatStyle.Flat;
        btnMultiply.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnMultiply.ForeColor = Color.White;
        btnMultiply.Location = new Point(20, 208);
        btnMultiply.Name = "btnMultiply";
        btnMultiply.Size = new Size(164, 40);
        btnMultiply.TabIndex = 6;
        btnMultiply.Text = "*  Multiply";
        btnMultiply.UseVisualStyleBackColor = false;
        btnMultiply.Click += btnMultiply_Click;

        // 
        // btnDivide
        // 
        btnDivide.BackColor = Color.FromArgb(217, 119, 6);
        btnDivide.Cursor = Cursors.Hand;
        btnDivide.FlatAppearance.BorderSize = 0;
        btnDivide.FlatStyle = FlatStyle.Flat;
        btnDivide.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnDivide.ForeColor = Color.White;
        btnDivide.Location = new Point(196, 208);
        btnDivide.Name = "btnDivide";
        btnDivide.Size = new Size(164, 40);
        btnDivide.TabIndex = 7;
        btnDivide.Text = "/  Divide";
        btnDivide.UseVisualStyleBackColor = false;
        btnDivide.Click += btnDivide_Click;

        // 
        // lblResult
        // 
        lblResult.AutoSize = true;
        lblResult.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblResult.Location = new Point(20, 266);
        lblResult.Name = "lblResult";
        lblResult.Size = new Size(55, 17);
        lblResult.TabIndex = 8;
        lblResult.Text = "Result:";

        // 
        // txtResult
        // 
        txtResult.BackColor = Color.FromArgb(241, 245, 249);
        txtResult.Font = new Font("Consolas", 13F, FontStyle.Bold);
        txtResult.ForeColor = Color.FromArgb(15, 23, 42);
        txtResult.Location = new Point(20, 286);
        txtResult.Name = "txtResult";
        txtResult.ReadOnly = true;
        txtResult.Size = new Size(224, 28);
        txtResult.TabIndex = 9;
        txtResult.TextAlign = HorizontalAlignment.Right;

        // 
        // btnClear
        // 
        btnClear.BackColor = Color.FromArgb(226, 232, 240);
        btnClear.Cursor = Cursors.Hand;
        btnClear.FlatAppearance.BorderSize = 0;
        btnClear.FlatStyle = FlatStyle.Flat;
        btnClear.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        btnClear.ForeColor = Color.FromArgb(30, 41, 59);
        btnClear.Location = new Point(254, 285);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(106, 30);
        btnClear.TabIndex = 10;
        btnClear.Text = "Clear";
        btnClear.UseVisualStyleBackColor = false;
        btnClear.Click += btnClear_Click;

        // 
        // grpHistory
        // 
        grpHistory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grpHistory.Controls.Add(lstHistory);
        grpHistory.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpHistory.ForeColor = Color.FromArgb(30, 41, 59);
        grpHistory.Location = new Point(414, 88);
        grpHistory.Name = "grpHistory";
        grpHistory.Size = new Size(328, 360);
        grpHistory.TabIndex = 2;
        grpHistory.TabStop = false;
        grpHistory.Text = " Calculation History ";

        // 
        // lstHistory
        // 
        lstHistory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lstHistory.BorderStyle = BorderStyle.FixedSingle;
        lstHistory.Font = new Font("Consolas", 10F);
        lstHistory.FormattingEnabled = true;
        lstHistory.ItemHeight = 16;
        lstHistory.Location = new Point(16, 34);
        lstHistory.Name = "lstHistory";
        lstHistory.Size = new Size(296, 306);
        lstHistory.TabIndex = 0;

        // 
        // statusStrip
        // 
        statusStrip.BackColor = Color.FromArgb(241, 245, 249);
        statusStrip.Items.AddRange(new ToolStripItem[] { statusLabel });
        statusStrip.Location = new Point(0, 466);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(760, 22);
        statusStrip.TabIndex = 3;
        statusStrip.Text = "statusStrip1";

        // 
        // statusLabel
        // 
        statusLabel.Font = new Font("Segoe UI", 9F);
        statusLabel.ForeColor = Color.FromArgb(51, 65, 85);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(210, 17);
        statusLabel.Text = "Ready — enter two numbers and select an operation";

        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(760, 488);
        Controls.Add(statusStrip);
        Controls.Add(grpHistory);
        Controls.Add(grpCalculator);
        Controls.Add(pnlHeader);
        MinimumSize = new Size(720, 470);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Calculator (ICalculator) - Assignment 4.1.2";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        grpCalculator.ResumeLayout(false);
        grpCalculator.PerformLayout();
        grpHistory.ResumeLayout(false);
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
