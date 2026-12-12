
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.Security.Cryptography;

namespace ResaleTrust.Buyer
{
    internal partial class BookingForm : Form
    {
        private int userID;
        private int eventID;

        public BookingForm(int buyer, int eventId, string title)
        {
            userID = buyer;
            eventID = eventId;

            InitializeComponent();

            eventName.Text = title;
        }

        private void BookingForm_Shown(object? sender, EventArgs e)
        {
            LoadTiers();
        }

        private SqlCommand Command(
            SqlConnection con,
            SqlTransaction? tx,
            string query,
            params SqlParameter[] parameters)
        {
            SqlCommand cmd = new SqlCommand(query, con, tx);

            cmd.Parameters.AddRange(parameters);

            return cmd;
        }

        // negeb el ticket types el mota7a
        private void LoadTiers()
        {
            try
            {
                using SqlConnection con = Database.GetConnection();
                con.Open();

                string query = @"SELECT tt.TierID,
                    tt.TierName, tt.FaceValue, tt.IsSeated,
                    CONCAT(tt.TierName, ' - EGP ', tt.FaceValue,
                    ' (', tt.QuantityQuota - COUNT(t.TicketID),
                    ' left)') AS DisplayName
                    FROM dbo.ticket_tier tt
                    LEFT JOIN dbo.ticket t ON t.TierID = tt.TierID
                    JOIN dbo.event e ON tt.EventID = e.EventID
                    WHERE tt.EventID = @event
                    AND e.Status = 'Scheduled'
                    AND e.StartTime > SYSDATETIMEOFFSET()
                    GROUP BY tt.TierID, tt.TierName,
                    tt.FaceValue, tt.IsSeated, tt.QuantityQuota
                    HAVING COUNT(t.TicketID) < tt.QuantityQuota
                    ORDER BY tt.FaceValue";

                using SqlCommand cmd = Command(
                    con, null, query,
                    new SqlParameter("@event", eventID));

                DataTable table = new DataTable();

                using SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(table);

                tiers.SelectedIndexChanged -= TierChanged;

                tiers.DisplayMember = "DisplayName";
                tiers.ValueMember = "TierID";
                tiers.DataSource = table;

                tiers.SelectedIndexChanged += TierChanged;

                LoadSeats();
            }
            catch (Exception)
            {
                buy.Enabled = false;
                MessageBox.Show("Unable to load ticket types");
            }
        }

        private void TierChanged(object? sender, EventArgs e)
        {
            LoadSeats();
        }

