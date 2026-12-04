using System;
using System.Windows.Forms;

namespace Assignment4_2;

public partial class LoginForm : Form
{
    private const string ExpectedUserId = "Teacher";
    private const string ExpectedPassword = "Admin";

    public LoginForm()
    {
        InitializeComponent();
    }

    private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
    {
        txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
    }

    private void btnLogin_Click(object? sender, EventArgs e)
    {
        string userId = txtUserId.Text.Trim();
        string password = txtPassword.Text;

        if (string.Equals(userId, ExpectedUserId, StringComparison.Ordinal) &&
            string.Equals(password, ExpectedPassword, StringComparison.Ordinal))
        {
            lblError.Text = string.Empty;
            Hide();

            using var dashboard = new TeacherDashboardForm(userId);
            dashboard.ShowDialog();

            if (dashboard.IsLoggedOut)
            {
                txtUserId.Clear();
                txtPassword.Clear();
                lblError.ForeColor = System.Drawing.Color.FromArgb(22, 101, 52);
                lblError.Text = "Signed out of Teacher Portal.";
                Show();
                txtUserId.Focus();
            }
            else
            {
                Close();
            }
        }
        else
        {
            lblError.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            lblError.Text = "Invalid credentials. Use User ID \"Teacher\" and Password \"Admin\".";
            MessageBox.Show(
                "Access Denied.\n\nPlease enter User ID: Teacher and Password: Admin.",
                "Login Failed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            txtPassword.Clear();
            txtUserId.Focus();
            txtUserId.SelectAll();
        }
    }

    private void btnExit_Click(object? sender, EventArgs e)
    {
        Close();
    }
}
