namespace ResaleTrust.Buyer.Organizer
{
    partial class FrmSalesReport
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
            lblTotal = new Label();
            lblPerEvent = new Label();
            lblTierEvent = new Label();
            dgvEvents = new DataGridView();
            cmbEvent = new ComboBox();
            dgvTiers = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvEvents).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTiers).BeginInit();
            SuspendLayout();
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotal.Location = new Point(25, 20);
            lblTotal.Name = "lblTotal";
            lblTotal.Text = "Total revenue:";
            lblPerEvent.AutoSize = true;
            lblPerEvent.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPerEvent.Location = new Point(25, 60);
            lblPerEvent.Name = "lblPerEvent";
            lblPerEvent.Text = "Sales per event";
            lblTierEvent.AutoSize = true;
            lblTierEvent.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTierEvent.Location = new Point(25, 300);
            lblTierEvent.Name = "lblTierEvent";
            lblTierEvent.Text = "Tiers of event";
            dgvEvents.Location = new Point(25, 90);
            dgvEvents.Name = "dgvEvents";
            dgvEvents.Size = new Size(670, 190);
            dgvEvents.AllowUserToAddRows = false;
            dgvEvents.AllowUserToDeleteRows = false;
            dgvEvents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEvents.ReadOnly = true;
            dgvEvents.RowHeadersVisible = false;
            cmbEvent.Location = new Point(190, 296);
            cmbEvent.Name = "cmbEvent";
            cmbEvent.Size = new Size(400, 28);
            cmbEvent.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEvent.SelectedIndexChanged += new EventHandler(cmbEvent_SelectedIndexChanged);
            dgvTiers.Location = new Point(25, 340);
            dgvTiers.Name = "dgvTiers";
            dgvTiers.Size = new Size(670, 240);
            dgvTiers.AllowUserToAddRows = false;
            dgvTiers.AllowUserToDeleteRows = false;
            dgvTiers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTiers.ReadOnly = true;
            dgvTiers.RowHeadersVisible = false;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(720, 610);
            Controls.Add(lblTotal);
            Controls.Add(lblPerEvent);
            Controls.Add(lblTierEvent);
            Controls.Add(dgvEvents);
            Controls.Add(cmbEvent);
            Controls.Add(dgvTiers);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FrmSalesReport";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sales Analytics";
            ((System.ComponentModel.ISupportInitialize)dgvEvents).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTiers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTotal;
        private Label lblPerEvent;
        private Label lblTierEvent;
        private DataGridView dgvEvents;
        private ComboBox cmbEvent;
        private DataGridView dgvTiers;
    }
}
