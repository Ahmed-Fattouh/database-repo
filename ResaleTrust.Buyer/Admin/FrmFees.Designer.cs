namespace ResaleTrust.Buyer.Admin
{
    partial class FrmFees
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
            lblType = new Label();
            cmbType = new ComboBox();
            lblPercent = new Label();
            txtPercent = new TextBox();
            btnSet = new Button();
            lblHistory = new Label();
            dgvFees = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvFees).BeginInit();
            SuspendLayout();
            lblType.AutoSize = true;
            lblType.Location = new Point(25, 28);
            lblType.Name = "lblType";
            lblType.Text = "Sale type";
            cmbType.Location = new Point(150, 22);
            cmbType.Name = "cmbType";
            cmbType.Size = new Size(200, 28);
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            lblPercent.AutoSize = true;
            lblPercent.Location = new Point(25, 68);
            lblPercent.Name = "lblPercent";
            lblPercent.Text = "Fee %";
            txtPercent.Location = new Point(150, 65);
            txtPercent.Name = "txtPercent";
            txtPercent.Size = new Size(200, 27);
            txtPercent.MaxLength = 6;
            btnSet.Location = new Point(150, 110);
            btnSet.Name = "btnSet";
            btnSet.Size = new Size(200, 36);
            btnSet.Text = "Set fee";
            btnSet.UseVisualStyleBackColor = true;
            btnSet.Click += new EventHandler(btnSet_Click);
            lblHistory.AutoSize = true;
            lblHistory.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblHistory.Location = new Point(25, 170);
            lblHistory.Name = "lblHistory";
            lblHistory.Text = "Fee history (newest first)";
            dgvFees.Location = new Point(25, 200);
            dgvFees.Name = "dgvFees";
            dgvFees.Size = new Size(650, 270);
            dgvFees.AllowUserToAddRows = false;
            dgvFees.AllowUserToDeleteRows = false;
            dgvFees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFees.MultiSelect = false;
            dgvFees.ReadOnly = true;
            dgvFees.RowHeadersVisible = false;
            dgvFees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 490);
            Controls.Add(lblType);
            Controls.Add(cmbType);
            Controls.Add(lblPercent);
            Controls.Add(txtPercent);
            Controls.Add(btnSet);
            Controls.Add(lblHistory);
            Controls.Add(dgvFees);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FrmFees";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Platform Fees";
            ((System.ComponentModel.ISupportInitialize)dgvFees).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblType;
        private ComboBox cmbType;
        private Label lblPercent;
        private TextBox txtPercent;
        private Button btnSet;
        private Label lblHistory;
        private DataGridView dgvFees;
    }
}
