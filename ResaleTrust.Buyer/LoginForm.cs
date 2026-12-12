
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace ResaleTrust.Buyer
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            // nakhod el email wel password
            string email = txtEmail.Text.Trim().ToLowerInvariant();
            string password = txtPassword.Text;

            if (email == "" || password == "")
            {
                MessageBox.Show("Enter email and password");
                return;
            }

            try
            {
                using SqlConnection con = Database.GetConnection();
                con.Open();

                // nedawar 3ala el user fel database
                string query = @"SELECT UserID, FullName,
                                 PasswordHash, Role, AccountStatus
                                 FROM dbo.users
                                 WHERE Email = @Email";

                using SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 255).Value = email;

                using SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read() == false)
                {
                    MessageBox.Show("Invalid email or password");
                    return;
                }

                // net2aked en el password sah
                string hash = reader["PasswordHash"].ToString()!;

                if (PasswordHelper.VerifyPassword(password, hash) == false)
                {
                    MessageBox.Show("Invalid email or password");
                    return;
                }

                if (reader["AccountStatus"].ToString() != "Active")
                {
                    MessageBox.Show("Account is not active");
                    return;
                }

                // el login da lel buyer bs
                if (reader["Role"].ToString() != "Buyer")
                {
                    MessageBox.Show("This login is for buyers only");
                    return;
                }

                int userID = Convert.ToInt32(reader["UserID"]);
                string fullName = reader["FullName"].ToString()!;

                reader.Close();
                con.Close();

                txtPassword.Clear();
                chkShowPassword.Checked = false;

                // nefta7 el dashboard
                using BuyerDashboard dashboard =
                    new BuyerDashboard(userID, fullName);

                Hide();

                try
                {
                    dashboard.ShowDialog();
                }
                finally
                {
                    Show();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Unable to login");
            }
        }

        private void ChkShowPassword_CheckedChanged(object? sender, EventArgs e)
        {
            // nezhar aw ne5fy el password
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void BtnSignUp_Click(object? sender, EventArgs e)
        {
            // nefta7 el signup form
            using SignUpForm form = new SignUpForm();
            form.ShowDialog(this);
        }
    }
}
