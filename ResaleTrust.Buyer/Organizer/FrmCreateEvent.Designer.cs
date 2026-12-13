namespace ResaleTrust.Buyer.Organizer
{
    partial class FrmCreateEvent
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
            lblTitle = new Label();
            lblArtist = new Label();
            lblGenre = new Label();
            lblStart = new Label();
            lblVenue = new Label();
            lblMyEvents = new Label();
            txtTitle = new TextBox();
            txtArtist = new TextBox();
            txtGenre = new TextBox();
            dtpStart = new DateTimePicker();
            cmbVenue = new ComboBox();
            btnCreate = new Button();
            dgvEvents = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvEvents).BeginInit();
            SuspendLayout();
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(25, 25);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Title";
            lblArtist.AutoSize = true;
            lblArtist.Location = new Point(25, 65);
            lblArtist.Name = "lblArtist";
            lblArtist.Text = "Artist";
            lblGenre.AutoSize = true;
            lblGenre.Location = new Point(25, 105);
            lblGenre.Name = "lblGenre";
            lblGenre.Text = "Genre (optional)";
            lblStart.AutoSize = true;
            lblStart.Location = new Point(25, 145);
            lblStart.Name = "lblStart";
            lblStart.Text = "Start time";
            lblVenue.AutoSize = true;
            lblVenue.Location = new Point(25, 185);
            lblVenue.Name = "lblVenue";
            lblVenue.Text = "Venue";
            lblMyEvents.AutoSize = true;
            lblMyEvents.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMyEvents.Location = new Point(25, 280);
            lblMyEvents.Name = "lblMyEvents";
            lblMyEvents.Text = "My events";
            txtTitle.Location = new Point(170, 22);
            txtTitle.MaxLength = 200;
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(300, 27);
            txtArtist.Location = new Point(170, 62);
            txtArtist.MaxLength = 150;
            txtArtist.Name = "txtArtist";
            txtArtist.Size = new Size(300, 27);
            txtGenre.Location = new Point(170, 102);
            txtGenre.MaxLength = 80;
            txtGenre.Name = "txtGenre";
            txtGenre.Size = new Size(300, 27);
            dtpStart.CustomFormat = "yyyy-MM-dd HH:mm";
            dtpStart.Format = DateTimePickerFormat.Custom;
            dtpStart.Location = new Point(170, 142);
            dtpStart.Name = "dtpStart";
            dtpStart.Size = new Size(300, 27);
            cmbVenue.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVenue.Location = new Point(170, 182);
            cmbVenue.Name = "cmbVenue";
            cmbVenue.Size = new Size(300, 28);
            btnCreate.Location = new Point(170, 228);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(300, 36);
            btnCreate.Text = "Create event";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += new EventHandler(btnCreate_Click);
            dgvEvents.AllowUserToAddRows = false;
            dgvEvents.AllowUserToDeleteRows = false;
            dgvEvents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEvents.Location = new Point(25, 310);
            dgvEvents.Name = "dgvEvents";
            dgvEvents.ReadOnly = true;
            dgvEvents.RowHeadersVisible = false;
            dgvEvents.Size = new Size(650, 200);
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 530);
            Controls.Add(lblTitle);
            Controls.Add(lblArtist);
            Controls.Add(lblGenre);
            Controls.Add(lblStart);
            Controls.Add(lblVenue);
            Controls.Add(lblMyEvents);
            Controls.Add(txtTitle);
            Controls.Add(txtArtist);
            Controls.Add(txtGenre);
            Controls.Add(dtpStart);
            Controls.Add(cmbVenue);
            Controls.Add(btnCreate);
            Controls.Add(dgvEvents);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FrmCreateEvent";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Create Event";
            ((System.ComponentModel.ISupportInitialize)dgvEvents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private Label lblArtist;
        private Label lblGenre;
        private Label lblStart;
        private Label lblVenue;
        private Label lblMyEvents;
        private TextBox txtTitle;
        private TextBox txtArtist;
        private TextBox txtGenre;
        private DateTimePicker dtpStart;
        private ComboBox cmbVenue;
        private Button btnCreate;
        private DataGridView dgvEvents;
    }
}
