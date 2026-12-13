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

            if (email == "" || password == "")
            {
                MessageBox.Show("Enter email and password");
                return;
            }

            // null ya3ny el email mesh mawgood fel database
            DataTable? dt = controllerObj.GetUserByEmail(email);
            if (dt == null)
            {
                MessageBox.Show("Invalid email or password");
                return;
            }

            string hash = dt.Rows[0]["PasswordHash"].ToString()!;
            // PasswordHelper el fari2 kateboh, byt2aked en el password ye3adel el hash el mekhazzan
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

            // el login da lel organizer bas, el buyer ma ye2dar yedkhol menno
            if (dt.Rows[0]["Role"].ToString() != "Organizer")
            {
                MessageBox.Show("This login is for event organizers only");
                return;
            }

            int userId = Convert.ToInt32(dt.Rows[0]["UserID"]);
            string fullName = dt.Rows[0]["FullName"].ToString()!;

            txtPassword.Clear();
            // bnefta7 el dashboard w nb3at leha el UserID w el esm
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
