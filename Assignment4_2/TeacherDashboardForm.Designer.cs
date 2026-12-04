namespace Assignment4_2;

partial class TeacherDashboardForm
{
    private System.ComponentModel.IContainer components = null;

    private Panel pnlHeader;
    private Label lblTitle;
    private Label lblSubtitle;
    private Button btnLogout;

    private GroupBox grpStudentEntry;
    private Label lblStudentId;
    private TextBox txtStudentId;
    private Label lblStudentName;
    private TextBox txtStudentName;
    private Label lblGpa;
    private TextBox txtGpa;
    private Label lblCourse;
    private TextBox txtCourse;
    private Button btnAdd;
    private Button btnClear;
    private Button btnSeed;

    private GroupBox grpTopStudent;
    private Label lblTopStudent;
    private Button btnSaveTopGpa;
    private Button btnSaveAsTopGpa;

    private GroupBox grpStudentsGrid;
    private DataGridView dgvStudents;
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
        btnLogout = new Button();

        grpStudentEntry = new GroupBox();
        lblStudentId = new Label();
        txtStudentId = new TextBox();
        lblStudentName = new Label();
        txtStudentName = new TextBox();
        lblGpa = new Label();
        txtGpa = new TextBox();
        lblCourse = new Label();
        txtCourse = new TextBox();
        btnAdd = new Button();
        btnClear = new Button();
        btnSeed = new Button();

        grpTopStudent = new GroupBox();
        lblTopStudent = new Label();
        btnSaveTopGpa = new Button();
        btnSaveAsTopGpa = new Button();

        grpStudentsGrid = new GroupBox();
        dgvStudents = new DataGridView();
        btnDelete = new Button();
        lblCount = new Label();

        statusStrip = new StatusStrip();
        statusLabel = new ToolStripStatusLabel();

        pnlHeader.SuspendLayout();
        grpStudentEntry.SuspendLayout();
        grpTopStudent.SuspendLayout();
        grpStudentsGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
        statusStrip.SuspendLayout();
        SuspendLayout();

        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(30, 58, 138);
        pnlHeader.Controls.Add(btnLogout);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblSubtitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(1060, 76);
        pnlHeader.TabIndex = 0;

        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(18, 12);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(420, 30);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Mini Learning Management System — Teacher Portal";

        // 
        // lblSubtitle
        // 
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI", 9.5F);
        lblSubtitle.ForeColor = Color.FromArgb(219, 234, 254);
        lblSubtitle.Location = new Point(20, 44);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(640, 17);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "20483 Assignment 4.2 — Generic List<Student>, Add/Delete Records, and Highest GPA Text File Export";

        // 
        // btnLogout
        // 
        btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnLogout.BackColor = Color.FromArgb(59, 130, 246);
        btnLogout.Cursor = Cursors.Hand;
        btnLogout.FlatAppearance.BorderSize = 0;
        btnLogout.FlatStyle = FlatStyle.Flat;
        btnLogout.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnLogout.ForeColor = Color.White;
        btnLogout.Location = new Point(942, 20);
        btnLogout.Name = "btnLogout";
        btnLogout.Size = new Size(98, 34);
        btnLogout.TabIndex = 2;
        btnLogout.Text = "Logout";
        btnLogout.UseVisualStyleBackColor = false;
        btnLogout.Click += btnLogout_Click;

        // 
        // grpStudentEntry
        // 
        grpStudentEntry.Controls.Add(lblStudentId);
        grpStudentEntry.Controls.Add(txtStudentId);
        grpStudentEntry.Controls.Add(lblStudentName);
        grpStudentEntry.Controls.Add(txtStudentName);
        grpStudentEntry.Controls.Add(lblGpa);
        grpStudentEntry.Controls.Add(txtGpa);
        grpStudentEntry.Controls.Add(lblCourse);
        grpStudentEntry.Controls.Add(txtCourse);
        grpStudentEntry.Controls.Add(btnAdd);
        grpStudentEntry.Controls.Add(btnClear);
        grpStudentEntry.Controls.Add(btnSeed);
        grpStudentEntry.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpStudentEntry.ForeColor = Color.FromArgb(30, 58, 138);
        grpStudentEntry.Location = new Point(18, 90);
        grpStudentEntry.Name = "grpStudentEntry";
        grpStudentEntry.Size = new Size(330, 540);
        grpStudentEntry.TabIndex = 1;
        grpStudentEntry.TabStop = false;
        grpStudentEntry.Text = " Add Student Record ";

