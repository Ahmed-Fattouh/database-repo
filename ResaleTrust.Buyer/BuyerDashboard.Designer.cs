
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace ResaleTrust.Buyer
{
    public partial class BuyerDashboard
    {
        private Label lblWelcome = null!;
        private Label pageTitle = null!;
        private DataGridView grid = null!;

        private Button btnBuy = null!;
        private Button btnEvents = null!;
        private Button btnTickets = null!;
        private Button btnOrders = null!;
        private Button btnMarket = null!;
        private Button btnListings = null!;
        private Button btnReviews = null!;
        private Button btnNotifications = null!;
        private Button btnDisputes = null!;
        private Button btnChangePassword = null!;
        private Button btnLogout = null!;

        private void InitializeComponent()
        {
            // ne3mel el controls
            lblWelcome = new Label();
            pageTitle = new Label();
            grid = new DataGridView();

            btnBuy = new Button();
            btnEvents = new Button();
            btnTickets = new Button();
            btnOrders = new Button();
            btnMarket = new Button();
            btnListings = new Button();
            btnReviews = new Button();
            btnNotifications = new Button();
            btnDisputes = new Button();
            btnChangePassword = new Button();
            btnLogout = new Button();

            SuspendLayout();

            lblWelcome.Name = "lblWelcome";
            lblWelcome.Text = "Welcome";
            lblWelcome.Location = new Point(20, 15);
            lblWelcome.Size = new Size(850, 25);

            pageTitle.Name = "pageTitle";
            pageTitle.Text = "Explore events";
            pageTitle.Location = new Point(205, 57);
            pageTitle.Size = new Size(520, 25);

            // el table elly hn3red feh el data
            grid.Name = "grid";
            grid.Location = new Point(205, 95);
            grid.Size = new Size(705, 435);
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.MultiSelect = false;
            grid.RowHeadersVisible = false;

            grid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            // ne5aly kol column 3ala 7asab el data
            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.AllCells;

            grid.ScrollBars = ScrollBars.Both;
            grid.BackgroundColor = SystemColors.Window;

            btnBuy.Name = "btnBuy";
            btnBuy.Text = "Buy ticket";
            btnBuy.Location = new Point(735, 52);
            btnBuy.Size = new Size(175, 30);

            // el menu buttons
            btnEvents.Name = "btnEvents";
            btnEvents.Text = "Explore events";
            btnEvents.Location = new Point(20, 55);
            btnEvents.Size = new Size(165, 35);

            btnTickets.Name = "btnTickets";
            btnTickets.Text = "My tickets";
            btnTickets.Location = new Point(20, 102);
            btnTickets.Size = new Size(165, 35);

            btnOrders.Name = "btnOrders";
            btnOrders.Text = "My orders";
            btnOrders.Location = new Point(20, 149);
            btnOrders.Size = new Size(165, 35);

            btnMarket.Name = "btnMarket";
            btnMarket.Text = "Resale market";
            btnMarket.Location = new Point(20, 196);
            btnMarket.Size = new Size(165, 35);

            btnListings.Name = "btnListings";
            btnListings.Text = "My listings";
            btnListings.Location = new Point(20, 243);
            btnListings.Size = new Size(165, 35);

            btnReviews.Name = "btnReviews";
            btnReviews.Text = "Reviews";
            btnReviews.Location = new Point(20, 290);
            btnReviews.Size = new Size(165, 35);

            btnNotifications.Name = "btnNotifications";
            btnNotifications.Text = "Notifications";
            btnNotifications.Location = new Point(20, 337);
            btnNotifications.Size = new Size(165, 35);

            btnDisputes.Name = "btnDisputes";
            btnDisputes.Text = "My disputes";
            btnDisputes.Location = new Point(20, 384);
            btnDisputes.Size = new Size(165, 35);

            btnChangePassword.Name = "btnChangePassword";
            btnChangePassword.Text = "Change password";
            btnChangePassword.Location = new Point(20, 431);
            btnChangePassword.Size = new Size(165, 35);

            btnLogout.Name = "btnLogout";
            btnLogout.Text = "Logout";
            btnLogout.Location = new Point(20, 478);
            btnLogout.Size = new Size(165, 35);

            // nrbot kol button bel function bta3to
            btnEvents.Click += btnEvents_Click;
            btnTickets.Click += btnTickets_Click;
            btnOrders.Click += btnOrders_Click;
            btnMarket.Click += btnMarket_Click;
            btnListings.Click += btnListings_Click;
            btnReviews.Click += btnReviews_Click;
            btnNotifications.Click += btnNotifications_Click;
            btnDisputes.Click += btnDisputes_Click;
            btnChangePassword.Click += btnChangePassword_Click;
            btnLogout.Click += btnLogout_Click;
            btnBuy.Click += PageAction;

            // properties bta3t el form
            Name = "BuyerDashboard";
            Text = "ResaleTrust - Buyer";
            ClientSize = new Size(930, 550);

            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            Controls.Add(lblWelcome);
            Controls.Add(pageTitle);
            Controls.Add(grid);

            Controls.Add(btnBuy);
            Controls.Add(btnEvents);
            Controls.Add(btnTickets);
            Controls.Add(btnOrders);
            Controls.Add(btnMarket);
            Controls.Add(btnListings);
            Controls.Add(btnReviews);
            Controls.Add(btnNotifications);
            Controls.Add(btnDisputes);
            Controls.Add(btnChangePassword);
            Controls.Add(btnLogout);

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
