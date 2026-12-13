namespace ResaleTrust.Buyer.Admin
{
    partial class AdminDashboard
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
            btnUsers = new Button();
            btnMarkup = new Button();
            btnCreateAccount = new Button();
            btnTickets = new Button();
            btnFinance = new Button();
            btnDisputes = new Button();
            btnFees = new Button();
            btnChangePassword = new Button();
            btnLogout = new Button();
            SuspendLayout();
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblWelcome.Location = new Point(30, 25);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Text = "Welcome";
            btnUsers.Location = new Point(30, 80);
            btnUsers.Name = "btnUsers";
            btnUsers.Size = new Size(210, 45);
            btnUsers.Text = "Manage users";
            btnUsers.UseVisualStyleBackColor = true;
            btnUsers.Click += new EventHandler(btnUsers_Click);
            btnMarkup.Location = new Point(260, 80);
            btnMarkup.Name = "btnMarkup";
            btnMarkup.Size = new Size(210, 45);
            btnMarkup.Text = "Audit resale markups";
            btnMarkup.UseVisualStyleBackColor = true;
            btnMarkup.Click += new EventHandler(btnMarkup_Click);
            btnCreateAccount.Location = new Point(30, 140);
            btnCreateAccount.Name = "btnCreateAccount";
            btnCreateAccount.Size = new Size(210, 45);
            btnCreateAccount.Text = "Create accounts";
            btnCreateAccount.UseVisualStyleBackColor = true;
            btnCreateAccount.Click += new EventHandler(btnCreateAccount_Click);
            btnTickets.Location = new Point(260, 140);
            btnTickets.Name = "btnTickets";
            btnTickets.Size = new Size(210, 45);
            btnTickets.Text = "Reissue / transfer tickets";
            btnTickets.UseVisualStyleBackColor = true;
            btnTickets.Click += new EventHandler(btnTickets_Click);
            btnFinance.Location = new Point(30, 200);
            btnFinance.Name = "btnFinance";
            btnFinance.Size = new Size(210, 45);
            btnFinance.Text = "Financial reports";
            btnFinance.UseVisualStyleBackColor = true;
            btnFinance.Click += new EventHandler(btnFinance_Click);
            btnDisputes.Location = new Point(260, 200);
            btnDisputes.Name = "btnDisputes";
            btnDisputes.Size = new Size(210, 45);
            btnDisputes.Text = "Resolve disputes";
            btnDisputes.UseVisualStyleBackColor = true;
            btnDisputes.Click += new EventHandler(btnDisputes_Click);
            btnFees.Location = new Point(30, 260);
            btnFees.Name = "btnFees";
            btnFees.Size = new Size(210, 45);
            btnFees.Text = "Platform fees";
            btnFees.UseVisualStyleBackColor = true;
            btnFees.Click += new EventHandler(btnFees_Click);
            btnChangePassword.Location = new Point(260, 260);
            btnChangePassword.Name = "btnChangePassword";
            btnChangePassword.Size = new Size(210, 45);
            btnChangePassword.Text = "Change password";
            btnChangePassword.UseVisualStyleBackColor = true;
            btnChangePassword.Click += new EventHandler(btnChangePassword_Click);
            btnLogout.Location = new Point(30, 320);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(210, 45);
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += new EventHandler(btnLogout_Click);
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(490, 400);
            Controls.Add(lblWelcome);
            Controls.Add(btnUsers);
            Controls.Add(btnMarkup);
            Controls.Add(btnCreateAccount);
            Controls.Add(btnTickets);
            Controls.Add(btnFinance);
            Controls.Add(btnDisputes);
            Controls.Add(btnFees);
            Controls.Add(btnChangePassword);
            Controls.Add(btnLogout);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "AdminDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Platform Administrator Dashboard";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblWelcome;
        private Button btnUsers;
        private Button btnMarkup;
        private Button btnCreateAccount;
        private Button btnTickets;
        private Button btnFinance;
        private Button btnDisputes;
        private Button btnFees;
        private Button btnChangePassword;
        private Button btnLogout;
    }
}
