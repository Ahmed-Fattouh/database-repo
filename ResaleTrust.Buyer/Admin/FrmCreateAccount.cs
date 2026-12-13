namespace ResaleTrust.Buyer.Admin
{
    public partial class FrmCreateAccount : Form
    {
        AdminController controllerObj;

        public FrmCreateAccount()
        {
            InitializeComponent();
            controllerObj = new AdminController();

            cmbRole.Items.Add("Admin");
            cmbRole.Items.Add("Organizer");
            cmbRole.Items.Add("VenueManager");
            cmbRole.SelectedIndex = 0;
        }

        private void chkShow_CheckedChanged(object? sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShow.Checked;
            txtConfirm.UseSystemPasswordChar = !chkShow.Checked;
        }

        private void btnCreate_Click(object? sender, EventArgs e)
        {
            string fullName = txtName.Text.Trim();
            string email = txtEmail.Text.Trim().ToLowerInvariant();
            string password = txtPassword.Text;

            if (fullName == "" || email == "" || password == "")
            {
                MessageBox.Show("Fill all the fields");
                return;
            }
            if (email.Contains("@") == false || email.Contains(".") == false)
            {
                MessageBox.Show("Enter a valid email");
                return;
            }
            if (password.Length < 8)
            {
                MessageBox.Show("Password must be at least 8 characters");
                return;
            }
            if (password != txtConfirm.Text)
            {
                MessageBox.Show("Passwords do not match");
                return;
            }
            if (controllerObj.CountUsersByEmail(email) > 0)
            {
                MessageBox.Show("This email is already registered");
                return;
            }

            string hash = PasswordHelper.HashPassword(password);
            int result = controllerObj.CreateUser(fullName, email, hash, cmbRole.Text);

            if (result == 0)
            {
                MessageBox.Show("Failed to create the account");
            }
            else
            {
                MessageBox.Show("Account created successfully");
                txtName.Clear();
                txtEmail.Clear();
                txtPassword.Clear();
                txtConfirm.Clear();
            }
        }
    }
}
