namespace ResaleTrust.Buyer.Admin
{
    partial class FrmTickets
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
            lblEvent = new Label();
            cmbEvent = new ComboBox();
            dgvTickets = new DataGridView();
            btnReissue = new Button();
            lblNewOwner = new Label();
            cmbNewOwner = new ComboBox();
            btnTransfer = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvTickets).BeginInit();
            SuspendLayout();
            lblEvent.AutoSize = true;
            lblEvent.Location = new Point(25, 28);
            lblEvent.Name = "lblEvent";
            lblEvent.Text = "Event";
            cmbEvent.Location = new Point(120, 22);
            cmbEvent.Name = "cmbEvent";
            cmbEvent.Size = new Size(400, 28);
            cmbEvent.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEvent.SelectedIndexChanged += new EventHandler(cmbEvent_SelectedIndexChanged);
            dgvTickets.Location = new Point(25, 70);
            dgvTickets.Name = "dgvTickets";
            dgvTickets.Size = new Size(730, 300);
            dgvTickets.AllowUserToAddRows = false;
            dgvTickets.AllowUserToDeleteRows = false;
            dgvTickets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTickets.MultiSelect = false;
            dgvTickets.ReadOnly = true;
            dgvTickets.RowHeadersVisible = false;
            dgvTickets.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            btnReissue.Location = new Point(25, 385);
            btnReissue.Name = "btnReissue";
            btnReissue.Size = new Size(220, 36);
            btnReissue.Text = "Reissue barcode";
            btnReissue.UseVisualStyleBackColor = true;
            btnReissue.Click += new EventHandler(btnReissue_Click);
            lblNewOwner.AutoSize = true;
            lblNewOwner.Location = new Point(25, 448);
            lblNewOwner.Name = "lblNewOwner";
            lblNewOwner.Text = "New owner";
            cmbNewOwner.Location = new Point(120, 442);
            cmbNewOwner.Name = "cmbNewOwner";
            cmbNewOwner.Size = new Size(400, 28);
            cmbNewOwner.DropDownStyle = ComboBoxStyle.DropDownList;
            btnTransfer.Location = new Point(120, 485);
            btnTransfer.Name = "btnTransfer";
            btnTransfer.Size = new Size(250, 36);
            btnTransfer.Text = "Transfer ownership";
            btnTransfer.UseVisualStyleBackColor = true;
            btnTransfer.Click += new EventHandler(btnTransfer_Click);
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(780, 545);
            Controls.Add(lblEvent);
            Controls.Add(cmbEvent);
            Controls.Add(dgvTickets);
            Controls.Add(btnReissue);
            Controls.Add(lblNewOwner);
            Controls.Add(cmbNewOwner);
            Controls.Add(btnTransfer);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FrmTickets";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Reissue / Transfer Tickets";
            ((System.ComponentModel.ISupportInitialize)dgvTickets).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblEvent;
        private ComboBox cmbEvent;
        private DataGridView dgvTickets;
        private Button btnReissue;
        private Label lblNewOwner;
        private ComboBox cmbNewOwner;
        private Button btnTransfer;
    }
}
