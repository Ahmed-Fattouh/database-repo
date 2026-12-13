using System.Data;
using System.Security.Cryptography;

namespace ResaleTrust.Buyer.Admin
{
    public partial class FrmTickets : Form
    {
        AdminController controllerObj;

        public FrmTickets()
        {
            InitializeComponent();
            controllerObj = new AdminController();

            cmbNewOwner.DisplayMember = "DisplayName";
            cmbNewOwner.ValueMember = "UserID";
            cmbNewOwner.DataSource = controllerObj.GetBuyers();

            cmbEvent.DisplayMember = "DisplayName";
            cmbEvent.ValueMember = "EventID";
            cmbEvent.DataSource = controllerObj.GetAllEvents();

            LoadTickets();
        }

        private void LoadTickets()
        {
            if (cmbEvent.SelectedValue == null)
            {
                dgvTickets.DataSource = null;
                return;
            }
            int eventId;
            if (int.TryParse(cmbEvent.SelectedValue.ToString(), out eventId) == false)
                return;

            dgvTickets.DataSource = controllerObj.GetTicketsByEvent(eventId);
            if (dgvTickets.Columns.Contains("TicketID"))
                dgvTickets.Columns["TicketID"].Visible = false;
            if (dgvTickets.Columns.Contains("OwnerUserID"))
                dgvTickets.Columns["OwnerUserID"].Visible = false;
        }

        private void cmbEvent_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LoadTickets();
        }

        private void btnReissue_Click(object? sender, EventArgs e)
        {
            if (dgvTickets.CurrentRow == null)
            {
                MessageBox.Show("Select a ticket");
                return;
            }

            DialogResult answer = MessageBox.Show("Issue a new barcode for this ticket? The old barcode will stop working.", "Confirm", MessageBoxButtons.YesNo);
            if (answer != DialogResult.Yes)
                return;

            int ticketId = Convert.ToInt32(dgvTickets.CurrentRow.Cells["TicketID"].Value);
            string newHash = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

            int result = controllerObj.ReissueBarcode(ticketId, newHash);

            if (result == 0)
            {
                MessageBox.Show("Failed to reissue the barcode");
            }
            else
            {
                MessageBox.Show("New barcode issued");
                LoadTickets();
            }
        }

        private void btnTransfer_Click(object? sender, EventArgs e)
        {
            if (dgvTickets.CurrentRow == null)
            {
                MessageBox.Show("Select a ticket");
                return;
            }
            if (cmbNewOwner.SelectedValue == null)
            {
                MessageBox.Show("Choose the new owner");
                return;
            }

            int ticketId = Convert.ToInt32(dgvTickets.CurrentRow.Cells["TicketID"].Value);
            int currentOwnerId = Convert.ToInt32(dgvTickets.CurrentRow.Cells["OwnerUserID"].Value);
            int newOwnerId = Convert.ToInt32(cmbNewOwner.SelectedValue);

            if (newOwnerId == currentOwnerId)
            {
                MessageBox.Show("The ticket already belongs to this user");
                return;
            }

            DialogResult answer = MessageBox.Show("Transfer this ticket to the selected user?", "Confirm", MessageBoxButtons.YesNo);
            if (answer != DialogResult.Yes)
                return;

            int result = controllerObj.TransferTicket(ticketId, newOwnerId);

            if (result == 0)
            {
                MessageBox.Show("Failed to transfer the ticket");
            }
            else
            {
                controllerObj.CancelTicketListings(ticketId);
                MessageBox.Show("Ticket transferred");
                LoadTickets();
            }
        }
    }
}