        // negeb el seats el fadya
        private void LoadSeats()
        {
            buy.Enabled = false;

            seats.DataSource = null;
            seats.DisplayMember = "";
            seats.ValueMember = "";
            seats.Items.Clear();

            DataRowView? tier = tiers.SelectedItem as DataRowView;

            if (tier == null)
            {
                priceLabel.Text = "No tickets available";
                return;
            }

            decimal price = Convert.ToDecimal(tier["FaceValue"]);

            priceLabel.Text =
                "Ticket price: EGP " + price.ToString("0.00")
                + " (before fees / discount)";

            bool seated = Convert.ToBoolean(tier["IsSeated"]);

            if (!seated)
            {
                seats.Enabled = false;
                seats.Items.Add("General admission");
                seats.SelectedIndex = 0;
                buy.Enabled = true;
                return;
            }

            seats.Enabled = true;

            try
            {
                using SqlConnection con = Database.GetConnection();
                con.Open();

                string query = @"SELECT s.SeatID,
                    CONCAT(s.SectionName, ' / Row ',
                    s.RowLabel, ' / Seat ', s.SeatNumber)
                    AS DisplayName
                    FROM dbo.seat s
                    JOIN dbo.event e ON e.VenueID = s.VenueID
                    WHERE e.EventID = @event
                    AND s.IsOperational = 1
                    AND NOT EXISTS
                    (SELECT 1 FROM dbo.ticket t
                     JOIN dbo.ticket_tier tt
                        ON t.TierID = tt.TierID
                     WHERE t.SeatID = s.SeatID
                     AND tt.EventID = e.EventID)
                    ORDER BY s.SectionName,
                    s.RowLabel, s.SeatNumber";

                using SqlCommand cmd = Command(
                    con, null, query,
                    new SqlParameter("@event", eventID));

                DataTable table = new DataTable();

                using SqlDataAdapter adapter = new SqlDataAdapter(cmd);

                adapter.Fill(table);

                seats.DisplayMember = "DisplayName";
                seats.ValueMember = "SeatID";
                seats.DataSource = table;

                buy.Enabled = table.Rows.Count > 0;

                if (table.Rows.Count == 0)
                {
                    priceLabel.Text = "No available seats";
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Unable to load seats");
            }
        }

        private class Quote
        {
            public decimal Price;
            public decimal Discount;
            public decimal Fee;
            public int? PromoID;
            public decimal Net;
            public decimal Total;

            public Quote(decimal price, decimal discount,
                decimal fee, int? promoID)
            {
                Price = price;
                Discount = discount;
                Fee = fee;
                PromoID = promoID;

                Net = Price - Discount;
                Total = Net + Fee;
            }
        }

        private decimal Money(decimal value)
        {
            return Math.Round(
                value, 2, MidpointRounding.AwayFromZero);
        }

        // net2aked mn el ticket wel seat wel promo code
        private Quote GetQuote(
            SqlConnection con,
            SqlTransaction? tx,
            int tierID,
            int? seatID,
            string code)
        {
            string query = @"SELECT UserID
                FROM dbo.users
                WHERE UserID = @buyer
                AND Role = 'Buyer'
                AND AccountStatus = 'Active'";

            using (SqlCommand cmd = Command(
                con, tx, query,
                new SqlParameter("@buyer", userID)))
            {
                if (cmd.ExecuteScalar() == null)
                {
                    throw new InvalidOperationException(
                        "Your account is not active");
                }
            }

            decimal price;
            bool seated;
            int quota;
            int capacity;
            int venueID;

            query = @"SELECT tt.FaceValue,
                tt.IsSeated, tt.QuantityQuota,
                e.VenueID, v.MaxCapacity
                FROM dbo.ticket_tier tt
                JOIN dbo.event e ON tt.EventID = e.EventID
                JOIN dbo.venue v ON v.VenueID = e.VenueID
                WHERE tt.TierID = @tier
                AND e.EventID = @event
                AND e.Status = 'Scheduled'
                AND e.StartTime > SYSDATETIMEOFFSET()";

            using (SqlCommand cmd = Command(
                con, tx, query,
                new SqlParameter("@tier", tierID),
                new SqlParameter("@event", eventID)))
            {
                using SqlDataReader reader = cmd.ExecuteReader();

                if (!reader.Read())
                {
                    throw new InvalidOperationException(
                        "Ticket type is not available");
                }

                price = reader.GetDecimal(0);
                seated = reader.GetBoolean(1);
                quota = reader.GetInt32(2);
                venueID = reader.GetInt32(3);
                capacity = reader.GetInt32(4);
            }

            query = @"SELECT COUNT(*) FROM dbo.ticket
                WHERE TierID = @tier";

            using (SqlCommand cmd = Command(
                con, tx, query,
                new SqlParameter("@tier", tierID)))
            {
                if (Convert.ToInt32(cmd.ExecuteScalar()) >= quota)
                {
                    throw new InvalidOperationException(
                        "Ticket type is sold out");
                }
            }

            query = @"SELECT COUNT(*)
                FROM dbo.ticket t
                JOIN dbo.ticket_tier tt ON t.TierID = tt.TierID
                WHERE tt.EventID = @event";

            using (SqlCommand cmd = Command(
                con, tx, query,
                new SqlParameter("@event", eventID)))
            {
                if (Convert.ToInt32(cmd.ExecuteScalar()) >= capacity)
                {
                    throw new InvalidOperationException(
                        "Event is sold out");
                }
            }

            if (seated != seatID.HasValue)
            {
                throw new InvalidOperationException(
                    "Select a valid seat");
            }

            if (seatID.HasValue)
            {
                query = @"SELECT s.SeatID FROM dbo.seat s
                    WHERE s.SeatID = @seat
                    AND s.VenueID = @venue
                    AND s.IsOperational = 1
                    AND NOT EXISTS
                    (SELECT 1 FROM dbo.ticket t
                     JOIN dbo.ticket_tier tt
                        ON t.TierID = tt.TierID
                     WHERE t.SeatID = s.SeatID
                     AND tt.EventID = @event)";

                using SqlCommand cmd = Command(
                    con, tx, query,
                    new SqlParameter("@seat", seatID.Value),
                    new SqlParameter("@venue", venueID),
                    new SqlParameter("@event", eventID));

                if (cmd.ExecuteScalar() == null)
                {
                    throw new InvalidOperationException(
                        "Seat is not available");
                }
            }

            decimal discount = 0;
            int? promoID = null;

            // law fe promo code ne7seb el discount
            if (code != "")
            {
                query = @"SELECT CodeID, DiscountPercent
                    FROM dbo.promo_code
                    WHERE VoucherCode = @code
                    AND EventID = @event
                    AND ExpiryDate > SYSDATETIMEOFFSET()
                    AND UsageCount < UsageLimit";

                using SqlCommand cmd = Command(
                    con, tx, query,
                    new SqlParameter("@code", code),
                    new SqlParameter("@event", eventID));

                using SqlDataReader reader = cmd.ExecuteReader();

                if (!reader.Read())
                {
                    throw new InvalidOperationException(
                        "Invalid or expired promo code");
                }

                promoID = reader.GetInt32(0);

                discount = Money(
                    price * reader.GetDecimal(1) / 100);
            }

            query = @"SELECT TOP (1) FeePercent
                FROM dbo.fee_setting
                WHERE SaleType = 'Primary'
                AND EffectiveDate <= SYSDATETIMEOFFSET()
                ORDER BY EffectiveDate DESC, FeeID DESC";

            using SqlCommand feeCmd = Command(con, tx, query);

            object? feeRate = feeCmd.ExecuteScalar();

            if (feeRate == null || feeRate == DBNull.Value)
            {
                throw new InvalidOperationException(
                    "Service fee is not configured");
            }

            decimal fee = Money(
                (price - discount) *
                Convert.ToDecimal(feeRate) / 100);

            if (price - discount + fee > 99999999.99m)
            {
                throw new InvalidOperationException(
                    "Total exceeds the supported amount");
            }

            return new Quote(price, discount, fee, promoID);
        }

        private void Buy_Click(object? sender, EventArgs e)
        {
            DataRowView? tier =
                tiers.SelectedItem as DataRowView;

            if (tier == null)
            {
                return;
            }

            int tierID = Convert.ToInt32(tier["TierID"]);
            bool seated = Convert.ToBoolean(tier["IsSeated"]);
            int? seatID = null;

            if (seated)
            {
                DataRowView? seat =
                    seats.SelectedItem as DataRowView;

                if (seat == null)
                {
                    return;
                }

                seatID = Convert.ToInt32(seat["SeatID"]);
            }

            string code = promo.Text.Trim();

            buy.Enabled = false;

            try
            {
                using SqlConnection con = Database.GetConnection();
                con.Open();

                Quote preview =
                    GetQuote(con, null, tierID, seatID, code);

                string message =
                    "Ticket: EGP " + preview.Price.ToString("0.00") +
                    "\nDiscount: EGP " + preview.Discount.ToString("0.00") +
                    "\nService fee: EGP " + preview.Fee.ToString("0.00") +
                    "\nTotal: EGP " + preview.Total.ToString("0.00") +
                    "\n\nConfirm demo purchase? No real payment.";

                if (MessageBox.Show(message, "Confirm purchase",
                    MessageBoxButtons.YesNo) != DialogResult.Yes)
                {
                    return;
                }

                using SqlTransaction tx =
                    con.BeginTransaction(IsolationLevel.Serializable);

                // lock lel event 3ashan manbe3sh nafs el seat marten
                string query = @"SELECT EventID
                    FROM dbo.event WITH (UPDLOCK, HOLDLOCK)
                    WHERE EventID = @event";

                using (SqlCommand cmd = Command(
                    con, tx, query,
                    new SqlParameter("@event", eventID)))
                {
                    if (cmd.ExecuteScalar() == null)
                    {
                        throw new InvalidOperationException(
                            "Event unavailable");
                    }
                }

                Quote current =
                    GetQuote(con, tx, tierID, seatID, code);

                if (preview.Price != current.Price ||
                    preview.Discount != current.Discount ||
                    preview.Fee != current.Fee ||
                    preview.PromoID != current.PromoID)
                {
                    throw new InvalidOperationException(
                        "Price changed. Please try again");
                }

                if (current.PromoID.HasValue)
                {
                    query = @"UPDATE dbo.promo_code
                        SET UsageCount = UsageCount + 1
                        WHERE CodeID = @id
                        AND UsageCount < UsageLimit
                        AND ExpiryDate > SYSDATETIMEOFFSET()";

                    using SqlCommand cmd = Command(
                        con, tx, query,
                        new SqlParameter("@id", current.PromoID.Value));

                    if (cmd.ExecuteNonQuery() != 1)
                    {
                        throw new InvalidOperationException(
                            "Promo code is not available");
                    }
                }

                // ne3mel ticket gedida
                string barcode = Convert.ToHexString(
                    RandomNumberGenerator.GetBytes(32));

                query = @"INSERT INTO dbo.ticket
                    (TierID, SeatID, OwnerUserID, BarcodeHash)
                    VALUES (@tier, @seat, @buyer, @barcode);
                    SELECT CONVERT(int, SCOPE_IDENTITY())";

                SqlParameter seatParameter =
                    new SqlParameter("@seat", SqlDbType.Int);

                seatParameter.Value =
                    (object?)seatID ?? DBNull.Value;

                int ticketID;

                using (SqlCommand cmd = Command(
                    con, tx, query,
                    new SqlParameter("@tier", tierID),
                    seatParameter,
                    new SqlParameter("@buyer", userID),
                    new SqlParameter("@barcode", barcode)))
                {
                    ticketID = Convert.ToInt32(
                        cmd.ExecuteScalar());
                }

                // ne7faz el order
                query = @"INSERT INTO dbo.orders
                    (BuyerUserID, TotalAmount,
                     ServiceFee, PromoCodeID, PaymentStatus)
                    VALUES (@buyer, @total, @fee, @promo, 'Completed');
                    SELECT CONVERT(int, SCOPE_IDENTITY())";

                SqlParameter promoParameter =
                    new SqlParameter("@promo", SqlDbType.Int);

                promoParameter.Value =
                    (object?)current.PromoID ?? DBNull.Value;

                int orderID;

                using (SqlCommand cmd = Command(
                    con, tx, query,
                    new SqlParameter("@buyer", userID),
                    new SqlParameter("@total", current.Total),
                    new SqlParameter("@fee", current.Fee),
                    promoParameter))
                {
                    orderID = Convert.ToInt32(cmd.ExecuteScalar());
                }

                query = @"INSERT INTO dbo.order_item
                    (OrderID, TicketID, PurchasePrice, ItemType)
                    VALUES (@order, @ticket, @price, 'Primary')";

                using (SqlCommand cmd = Command(
                    con, tx, query,
                    new SqlParameter("@order", orderID),
                    new SqlParameter("@ticket", ticketID),
                    new SqlParameter("@price", current.Net)))
                {
                    cmd.ExecuteNonQuery();
                }

                // ne7faz kol el operations ma3 ba3d
                tx.Commit();

                MessageBox.Show("Ticket purchased successfully");

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception)
            {
                MessageBox.Show("Purchase failed. Please try again");
            }
            finally
            {
                if (DialogResult != DialogResult.OK)
                {
                    LoadTiers();
                }
            }
        }
    }
}