        // 
        // lblStudentId
        // 
        lblStudentId.AutoSize = true;
        lblStudentId.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblStudentId.ForeColor = Color.FromArgb(30, 41, 59);
        lblStudentId.Location = new Point(16, 32);
        lblStudentId.Name = "lblStudentId";
        lblStudentId.Size = new Size(70, 15);
        lblStudentId.TabIndex = 0;
        lblStudentId.Text = "Student ID:";

        // 
        // txtStudentId
        // 
        txtStudentId.Font = new Font("Segoe UI", 9.5F);
        txtStudentId.Location = new Point(16, 50);
        txtStudentId.Name = "txtStudentId";
        txtStudentId.PlaceholderText = "e.g., 105";
        txtStudentId.Size = new Size(296, 24);
        txtStudentId.TabIndex = 1;

        // 
        // lblStudentName
        // 
        lblStudentName.AutoSize = true;
        lblStudentName.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblStudentName.ForeColor = Color.FromArgb(30, 41, 59);
        lblStudentName.Location = new Point(16, 88);
        lblStudentName.Name = "lblStudentName";
        lblStudentName.Size = new Size(90, 15);
        lblStudentName.TabIndex = 2;
        lblStudentName.Text = "Student Name:";

        // 
        // txtStudentName
        // 
        txtStudentName.Font = new Font("Segoe UI", 9.5F);
        txtStudentName.Location = new Point(16, 106);
        txtStudentName.Name = "txtStudentName";
        txtStudentName.PlaceholderText = "e.g., Fabian Rollins";
        txtStudentName.Size = new Size(296, 24);
        txtStudentName.TabIndex = 3;

        // 
        // lblGpa
        // 
        lblGpa.AutoSize = true;
        lblGpa.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblGpa.ForeColor = Color.FromArgb(30, 41, 59);
        lblGpa.Location = new Point(16, 144);
        lblGpa.Name = "lblGpa";
        lblGpa.Size = new Size(92, 15);
        lblGpa.TabIndex = 4;
        lblGpa.Text = "GPA (0.00 - 4.00):";

        // 
        // txtGpa
        // 
        txtGpa.Font = new Font("Segoe UI", 9.5F);
        txtGpa.Location = new Point(16, 162);
        txtGpa.Name = "txtGpa";
        txtGpa.PlaceholderText = "e.g., 3.92";
        txtGpa.Size = new Size(296, 24);
        txtGpa.TabIndex = 5;

        // 
        // lblCourse
        // 
        lblCourse.AutoSize = true;
        lblCourse.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblCourse.ForeColor = Color.FromArgb(30, 41, 59);
        lblCourse.Location = new Point(16, 200);
        lblCourse.Name = "lblCourse";
        lblCourse.Size = new Size(105, 15);
        lblCourse.TabIndex = 6;
        lblCourse.Text = "Course (Optional):";

        // 
        // txtCourse
        // 
        txtCourse.Font = new Font("Segoe UI", 9.5F);
        txtCourse.Location = new Point(16, 218);
        txtCourse.Name = "txtCourse";
        txtCourse.PlaceholderText = "e.g., MSSA CCAD";
        txtCourse.Size = new Size(296, 24);
        txtCourse.TabIndex = 7;

        // 
        // btnAdd
        // 
        btnAdd.BackColor = Color.FromArgb(22, 101, 52);
        btnAdd.Cursor = Cursors.Hand;
        btnAdd.FlatAppearance.BorderSize = 0;
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnAdd.ForeColor = Color.White;
        btnAdd.Location = new Point(16, 270);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(296, 38);
        btnAdd.TabIndex = 8;
        btnAdd.Text = "+ Add Student";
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
        btnClear.Location = new Point(16, 320);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(142, 34);
        btnClear.TabIndex = 9;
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
        btnSeed.Location = new Point(170, 320);
        btnSeed.Name = "btnSeed";
        btnSeed.Size = new Size(142, 34);
        btnSeed.TabIndex = 10;
        btnSeed.Text = "Load Samples";
        btnSeed.UseVisualStyleBackColor = false;
        btnSeed.Click += btnSeed_Click;

