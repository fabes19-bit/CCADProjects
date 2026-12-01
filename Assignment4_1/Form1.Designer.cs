namespace Assignment4_1;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    private Panel pnlHeader;
    private Label lblTitle;
    private Label lblSubtitle;

    private GroupBox grpAddContact;
    private Label lblFirstName;
    private TextBox txtFirstName;
    private Label lblLastName;
    private TextBox txtLastName;
    private Label lblMobilePhone;
    private TextBox txtMobilePhone;
    private Label lblWorkPhone;
    private TextBox txtWorkPhone;
    private Label lblAddress;
    private TextBox txtAddress;
    private Button btnAdd;
    private Button btnClear;
    private Button btnSeed;

    private GroupBox grpSearch;
    private Label lblSearchPrompt;
    private TextBox txtSearch;
    private Button btnSearch;
    private Button btnShowAll;
    private TextBox txtSearchDetails;

    private GroupBox grpGrid;
    private DataGridView dgvContacts;
    private Button btnDelete;
    private Label lblCount;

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

        grpAddContact = new GroupBox();
        lblFirstName = new Label();
        txtFirstName = new TextBox();
        lblLastName = new Label();
        txtLastName = new TextBox();
        lblMobilePhone = new Label();
        txtMobilePhone = new TextBox();
        lblWorkPhone = new Label();
        txtWorkPhone = new TextBox();
        lblAddress = new Label();
        txtAddress = new TextBox();
        btnAdd = new Button();
        btnClear = new Button();
        btnSeed = new Button();

        grpSearch = new GroupBox();
        lblSearchPrompt = new Label();
        txtSearch = new TextBox();
        btnSearch = new Button();
        btnShowAll = new Button();
        txtSearchDetails = new TextBox();

        grpGrid = new GroupBox();
        dgvContacts = new DataGridView();
        btnDelete = new Button();
        lblCount = new Label();

        statusStrip = new StatusStrip();
        statusLabel = new ToolStripStatusLabel();

        pnlHeader.SuspendLayout();
        grpAddContact.SuspendLayout();
        grpSearch.SuspendLayout();
        grpGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvContacts).BeginInit();
        statusStrip.SuspendLayout();
        SuspendLayout();

        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(15, 76, 92);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblSubtitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(1090, 75);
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
        lblTitle.Text = "Personal Phone & Address Book";

        // 
        // lblSubtitle
        // 
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI", 9.5F);
        lblSubtitle.ForeColor = Color.FromArgb(204, 238, 244);
        lblSubtitle.Location = new Point(20, 44);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(650, 17);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "20483 Assignment 4.1 — Dictionary<string, Person>, Name Key Lookup, Grid Display, and Add/Delete CRUD";

        // 
        // grpAddContact
        // 
        grpAddContact.Controls.Add(lblFirstName);
        grpAddContact.Controls.Add(txtFirstName);
        grpAddContact.Controls.Add(lblLastName);
        grpAddContact.Controls.Add(txtLastName);
        grpAddContact.Controls.Add(lblMobilePhone);
        grpAddContact.Controls.Add(txtMobilePhone);
        grpAddContact.Controls.Add(lblWorkPhone);
        grpAddContact.Controls.Add(txtWorkPhone);
        grpAddContact.Controls.Add(lblAddress);
        grpAddContact.Controls.Add(txtAddress);
        grpAddContact.Controls.Add(btnAdd);
        grpAddContact.Controls.Add(btnClear);
        grpAddContact.Controls.Add(btnSeed);
        grpAddContact.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpAddContact.ForeColor = Color.FromArgb(15, 76, 92);
        grpAddContact.Location = new Point(18, 88);
        grpAddContact.Name = "grpAddContact";
        grpAddContact.Size = new Size(340, 560);
        grpAddContact.TabIndex = 1;
        grpAddContact.TabStop = false;
        grpAddContact.Text = " Add Person to Address Book ";

        // 
        // lblFirstName
        // 
        lblFirstName.AutoSize = true;
        lblFirstName.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblFirstName.ForeColor = Color.FromArgb(30, 41, 59);
        lblFirstName.Location = new Point(16, 30);
        lblFirstName.Name = "lblFirstName";
        lblFirstName.Size = new Size(70, 15);
        lblFirstName.TabIndex = 0;
        lblFirstName.Text = "First Name:";

        // 
        // txtFirstName
        // 
        txtFirstName.Font = new Font("Segoe UI", 9.5F);
        txtFirstName.Location = new Point(16, 48);
        txtFirstName.Name = "txtFirstName";
        txtFirstName.PlaceholderText = "e.g., Fabian";
        txtFirstName.Size = new Size(305, 24);
        txtFirstName.TabIndex = 1;

        // 
        // lblLastName
        // 
        lblLastName.AutoSize = true;
        lblLastName.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblLastName.ForeColor = Color.FromArgb(30, 41, 59);
        lblLastName.Location = new Point(16, 84);
        lblLastName.Name = "lblLastName";
        lblLastName.Size = new Size(70, 15);
        lblLastName.TabIndex = 2;
        lblLastName.Text = "Last Name:";

        // 
        // txtLastName
        // 
        txtLastName.Font = new Font("Segoe UI", 9.5F);
        txtLastName.Location = new Point(16, 102);
        txtLastName.Name = "txtLastName";
        txtLastName.PlaceholderText = "e.g., Rollins";
        txtLastName.Size = new Size(305, 24);
        txtLastName.TabIndex = 3;

        // 
        // lblMobilePhone
        // 
        lblMobilePhone.AutoSize = true;
        lblMobilePhone.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblMobilePhone.ForeColor = Color.FromArgb(30, 41, 59);
        lblMobilePhone.Location = new Point(16, 138);
        lblMobilePhone.Name = "lblMobilePhone";
        lblMobilePhone.Size = new Size(85, 15);
        lblMobilePhone.TabIndex = 4;
        lblMobilePhone.Text = "Mobile Phone:";

        // 
        // txtMobilePhone
        // 
        txtMobilePhone.Font = new Font("Segoe UI", 9.5F);
        txtMobilePhone.Location = new Point(16, 156);
        txtMobilePhone.Name = "txtMobilePhone";
        txtMobilePhone.PlaceholderText = "e.g., (555) 234-5678";
        txtMobilePhone.Size = new Size(305, 24);
        txtMobilePhone.TabIndex = 5;

        // 
        // lblWorkPhone
        // 
        lblWorkPhone.AutoSize = true;
        lblWorkPhone.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblWorkPhone.ForeColor = Color.FromArgb(30, 41, 59);
        lblWorkPhone.Location = new Point(16, 192);
        lblWorkPhone.Name = "lblWorkPhone";
        lblWorkPhone.Size = new Size(78, 15);
        lblWorkPhone.TabIndex = 6;
        lblWorkPhone.Text = "Work Phone:";

        // 
        // txtWorkPhone
        // 
        txtWorkPhone.Font = new Font("Segoe UI", 9.5F);
        txtWorkPhone.Location = new Point(16, 210);
        txtWorkPhone.Name = "txtWorkPhone";
        txtWorkPhone.PlaceholderText = "e.g., (555) 987-6543";
        txtWorkPhone.Size = new Size(305, 24);
        txtWorkPhone.TabIndex = 7;

        // 
        // lblAddress
        // 
        lblAddress.AutoSize = true;
        lblAddress.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblAddress.ForeColor = Color.FromArgb(30, 41, 59);
        lblAddress.Location = new Point(16, 246);
        lblAddress.Name = "lblAddress";
        lblAddress.Size = new Size(55, 15);
        lblAddress.TabIndex = 8;
        lblAddress.Text = "Address:";

        // 
        // txtAddress
        // 
        txtAddress.Font = new Font("Segoe UI", 9.5F);
        txtAddress.Location = new Point(16, 264);
        txtAddress.Multiline = true;
        txtAddress.Name = "txtAddress";
        txtAddress.PlaceholderText = "e.g., 742 Evergreen Terrace, Austin, TX";
        txtAddress.Size = new Size(305, 52);
        txtAddress.TabIndex = 9;

        // 
        // btnAdd
        // 
        btnAdd.BackColor = Color.FromArgb(15, 118, 110);
        btnAdd.Cursor = Cursors.Hand;
        btnAdd.FlatAppearance.BorderSize = 0;
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnAdd.ForeColor = Color.White;
        btnAdd.Location = new Point(16, 336);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(305, 38);
        btnAdd.TabIndex = 10;
        btnAdd.Text = "+ Add Contact";
        btnAdd.UseVisualStyleBackColor = false;
        btnAdd.Click += btnAdd_Click;

        // 
        // btnClear
        // 
        btnClear.BackColor = Color.FromArgb(226, 232, 240);
        btnClear.Cursor = Cursors.Hand;
        btnClear.FlatAppearance.BorderSize = 0;
        btnClear.FlatStyle = FlatStyle.Flat;
        btnClear.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        btnClear.ForeColor = Color.FromArgb(30, 41, 59);
        btnClear.Location = new Point(16, 384);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(147, 34);
        btnClear.TabIndex = 11;
        btnClear.Text = "Clear Fields";
        btnClear.UseVisualStyleBackColor = false;
        btnClear.Click += btnClear_Click;

        // 
        // btnSeed
        // 
        btnSeed.BackColor = Color.FromArgb(226, 232, 240);
        btnSeed.Cursor = Cursors.Hand;
        btnSeed.FlatAppearance.BorderSize = 0;
        btnSeed.FlatStyle = FlatStyle.Flat;
        btnSeed.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        btnSeed.ForeColor = Color.FromArgb(30, 41, 59);
        btnSeed.Location = new Point(174, 384);
        btnSeed.Name = "btnSeed";
        btnSeed.Size = new Size(147, 34);
        btnSeed.TabIndex = 12;
        btnSeed.Text = "Load Samples";
        btnSeed.UseVisualStyleBackColor = false;
        btnSeed.Click += btnSeed_Click;

        // 
        // grpSearch
        // 
        grpSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        grpSearch.Controls.Add(lblSearchPrompt);
        grpSearch.Controls.Add(txtSearch);
        grpSearch.Controls.Add(btnSearch);
        grpSearch.Controls.Add(btnShowAll);
        grpSearch.Controls.Add(txtSearchDetails);
        grpSearch.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpSearch.ForeColor = Color.FromArgb(15, 76, 92);
        grpSearch.Location = new Point(372, 88);
        grpSearch.Name = "grpSearch";
        grpSearch.Size = new Size(700, 165);
        grpSearch.TabIndex = 2;
        grpSearch.TabStop = false;
        grpSearch.Text = " Search by Name (Dictionary Key Lookup) ";

        // 
        // lblSearchPrompt
        // 
        lblSearchPrompt.AutoSize = true;
        lblSearchPrompt.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblSearchPrompt.ForeColor = Color.FromArgb(30, 41, 59);
        lblSearchPrompt.Location = new Point(16, 30);
        lblSearchPrompt.Name = "lblSearchPrompt";
        lblSearchPrompt.Size = new Size(155, 15);
        lblSearchPrompt.TabIndex = 0;
        lblSearchPrompt.Text = "Full or Partial Name Key:";

        // 
        // txtSearch
        // 
        txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtSearch.Font = new Font("Segoe UI", 9.5F);
        txtSearch.Location = new Point(16, 48);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderText = "Enter full name (e.g., Fabian Rollins) or partial name...";
        txtSearch.Size = new Size(440, 24);
        txtSearch.TabIndex = 1;
        txtSearch.KeyDown += txtSearch_KeyDown;

        // 
        // btnSearch
        // 
        btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSearch.BackColor = Color.FromArgb(15, 76, 92);
        btnSearch.Cursor = Cursors.Hand;
        btnSearch.FlatAppearance.BorderSize = 0;
        btnSearch.FlatStyle = FlatStyle.Flat;
        btnSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnSearch.ForeColor = Color.White;
        btnSearch.Location = new Point(468, 45);
        btnSearch.Name = "btnSearch";
        btnSearch.Size = new Size(100, 29);
        btnSearch.TabIndex = 2;
        btnSearch.Text = "Search";
        btnSearch.UseVisualStyleBackColor = false;
        btnSearch.Click += btnSearch_Click;

        // 
        // btnShowAll
        // 
        btnShowAll.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnShowAll.BackColor = Color.FromArgb(226, 232, 240);
        btnShowAll.Cursor = Cursors.Hand;
        btnShowAll.FlatAppearance.BorderSize = 0;
        btnShowAll.FlatStyle = FlatStyle.Flat;
        btnShowAll.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        btnShowAll.ForeColor = Color.FromArgb(30, 41, 59);
        btnShowAll.Location = new Point(576, 45);
        btnShowAll.Name = "btnShowAll";
        btnShowAll.Size = new Size(108, 29);
        btnShowAll.TabIndex = 3;
        btnShowAll.Text = "Show All";
        btnShowAll.UseVisualStyleBackColor = false;
        btnShowAll.Click += btnShowAll_Click;

        // 
        // txtSearchDetails
        // 
        txtSearchDetails.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtSearchDetails.BackColor = Color.FromArgb(248, 250, 252);
        txtSearchDetails.BorderStyle = BorderStyle.FixedSingle;
        txtSearchDetails.Font = new Font("Consolas", 9.5F);
        txtSearchDetails.ForeColor = Color.FromArgb(30, 41, 59);
        txtSearchDetails.Location = new Point(16, 84);
        txtSearchDetails.Multiline = true;
        txtSearchDetails.Name = "txtSearchDetails";
        txtSearchDetails.ReadOnly = true;
        txtSearchDetails.Size = new Size(668, 68);
        txtSearchDetails.TabIndex = 4;
        txtSearchDetails.Text = "Search results will display person details here...";

        // 
        // grpGrid
        // 
        grpGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grpGrid.Controls.Add(dgvContacts);
        grpGrid.Controls.Add(btnDelete);
        grpGrid.Controls.Add(lblCount);
        grpGrid.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpGrid.ForeColor = Color.FromArgb(15, 76, 92);
        grpGrid.Location = new Point(372, 265);
        grpGrid.Name = "grpGrid";
        grpGrid.Size = new Size(700, 383);
        grpGrid.TabIndex = 3;
        grpGrid.TabStop = false;
        grpGrid.Text = " Contacts Directory (Grid View) ";

        // 
        // dgvContacts
        // 
        dgvContacts.AllowUserToAddRows = false;
        dgvContacts.AllowUserToDeleteRows = false;
        dgvContacts.AllowUserToOrderColumns = true;
        dgvContacts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvContacts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvContacts.BackgroundColor = Color.White;
        dgvContacts.BorderStyle = BorderStyle.Fixed3D;
        dgvContacts.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

        dgvHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dgvHeaderStyle.BackColor = Color.FromArgb(15, 76, 92);
        dgvHeaderStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        dgvHeaderStyle.ForeColor = Color.White;
        dgvHeaderStyle.SelectionBackColor = Color.FromArgb(15, 76, 92);
        dgvHeaderStyle.SelectionForeColor = Color.White;
        dgvHeaderStyle.WrapMode = DataGridViewTriState.True;
        dgvContacts.ColumnHeadersDefaultCellStyle = dgvHeaderStyle;
        dgvContacts.ColumnHeadersHeight = 34;
        dgvContacts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvContacts.EnableHeadersVisualStyles = false;

        dgvDefaultRowStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dgvDefaultRowStyle.BackColor = Color.White;
        dgvDefaultRowStyle.Font = new Font("Segoe UI", 9F);
        dgvDefaultRowStyle.ForeColor = Color.FromArgb(30, 41, 59);
        dgvDefaultRowStyle.SelectionBackColor = Color.FromArgb(186, 230, 238);
        dgvDefaultRowStyle.SelectionForeColor = Color.Black;
        dgvDefaultRowStyle.WrapMode = DataGridViewTriState.False;
        dgvContacts.DefaultCellStyle = dgvDefaultRowStyle;

        dgvAltRowStyle.BackColor = Color.FromArgb(248, 250, 252);
        dgvContacts.AlternatingRowsDefaultCellStyle = dgvAltRowStyle;

        dgvContacts.GridColor = Color.FromArgb(226, 232, 240);
        dgvContacts.Location = new Point(16, 28);
        dgvContacts.MultiSelect = false;
        dgvContacts.Name = "dgvContacts";
        dgvContacts.ReadOnly = true;
        dgvContacts.RowHeadersVisible = false;
        dgvContacts.RowTemplate.Height = 28;
        dgvContacts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvContacts.Size = new Size(668, 294);
        dgvContacts.TabIndex = 0;
        dgvContacts.SelectionChanged += dgvContacts_SelectionChanged;

        // 
        // btnDelete
        // 
        btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnDelete.BackColor = Color.FromArgb(197, 34, 31);
        btnDelete.Cursor = Cursors.Hand;
        btnDelete.FlatAppearance.BorderSize = 0;
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnDelete.ForeColor = Color.White;
        btnDelete.Location = new Point(504, 334);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(180, 36);
        btnDelete.TabIndex = 1;
        btnDelete.Text = "Delete Selected Contact";
        btnDelete.UseVisualStyleBackColor = false;
        btnDelete.Click += btnDelete_Click;

        // 
        // lblCount
        // 
        lblCount.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblCount.AutoSize = true;
        lblCount.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
        lblCount.ForeColor = Color.FromArgb(71, 85, 105);
        lblCount.Location = new Point(16, 344);
        lblCount.Name = "lblCount";
        lblCount.Size = new Size(180, 17);
        lblCount.TabIndex = 2;
        lblCount.Text = "Total Contacts: 0";

        // 
        // statusStrip
        // 
        statusStrip.BackColor = Color.FromArgb(241, 245, 249);
        statusStrip.Items.AddRange(new ToolStripItem[] { statusLabel });
        statusStrip.Location = new Point(0, 661);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(1090, 22);
        statusStrip.TabIndex = 4;
        statusStrip.Text = "statusStrip1";

        // 
        // statusLabel
        // 
        statusLabel.Font = new Font("Segoe UI", 9F);
        statusLabel.ForeColor = Color.FromArgb(51, 65, 85);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(230, 17);
        statusLabel.Text = "Ready — enter contact details or search by name";

        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 248, 250);
        ClientSize = new Size(1090, 683);
        Controls.Add(statusStrip);
        Controls.Add(grpGrid);
        Controls.Add(grpSearch);
        Controls.Add(grpAddContact);
        Controls.Add(pnlHeader);
        MinimumSize = new Size(980, 650);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Phone & Address Book - Assignment 4.1";
        Load += Form1_Load;
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        grpAddContact.ResumeLayout(false);
        grpAddContact.PerformLayout();
        grpSearch.ResumeLayout(false);
        grpSearch.PerformLayout();
        grpGrid.ResumeLayout(false);
        grpGrid.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvContacts).EndInit();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
