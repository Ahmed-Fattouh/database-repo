
using System.Drawing;
using System.Windows.Forms;

namespace ResaleTrust.Buyer
{
    internal partial class BookingForm
    {
        private Label eventName = null!;
        private Label lblTier = null!;
        private Label lblSeat = null!;
        private Label lblPromo = null!;
        private Label priceLabel = null!;

        private ComboBox tiers = null!;
        private ComboBox seats = null!;

        private TextBox promo = null!;

        private Button buy = null!;

        private void InitializeComponent()
        {
            // ne3mel el controls bta3t el booking
            eventName = new Label();
            lblTier = new Label();
            lblSeat = new Label();
            lblPromo = new Label();
            priceLabel = new Label();

            tiers = new ComboBox();
            seats = new ComboBox();

            promo = new TextBox();
            buy = new Button();

            SuspendLayout();

            eventName.Name = "eventName";
            eventName.Text = "Event";
            eventName.Location = new Point(20, 15);
            eventName.Size = new Size(420, 25);

            // ticket type
            lblTier.Name = "lblTier";
            lblTier.Text = "Ticket type";
            lblTier.Location = new Point(20, 55);
            lblTier.Size = new Size(130, 25);

            tiers.Name = "tiers";
            tiers.Location = new Point(155, 52);
            tiers.Size = new Size(285, 25);
            tiers.DropDownStyle = ComboBoxStyle.DropDownList;

            // seat
            lblSeat.Name = "lblSeat";
            lblSeat.Text = "Available seat";
            lblSeat.Location = new Point(20, 95);
            lblSeat.Size = new Size(130, 25);

            seats.Name = "seats";
            seats.Location = new Point(155, 92);
            seats.Size = new Size(285, 25);
            seats.DropDownStyle = ComboBoxStyle.DropDownList;

            // promo code
            lblPromo.Name = "lblPromo";
            lblPromo.Text = "Promo code";
            lblPromo.Location = new Point(20, 135);
            lblPromo.Size = new Size(130, 25);

            promo.Name = "promo";
            promo.Location = new Point(155, 132);
            promo.Size = new Size(285, 25);
            promo.MaxLength = 50;

            priceLabel.Name = "priceLabel";
            priceLabel.Text = "Ticket price";
            priceLabel.Location = new Point(20, 177);
            priceLabel.Size = new Size(420, 45);

            buy.Name = "buy";
            buy.Text = "Review and buy ticket";
            buy.Location = new Point(20, 240);
            buy.Size = new Size(420, 35);
            buy.Enabled = false;

            // nrbot el button bel function
            buy.Click += Buy_Click;
            Shown += BookingForm_Shown;

            Name = "BookingForm";
            Text = "Book ticket";
            ClientSize = new Size(460, 300);

            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;

            Controls.Add(eventName);
            Controls.Add(lblTier);
            Controls.Add(tiers);
            Controls.Add(lblSeat);
            Controls.Add(seats);
            Controls.Add(lblPromo);
            Controls.Add(promo);
            Controls.Add(priceLabel);
            Controls.Add(buy);

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
