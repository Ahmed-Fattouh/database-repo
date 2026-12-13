using System.Data;

namespace ResaleTrust.Buyer.Admin
{
    public partial class AdminLoginForm : Form
    {
        AdminController controllerObj;

        public AdminLoginForm()
        {
            InitializeComponent();
            controllerObj = new AdminController();
        }

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim().ToLowerInvariant();
            string password = txtPassword.Text;

            if (email == "" || password == "")
            {
                MessageBox.Show("Enter email and password");
                return;
            }

            DataTable? dt = controllerObj.GetUserByEmail(email);
            if (dt == null)
            {
                MessageBox.Show("Invalid email or password");
                return;
            }

            string hash = dt.Rows[0]["PasswordHash"].ToString()!;
            if (PasswordHelper.VerifyPassword(password, hash) == false)
            {
                MessageBox.Show("Invalid email or password");
                return;
            }

            if (dt.Rows[0]["AccountStatus"].ToString() != "Active")
            {
                MessageBox.Show("Account is not active");
                return;
            }

            if (dt.Rows[0]["Role"].ToString() != "Admin")
            {
                MessageBox.Show("This login is for platform administrators only");
                return;
            }

            int userId = Convert.ToInt32(dt.Rows[0]["UserID"]);
            string fullName = dt.Rows[0]["FullName"].ToString()!;

            txtPassword.Clear();
            AdminDashboard f = new AdminDashboard(userId, fullName);
            Hide();
            f.ShowDialog();
            Show();
        }

        private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }
    }
}
