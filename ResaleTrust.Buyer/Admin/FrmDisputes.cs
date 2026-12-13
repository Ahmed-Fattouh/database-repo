using System.Data;
using System.Globalization;

namespace ResaleTrust.Buyer.Admin
{
    public partial class FrmDisputes : Form
    {
        AdminController controllerObj;
        int adminId;

        public FrmDisputes(int id)
        {
            InitializeComponent();
            controllerObj = new AdminController();
            adminId = id;
            LoadDisputes();
        }

        private void LoadDisputes()
        {
            dgvDisputes.DataSource = controllerObj.GetOpenDisputes();
            if (dgvDisputes.Columns.Contains("DisputeID"))
                dgvDisputes.Columns["DisputeID"].Visible = false;
        }

        private void btnReview_Click(object? sender, EventArgs e)
        {
            if (dgvDisputes.CurrentRow == null)
            {
                MessageBox.Show("Select a dispute");
                return;
            }

            int disputeId = Convert.ToInt32(dgvDisputes.CurrentRow.Cells["DisputeID"].Value);
            int result = controllerObj.MarkUnderReview(disputeId);

            if (result == 0)
            {
                MessageBox.Show("This dispute is already under review");
            }
            else
            {
                MessageBox.Show("Dispute is now under review");
                LoadDisputes();
            }
        }

        private void CloseSelected(string status)
        {
            if (dgvDisputes.CurrentRow == null)
            {
                MessageBox.Show("Select a dispute");
                return;
            }

            string outcome = txtOutcome.Text.Trim();
            if (outcome == "")
            {
                MessageBox.Show("Write the outcome (decision) first");
                return;
            }

            int disputeId = Convert.ToInt32(dgvDisputes.CurrentRow.Cells["DisputeID"].Value);
            string resolvedDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

            int result = controllerObj.CloseDispute(disputeId, status, adminId, outcome, resolvedDate);

            if (result == 0)
            {
                MessageBox.Show("Failed to close the dispute");
            }
            else
            {
                MessageBox.Show("Dispute " + status);
                txtOutcome.Clear();
                LoadDisputes();
            }
        }

        private void btnResolve_Click(object? sender, EventArgs e)
        {
            CloseSelected("Resolved");
        }

        private void btnReject_Click(object? sender, EventArgs e)
        {
            CloseSelected("Rejected");
        }
    }
}
