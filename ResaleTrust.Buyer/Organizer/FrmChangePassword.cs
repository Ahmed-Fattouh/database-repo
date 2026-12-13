namespace ResaleTrust.Buyer.Organizer
{
    public partial class FrmChangePassword : Form
    {
        OrganizerController controllerObj;
        int userId;

        public FrmChangePassword(int id)
        {
            InitializeComponent();
            controllerObj = new OrganizerController();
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

            // bngeeb el hash el adeem w netaked en el password el adeem sa7
            string oldHash = controllerObj.GetPasswordHash(userId);
            if (PasswordHelper.VerifyPassword(txtOld.Text, oldHash) == false)
            {
                MessageBox.Show("Current password is incorrect");
                return;
            }

            // HashPassword bt7awel el password le hash, w da elly bnekhazzeno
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
