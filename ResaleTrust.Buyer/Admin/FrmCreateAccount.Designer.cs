namespace ResaleTrust.Buyer.Admin
{
    partial class FrmCreateAccount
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
            lblName = new Label();
            lblEmail = new Label();
            lblPassword = new Label();
            lblConfirm = new Label();
            lblRole = new Label();
            txtName = new TextBox();
            txtEmail = new TextBox();
            txtPassword = new TextBox();
            txtConfirm = new TextBox();
            cmbRole = new ComboBox();
            chkShow = new CheckBox();
            btnCreate = new Button();
            SuspendLayout();
            lblName.AutoSize = true;
            lblName.Location = new Point(25, 28);
            lblName.Name = "lblName";
            lblName.Text = "Full name";
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(25, 68);
            lblEmail.Name = "lblEmail";
            lblEmail.Text = "Email";
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(25, 108);
            lblPassword.Name = "lblPassword";
            lblPassword.Text = "Password";
            lblConfirm.AutoSize = true;
            lblConfirm.Location = new Point(25, 148);
            lblConfirm.Name = "lblConfirm";
            lblConfirm.Text = "Confirm password";
            lblRole.AutoSize = true;
            lblRole.Location = new Point(25, 188);
            lblRole.Name = "lblRole";
            lblRole.Text = "Role";
            txtName.Location = new Point(210, 25);
            txtName.Name = "txtName";
            txtName.Size = new Size(200, 27);
            txtName.MaxLength = 150;
            txtEmail.Location = new Point(210, 65);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(200, 27);
            txtEmail.MaxLength = 255;
            txtPassword.Location = new Point(210, 105);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(200, 27);
            txtPassword.MaxLength = 128;
            txtPassword.UseSystemPasswordChar = true;
            txtConfirm.Location = new Point(210, 145);
            txtConfirm.Name = "txtConfirm";
            txtConfirm.Size = new Size(200, 27);
            txtConfirm.MaxLength = 128;
            txtConfirm.UseSystemPasswordChar = true;
            cmbRole.Location = new Point(210, 185);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(200, 28);
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            chkShow.Location = new Point(210, 225);
            chkShow.Name = "chkShow";
            chkShow.Text = "Show passwords";
            chkShow.AutoSize = true;
            chkShow.CheckedChanged += new EventHandler(chkShow_CheckedChanged);
            btnCreate.Location = new Point(210, 265);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(200, 36);
            btnCreate.Text = "Create account";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += new EventHandler(btnCreate_Click);
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(450, 330);
            Controls.Add(lblName);
            Controls.Add(lblEmail);
            Controls.Add(lblPassword);
            Controls.Add(lblConfirm);
            Controls.Add(lblRole);
            Controls.Add(txtName);
            Controls.Add(txtEmail);
            Controls.Add(txtPassword);
            Controls.Add(txtConfirm);
            Controls.Add(cmbRole);
            Controls.Add(chkShow);
            Controls.Add(btnCreate);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FrmCreateAccount";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Create Account";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblName;
        private Label lblEmail;
        private Label lblPassword;
        private Label lblConfirm;
        private Label lblRole;
        private TextBox txtName;
        private TextBox txtEmail;
        private TextBox txtPassword;
        private TextBox txtConfirm;
        private ComboBox cmbRole;
        private CheckBox chkShow;
        private Button btnCreate;
    }
}
