namespace ResaleTrust.Buyer.Admin
{
    partial class FrmDisputes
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
            dgvDisputes = new DataGridView();
            lblOutcome = new Label();
            txtOutcome = new TextBox();
            btnReview = new Button();
            btnResolve = new Button();
            btnReject = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDisputes).BeginInit();
            SuspendLayout();
            lblInfo.AutoSize = true;
            lblInfo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblInfo.Location = new Point(25, 20);
            lblInfo.Name = "lblInfo";
            lblInfo.Text = "Open disputes";
            dgvDisputes.Location = new Point(25, 50);
            dgvDisputes.Name = "dgvDisputes";
            dgvDisputes.Size = new Size(730, 250);
            dgvDisputes.AllowUserToAddRows = false;
            dgvDisputes.AllowUserToDeleteRows = false;
            dgvDisputes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDisputes.MultiSelect = false;
            dgvDisputes.ReadOnly = true;
            dgvDisputes.RowHeadersVisible = false;
            dgvDisputes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            lblOutcome.AutoSize = true;
            lblOutcome.Location = new Point(25, 315);
            lblOutcome.Name = "lblOutcome";
            lblOutcome.Text = "Outcome (decision)";
            txtOutcome.Location = new Point(25, 345);
            txtOutcome.Name = "txtOutcome";
            txtOutcome.Size = new Size(730, 80);
            txtOutcome.Multiline = true;
            txtOutcome.MaxLength = 1000;
            btnReview.Location = new Point(25, 440);
            btnReview.Name = "btnReview";
            btnReview.Size = new Size(200, 36);
            btnReview.Text = "Mark under review";
            btnReview.UseVisualStyleBackColor = true;
            btnReview.Click += new EventHandler(btnReview_Click);
            btnResolve.Location = new Point(245, 440);
            btnResolve.Name = "btnResolve";
            btnResolve.Size = new Size(200, 36);
            btnResolve.Text = "Resolve";
            btnResolve.UseVisualStyleBackColor = true;
            btnResolve.Click += new EventHandler(btnResolve_Click);
            btnReject.Location = new Point(465, 440);
            btnReject.Name = "btnReject";
            btnReject.Size = new Size(200, 36);
            btnReject.Text = "Reject";
            btnReject.UseVisualStyleBackColor = true;
            btnReject.Click += new EventHandler(btnReject_Click);
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(780, 500);
            Controls.Add(lblInfo);
            Controls.Add(dgvDisputes);
            Controls.Add(lblOutcome);
            Controls.Add(txtOutcome);
            Controls.Add(btnReview);
            Controls.Add(btnResolve);
            Controls.Add(btnReject);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FrmDisputes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Resolve Disputes";
            ((System.ComponentModel.ISupportInitialize)dgvDisputes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblInfo;
        private DataGridView dgvDisputes;
        private Label lblOutcome;
        private TextBox txtOutcome;
        private Button btnReview;
        private Button btnResolve;
        private Button btnReject;
    }
}
