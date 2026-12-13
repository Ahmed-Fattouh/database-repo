using System.Data;

namespace ResaleTrust.Buyer.Admin
{
    public partial class FrmMarkupAudit : Form
    {
        AdminController controllerObj;

        public FrmMarkupAudit()
        {
            InitializeComponent();
            controllerObj = new AdminController();
            LoadListings();
        }

        private void LoadListings()
        {
            dgvListings.DataSource = controllerObj.GetMarkupViolations();
            if (dgvListings.Columns.Contains("ListingID"))
                dgvListings.Columns["ListingID"].Visible = false;
        }

        private void btnFlag_Click(object? sender, EventArgs e)
        {
            if (dgvListings.CurrentRow == null)
            {
                MessageBox.Show("Select a listing");
                return;
            }

            if (dgvListings.CurrentRow.Cells["ListingStatus"].Value.ToString() == "Flagged")
            {
                MessageBox.Show("This listing is already flagged");
                return;
            }

            int listingId = Convert.ToInt32(dgvListings.CurrentRow.Cells["ListingID"].Value);
            int result = controllerObj.FlagListing(listingId);

            if (result == 0)
            {
                MessageBox.Show("Failed to flag the listing");
            }
            else
            {
                MessageBox.Show("Listing flagged");
                LoadListings();
            }
        }
    }
}
