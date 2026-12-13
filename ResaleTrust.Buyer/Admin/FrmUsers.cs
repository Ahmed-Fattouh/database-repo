using System.Data;

namespace ResaleTrust.Buyer.Admin
{
    public partial class FrmUsers : Form
    {
        AdminController controllerObj;
        int adminId;

        public FrmUsers(int id)
        {
            InitializeComponent();
            controllerObj = new AdminController();
            adminId = id;

            cmbUser.DisplayMember = "DisplayName";
            cmbUser.ValueMember = "UserID";
            cmbUser.DataSource = controllerObj.GetUsersList();

            dgvUsers.DataSource = controllerObj.GetAllUsers();
            HideColumns();
        }

        private void HideColumns()
        {
            if (dgvUsers.Columns.Contains("UserID"))
                dgvUsers.Columns["UserID"].Visible = false;
        }

        private void ChangeStatus(string status)
        {
            if (cmbUser.SelectedValue == null)
            {
                MessageBox.Show("Choose a user");
                return;
            }

            int userId = Convert.ToInt32(cmbUser.SelectedValue);
            if (userId == adminId)
            {
                MessageBox.Show("You cannot change your own account");
                return;
            }

            int result = controllerObj.SetAccountStatus(userId, status, adminId);

            if (result == 0)
            {
                MessageBox.Show("Failed to update the account");
            }
            else
            {
                MessageBox.Show("Account is now " + status);
                dgvUsers.DataSource = controllerObj.GetAllUsers();
                HideColumns();
            }
        }

        private void btnSuspend_Click(object? sender, EventArgs e)
        {
            ChangeStatus("Suspended");
        }

        private void btnActivate_Click(object? sender, EventArgs e)
        {
            ChangeStatus("Active");
        }
    }
}
