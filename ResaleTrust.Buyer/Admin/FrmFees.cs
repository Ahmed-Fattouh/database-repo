using System.Data;
using System.Globalization;

namespace ResaleTrust.Buyer.Admin
{
    public partial class FrmFees : Form
    {
        AdminController controllerObj;
        int adminId;

        public FrmFees(int id)
        {
            InitializeComponent();
            controllerObj = new AdminController();
            adminId = id;

            cmbType.Items.Add("Primary");
            cmbType.Items.Add("Resale");
            cmbType.SelectedIndex = 0;

            dgvFees.DataSource = controllerObj.GetFeeHistory();
        }

        private void btnSet_Click(object? sender, EventArgs e)
        {
            decimal percent;
            if (decimal.TryParse(txtPercent.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out percent) == false || percent < 0 || percent > 100)
            {
                MessageBox.Show("Fee must be a number between 0 and 100");
                return;
            }

            int result = controllerObj.AddFee(cmbType.Text, percent, adminId);

            if (result == 0)
            {
                MessageBox.Show("Failed to set the fee");
            }
            else
            {
                MessageBox.Show("Fee updated");
                txtPercent.Clear();
                dgvFees.DataSource = controllerObj.GetFeeHistory();
            }
        }
    }
}
