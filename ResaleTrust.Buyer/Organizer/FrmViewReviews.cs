using System.Data;
using System.Globalization;

namespace ResaleTrust.Buyer.Organizer
{
    public partial class FrmViewReviews : Form
    {
        OrganizerController controllerObj;
        int organizerId;

        public FrmViewReviews(int id)
        {
            InitializeComponent();
            controllerObj = new OrganizerController();
            organizerId = id;

            cmbEvent.DisplayMember = "DisplayName";
            cmbEvent.ValueMember = "EventID";
            cmbEvent.DataSource = controllerObj.GetAllMyEvents(organizerId);

            LoadReviews();
        }

        private void LoadReviews()
        {
            if (cmbEvent.SelectedValue == null)
            {
                dgvReviews.DataSource = null;
                return;
            }
            int eventId;
            if (int.TryParse(cmbEvent.SelectedValue.ToString(), out eventId) == false)
                return;

            dgvReviews.DataSource = controllerObj.GetReviewsByEvent(eventId);

            // AVG law mafesh reviews bterga3 NULL (DBNull) fa lazem netaked abl ma n7awel
            object? average = controllerObj.GetAverageRating(eventId);
            if (average == null || average is DBNull)
            {
                lblAverage.Text = "Average rating: no reviews yet";
            }
            else
            {
                lblAverage.Text = "Average rating: " + Convert.ToDecimal(average).ToString("0.0", CultureInfo.InvariantCulture) + " / 5";
            }
        }

        private void cmbEvent_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LoadReviews();
        }
    }
}
