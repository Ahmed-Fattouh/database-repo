namespace ResaleTrust.Buyer.Admin
{
    partial class AdminLoginForm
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
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitle.Location = new Point(30, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "ResaleTrust - Platform Administrator";
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(30, 73);
            lblEmail.Name = "lblEmail";
            lblEmail.Text = "Email";
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(30, 113);
            lblPassword.Name = "lblPassword";
            lblPassword.Text = "Password";
            txtEmail.Location = new Point(130, 66);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(230, 27);
            txtEmail.MaxLength = 255;
            txtPassword.Location = new Point(130, 106);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(230, 27);
            txtPassword.MaxLength = 128;
            txtPassword.UseSystemPasswordChar = true;
            chkShowPassword.Location = new Point(130, 142);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Text = "Show password";
            chkShowPassword.AutoSize = true;
            chkShowPassword.CheckedChanged += new EventHandler(chkShowPassword_CheckedChanged);
            btnLogin.Location = new Point(130, 180);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(230, 35);
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += new EventHandler(btnLogin_Click);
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
            Name = "AdminLoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Administrator Login";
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
