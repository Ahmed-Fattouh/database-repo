
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Net.Mail;
using System.Windows.Forms;
using System.Xml.Linq;

namespace ResaleTrust.Buyer
{
    public partial class SignUpForm : Form
    {
        public SignUpForm()
        {
            InitializeComponent();
        }

        private void BtnCreate_Click(object? sender, EventArgs e)
        {
            // nakhod el data mn el textboxes
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim().ToLowerInvariant();
            string password = txtPassword.Text;
            string confirm = txtConfirm.Text;

            // net2aked en kol el fields malyana
            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirm))
            {
                MessageBox.Show("Fill all fields");
                return;
            }

            if (!MailAddress.TryCreate(email, out MailAddress? address) ||
                address.Address != email)
            {
                MessageBox.Show("Invalid email");
                return;
            }

            if (password.Length < 8)
            {
                MessageBox.Show("Password must be at least 8 characters");
                return;
            }

            // net2aked en el passwords zy ba3d
            if (password != confirm)
            {
                MessageBox.Show("Passwords do not match");
                return;
            }

            try
            {
                // ne7faz el hash badal el password
                string hash = PasswordHelper.HashPassword(password);

                using SqlConnection con = Database.GetConnection();
                con.Open();

                // ne3mel account gedid fel database
                string query = @"INSERT INTO dbo.users
                    (FullName, Email, PasswordHash, Role, AccountStatus)
                    VALUES
                    (@Name, @Email, @Password, 'Buyer', 'Active')";

                using SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 150).Value = name;
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 255).Value = email;
                cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 255).Value = hash;

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    MessageBox.Show("Account created successfully");
                    Close();
                }
                else
                {
                    MessageBox.Show("Account creation failed");
                }
            }
            catch (SqlException ex)
            {
                // law el email mwgod abl keda
                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    MessageBox.Show("Email already exists");
                }
                else
                {
                    MessageBox.Show("Database error");
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Unable to create account");
            }
        }

        private void ChkShow_CheckedChanged(object? sender, EventArgs e)
        {
            // nezhar aw ne5fy el passwords
            txtPassword.UseSystemPasswordChar = !chkShow.Checked;
            txtConfirm.UseSystemPasswordChar = !chkShow.Checked;
        }

        private void BtnBack_Click(object? sender, EventArgs e)
        {
            // nerga3 lel login
            Close();
        }
    }
}
