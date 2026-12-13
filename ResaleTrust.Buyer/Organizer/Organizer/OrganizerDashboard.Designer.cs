namespace ResaleTrust.Buyer.Organizer
{
    partial class OrganizerDashboard
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblWelcome = new Label();
            btnCreateEvent = new Button();
            btnTiers = new Button();
            btnSchedule = new Button();
            btnPromo = new Button();
            btnCancelEvent = new Button();
            btnReviews = new Button();
            btnAnalytics = new Button();
            btnLogout = new Button();
            SuspendLayout();
            // lblWelcome
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblWelcome.Location = new Point(30, 25);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Text = "Welcome";
            // btnCreateEvent
            btnCreateEvent.Location = new Point(30, 80);
            btnCreateEvent.Name = "btnCreateEvent";
            btnCreateEvent.Size = new Size(200, 45);
            btnCreateEvent.Text = "Create event";
            btnCreateEvent.UseVisualStyleBackColor = true;
            btnCreateEvent.Click += new EventHandler(btnCreateEvent_Click);
            // btnTiers
            btnTiers.Location = new Point(250, 80);
            btnTiers.Name = "btnTiers";
            btnTiers.Size = new Size(200, 45);
            btnTiers.Text = "Define ticket tiers";
            btnTiers.UseVisualStyleBackColor = true;
            btnTiers.Click += new EventHandler(btnTiers_Click);
            // btnSchedule
            btnSchedule.Location = new Point(30, 140);
            btnSchedule.Name = "btnSchedule";
            btnSchedule.Size = new Size(200, 45);
            btnSchedule.Text = "Update schedule";
            btnSchedule.UseVisualStyleBackColor = true;
            btnSchedule.Click += new EventHandler(btnSchedule_Click);
            // btnPromo
            btnPromo.Location = new Point(250, 140);
            btnPromo.Name = "btnPromo";
            btnPromo.Size = new Size(200, 45);
            btnPromo.Text = "Issue promo codes";
            btnPromo.UseVisualStyleBackColor = true;
            btnPromo.Click += new EventHandler(btnPromo_Click);
            // btnCancelEvent
            btnCancelEvent.Location = new Point(30, 200);
            btnCancelEvent.Name = "btnCancelEvent";
            btnCancelEvent.Size = new Size(200, 45);
            btnCancelEvent.Text = "Cancel event";
            btnCancelEvent.UseVisualStyleBackColor = true;
            btnCancelEvent.Click += new EventHandler(btnCancelEvent_Click);
            // btnReviews
            btnReviews.Location = new Point(250, 200);
            btnReviews.Name = "btnReviews";
            btnReviews.Size = new Size(200, 45);
            btnReviews.Text = "View event reviews";
            btnReviews.UseVisualStyleBackColor = true;
            btnReviews.Click += new EventHandler(btnReviews_Click);
            // btnAnalytics
            btnAnalytics.Location = new Point(30, 260);
            btnAnalytics.Name = "btnAnalytics";
            btnAnalytics.Size = new Size(200, 45);
            btnAnalytics.Text = "Sales analytics";
            btnAnalytics.UseVisualStyleBackColor = true;
            btnAnalytics.Click += new EventHandler(btnAnalytics_Click);
            // btnLogout
            btnLogout.Location = new Point(250, 260);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(200, 45);
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += new EventHandler(btnLogout_Click);
            // OrganizerDashboard
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(470, 330);
            Controls.Add(lblWelcome);
            Controls.Add(btnCreateEvent);
            Controls.Add(btnTiers);
            Controls.Add(btnSchedule);
            Controls.Add(btnPromo);
            Controls.Add(btnCancelEvent);
            Controls.Add(btnReviews);
            Controls.Add(btnAnalytics);
            Controls.Add(btnLogout);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "OrganizerDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Event Organizer Dashboard";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblWelcome;
        private Button btnCreateEvent;
        private Button btnTiers;
        private Button btnSchedule;
        private Button btnPromo;
        private Button btnCancelEvent;
        private Button btnReviews;
        private Button btnAnalytics;
        private Button btnLogout;
    }
}
