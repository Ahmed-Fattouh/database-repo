namespace ResaleTrust.Buyer.Organizer
{
    partial class FrmPromoCodes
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
            lblCode = new Label();
            lblDiscount = new Label();
            lblExpiry = new Label();
            lblLimit = new Label();
            lblPromos = new Label();
            cmbEvent = new ComboBox();
            txtCode = new TextBox();
            txtDiscount = new TextBox();
            dtpExpiry = new DateTimePicker();
            txtLimit = new TextBox();
            btnCreate = new Button();
            dgvPromos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvPromos).BeginInit();
            SuspendLayout();
            lblEvent.AutoSize = true;
            lblEvent.Location = new Point(25, 25);
            lblEvent.Name = "lblEvent";
            lblEvent.Text = "Event";
            lblCode.AutoSize = true;
            lblCode.Location = new Point(25, 65);
            lblCode.Name = "lblCode";
            lblCode.Text = "Promo code";
            lblDiscount.AutoSize = true;
            lblDiscount.Location = new Point(25, 105);
            lblDiscount.Name = "lblDiscount";
            lblDiscount.Text = "Discount %";
            lblExpiry.AutoSize = true;
            lblExpiry.Location = new Point(25, 145);
            lblExpiry.Name = "lblExpiry";
            lblExpiry.Text = "Expiry date";
            lblLimit.AutoSize = true;
            lblLimit.Location = new Point(25, 185);
            lblLimit.Name = "lblLimit";
            lblLimit.Text = "Usage limit";
            lblPromos.AutoSize = true;
            lblPromos.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPromos.Location = new Point(25, 285);
            lblPromos.Name = "lblPromos";
            lblPromos.Text = "Promo codes of the selected event";
            cmbEvent.Location = new Point(220, 22);
            cmbEvent.Name = "cmbEvent";
            cmbEvent.Size = new Size(250, 28);
            cmbEvent.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEvent.SelectedIndexChanged += new EventHandler(cmbEvent_SelectedIndexChanged);
            txtCode.Location = new Point(220, 62);
            txtCode.Name = "txtCode";
            txtCode.Size = new Size(250, 27);
            txtCode.MaxLength = 50;
            txtDiscount.Location = new Point(220, 102);
            txtDiscount.Name = "txtDiscount";
            txtDiscount.Size = new Size(250, 27);
            txtDiscount.MaxLength = 6;
            dtpExpiry.Location = new Point(220, 142);
            dtpExpiry.Name = "dtpExpiry";
            dtpExpiry.Size = new Size(250, 27);
            dtpExpiry.CustomFormat = "yyyy-MM-dd HH:mm";
            dtpExpiry.Format = DateTimePickerFormat.Custom;
            txtLimit.Location = new Point(220, 182);
            txtLimit.Name = "txtLimit";
            txtLimit.Size = new Size(250, 27);
            txtLimit.MaxLength = 9;
            btnCreate.Location = new Point(220, 228);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(250, 36);
            btnCreate.Text = "Create promo code";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += new EventHandler(btnCreate_Click);
            dgvPromos.Location = new Point(25, 315);
            dgvPromos.Name = "dgvPromos";
            dgvPromos.Size = new Size(650, 205);
            dgvPromos.AllowUserToAddRows = false;
            dgvPromos.AllowUserToDeleteRows = false;
            dgvPromos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPromos.ReadOnly = true;
            dgvPromos.RowHeadersVisible = false;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 540);
            Controls.Add(lblEvent);
            Controls.Add(lblCode);
            Controls.Add(lblDiscount);
            Controls.Add(lblExpiry);
            Controls.Add(lblLimit);
            Controls.Add(lblPromos);
            Controls.Add(cmbEvent);
            Controls.Add(txtCode);
            Controls.Add(txtDiscount);
            Controls.Add(dtpExpiry);
            Controls.Add(txtLimit);
            Controls.Add(btnCreate);
            Controls.Add(dgvPromos);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FrmPromoCodes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Issue Promo Codes";
            ((System.ComponentModel.ISupportInitialize)dgvPromos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblEvent;
        private Label lblCode;
        private Label lblDiscount;
        private Label lblExpiry;
        private Label lblLimit;
        private Label lblPromos;
        private ComboBox cmbEvent;
        private TextBox txtCode;
        private TextBox txtDiscount;
        private DateTimePicker dtpExpiry;
        private TextBox txtLimit;
        private Button btnCreate;
        private DataGridView dgvPromos;
    }
}
