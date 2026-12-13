
using System.Drawing;
using System.Windows.Forms;

namespace ResaleTrust.Buyer
{
    public partial class SignUpForm
    {
        private Label lblTitle = null!;
        private Label lblName = null!;
        private Label lblEmail = null!;
        private Label lblPassword = null!;
        private Label lblConfirm = null!;

        private TextBox txtName = null!;
        private TextBox txtEmail = null!;
        private TextBox txtPassword = null!;
        private TextBox txtConfirm = null!;

        private CheckBox chkShow = null!;

        private Button btnCreate = null!;
        private Button btnBack = null!;

        private void InitializeComponent()
        {
            // ne3mel el controls
            lblTitle = new Label();
            lblName = new Label();
            lblEmail = new Label();
            lblPassword = new Label();
            lblConfirm = new Label();

            txtName = new TextBox();
            txtEmail = new TextBox();
            txtPassword = new TextBox();
            txtConfirm = new TextBox();

            chkShow = new CheckBox();

            btnCreate = new Button();
            btnBack = new Button();

            SuspendLayout();

            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Create account";
            lblTitle.Location = new Point(25, 15);
            lblTitle.Size = new Size(400, 25);

            // el full name
            lblName.Name = "lblName";
            lblName.Text = "Full name";
            lblName.Location = new Point(25, 57);
            lblName.Size = new Size(145, 25);

            txtName.Name = "txtName";
            txtName.Location = new Point(175, 55);
            txtName.Size = new Size(250, 25);
            txtName.MaxLength = 150;

            // el email
            lblEmail.Name = "lblEmail";
            lblEmail.Text = "Email";
            lblEmail.Location = new Point(25, 97);
            lblEmail.Size = new Size(145, 25);

            txtEmail.Name = "txtEmail";
            txtEmail.Location = new Point(175, 95);
            txtEmail.Size = new Size(250, 25);
            txtEmail.MaxLength = 255;

            // el password
            lblPassword.Name = "lblPassword";
            lblPassword.Text = "Password";
            lblPassword.Location = new Point(25, 137);
            lblPassword.Size = new Size(145, 25);

            txtPassword.Name = "txtPassword";
            txtPassword.Location = new Point(175, 135);
            txtPassword.Size = new Size(250, 25);
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.MaxLength = 128;

            // confirm password
            lblConfirm.Name = "lblConfirm";
            lblConfirm.Text = "Confirm password";
            lblConfirm.Location = new Point(25, 177);
            lblConfirm.Size = new Size(145, 25);

            txtConfirm.Name = "txtConfirm";
            txtConfirm.Location = new Point(175, 175);
            txtConfirm.Size = new Size(250, 25);
            txtConfirm.UseSystemPasswordChar = true;
            txtConfirm.MaxLength = 128;

            chkShow.Name = "chkShow";
            chkShow.Text = "Show passwords";
            chkShow.Location = new Point(175, 211);
            chkShow.Size = new Size(230, 25);

            // el buttons
            btnCreate.Name = "btnCreate";
            btnCreate.Text = "Create account";
            btnCreate.Location = new Point(25, 260);
            btnCreate.Size = new Size(190, 30);

            btnBack.Name = "btnBack";
            btnBack.Text = "Back to login";
            btnBack.Location = new Point(235, 260);
            btnBack.Size = new Size(190, 30);

            // nrbot el buttons bel functions
            btnCreate.Click += BtnCreate_Click;
            btnBack.Click += BtnBack_Click;
            chkShow.CheckedChanged += ChkShow_CheckedChanged;

            // properties bta3t el form
            Name = "SignUpForm";
            Text = "Sign Up";
            ClientSize = new Size(450, 315);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            AcceptButton = btnCreate;

            // ne7ot el controls fel form
            Controls.Add(lblTitle);
            Controls.Add(lblName);
            Controls.Add(lblEmail);
            Controls.Add(lblPassword);
            Controls.Add(lblConfirm);

            Controls.Add(txtName);
            Controls.Add(txtEmail);
            Controls.Add(txtPassword);
            Controls.Add(txtConfirm);

            Controls.Add(chkShow);
            Controls.Add(btnCreate);
            Controls.Add(btnBack);

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
