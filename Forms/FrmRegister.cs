
using System;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using OrderProcessingSystem.Data;

namespace OrderProcessingSystem.Forms
{
    public partial class FrmRegister : Form
    {
        public FrmRegister()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            // Check for empty fields
            if (username == "" || email == "" ||
                password == "" || confirmPassword == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            // Validate username length
            if (username.Length < 3 || username.Length > 50)
            {
                MessageBox.Show(
                    "Username must be between 3 and 50 characters.");
                return;
            }

            // Validate email format
            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Please enter a valid email address.");
                return;
            }

            // Validate password length
            if (password.Length < 8)
            {
                MessageBox.Show(
                    "Password must contain at least 8 characters.");
                return;
            }

            // Check password confirmation
            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }

            string passwordHash = PasswordHelper.HashPassword(password);

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"INSERT INTO Users
                                     (Username, PasswordHash, EmailAddress)
                                     VALUES
                                     (@Username, @PasswordHash, @EmailAddress)";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@Username", username);

                        command.Parameters.AddWithValue(
                            "@PasswordHash", passwordHash);

                        command.Parameters.AddWithValue(
                            "@EmailAddress", email);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Registration successful!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.Close();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show(
                        "Username or email address already exists.");
                }
                else
                {
                    MessageBox.Show(
                        "Unable to complete registration. Please try again.");
                }
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "An unexpected error occurred. Please try again.");
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
