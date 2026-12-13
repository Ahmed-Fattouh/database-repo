namespace ResaleTrust.Buyer.Admin
{
    partial class FrmUsers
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
            lblUser = new Label();
            cmbUser = new ComboBox();
            btnSuspend = new Button();
            btnActivate = new Button();
            dgvUsers = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();
            lblUser.AutoSize = true;
            lblUser.Location = new Point(25, 28);
            lblUser.Name = "lblUser";
            lblUser.Text = "User";
            cmbUser.Location = new Point(150, 22);
            cmbUser.Name = "cmbUser";
            cmbUser.Size = new Size(400, 28);
            cmbUser.DropDownStyle = ComboBoxStyle.DropDownList;
            btnSuspend.Location = new Point(150, 70);
            btnSuspend.Name = "btnSuspend";
            btnSuspend.Size = new Size(190, 36);
            btnSuspend.Text = "Suspend account";
            btnSuspend.UseVisualStyleBackColor = true;
            btnSuspend.Click += new EventHandler(btnSuspend_Click);
            btnActivate.Location = new Point(360, 70);
            btnActivate.Name = "btnActivate";
            btnActivate.Size = new Size(190, 36);
            btnActivate.Text = "Activate account";
            btnActivate.UseVisualStyleBackColor = true;
            btnActivate.Click += new EventHandler(btnActivate_Click);
            dgvUsers.Location = new Point(25, 130);
            dgvUsers.Name = "dgvUsers";
            dgvUsers.Size = new Size(650, 370);
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.MultiSelect = false;
            dgvUsers.ReadOnly = true;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 520);
            Controls.Add(lblUser);
            Controls.Add(cmbUser);
            Controls.Add(btnSuspend);
            Controls.Add(btnActivate);
            Controls.Add(dgvUsers);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FrmUsers";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Manage Users";
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblUser;
        private ComboBox cmbUser;
        private Button btnSuspend;
        private Button btnActivate;
        private DataGridView dgvUsers;
    }
}
