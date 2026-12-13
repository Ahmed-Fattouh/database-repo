using System.Data;
using System.Globalization;

namespace ResaleTrust.Buyer.Organizer
{
    public partial class FrmUpdateSchedule : Form
    {
        OrganizerController controllerObj;
        int organizerId;

        public FrmUpdateSchedule(int id)
        {
            InitializeComponent();
            controllerObj = new OrganizerController();
            organizerId = id;

            cmbEvent.DisplayMember = "DisplayName";
            cmbEvent.ValueMember = "EventID";
            cmbEvent.DataSource = controllerObj.GetOpenEvents(organizerId);

            cmbStatus.Items.Add("Scheduled");
            cmbStatus.Items.Add("Postponed");
            cmbStatus.SelectedIndex = 0;

            dgvEvents.DataSource = controllerObj.GetMyEvents(organizerId);
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (cmbEvent.SelectedValue == null)
            {
                MessageBox.Show("Choose an event");
                return;
            }
            if (dtpNewStart.Value <= DateTime.Now)
            {
                MessageBox.Show("The new time must be in the future");
                return;
            }

            int eventId = Convert.ToInt32(cmbEvent.SelectedValue);
            string startTime = dtpNewStart.Value.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
            // el status betet5eyar men el combobox, bn2raha men .Text
            string status = cmbStatus.Text;

            int result = controllerObj.UpdateSchedule(eventId, organizerId, startTime, status);

            if (result == 0)
            {
                MessageBox.Show("Failed to update the schedule");
            }
            else
            {
                string title = controllerObj.GetEventTitle(eventId);
                controllerObj.NotifyTicketHolders(eventId, "The event " + title + " is now " + status + ". New start time: " + startTime);
                MessageBox.Show("Schedule updated successfully");
                dgvEvents.DataSource = controllerObj.GetMyEvents(organizerId);
            }
        }
    }
}
