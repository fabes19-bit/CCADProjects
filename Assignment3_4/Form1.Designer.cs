namespace Assignment3_4;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    private Panel pnlHeader;
    private Label lblTitle;
    private Label lblSubtitle;

    private GroupBox grpCoffeeInfo;
    private Label lblBeverageId;
    private TextBox txtBeverageId;
    private Label lblName;
    private TextBox txtName;
    private Label lblSize;
    private ComboBox cmbSize;
    private Label lblPrice;
    private TextBox txtPrice;
    private Label lblRoast;
    private ComboBox cmbRoast;
    private Label lblOrigin;
    private TextBox txtOrigin;
    private Label lblMilkType;
    private ComboBox cmbMilkType;
    private Label lblShots;
    private NumericUpDown numShots;
    private CheckBox chkIsHot;
    private CheckBox chkIsDecaf;
    private Button btnAdd;
    private Button btnClear;
    private Button btnSeed;

    private GroupBox grpGrid;
    private DataGridView dgvCoffees;
    private Button btnDelete;
    private Label lblSummary;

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
        DataGridViewCellStyle dgvHeaderStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle dgvAltRowStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle dgvDefaultRowStyle = new DataGridViewCellStyle();

        pnlHeader = new Panel();
        lblTitle = new Label();
        lblSubtitle = new Label();

        grpCoffeeInfo = new GroupBox();
        lblBeverageId = new Label();
        txtBeverageId = new TextBox();
        lblName = new Label();
        txtName = new TextBox();
        lblSize = new Label();
        cmbSize = new ComboBox();
        lblPrice = new Label();
        txtPrice = new TextBox();
        lblRoast = new Label();
        cmbRoast = new ComboBox();
        lblOrigin = new Label();
        txtOrigin = new TextBox();
        lblMilkType = new Label();
        cmbMilkType = new ComboBox();
        lblShots = new Label();
        numShots = new NumericUpDown();
        chkIsHot = new CheckBox();
        chkIsDecaf = new CheckBox();
        btnAdd = new Button();
        btnClear = new Button();
        btnSeed = new Button();

        grpGrid = new GroupBox();
        dgvCoffees = new DataGridView();
        btnDelete = new Button();
        lblSummary = new Label();

        statusStrip = new StatusStrip();
        statusLabel = new ToolStripStatusLabel();

        pnlHeader.SuspendLayout();
        grpCoffeeInfo.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numShots).BeginInit();
        grpGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvCoffees).BeginInit();
        statusStrip.SuspendLayout();
        SuspendLayout();

        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(62, 39, 35);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblSubtitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(1080, 75);
        pnlHeader.TabIndex = 0;

        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(18, 12);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(340, 30);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Coffee & Beverage Menu Manager";

        // 
        // lblSubtitle
        // 
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI", 9.5F);
        lblSubtitle.ForeColor = Color.FromArgb(239, 225, 210);
        lblSubtitle.Location = new Point(20, 44);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(650, 17);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "20483 Assignment 3.4 — Abstract Beverage Class, Coffee Inheritance, List<Coffee>, and DataGridView CRUD";

        // 
        // grpCoffeeInfo
        // 
        grpCoffeeInfo.Controls.Add(lblBeverageId);
        grpCoffeeInfo.Controls.Add(txtBeverageId);
        grpCoffeeInfo.Controls.Add(lblName);
        grpCoffeeInfo.Controls.Add(txtName);
        grpCoffeeInfo.Controls.Add(lblSize);
        grpCoffeeInfo.Controls.Add(cmbSize);
        grpCoffeeInfo.Controls.Add(lblPrice);
        grpCoffeeInfo.Controls.Add(txtPrice);
        grpCoffeeInfo.Controls.Add(lblRoast);
        grpCoffeeInfo.Controls.Add(cmbRoast);
        grpCoffeeInfo.Controls.Add(lblOrigin);
        grpCoffeeInfo.Controls.Add(txtOrigin);
        grpCoffeeInfo.Controls.Add(lblMilkType);
        grpCoffeeInfo.Controls.Add(cmbMilkType);
        grpCoffeeInfo.Controls.Add(lblShots);
        grpCoffeeInfo.Controls.Add(numShots);
        grpCoffeeInfo.Controls.Add(chkIsHot);
        grpCoffeeInfo.Controls.Add(chkIsDecaf);
        grpCoffeeInfo.Controls.Add(btnAdd);
        grpCoffeeInfo.Controls.Add(btnClear);
        grpCoffeeInfo.Controls.Add(btnSeed);
        grpCoffeeInfo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpCoffeeInfo.ForeColor = Color.FromArgb(62, 39, 35);
        grpCoffeeInfo.Location = new Point(18, 88);
        grpCoffeeInfo.Name = "grpCoffeeInfo";
        grpCoffeeInfo.Size = new Size(340, 560);
        grpCoffeeInfo.TabIndex = 1;
        grpCoffeeInfo.TabStop = false;
        grpCoffeeInfo.Text = " Coffee Details (Inherits Beverage) ";

        // 
        // lblBeverageId
        // 
        lblBeverageId.AutoSize = true;
        lblBeverageId.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblBeverageId.Location = new Point(16, 28);
        lblBeverageId.Name = "lblBeverageId";
        lblBeverageId.Size = new Size(78, 15);
        lblBeverageId.TabIndex = 0;
        lblBeverageId.Text = "Beverage ID:";

        // 
        // txtBeverageId
        // 
        txtBeverageId.Font = new Font("Segoe UI", 9.5F);
        txtBeverageId.Location = new Point(16, 46);
        txtBeverageId.Name = "txtBeverageId";
        txtBeverageId.PlaceholderText = "e.g., 105";
        txtBeverageId.Size = new Size(145, 24);
        txtBeverageId.TabIndex = 1;

        // 
        // lblPrice
        // 
        lblPrice.AutoSize = true;
        lblPrice.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblPrice.Location = new Point(176, 28);
        lblPrice.Name = "lblPrice";
        lblPrice.Size = new Size(65, 15);
        lblPrice.TabIndex = 2;
        lblPrice.Text = "Price ($):";

        // 
        // txtPrice
        // 
        txtPrice.Font = new Font("Segoe UI", 9.5F);
        txtPrice.Location = new Point(176, 46);
        txtPrice.Name = "txtPrice";
        txtPrice.PlaceholderText = "e.g., 4.95";
        txtPrice.Size = new Size(145, 24);
        txtPrice.TabIndex = 3;

        // 
        // lblName
        // 
        lblName.AutoSize = true;
        lblName.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblName.Location = new Point(16, 80);
        lblName.Name = "lblName";
        lblName.Size = new Size(85, 15);
        lblName.TabIndex = 4;
        lblName.Text = "Coffee Name:";

        // 
        // txtName
        // 
        txtName.Font = new Font("Segoe UI", 9.5F);
        txtName.Location = new Point(16, 98);
        txtName.Name = "txtName";
        txtName.PlaceholderText = "e.g., Caramel Macchiato";
        txtName.Size = new Size(305, 24);
        txtName.TabIndex = 5;

        // 
        // lblSize
        // 
        lblSize.AutoSize = true;
        lblSize.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblSize.Location = new Point(16, 132);
        lblSize.Name = "lblSize";
        lblSize.Size = new Size(85, 15);
        lblSize.TabIndex = 6;
        lblSize.Text = "Beverage Size:";

        // 
        // cmbSize
        // 
        cmbSize.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbSize.Font = new Font("Segoe UI", 9.5F);
        cmbSize.FormattingEnabled = true;
        cmbSize.Location = new Point(16, 150);
        cmbSize.Name = "cmbSize";
        cmbSize.Size = new Size(145, 25);
        cmbSize.TabIndex = 7;

        // 
        // lblRoast
        // 
        lblRoast.AutoSize = true;
        lblRoast.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblRoast.Location = new Point(176, 132);
        lblRoast.Name = "lblRoast";
        lblRoast.Size = new Size(75, 15);
        lblRoast.TabIndex = 8;
        lblRoast.Text = "Roast Level:";

        // 
        // cmbRoast
        // 
        cmbRoast.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbRoast.Font = new Font("Segoe UI", 9.5F);
        cmbRoast.FormattingEnabled = true;
        cmbRoast.Location = new Point(176, 150);
        cmbRoast.Name = "cmbRoast";
        cmbRoast.Size = new Size(145, 25);
        cmbRoast.TabIndex = 9;

        // 
        // lblOrigin
        // 
        lblOrigin.AutoSize = true;
        lblOrigin.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblOrigin.Location = new Point(16, 186);
        lblOrigin.Name = "lblOrigin";
        lblOrigin.Size = new Size(78, 15);
        lblOrigin.TabIndex = 10;
        lblOrigin.Text = "Bean Origin:";

        // 
        // txtOrigin
        // 
        txtOrigin.Font = new Font("Segoe UI", 9.5F);
        txtOrigin.Location = new Point(16, 204);
        txtOrigin.Name = "txtOrigin";
        txtOrigin.PlaceholderText = "e.g., Colombia / Ethiopia";
        txtOrigin.Size = new Size(305, 24);
        txtOrigin.TabIndex = 11;

        // 
        // lblMilkType
        // 
        lblMilkType.AutoSize = true;
        lblMilkType.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblMilkType.Location = new Point(16, 238);
        lblMilkType.Name = "lblMilkType";
        lblMilkType.Size = new Size(65, 15);
        lblMilkType.TabIndex = 12;
        lblMilkType.Text = "Milk Type:";

        // 
        // cmbMilkType
        // 
        cmbMilkType.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbMilkType.Font = new Font("Segoe UI", 9.5F);
        cmbMilkType.FormattingEnabled = true;
        cmbMilkType.Location = new Point(16, 256);
        cmbMilkType.Name = "cmbMilkType";
        cmbMilkType.Size = new Size(185, 25);
        cmbMilkType.TabIndex = 13;

        // 
        // lblShots
        // 
        lblShots.AutoSize = true;
        lblShots.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblShots.Location = new Point(214, 238);
        lblShots.Name = "lblShots";
        lblShots.Size = new Size(92, 15);
        lblShots.TabIndex = 14;
        lblShots.Text = "Espresso Shots:";

        // 
        // numShots
        // 
        numShots.Font = new Font("Segoe UI", 9.5F);
        numShots.Location = new Point(214, 256);
        numShots.Maximum = new decimal(new int[] { 6, 0, 0, 0 });
        numShots.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
        numShots.Name = "numShots";
        numShots.Size = new Size(107, 24);
        numShots.TabIndex = 15;
        numShots.Value = new decimal(new int[] { 2, 0, 0, 0 });

        // 
        // chkIsHot
        // 
        chkIsHot.AutoSize = true;
        chkIsHot.Checked = true;
        chkIsHot.CheckState = CheckState.Checked;
        chkIsHot.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        chkIsHot.Location = new Point(16, 298);
        chkIsHot.Name = "chkIsHot";
        chkIsHot.Size = new Size(140, 21);
        chkIsHot.TabIndex = 16;
        chkIsHot.Text = "Served Hot (vs. Iced)";
        chkIsHot.UseVisualStyleBackColor = true;

        // 
        // chkIsDecaf
        // 
        chkIsDecaf.AutoSize = true;
        chkIsDecaf.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        chkIsDecaf.Location = new Point(185, 298);
        chkIsDecaf.Name = "chkIsDecaf";
        chkIsDecaf.Size = new Size(110, 21);
        chkIsDecaf.TabIndex = 17;
        chkIsDecaf.Text = "Decaf Coffee";
        chkIsDecaf.UseVisualStyleBackColor = true;

        // 
        // btnAdd
        // 
        btnAdd.BackColor = Color.FromArgb(109, 76, 65);
        btnAdd.Cursor = Cursors.Hand;
        btnAdd.FlatAppearance.BorderSize = 0;
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnAdd.ForeColor = Color.White;
        btnAdd.Location = new Point(16, 344);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(305, 38);
        btnAdd.TabIndex = 18;
        btnAdd.Text = "+ Add Coffee to Menu";
        btnAdd.UseVisualStyleBackColor = false;
        btnAdd.Click += btnAdd_Click;

        // 
        // btnClear
        // 
        btnClear.BackColor = Color.FromArgb(232, 224, 218);
        btnClear.Cursor = Cursors.Hand;
        btnClear.FlatAppearance.BorderSize = 0;
        btnClear.FlatStyle = FlatStyle.Flat;
        btnClear.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        btnClear.ForeColor = Color.FromArgb(62, 39, 35);
        btnClear.Location = new Point(16, 392);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(147, 34);
        btnClear.TabIndex = 19;
        btnClear.Text = "Clear Fields";
        btnClear.UseVisualStyleBackColor = false;
        btnClear.Click += btnClear_Click;

        // 
        // btnSeed
        // 
        btnSeed.BackColor = Color.FromArgb(232, 224, 218);
        btnSeed.Cursor = Cursors.Hand;
        btnSeed.FlatAppearance.BorderSize = 0;
        btnSeed.FlatStyle = FlatStyle.Flat;
        btnSeed.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        btnSeed.ForeColor = Color.FromArgb(62, 39, 35);
        btnSeed.Location = new Point(174, 392);
        btnSeed.Name = "btnSeed";
        btnSeed.Size = new Size(147, 34);
        btnSeed.TabIndex = 20;
        btnSeed.Text = "Load Samples";
        btnSeed.UseVisualStyleBackColor = false;
        btnSeed.Click += btnSeed_Click;

        // 
        // grpGrid
        // 
        grpGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grpGrid.Controls.Add(dgvCoffees);
        grpGrid.Controls.Add(btnDelete);
        grpGrid.Controls.Add(lblSummary);
        grpGrid.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpGrid.ForeColor = Color.FromArgb(62, 39, 35);
        grpGrid.Location = new Point(372, 88);
        grpGrid.Name = "grpGrid";
        grpGrid.Size = new Size(690, 560);
        grpGrid.TabIndex = 2;
        grpGrid.TabStop = false;
        grpGrid.Text = " Coffee Menu List (DataGridView) ";

        // 
        // dgvCoffees
        // 
        dgvCoffees.AllowUserToAddRows = false;
        dgvCoffees.AllowUserToDeleteRows = false;
        dgvCoffees.AllowUserToOrderColumns = true;
        dgvCoffees.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvCoffees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvCoffees.BackgroundColor = Color.White;
        dgvCoffees.BorderStyle = BorderStyle.Fixed3D;
        dgvCoffees.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

        dgvHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dgvHeaderStyle.BackColor = Color.FromArgb(78, 52, 46);
        dgvHeaderStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        dgvHeaderStyle.ForeColor = Color.White;
        dgvHeaderStyle.SelectionBackColor = Color.FromArgb(78, 52, 46);
        dgvHeaderStyle.SelectionForeColor = Color.White;
        dgvHeaderStyle.WrapMode = DataGridViewTriState.True;
        dgvCoffees.ColumnHeadersDefaultCellStyle = dgvHeaderStyle;
        dgvCoffees.ColumnHeadersHeight = 36;
        dgvCoffees.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvCoffees.EnableHeadersVisualStyles = false;

        dgvDefaultRowStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dgvDefaultRowStyle.BackColor = Color.White;
        dgvDefaultRowStyle.Font = new Font("Segoe UI", 9F);
        dgvDefaultRowStyle.ForeColor = Color.FromArgb(40, 30, 25);
        dgvDefaultRowStyle.SelectionBackColor = Color.FromArgb(225, 206, 192);
        dgvDefaultRowStyle.SelectionForeColor = Color.Black;
        dgvDefaultRowStyle.WrapMode = DataGridViewTriState.False;
        dgvCoffees.DefaultCellStyle = dgvDefaultRowStyle;

        dgvAltRowStyle.BackColor = Color.FromArgb(250, 246, 242);
        dgvCoffees.AlternatingRowsDefaultCellStyle = dgvAltRowStyle;

        dgvCoffees.GridColor = Color.FromArgb(230, 222, 215);
        dgvCoffees.Location = new Point(16, 30);
        dgvCoffees.MultiSelect = false;
        dgvCoffees.Name = "dgvCoffees";
        dgvCoffees.ReadOnly = true;
        dgvCoffees.RowHeadersVisible = false;
        dgvCoffees.RowTemplate.Height = 28;
        dgvCoffees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCoffees.Size = new Size(658, 466);
        dgvCoffees.TabIndex = 0;
        dgvCoffees.SelectionChanged += dgvCoffees_SelectionChanged;

        // 
        // btnDelete
        // 
        btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnDelete.BackColor = Color.FromArgb(183, 28, 28);
        btnDelete.Cursor = Cursors.Hand;
        btnDelete.FlatAppearance.BorderSize = 0;
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnDelete.ForeColor = Color.White;
        btnDelete.Location = new Point(494, 510);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(180, 36);
        btnDelete.TabIndex = 1;
        btnDelete.Text = "Delete Selected Coffee";
        btnDelete.UseVisualStyleBackColor = false;
        btnDelete.Click += btnDelete_Click;

        // 
        // lblSummary
        // 
        lblSummary.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblSummary.AutoSize = true;
        lblSummary.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
        lblSummary.ForeColor = Color.FromArgb(93, 64, 55);
        lblSummary.Location = new Point(16, 520);
        lblSummary.Name = "lblSummary";
        lblSummary.Size = new Size(200, 17);
        lblSummary.TabIndex = 2;
        lblSummary.Text = "Total Coffees: 0";

        // 
        // statusStrip
        // 
        statusStrip.BackColor = Color.FromArgb(245, 239, 234);
        statusStrip.Items.AddRange(new ToolStripItem[] { statusLabel });
        statusStrip.Location = new Point(0, 661);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(1080, 22);
        statusStrip.TabIndex = 3;
        statusStrip.Text = "statusStrip1";

        // 
        // statusLabel
        // 
        statusLabel.Font = new Font("Segoe UI", 9F);
        statusLabel.ForeColor = Color.FromArgb(62, 39, 35);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(210, 17);
        statusLabel.Text = "Ready — add a coffee or select a row";

        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(250, 248, 245);
        ClientSize = new Size(1080, 683);
        Controls.Add(statusStrip);
        Controls.Add(grpGrid);
        Controls.Add(grpCoffeeInfo);
        Controls.Add(pnlHeader);
        MinimumSize = new Size(980, 650);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Coffee Menu Manager - Assignment 3.4";
        Load += Form1_Load;
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        grpCoffeeInfo.ResumeLayout(false);
        grpCoffeeInfo.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numShots).EndInit();
        grpGrid.ResumeLayout(false);
        grpGrid.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvCoffees).EndInit();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
