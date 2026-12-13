namespace ResaleTrust.Buyer.Organizer
{
    partial class OrganizerLoginForm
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
            lblTitle = new Label();
            lblEmail = new Label();
            lblPassword = new Label();
            txtEmail = new TextBox();
            txtPassword = new TextBox();
            chkShowPassword = new CheckBox();
            btnLogin = new Button();
            SuspendLayout();
            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.Location = new Point(30, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "ResaleTrust - Event Organizer";
            // lblEmail
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(30, 70);
            lblEmail.Name = "lblEmail";
            lblEmail.Text = "Email";
            // lblPassword
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(30, 110);
            lblPassword.Name = "lblPassword";
            lblPassword.Text = "Password";
            // txtEmail
            txtEmail.Location = new Point(130, 66);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(230, 27);
            // txtPassword
            txtPassword.Location = new Point(130, 106);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(230, 27);
            txtPassword.UseSystemPasswordChar = true;
            // chkShowPassword
            chkShowPassword.AutoSize = true;
            chkShowPassword.Location = new Point(130, 142);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Text = "Show password";
            chkShowPassword.CheckedChanged += new EventHandler(chkShowPassword_CheckedChanged);
            // btnLogin
            btnLogin.Location = new Point(130, 180);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(230, 35);
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += new EventHandler(btnLogin_Click);
            // OrganizerLoginForm
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 245);
            Controls.Add(lblTitle);
            Controls.Add(lblEmail);
            Controls.Add(lblPassword);
            Controls.Add(txtEmail);
            Controls.Add(txtPassword);
            Controls.Add(chkShowPassword);
            Controls.Add(btnLogin);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "OrganizerLoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Organizer Login";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private Label lblEmail;
        private Label lblPassword;
        private TextBox txtEmail;
        private TextBox txtPassword;
        private CheckBox chkShowPassword;
        private Button btnLogin;
    }
}
