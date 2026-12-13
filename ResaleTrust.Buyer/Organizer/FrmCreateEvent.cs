using System.Data;
using System.Globalization;

namespace ResaleTrust.Buyer.Organizer
{
    public partial class FrmCreateEvent : Form
    {
        OrganizerController controllerObj;
        int organizerId;

        public FrmCreateEvent(int id)
        {
            InitializeComponent();
            controllerObj = new OrganizerController();
            organizerId = id;

            cmbVenue.DataSource = controllerObj.GetVenues();
            // DisplayMember = elly yzhar lel user (el esm), ValueMember = elly bnesta5demo fel query (el ID)
            cmbVenue.DisplayMember = "Name";
            cmbVenue.ValueMember = "VenueID";

            dgvEvents.DataSource = controllerObj.GetMyEvents(organizerId);
        }

        private void btnCreate_Click(object? sender, EventArgs e)
        {
            string title = txtTitle.Text.Trim();
            string artist = txtArtist.Text.Trim();
            string genre = txtGenre.Text.Trim();

            if (title == "" || artist == "")
            {
                MessageBox.Show("Title and artist are required");
                return;
            }
            if (cmbVenue.SelectedValue == null)
            {
                MessageBox.Show("Choose a venue");
                return;
            }
            // el event lazem yeb2a fel mostaqbal
            if (dtpStart.Value <= DateTime.Now)
            {
                MessageBox.Show("The event time must be in the future");
                return;
            }

            // SelectedValue bteragga3 el ValueMember (el VenueID) fa bn7awelha le int
            int venueId = Convert.ToInt32(cmbVenue.SelectedValue);
            // InvariantCulture 3shan el ar2am tefdal englishi (mesh 3arabi) w el SQL yefhamha
            string startTime = dtpStart.Value.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

            int result = controllerObj.CreateEvent(title, artist, genre, startTime, venueId, organizerId);

            // 0 ya3ny mafesh sef et3'ayar yb2a el INSERT fashal
            if (result == 0)
            {
                MessageBox.Show("Failed to create the event");
            }
            else
            {
                MessageBox.Show("Event created successfully");
                txtTitle.Clear();
                txtArtist.Clear();
                txtGenre.Clear();
                dgvEvents.DataSource = controllerObj.GetMyEvents(organizerId);
            }
        }
    }
}
