namespace ResaleTrust.Buyer.Organizer
{
    partial class FrmUpdateSchedule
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
            lblNewStart = new Label();
            lblStatus = new Label();
            lblMyEvents = new Label();
            cmbEvent = new ComboBox();
            dtpNewStart = new DateTimePicker();
            cmbStatus = new ComboBox();
            btnUpdate = new Button();
            dgvEvents = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvEvents).BeginInit();
            SuspendLayout();
            lblEvent.AutoSize = true;
            lblEvent.Location = new Point(25, 28);
            lblEvent.Name = "lblEvent";
            lblEvent.Text = "Event";
            lblNewStart.AutoSize = true;
            lblNewStart.Location = new Point(25, 68);
            lblNewStart.Name = "lblNewStart";
            lblNewStart.Text = "New start time";
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(25, 108);
            lblStatus.Name = "lblStatus";
            lblStatus.Text = "Status";
            lblMyEvents.AutoSize = true;
            lblMyEvents.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMyEvents.Location = new Point(25, 225);
            lblMyEvents.Name = "lblMyEvents";
            lblMyEvents.Text = "My events";
            cmbEvent.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEvent.Location = new Point(190, 22);
            cmbEvent.Name = "cmbEvent";
            cmbEvent.Size = new Size(300, 28);
            dtpNewStart.CustomFormat = "yyyy-MM-dd HH:mm";
            dtpNewStart.Format = DateTimePickerFormat.Custom;
            dtpNewStart.Location = new Point(190, 62);
            dtpNewStart.Name = "dtpNewStart";
            dtpNewStart.Size = new Size(300, 27);
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Location = new Point(190, 102);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(300, 28);
            btnUpdate.Location = new Point(190, 150);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(300, 36);
            btnUpdate.Text = "Update schedule";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += new EventHandler(btnUpdate_Click);
            dgvEvents.AllowUserToAddRows = false;
            dgvEvents.AllowUserToDeleteRows = false;
            dgvEvents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEvents.Location = new Point(25, 255);
            dgvEvents.Name = "dgvEvents";
            dgvEvents.ReadOnly = true;
            dgvEvents.RowHeadersVisible = false;
            dgvEvents.Size = new Size(650, 215);
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 490);
            Controls.Add(lblEvent);
            Controls.Add(lblNewStart);
            Controls.Add(lblStatus);
            Controls.Add(lblMyEvents);
            Controls.Add(cmbEvent);
            Controls.Add(dtpNewStart);
            Controls.Add(cmbStatus);
            Controls.Add(btnUpdate);
            Controls.Add(dgvEvents);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FrmUpdateSchedule";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Update Event Schedule";
            ((System.ComponentModel.ISupportInitialize)dgvEvents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblEvent;
        private Label lblNewStart;
        private Label lblStatus;
        private Label lblMyEvents;
        private ComboBox cmbEvent;
        private DateTimePicker dtpNewStart;
        private ComboBox cmbStatus;
        private Button btnUpdate;
        private DataGridView dgvEvents;
    }
}
