namespace ResaleTrust.Buyer.Organizer
{
    public partial class OrganizerDashboard : Form
    {
        int organizerId;
        string organizerName;

        public OrganizerDashboard(int id, string name)
        {
            InitializeComponent();
            organizerId = id;
            organizerName = name;
            lblWelcome.Text = "Welcome, " + organizerName;
        }

        private void btnCreateEvent_Click(object? sender, EventArgs e)
        {
            FrmCreateEvent f = new FrmCreateEvent(organizerId);
            f.ShowDialog();
        }

        private void btnTiers_Click(object? sender, EventArgs e)
        {
            FrmDefineTiers f = new FrmDefineTiers(organizerId);
            f.ShowDialog();
        }

        private void btnSchedule_Click(object? sender, EventArgs e)
        {
            FrmUpdateSchedule f = new FrmUpdateSchedule(organizerId);
            f.ShowDialog();
        }

        private void btnPromo_Click(object? sender, EventArgs e)
        {
            FrmPromoCodes f = new FrmPromoCodes(organizerId);
            f.ShowDialog();
        }

        private void btnCancelEvent_Click(object? sender, EventArgs e)
        {
            FrmCancelEvent f = new FrmCancelEvent(organizerId);
            f.ShowDialog();
        }

        private void btnReviews_Click(object? sender, EventArgs e)
        {
            FrmViewReviews f = new FrmViewReviews(organizerId);
            f.ShowDialog();
        }

        private void btnAnalytics_Click(object? sender, EventArgs e)
        {
            FrmSalesReport f = new FrmSalesReport(organizerId);
            f.ShowDialog();
        }

        private void btnChangePassword_Click(object? sender, EventArgs e)
        {
            FrmChangePassword f = new FrmChangePassword(organizerId);
            f.ShowDialog();
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            // Close bt2fel el dashboard w nergaa3 le shashet el login
            Close();
        }
    }
}
