using System.Data;
using System.Globalization;

namespace ResaleTrust.Buyer.Organizer
{
    public partial class FrmPromoCodes : Form
    {
        OrganizerController controllerObj;
        int organizerId;

        public FrmPromoCodes(int id)
        {
            InitializeComponent();
            controllerObj = new OrganizerController();
            organizerId = id;

            cmbEvent.DisplayMember = "DisplayName";
            cmbEvent.ValueMember = "EventID";
            cmbEvent.DataSource = controllerObj.GetOpenEvents(organizerId);

            RefreshPromos();
        }

        private void RefreshPromos()
        {
            if (cmbEvent.SelectedValue == null)
            {
                dgvPromos.DataSource = null;
                return;
            }
            int eventId;
            if (int.TryParse(cmbEvent.SelectedValue.ToString(), out eventId) == false)
                return;
            dgvPromos.DataSource = controllerObj.GetPromosByEvent(eventId);
        }

        private void cmbEvent_SelectedIndexChanged(object? sender, EventArgs e)
        {
            RefreshPromos();
        }

        private void btnCreate_Click(object? sender, EventArgs e)
        {
            if (cmbEvent.SelectedValue == null)
            {
                MessageBox.Show("Choose an event");
                return;
            }

            // el code bn7welo capital 3shan ABC w abc yeb2o nafs el code
            string code = txtCode.Text.Trim().ToUpper();
            if (code == "")
            {
                MessageBox.Show("Promo code is required");
                return;
            }

            decimal discount;
            if (decimal.TryParse(txtDiscount.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out discount) == false || discount <= 0 || discount > 100)
            {
                MessageBox.Show("Discount must be a number between 1 and 100");
                return;
            }

            if (dtpExpiry.Value <= DateTime.Now)
            {
                MessageBox.Show("The expiry date must be in the future");
                return;
            }

            int usageLimit;
            if (int.TryParse(txtLimit.Text, out usageLimit) == false || usageLimit <= 0)
            {
                MessageBox.Show("Usage limit must be a whole number greater than 0");
                return;
            }

            // el code lazem yeb2a mesh mawgood abl keda (VoucherCode UNIQUE)
            if (controllerObj.CountPromoByCode(code) > 0)
            {
                MessageBox.Show("This promo code already exists, choose another one");
                return;
            }

            int eventId = Convert.ToInt32(cmbEvent.SelectedValue);
            string expiry = dtpExpiry.Value.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

            int result = controllerObj.CreatePromo(eventId, code, discount, expiry, usageLimit);

            if (result == 0)
            {
                MessageBox.Show("Failed to create the promo code");
            }
            else
            {
                MessageBox.Show("Promo code created successfully");
                txtCode.Clear();
                txtDiscount.Clear();
                txtLimit.Clear();
                RefreshPromos();
            }
        }
    }
}
