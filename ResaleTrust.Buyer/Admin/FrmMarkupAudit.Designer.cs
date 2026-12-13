namespace ResaleTrust.Buyer.Admin
{
    partial class FrmMarkupAudit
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
            lblInfo = new Label();
            dgvListings = new DataGridView();
            btnFlag = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvListings).BeginInit();
            SuspendLayout();
            lblInfo.AutoSize = true;
            lblInfo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblInfo.Location = new Point(25, 20);
            lblInfo.Name = "lblInfo";
            lblInfo.Text = "Resale listings priced above the allowed markup";
            dgvListings.Location = new Point(25, 55);
            dgvListings.Name = "dgvListings";
            dgvListings.Size = new Size(710, 360);
            dgvListings.AllowUserToAddRows = false;
            dgvListings.AllowUserToDeleteRows = false;
            dgvListings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvListings.MultiSelect = false;
            dgvListings.ReadOnly = true;
            dgvListings.RowHeadersVisible = false;
            dgvListings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            btnFlag.Location = new Point(25, 430);
            btnFlag.Name = "btnFlag";
            btnFlag.Size = new Size(250, 36);
            btnFlag.Text = "Flag selected listing";
            btnFlag.UseVisualStyleBackColor = true;
            btnFlag.Click += new EventHandler(btnFlag_Click);
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 500);
            Controls.Add(lblInfo);
            Controls.Add(dgvListings);
            Controls.Add(btnFlag);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FrmMarkupAudit";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Audit Resale Markups";
            ((System.ComponentModel.ISupportInitialize)dgvListings).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblInfo;
        private DataGridView dgvListings;
        private Button btnFlag;
    }
}
