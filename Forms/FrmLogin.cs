
using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using OrderProcessingSystem.Data;

namespace OrderProcessingSystem.Forms
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter your username and password.");
                return;
            }

            bool isAuthenticated = false;

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"SELECT PasswordHash
                                     FROM Users
                                     WHERE Username = @Username";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@Username", username);

                        object result = command.ExecuteScalar();

                        if (result != null)
                        {
                            string storedHash = result.ToString();

                            isAuthenticated =
                                PasswordHelper.VerifyPassword(
                                    password, storedHash);
                        }
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Unable to complete login. Please try again.");
                return;
            }

            if (!isAuthenticated)
            {
                MessageBox.Show("Invalid username or password.");
                return;
            }

            // Open the main interface
            txtPassword.Clear();
            this.Hide();

            using (FrmMain mainForm = new FrmMain(username))
            {
                mainForm.ShowDialog();
            }

            if (!this.IsDisposed && !this.Disposing)
            {
                txtUsername.Clear();
                this.Show();
                txtUsername.Focus();
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            using (FrmRegister registerForm = new FrmRegister())
            {
                registerForm.ShowDialog(this);
            }
        }
    }
}
