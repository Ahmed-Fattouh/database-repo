using System.Data;

namespace ResaleTrust.Buyer.Organizer
{
    public partial class OrganizerLoginForm : Form
    {
        OrganizerController controllerObj;

        public OrganizerLoginForm()
        {
            InitializeComponent();
            controllerObj = new OrganizerController();
        }

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim().ToLowerInvariant();
            string password = txtPassword.Text;

            // 1. validation
            if (email == "" || password == "")
            {
                MessageBox.Show("Enter email and password");
                return;
            }

            // 2. look for the user in the database
            DataTable? dt = controllerObj.GetUserByEmail(email);
            if (dt == null)
            {
                MessageBox.Show("Invalid email or password");
                return;
            }

            // 3. check the password (PasswordHelper is already written by the team)
            string hash = dt.Rows[0]["PasswordHash"].ToString()!;
            if (PasswordHelper.VerifyPassword(password, hash) == false)
            {
                MessageBox.Show("Invalid email or password");
                return;
            }

            // 4. the account must be Active
            if (dt.Rows[0]["AccountStatus"].ToString() != "Active")
            {
                MessageBox.Show("Account is not active");
                return;
            }

            // 5. this login is for organizers only
            if (dt.Rows[0]["Role"].ToString() != "Organizer")
            {
                MessageBox.Show("This login is for event organizers only");
                return;
            }

            int userId = Convert.ToInt32(dt.Rows[0]["UserID"]);
            string fullName = dt.Rows[0]["FullName"].ToString()!;

            // 6. open the dashboard
            txtPassword.Clear();
            OrganizerDashboard f = new OrganizerDashboard(userId, fullName);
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
