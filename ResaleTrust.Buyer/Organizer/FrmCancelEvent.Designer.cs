namespace ResaleTrust.Buyer.Organizer
{
    partial class FrmCancelEvent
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
            lblWarning = new Label();
            lblMyEvents = new Label();
            cmbEvent = new ComboBox();
            btnCancel = new Button();
            dgvEvents = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvEvents).BeginInit();
            SuspendLayout();
            lblEvent.AutoSize = true;
            lblEvent.Location = new Point(25, 25);
            lblEvent.Name = "lblEvent";
            lblEvent.Text = "Event";
            lblWarning.AutoSize = true;
            lblWarning.Location = new Point(25, 65);
            lblWarning.Name = "lblWarning";
            lblWarning.Text = "Cancelling an event cannot be undone.";
            lblMyEvents.AutoSize = true;
            lblMyEvents.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMyEvents.Location = new Point(25, 170);
            lblMyEvents.Name = "lblMyEvents";
            lblMyEvents.Text = "My events";
            cmbEvent.Location = new Point(190, 22);
            cmbEvent.Name = "cmbEvent";
            cmbEvent.Size = new Size(300, 28);
            cmbEvent.DropDownStyle = ComboBoxStyle.DropDownList;
            btnCancel.Location = new Point(190, 100);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(300, 36);
            btnCancel.Text = "Cancel event";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += new EventHandler(btnCancel_Click);
            dgvEvents.Location = new Point(25, 200);
            dgvEvents.Name = "dgvEvents";
            dgvEvents.Size = new Size(650, 250);
            dgvEvents.AllowUserToAddRows = false;
            dgvEvents.AllowUserToDeleteRows = false;
            dgvEvents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEvents.ReadOnly = true;
            dgvEvents.RowHeadersVisible = false;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 470);
            Controls.Add(lblEvent);
            Controls.Add(lblWarning);
            Controls.Add(lblMyEvents);
            Controls.Add(cmbEvent);
            Controls.Add(btnCancel);
            Controls.Add(dgvEvents);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FrmCancelEvent";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cancel Event";
            ((System.ComponentModel.ISupportInitialize)dgvEvents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblEvent;
        private Label lblWarning;
        private Label lblMyEvents;
        private ComboBox cmbEvent;
        private Button btnCancel;
        private DataGridView dgvEvents;
    }
}
