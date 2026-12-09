using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Week3_Prototype
{
    public partial class LoginForm : Form
    {
        private readonly UserRepository users = new UserRepository();

        public string UserName { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
            btnLogin.Click += btnLogin_Click;
            btnRegister.Click += btnRegister_Click;
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUser.Text) || txtPass.Text.Length == 0)
            {
                MessageBox.Show("Please enter your username and password.",
                    "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (users.Verify(txtUser.Text, txtPass.Text))
                {
                    UserName = txtUser.Text.Trim();
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    AppLog.Write("WARN", "Failed login for user: " + txtUser.Text.Trim());
                    MessageBox.Show("Invalid username or password.",
                        "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (SqlException)
            {
                AppLog.Write("ERROR", "Database error during login.");
                MessageBox.Show("Could not reach the database. Please try again.",
                    "Database problem", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUser.Text) || txtUser.Text.Trim().Length > 50)
            {
                MessageBox.Show("Username is required and must be 50 letters or less.",
                    "Create account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtPass.Text.Length < 8)
            {
                MessageBox.Show("Password must be at least 8 characters.",
                    "Create account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                users.Create(txtUser.Text, txtPass.Text);
                MessageBox.Show("Account created. You can log in now.",
                    "Create account", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException)
            {
                AppLog.Write("ERROR", "Could not create account.");
                MessageBox.Show("Could not create the account. The username may already exist.",
                    "Create account", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}