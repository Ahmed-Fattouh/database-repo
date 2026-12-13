
using System.Drawing;
using System.Windows.Forms;

namespace ResaleTrust.Buyer
{
    public partial class LoginForm
    {
        private Label lblBrand = null!;
        private Label lblEmail = null!;
        private Label lblPassword = null!;

        private TextBox txtEmail = null!;
        private TextBox txtPassword = null!;

        private CheckBox chkShowPassword = null!;

        private Button btnLogin = null!;
        private Button btnSignUp = null!;

        private void InitializeComponent()
        {
            // ne3mel el controls
            lblBrand = new Label();
            lblEmail = new Label();
            lblPassword = new Label();

            txtEmail = new TextBox();
            txtPassword = new TextBox();

            chkShowPassword = new CheckBox();

            btnLogin = new Button();
            btnSignUp = new Button();

            SuspendLayout();

            // esm el project
            lblBrand.Name = "lblBrand";
            lblBrand.Text = "ResaleTrust";
            lblBrand.Location = new Point(25, 15);
            lblBrand.Size = new Size(350, 25);

            // el email
            lblEmail.Name = "lblEmail";
            lblEmail.Text = "Email";
            lblEmail.Location = new Point(25, 60);
            lblEmail.Size = new Size(100, 25);

            txtEmail.Name = "txtEmail";
            txtEmail.Location = new Point(130, 58);
            txtEmail.Size = new Size(260, 25);
            txtEmail.MaxLength = 255;

            // el password
            lblPassword.Name = "lblPassword";
            lblPassword.Text = "Password";
            lblPassword.Location = new Point(25, 100);
            lblPassword.Size = new Size(100, 25);

            txtPassword.Name = "txtPassword";
            txtPassword.Location = new Point(130, 98);
            txtPassword.Size = new Size(260, 25);
            txtPassword.UseSystemPasswordChar = true;

            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Text = "Show password";
            chkShowPassword.Location = new Point(130, 132);
            chkShowPassword.Size = new Size(200, 25);

            // el buttons
            btnLogin.Name = "btnLogin";
            btnLogin.Text = "Login";
            btnLogin.Location = new Point(25, 175);
            btnLogin.Size = new Size(175, 30);

            btnSignUp.Name = "btnSignUp";
            btnSignUp.Text = "Create account";
            btnSignUp.Location = new Point(215, 175);
            btnSignUp.Size = new Size(175, 30);

            // nrbot el buttons bel functions
            btnLogin.Click += BtnLogin_Click;
            btnSignUp.Click += BtnSignUp_Click;

            chkShowPassword.CheckedChanged +=
                ChkShowPassword_CheckedChanged;

            // properties bta3t el form
            Name = "LoginForm";
            Text = "Login";
            ClientSize = new Size(420, 230);

            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            AcceptButton = btnLogin;

            Controls.Add(lblBrand);
            Controls.Add(lblEmail);
            Controls.Add(lblPassword);
            Controls.Add(txtEmail);
            Controls.Add(txtPassword);
            Controls.Add(chkShowPassword);
            Controls.Add(btnLogin);
            Controls.Add(btnSignUp);

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
