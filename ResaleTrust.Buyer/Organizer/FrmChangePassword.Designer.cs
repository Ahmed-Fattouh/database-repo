namespace ResaleTrust.Buyer.Organizer
{
    partial class FrmChangePassword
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
            lblOld = new Label();
            lblNew = new Label();
            lblConfirm = new Label();
            txtOld = new TextBox();
            txtNew = new TextBox();
            txtConfirm = new TextBox();
            chkShow = new CheckBox();
            btnChange = new Button();
            SuspendLayout();
            lblOld.AutoSize = true;
            lblOld.Location = new Point(25, 28);
            lblOld.Name = "lblOld";
            lblOld.Text = "Current password";
            lblNew.AutoSize = true;
            lblNew.Location = new Point(25, 68);
            lblNew.Name = "lblNew";
            lblNew.Text = "New password";
            lblConfirm.AutoSize = true;
            lblConfirm.Location = new Point(25, 108);
            lblConfirm.Name = "lblConfirm";
            lblConfirm.Text = "Confirm new password";
            txtOld.Location = new Point(210, 25);
            txtOld.Name = "txtOld";
            txtOld.Size = new Size(180, 27);
            txtOld.MaxLength = 128;
            txtOld.UseSystemPasswordChar = true;
            txtNew.Location = new Point(210, 65);
            txtNew.Name = "txtNew";
            txtNew.Size = new Size(180, 27);
            txtNew.MaxLength = 128;
            txtNew.UseSystemPasswordChar = true;
            txtConfirm.Location = new Point(210, 105);
            txtConfirm.Name = "txtConfirm";
            txtConfirm.Size = new Size(180, 27);
            txtConfirm.MaxLength = 128;
            txtConfirm.UseSystemPasswordChar = true;
            chkShow.Location = new Point(210, 142);
            chkShow.Name = "chkShow";
            chkShow.Text = "Show passwords";
            chkShow.AutoSize = true;
            chkShow.CheckedChanged += new EventHandler(chkShow_CheckedChanged);
            btnChange.Location = new Point(210, 185);
            btnChange.Name = "btnChange";
            btnChange.Size = new Size(180, 36);
            btnChange.Text = "Change password";
            btnChange.UseVisualStyleBackColor = true;
            btnChange.Click += new EventHandler(btnChange_Click);
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(420, 300);
            Controls.Add(lblOld);
            Controls.Add(lblNew);
            Controls.Add(lblConfirm);
            Controls.Add(txtOld);
            Controls.Add(txtNew);
            Controls.Add(txtConfirm);
            Controls.Add(chkShow);
            Controls.Add(btnChange);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FrmChangePassword";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Change Password";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblOld;
        private Label lblNew;
        private Label lblConfirm;
        private TextBox txtOld;
        private TextBox txtNew;
        private TextBox txtConfirm;
        private CheckBox chkShow;
        private Button btnChange;
    }
}
