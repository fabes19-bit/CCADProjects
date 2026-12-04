namespace Assignment4_2;

partial class LoginForm
{
    private System.ComponentModel.IContainer components = null;

    private Panel pnlHeader;
    private Label lblTitle;
    private Label lblSubtitle;

    private GroupBox grpLogin;
    private Label lblUserId;
    private TextBox txtUserId;
    private Label lblPassword;
    private TextBox txtPassword;
    private CheckBox chkShowPassword;
    private Button btnLogin;
    private Button btnExit;
    private Label lblHint;
    private Label lblError;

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

        grpLogin = new GroupBox();
        lblUserId = new Label();
        txtUserId = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        chkShowPassword = new CheckBox();
        btnLogin = new Button();
        btnExit = new Button();
        lblHint = new Label();
        lblError = new Label();

        pnlHeader.SuspendLayout();
        grpLogin.SuspendLayout();
        SuspendLayout();

        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(30, 58, 138);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblSubtitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(480, 78);
        pnlHeader.TabIndex = 0;

        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(20, 12);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(340, 28);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Mini Learning Management System";

        // 
        // lblSubtitle
        // 
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI", 9.5F);
        lblSubtitle.ForeColor = Color.FromArgb(219, 234, 254);
        lblSubtitle.Location = new Point(22, 44);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(320, 17);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "20483 Assignment 4.2 — Teacher Role Authentication";

        // 
        // grpLogin
        // 
        grpLogin.Controls.Add(lblUserId);
        grpLogin.Controls.Add(txtUserId);
        grpLogin.Controls.Add(lblPassword);
        grpLogin.Controls.Add(txtPassword);
        grpLogin.Controls.Add(chkShowPassword);
        grpLogin.Controls.Add(btnLogin);
        grpLogin.Controls.Add(btnExit);
        grpLogin.Controls.Add(lblHint);
        grpLogin.Controls.Add(lblError);
        grpLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpLogin.ForeColor = Color.FromArgb(30, 58, 138);
        grpLogin.Location = new Point(24, 94);
        grpLogin.Name = "grpLogin";
        grpLogin.Size = new Size(432, 315);
        grpLogin.TabIndex = 1;
        grpLogin.TabStop = false;
        grpLogin.Text = " Teacher Sign In ";

        // 
        // lblUserId
        // 
        lblUserId.AutoSize = true;
        lblUserId.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        lblUserId.ForeColor = Color.FromArgb(30, 41, 59);
        lblUserId.Location = new Point(22, 34);
        lblUserId.Name = "lblUserId";
        lblUserId.Size = new Size(58, 17);
        lblUserId.TabIndex = 0;
        lblUserId.Text = "User ID:";

        // 
        // txtUserId
        // 
        txtUserId.Font = new Font("Segoe UI", 10F);
        txtUserId.Location = new Point(22, 54);
        txtUserId.Name = "txtUserId";
        txtUserId.PlaceholderText = "Teacher";
        txtUserId.Size = new Size(388, 25);
        txtUserId.TabIndex = 1;

        // 
        // lblPassword
        // 
        lblPassword.AutoSize = true;
        lblPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        lblPassword.ForeColor = Color.FromArgb(30, 41, 59);
        lblPassword.Location = new Point(22, 92);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(68, 17);
        lblPassword.TabIndex = 2;
        lblPassword.Text = "Password:";

        // 
        // txtPassword
        // 
        txtPassword.Font = new Font("Segoe UI", 10F);
        txtPassword.Location = new Point(22, 112);
        txtPassword.Name = "txtPassword";
        txtPassword.PlaceholderText = "Admin";
        txtPassword.Size = new Size(388, 25);
        txtPassword.TabIndex = 3;
        txtPassword.UseSystemPasswordChar = true;

        // 
        // chkShowPassword
        // 
        chkShowPassword.AutoSize = true;
        chkShowPassword.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        chkShowPassword.ForeColor = Color.FromArgb(71, 85, 105);
        chkShowPassword.Location = new Point(22, 146);
        chkShowPassword.Name = "chkShowPassword";
        chkShowPassword.Size = new Size(118, 19);
        chkShowPassword.TabIndex = 4;
        chkShowPassword.Text = "Show password";
        chkShowPassword.UseVisualStyleBackColor = true;
        chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;

        // 
        // lblError
        // 
        lblError.AutoSize = true;
        lblError.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
        lblError.ForeColor = Color.FromArgb(185, 28, 28);
        lblError.Location = new Point(22, 176);
        lblError.Name = "lblError";
        lblError.Size = new Size(0, 15);
        lblError.TabIndex = 5;

        // 
        // btnLogin
        // 
        btnLogin.BackColor = Color.FromArgb(30, 58, 138);
        btnLogin.Cursor = Cursors.Hand;
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnLogin.ForeColor = Color.White;
        btnLogin.Location = new Point(22, 206);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(256, 38);
        btnLogin.TabIndex = 6;
        btnLogin.Text = "Login to Portal";
        btnLogin.UseVisualStyleBackColor = false;
        btnLogin.Click += btnLogin_Click;

        // 
        // btnExit
        // 
        btnExit.BackColor = Color.FromArgb(226, 232, 240);
        btnExit.Cursor = Cursors.Hand;
        btnExit.FlatAppearance.BorderSize = 0;
        btnExit.FlatStyle = FlatStyle.Flat;
        btnExit.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        btnExit.ForeColor = Color.FromArgb(30, 41, 59);
        btnExit.Location = new Point(290, 206);
        btnExit.Name = "btnExit";
        btnExit.Size = new Size(120, 38);
        btnExit.TabIndex = 7;
        btnExit.Text = "Exit";
        btnExit.UseVisualStyleBackColor = false;
        btnExit.Click += btnExit_Click;

        // 
        // lblHint
        // 
        lblHint.AutoSize = true;
        lblHint.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        lblHint.ForeColor = Color.FromArgb(100, 116, 139);
        lblHint.Location = new Point(22, 266);
        lblHint.Name = "lblHint";
        lblHint.Size = new Size(275, 15);
        lblHint.TabIndex = 8;
        lblHint.Text = "Credentials required: User ID = Teacher | Password = Admin";

        // 
        // LoginForm
        // 
        AcceptButton = btnLogin;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 247, 250);
        ClientSize = new Size(480, 430);
        Controls.Add(grpLogin);
        Controls.Add(pnlHeader);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Teacher Login - Assignment 4.2";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        grpLogin.ResumeLayout(false);
        grpLogin.PerformLayout();
        ResumeLayout(false);
    }

    #endregion
}
