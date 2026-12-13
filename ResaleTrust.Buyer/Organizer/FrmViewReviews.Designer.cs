namespace ResaleTrust.Buyer.Organizer
{
    partial class FrmViewReviews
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
            lblAverage = new Label();
            cmbEvent = new ComboBox();
            dgvReviews = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvReviews).BeginInit();
            SuspendLayout();
            lblEvent.AutoSize = true;
            lblEvent.Location = new Point(25, 25);
            lblEvent.Name = "lblEvent";
            lblEvent.Text = "Event";
            lblAverage.AutoSize = true;
            lblAverage.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblAverage.Location = new Point(25, 70);
            lblAverage.Name = "lblAverage";
            lblAverage.Text = "Average rating:";
            cmbEvent.Location = new Point(190, 22);
            cmbEvent.Name = "cmbEvent";
            cmbEvent.Size = new Size(400, 28);
            cmbEvent.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEvent.SelectedIndexChanged += new EventHandler(cmbEvent_SelectedIndexChanged);
            dgvReviews.Location = new Point(25, 110);
            dgvReviews.Name = "dgvReviews";
            dgvReviews.Size = new Size(650, 370);
            dgvReviews.AllowUserToAddRows = false;
            dgvReviews.AllowUserToDeleteRows = false;
            dgvReviews.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReviews.ReadOnly = true;
            dgvReviews.RowHeadersVisible = false;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 500);
            Controls.Add(lblEvent);
            Controls.Add(lblAverage);
            Controls.Add(cmbEvent);
            Controls.Add(dgvReviews);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FrmViewReviews";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Event Reviews";
            ((System.ComponentModel.ISupportInitialize)dgvReviews).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblEvent;
        private Label lblAverage;
        private ComboBox cmbEvent;
        private DataGridView dgvReviews;
    }
}
