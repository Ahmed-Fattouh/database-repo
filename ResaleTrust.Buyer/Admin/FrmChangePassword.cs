namespace ResaleTrust.Buyer.Admin
{
    public partial class FrmChangePassword : Form
    {
        AdminController controllerObj;
        int userId;

        public FrmChangePassword(int id)
        {
            InitializeComponent();
            controllerObj = new AdminController();
            userId = id;
        }

        private void chkShow_CheckedChanged(object? sender, EventArgs e)
        {
            txtOld.UseSystemPasswordChar = !chkShow.Checked;
            txtNew.UseSystemPasswordChar = !chkShow.Checked;
            txtConfirm.UseSystemPasswordChar = !chkShow.Checked;
        }

        private void btnChange_Click(object? sender, EventArgs e)
        {
            if (txtOld.Text == "" || txtNew.Text == "" || txtConfirm.Text == "")
            {
                MessageBox.Show("Fill all the fields");
                return;
            }
            if (txtNew.Text.Length < 8)
            {
                MessageBox.Show("Password must be at least 8 characters");
                return;
            }
            if (txtNew.Text != txtConfirm.Text)
            {
                MessageBox.Show("Passwords do not match");
                return;
            }
            if (txtNew.Text == txtOld.Text)
            {
                MessageBox.Show("Choose a different new password");
                return;
            }

            string oldHash = controllerObj.GetPasswordHash(userId);
            if (PasswordHelper.VerifyPassword(txtOld.Text, oldHash) == false)
            {
                MessageBox.Show("Current password is incorrect");
                return;
            }

            string newHash = PasswordHelper.HashPassword(txtNew.Text);
            int result = controllerObj.UpdatePassword(userId, newHash);

            if (result == 0)
            {
                MessageBox.Show("Failed to change the password");
            }
            else
            {
                MessageBox.Show("Password changed successfully");
                Close();
            }
        }
    }
}
