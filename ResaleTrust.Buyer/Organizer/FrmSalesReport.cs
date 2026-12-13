using System.Data;
using System.Globalization;

namespace ResaleTrust.Buyer.Organizer
{
    public partial class FrmSalesReport : Form
    {
        OrganizerController controllerObj;
        int organizerId;

        public FrmSalesReport(int id)
        {
            InitializeComponent();
            controllerObj = new OrganizerController();
            organizerId = id;

            dgvEvents.DataSource = controllerObj.GetSalesByEvent(organizerId);

            object? total = controllerObj.GetTotalRevenue(organizerId);
            if (total == null || total is DBNull)
            {
                lblTotal.Text = "Total revenue: 0";
            }
            else
            {
                lblTotal.Text = "Total revenue: " + Convert.ToDecimal(total).ToString("0.00", CultureInfo.InvariantCulture) + " EGP";
            }

            cmbEvent.DisplayMember = "DisplayName";
            cmbEvent.ValueMember = "EventID";
            cmbEvent.DataSource = controllerObj.GetAllMyEvents(organizerId);

            LoadTiers();
        }

        private void LoadTiers()
        {
            if (cmbEvent.SelectedValue == null)
            {
                dgvTiers.DataSource = null;
                return;
            }
            int eventId;
            if (int.TryParse(cmbEvent.SelectedValue.ToString(), out eventId) == false)
                return;
            dgvTiers.DataSource = controllerObj.GetTierSales(eventId);
        }

        private void cmbEvent_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LoadTiers();
        }
    }
}
