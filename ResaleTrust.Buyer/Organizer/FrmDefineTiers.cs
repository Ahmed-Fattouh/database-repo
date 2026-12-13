using System.Data;
using System.Globalization;

namespace ResaleTrust.Buyer.Organizer
{
    public partial class FrmDefineTiers : Form
    {
        OrganizerController controllerObj;
        int organizerId;

        public FrmDefineTiers(int id)
        {
            InitializeComponent();
            controllerObj = new OrganizerController();
            organizerId = id;

            // el awl nektb el Member w b3deha el DataSource 3shan el combobox mayeb3atsh 7aga ghalat
            cmbEvent.DisplayMember = "DisplayName";
            cmbEvent.ValueMember = "EventID";
            cmbEvent.DataSource = controllerObj.GetOpenEvents(organizerId);

            RefreshTiers();
        }

        private void RefreshTiers()
        {
            if (cmbEvent.SelectedValue == null)
            {
                dgvTiers.DataSource = null;
                return;
            }
            // TryParse bt7awel el SelectedValue le int w btrga3 false law fashalet
            int eventId;
            if (int.TryParse(cmbEvent.SelectedValue.ToString(), out eventId) == false)
                return;
            dgvTiers.DataSource = controllerObj.GetTiersByEvent(eventId);
        }

        private void cmbEvent_SelectedIndexChanged(object? sender, EventArgs e)
        {
            RefreshTiers();
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            string tierName = txtTierName.Text.Trim();

            if (cmbEvent.SelectedValue == null)
            {
                MessageBox.Show("Choose an event");
                return;
            }
            if (tierName == "")
            {
                MessageBox.Show("Tier name is required");
                return;
            }

            // TryParse + out: btgarreb t7awel el text le raqam w tekteb el natiga fel variable, w btrga3 false law el text mesh raqam
            decimal faceValue;
            if (decimal.TryParse(txtPrice.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out faceValue) == false || faceValue < 0)
            {
                MessageBox.Show("Price must be a number (0 or more)");
                return;
            }

            int quota;
            if (int.TryParse(txtQuota.Text, out quota) == false || quota <= 0)
            {
                MessageBox.Show("Quantity must be a whole number greater than 0");
                return;
            }

            decimal markup;
            if (decimal.TryParse(txtMarkup.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out markup) == false || markup < 0 || markup > 999)
            {
                MessageBox.Show("Max markup % must be a number between 0 and 999");
                return;
            }

            int eventId = Convert.ToInt32(cmbEvent.SelectedValue);

            // chkSeated.Checked bterga3 true aw false
            int result = controllerObj.CreateTier(eventId, tierName, faceValue, quota, markup, chkSeated.Checked);

            if (result == 0)
            {
                MessageBox.Show("Failed to add the tier");
            }
            else
            {
                MessageBox.Show("Tier added successfully");
                txtTierName.Clear();
                txtPrice.Clear();
                txtQuota.Clear();
                txtMarkup.Text = "0";
                RefreshTiers();
            }
        }
    }
}