        // 
        // grpTopStudent
        // 
        grpTopStudent.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        grpTopStudent.Controls.Add(lblTopStudent);
        grpTopStudent.Controls.Add(btnSaveTopGpa);
        grpTopStudent.Controls.Add(btnSaveAsTopGpa);
        grpTopStudent.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpTopStudent.ForeColor = Color.FromArgb(30, 58, 138);
        grpTopStudent.Location = new Point(364, 90);
        grpTopStudent.Name = "grpTopStudent";
        grpTopStudent.Size = new Size(678, 108);
        grpTopStudent.TabIndex = 2;
        grpTopStudent.TabStop = false;
        grpTopStudent.Text = " Highest GPA Student & File Export ";

        // 
        // lblTopStudent
        // 
        lblTopStudent.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblTopStudent.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        lblTopStudent.ForeColor = Color.FromArgb(22, 101, 52);
        lblTopStudent.Location = new Point(16, 28);
        lblTopStudent.Name = "lblTopStudent";
        lblTopStudent.Size = new Size(400, 62);
        lblTopStudent.TabIndex = 0;
        lblTopStudent.Text = "No students enrolled yet.";

        // 
        // btnSaveTopGpa
        // 
        btnSaveTopGpa.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSaveTopGpa.BackColor = Color.FromArgb(30, 58, 138);
        btnSaveTopGpa.Cursor = Cursors.Hand;
        btnSaveTopGpa.FlatAppearance.BorderSize = 0;
        btnSaveTopGpa.FlatStyle = FlatStyle.Flat;
        btnSaveTopGpa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnSaveTopGpa.ForeColor = Color.White;
        btnSaveTopGpa.Location = new Point(432, 26);
        btnSaveTopGpa.Name = "btnSaveTopGpa";
        btnSaveTopGpa.Size = new Size(230, 34);
        btnSaveTopGpa.TabIndex = 1;
        btnSaveTopGpa.Text = "Save Highest GPA to Text File";
        btnSaveTopGpa.UseVisualStyleBackColor = false;
        btnSaveTopGpa.Click += btnSaveTopGpa_Click;

        // 
        // btnSaveAsTopGpa
        // 
        btnSaveAsTopGpa.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSaveAsTopGpa.BackColor = Color.FromArgb(226, 232, 240);
        btnSaveAsTopGpa.Cursor = Cursors.Hand;
        btnSaveAsTopGpa.FlatAppearance.BorderSize = 0;
        btnSaveAsTopGpa.FlatStyle = FlatStyle.Flat;
        btnSaveAsTopGpa.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        btnSaveAsTopGpa.ForeColor = Color.FromArgb(30, 41, 59);
        btnSaveAsTopGpa.Location = new Point(432, 66);
        btnSaveAsTopGpa.Name = "btnSaveAsTopGpa";
        btnSaveAsTopGpa.Size = new Size(230, 30);
        btnSaveAsTopGpa.TabIndex = 2;
        btnSaveAsTopGpa.Text = "Save Highest GPA As...";
        btnSaveAsTopGpa.UseVisualStyleBackColor = false;
        btnSaveAsTopGpa.Click += btnSaveAsTopGpa_Click;

        // 
        // grpStudentsGrid
        // 
        grpStudentsGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grpStudentsGrid.Controls.Add(dgvStudents);
        grpStudentsGrid.Controls.Add(btnDelete);
        grpStudentsGrid.Controls.Add(lblCount);
        grpStudentsGrid.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpStudentsGrid.ForeColor = Color.FromArgb(30, 58, 138);
        grpStudentsGrid.Location = new Point(364, 210);
        grpStudentsGrid.Name = "grpStudentsGrid";
        grpStudentsGrid.Size = new Size(678, 420);
        grpStudentsGrid.TabIndex = 3;
        grpStudentsGrid.TabStop = false;
        grpStudentsGrid.Text = " Enrolled Students (List<Student>) ";

        // 
        // dgvStudents
        // 
        dgvStudents.AllowUserToAddRows = false;
        dgvStudents.AllowUserToDeleteRows = false;
        dgvStudents.AllowUserToOrderColumns = true;
        dgvStudents.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvStudents.BackgroundColor = Color.White;
        dgvStudents.BorderStyle = BorderStyle.Fixed3D;
        dgvStudents.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

        dgvHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dgvHeaderStyle.BackColor = Color.FromArgb(30, 58, 138);
        dgvHeaderStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        dgvHeaderStyle.ForeColor = Color.White;
        dgvHeaderStyle.SelectionBackColor = Color.FromArgb(30, 58, 138);
        dgvHeaderStyle.SelectionForeColor = Color.White;
        dgvHeaderStyle.WrapMode = DataGridViewTriState.True;
        dgvStudents.ColumnHeadersDefaultCellStyle = dgvHeaderStyle;
        dgvStudents.ColumnHeadersHeight = 34;
        dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvStudents.EnableHeadersVisualStyles = false;

        dgvDefaultRowStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dgvDefaultRowStyle.BackColor = Color.White;
        dgvDefaultRowStyle.Font = new Font("Segoe UI", 9.5F);
        dgvDefaultRowStyle.ForeColor = Color.FromArgb(30, 41, 59);
        dgvDefaultRowStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
        dgvDefaultRowStyle.SelectionForeColor = Color.Black;
        dgvDefaultRowStyle.WrapMode = DataGridViewTriState.False;
        dgvStudents.DefaultCellStyle = dgvDefaultRowStyle;

        dgvAltRowStyle.BackColor = Color.FromArgb(248, 250, 252);
        dgvStudents.AlternatingRowsDefaultCellStyle = dgvAltRowStyle;

        dgvStudents.GridColor = Color.FromArgb(226, 232, 240);
        dgvStudents.Location = new Point(16, 28);
        dgvStudents.MultiSelect = false;
        dgvStudents.Name = "dgvStudents";
        dgvStudents.ReadOnly = true;
        dgvStudents.RowHeadersVisible = false;
        dgvStudents.RowTemplate.Height = 28;
        dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvStudents.Size = new Size(646, 330);
        dgvStudents.TabIndex = 0;
        dgvStudents.SelectionChanged += dgvStudents_SelectionChanged;

        // 
        // btnDelete
        // 
        btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnDelete.BackColor = Color.FromArgb(185, 28, 28);
        btnDelete.Cursor = Cursors.Hand;
        btnDelete.FlatAppearance.BorderSize = 0;
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnDelete.ForeColor = Color.White;
        btnDelete.Location = new Point(482, 370);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(180, 36);
        btnDelete.TabIndex = 1;
        btnDelete.Text = "Delete Selected Student";
        btnDelete.UseVisualStyleBackColor = false;
        btnDelete.Click += btnDelete_Click;

        // 
        // lblCount
        // 
        lblCount.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblCount.AutoSize = true;
        lblCount.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
        lblCount.ForeColor = Color.FromArgb(71, 85, 105);
        lblCount.Location = new Point(16, 380);
        lblCount.Name = "lblCount";
        lblCount.Size = new Size(180, 17);
        lblCount.TabIndex = 2;
        lblCount.Text = "Total Students: 0";

        // 
        // statusStrip
        // 
        statusStrip.BackColor = Color.FromArgb(241, 245, 249);
        statusStrip.Items.AddRange(new ToolStripItem[] { statusLabel });
        statusStrip.Location = new Point(0, 646);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(1060, 22);
        statusStrip.TabIndex = 4;
        statusStrip.Text = "statusStrip1";

        // 
        // statusLabel
        // 
        statusLabel.Font = new Font("Segoe UI", 9F);
        statusLabel.ForeColor = Color.FromArgb(51, 65, 85);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(210, 17);
        statusLabel.Text = "Logged in as Teacher";

        // 
        // TeacherDashboardForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 247, 250);
        ClientSize = new Size(1060, 668);
        Controls.Add(statusStrip);
        Controls.Add(grpStudentsGrid);
        Controls.Add(grpTopStudent);
        Controls.Add(grpStudentEntry);
        Controls.Add(pnlHeader);
        MinimumSize = new Size(960, 630);
        Name = "TeacherDashboardForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Teacher Portal - Mini LMS (Assignment 4.2)";
        Load += TeacherDashboardForm_Load;
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        grpStudentEntry.ResumeLayout(false);
        grpStudentEntry.PerformLayout();
        grpTopStudent.ResumeLayout(false);
        grpStudentsGrid.ResumeLayout(false);
        grpStudentsGrid.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
