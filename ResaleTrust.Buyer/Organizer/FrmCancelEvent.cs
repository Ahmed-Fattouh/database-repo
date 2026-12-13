using System.Data;
using System.Globalization;

namespace ResaleTrust.Buyer.Organizer
{
    public partial class FrmCancelEvent : Form
    {
        OrganizerController controllerObj;
        int organizerId;

        public FrmCancelEvent(int id)
        {
            InitializeComponent();
            controllerObj = new OrganizerController();
            organizerId = id;

            cmbEvent.DisplayMember = "DisplayName";
            cmbEvent.ValueMember = "EventID";
            cmbEvent.DataSource = controllerObj.GetOpenEvents(organizerId);

            dgvEvents.DataSource = controllerObj.GetMyEvents(organizerId);
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            if (cmbEvent.SelectedValue == null)
            {
                MessageBox.Show("Choose an event");
                return;
            }

            // YesNo 3shan el cancel mayenfa3sh yetraga3
            DialogResult answer = MessageBox.Show("Are you sure you want to cancel this event?", "Confirm", MessageBoxButtons.YesNo);
            if (answer != DialogResult.Yes)
                return;

            int eventId = Convert.ToInt32(cmbEvent.SelectedValue);
            string title = controllerObj.GetEventTitle(eventId);
            int result = controllerObj.CancelEvent(eventId, organizerId);

            if (result == 0)
            {
                MessageBox.Show("Failed to cancel the event");
            }
            else
            {
                // b3d ma el event yetlaghy: nerga3 el flous w nelghy el resale w nb3at notification lel nas
                string refundDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                int refunded = controllerObj.RefundEventOrders(eventId, refundDate);
                controllerObj.CancelEventListings(eventId);
                controllerObj.NotifyTicketHolders(eventId, "The event " + title + " has been cancelled. Your order will be refunded.");
                MessageBox.Show("Event cancelled. Refunded orders: " + refunded);
                // el event elly etlaghet mayzharsh tany fel combobox
                cmbEvent.DataSource = controllerObj.GetOpenEvents(organizerId);
                dgvEvents.DataSource = controllerObj.GetMyEvents(organizerId);
            }
        }
    }
}
