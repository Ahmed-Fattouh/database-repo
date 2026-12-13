namespace ResaleTrust.Buyer.Organizer
{
    public partial class OrganizerDashboard : Form
    {
        int organizerId;     // the logged-in organizer's UserID
        string organizerName;

        public OrganizerDashboard(int id, string name)
        {
            InitializeComponent();
            organizerId = id;
            organizerName = name;
            lblWelcome.Text = "Welcome, " + organizerName;
        }

        // The forms for the 8 functions will be opened from these buttons, one by one.
        private void btnCreateEvent_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Create event: coming next");
        }

        private void btnTiers_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Ticket tiers: coming next");
        }

        private void btnSchedule_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Update schedule: coming next");
        }

        private void btnPromo_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Promo codes: coming next");
        }

        private void btnCancelEvent_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Cancel event: coming next");
        }

        private void btnReviews_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Event reviews: coming next");
        }

        private void btnAnalytics_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Sales analytics: coming next");
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            Close();   // goes back to the login form
        }
    }
}
