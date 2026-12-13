namespace ResaleTrust.Buyer.Admin
{
    public partial class AdminDashboard : Form
    {
        int adminId;
        string adminName;

        public AdminDashboard(int id, string name)
        {
            InitializeComponent();
            adminId = id;
            adminName = name;
            lblWelcome.Text = "Welcome, " + adminName;
        }

        private void btnUsers_Click(object? sender, EventArgs e)
        {
            FrmUsers f = new FrmUsers(adminId);
            f.ShowDialog();
        }

        private void btnMarkup_Click(object? sender, EventArgs e)
        {
            FrmMarkupAudit f = new FrmMarkupAudit();
            f.ShowDialog();
        }

        private void btnCreateAccount_Click(object? sender, EventArgs e)
        {
            FrmCreateAccount f = new FrmCreateAccount();
            f.ShowDialog();
        }

        private void btnTickets_Click(object? sender, EventArgs e)
        {
            FrmTickets f = new FrmTickets();
            f.ShowDialog();
        }

        private void btnFinance_Click(object? sender, EventArgs e)
        {
            FrmFinancialReport f = new FrmFinancialReport();
            f.ShowDialog();
        }

        private void btnDisputes_Click(object? sender, EventArgs e)
        {
            FrmDisputes f = new FrmDisputes(adminId);
            f.ShowDialog();
        }

        private void btnFees_Click(object? sender, EventArgs e)
        {
            FrmFees f = new FrmFees(adminId);
            f.ShowDialog();
        }

        private void btnChangePassword_Click(object? sender, EventArgs e)
        {
            FrmChangePassword f = new FrmChangePassword(adminId);
            f.ShowDialog();
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
