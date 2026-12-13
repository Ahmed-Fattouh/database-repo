namespace ResaleTrust.Buyer.Admin
{
    partial class FrmFinancialReport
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
            lblSummary = new Label();
            dgvSummary = new DataGridView();
            btnExportSummary = new Button();
            lblRevenue = new Label();
            dgvRevenue = new DataGridView();
            btnExportRevenue = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvSummary).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvRevenue).BeginInit();
            SuspendLayout();
            lblSummary.AutoSize = true;
            lblSummary.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSummary.Location = new Point(25, 20);
            lblSummary.Name = "lblSummary";
            lblSummary.Text = "Orders by payment status";
            dgvSummary.Location = new Point(25, 50);
            dgvSummary.Name = "dgvSummary";
            dgvSummary.Size = new Size(710, 130);
            dgvSummary.AllowUserToAddRows = false;
            dgvSummary.AllowUserToDeleteRows = false;
            dgvSummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSummary.MultiSelect = false;
            dgvSummary.ReadOnly = true;
            dgvSummary.RowHeadersVisible = false;
            dgvSummary.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            btnExportSummary.Location = new Point(25, 190);
            btnExportSummary.Name = "btnExportSummary";
            btnExportSummary.Size = new Size(200, 34);
            btnExportSummary.Text = "Export to CSV";
            btnExportSummary.UseVisualStyleBackColor = true;
            btnExportSummary.Click += new EventHandler(btnExportSummary_Click);
            lblRevenue.AutoSize = true;
            lblRevenue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblRevenue.Location = new Point(25, 245);
            lblRevenue.Name = "lblRevenue";
            lblRevenue.Text = "Revenue per event";
            dgvRevenue.Location = new Point(25, 275);
            dgvRevenue.Name = "dgvRevenue";
            dgvRevenue.Size = new Size(710, 230);
            dgvRevenue.AllowUserToAddRows = false;
            dgvRevenue.AllowUserToDeleteRows = false;
            dgvRevenue.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRevenue.MultiSelect = false;
            dgvRevenue.ReadOnly = true;
            dgvRevenue.RowHeadersVisible = false;
            dgvRevenue.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            btnExportRevenue.Location = new Point(25, 515);
            btnExportRevenue.Name = "btnExportRevenue";
            btnExportRevenue.Size = new Size(200, 34);
            btnExportRevenue.Text = "Export to CSV";
            btnExportRevenue.UseVisualStyleBackColor = true;
            btnExportRevenue.Click += new EventHandler(btnExportRevenue_Click);
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 565);
            Controls.Add(lblSummary);
            Controls.Add(dgvSummary);
            Controls.Add(btnExportSummary);
            Controls.Add(lblRevenue);
            Controls.Add(dgvRevenue);
            Controls.Add(btnExportRevenue);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FrmFinancialReport";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Financial Reports";
            ((System.ComponentModel.ISupportInitialize)dgvSummary).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvRevenue).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblSummary;
        private DataGridView dgvSummary;
        private Button btnExportSummary;
        private Label lblRevenue;
        private DataGridView dgvRevenue;
        private Button btnExportRevenue;
    }
}
