namespace ResaleTrust.Buyer.Organizer
{
    partial class FrmDefineTiers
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
            lblTierName = new Label();
            lblPrice = new Label();
            lblQuota = new Label();
            lblMarkup = new Label();
            lblTiers = new Label();
            txtTierName = new TextBox();
            txtPrice = new TextBox();
            txtQuota = new TextBox();
            txtMarkup = new TextBox();
            cmbEvent = new ComboBox();
            chkSeated = new CheckBox();
            btnAdd = new Button();
            dgvTiers = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvTiers).BeginInit();
            SuspendLayout();
            lblEvent.AutoSize = true;
            lblEvent.Location = new Point(25, 28);
            lblEvent.Name = "lblEvent";
            lblEvent.Text = "Event";
            lblTierName.AutoSize = true;
            lblTierName.Location = new Point(25, 68);
            lblTierName.Name = "lblTierName";
            lblTierName.Text = "Tier name";
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(25, 108);
            lblPrice.Name = "lblPrice";
            lblPrice.Text = "Price (EGP)";
            lblQuota.AutoSize = true;
            lblQuota.Location = new Point(25, 148);
            lblQuota.Name = "lblQuota";
            lblQuota.Text = "Quantity";
            lblMarkup.AutoSize = true;
            lblMarkup.Location = new Point(25, 188);
            lblMarkup.Name = "lblMarkup";
            lblMarkup.Text = "Max resale markup %";
            txtTierName.Location = new Point(220, 65);
            txtTierName.MaxLength = 100;
            txtTierName.Name = "txtTierName";
            txtTierName.Size = new Size(250, 27);
            txtPrice.Location = new Point(220, 105);
            txtPrice.MaxLength = 10;
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(250, 27);
            txtQuota.Location = new Point(220, 145);
            txtQuota.MaxLength = 9;
            txtQuota.Name = "txtQuota";
            txtQuota.Size = new Size(250, 27);
            txtMarkup.Location = new Point(220, 185);
            txtMarkup.MaxLength = 6;
            txtMarkup.Name = "txtMarkup";
            txtMarkup.Text = "0";
            txtMarkup.Size = new Size(250, 27);
            lblTiers.AutoSize = true;
            lblTiers.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTiers.Location = new Point(25, 310);
            lblTiers.Name = "lblTiers";
            lblTiers.Text = "Tiers of the selected event";
            cmbEvent.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEvent.Location = new Point(220, 22);
            cmbEvent.Name = "cmbEvent";
            cmbEvent.Size = new Size(250, 28);
            cmbEvent.SelectedIndexChanged += new EventHandler(cmbEvent_SelectedIndexChanged);
            chkSeated.AutoSize = true;
            chkSeated.Checked = true;
            chkSeated.CheckState = CheckState.Checked;
            chkSeated.Location = new Point(220, 225);
            chkSeated.Name = "chkSeated";
            chkSeated.Text = "Seated tier (tickets have a seat)";
            btnAdd.Location = new Point(220, 260);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(250, 36);
            btnAdd.Text = "Add tier";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += new EventHandler(btnAdd_Click);
            dgvTiers.AllowUserToAddRows = false;
            dgvTiers.AllowUserToDeleteRows = false;
            dgvTiers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTiers.Location = new Point(25, 340);
            dgvTiers.Name = "dgvTiers";
            dgvTiers.ReadOnly = true;
            dgvTiers.RowHeadersVisible = false;
            dgvTiers.Size = new Size(650, 180);
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 540);
            Controls.Add(lblEvent);
            Controls.Add(lblTierName);
            Controls.Add(lblPrice);
            Controls.Add(lblQuota);
            Controls.Add(lblMarkup);
            Controls.Add(lblTiers);
            Controls.Add(txtTierName);
            Controls.Add(txtPrice);
            Controls.Add(txtQuota);
            Controls.Add(txtMarkup);
            Controls.Add(cmbEvent);
            Controls.Add(chkSeated);
            Controls.Add(btnAdd);
            Controls.Add(dgvTiers);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FrmDefineTiers";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Define Ticket Tiers";
            ((System.ComponentModel.ISupportInitialize)dgvTiers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblEvent;
        private Label lblTierName;
        private Label lblPrice;
        private Label lblQuota;
        private Label lblMarkup;
        private Label lblTiers;
        private TextBox txtTierName;
        private TextBox txtPrice;
        private TextBox txtQuota;
        private TextBox txtMarkup;
        private ComboBox cmbEvent;
        private CheckBox chkSeated;
        private Button btnAdd;
        private DataGridView dgvTiers;
    }
}
