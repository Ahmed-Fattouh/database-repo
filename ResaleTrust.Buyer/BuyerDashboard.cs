using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.Security.Cryptography;

namespace ResaleTrust.Buyer
{
    public partial class BuyerDashboard : Form
    {
        private readonly int userID;
        private readonly string fullName;

        public BuyerDashboard(int id, string name)
        {
            InitializeComponent();
            userID = id;
            fullName = name;
            lblWelcome.Text = "Welcome, " + fullName;
            LoadEvents();
        }

        private void btnEvents_Click(object? sender, EventArgs e)
        {
            LoadEvents();
        }

        private void btnTickets_Click(object? sender, EventArgs e)
        {
            LoadTickets();
        }

        private void btnOrders_Click(object? sender, EventArgs e)
        {
            LoadOrders();
        }

        private void btnMarket_Click(object? sender, EventArgs e)
        {
            LoadMarket();
        }

        private void btnListings_Click(object? sender, EventArgs e)
        {
            LoadListings();
        }

        private void btnReviews_Click(object? sender, EventArgs e)
        {
            LoadReviews();
        }

        private void btnNotifications_Click(object? sender, EventArgs e)
        {
            LoadNotifications();
        }

        private void btnDisputes_Click(object? sender, EventArgs e)
        {
            LoadDisputes();
        }

        private void btnChangePassword_Click(object? sender, EventArgs e)
        {
            ChangePassword();
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            Close();
        }

        // ne3red el events elly lesa ma7saletsh
        private void LoadEvents()
        {
            pageTitle.Text = "Explore events";
            btnBuy.Text = "Buy ticket";
            btnBuy.Visible = true;
            LoadData(@"SELECT e.EventID, e.Title AS [Event], e.ArtistName AS [Artist],
                       e.Genre, v.Name AS [Venue], e.StartTime AS [Date]
                       FROM dbo.event e JOIN dbo.venue v ON e.VenueID = v.VenueID
                       WHERE e.Status = 'Scheduled' AND e.StartTime > SYSDATETIMEOFFSET()
                       ORDER BY e.StartTime;", false);
        }

        // negeb tickets bta3t el user bs
        private void LoadTickets()
        {
            pageTitle.Text = "My tickets";
            btnBuy.Text = "Resell ticket";
            btnBuy.Visible = true;
            LoadData(@"SELECT t.TicketID, e.Title AS [Event], tt.TierName AS [Ticket type],
                       v.Name AS [Venue], e.StartTime AS [Date],
                       CASE WHEN s.SeatID IS NULL THEN 'General admission' ELSE CONCAT(s.SectionName, ' / ', s.RowLabel, ' / ', s.SeatNumber) END AS [Seat]
                       FROM dbo.ticket t JOIN dbo.ticket_tier tt ON t.TierID = tt.TierID
                       JOIN dbo.event e ON tt.EventID = e.EventID
                       JOIN dbo.venue v ON e.VenueID = v.VenueID
                       LEFT JOIN dbo.seat s ON t.SeatID = s.SeatID
                       WHERE t.OwnerUserID = @UserID;", true);
        }

        // negeb orders bta3t el user
        private void LoadOrders()
        {
            pageTitle.Text = "My orders";
            btnBuy.Text = "Raise dispute";
            btnBuy.Visible = true;
            LoadData(@"SELECT OrderID, TotalAmount AS [Total], ServiceFee AS [Service fee],
                       PaymentStatus AS [Payment], [Timestamp] AS [Order date]
                       FROM dbo.orders WHERE BuyerUserID = @UserID
                       ORDER BY [Timestamp] DESC;", true);
        }

        private void LoadData(string query, bool filterByUser)
        {
            try
            {
                using SqlConnection con = Database.GetConnection();
                con.Open();
                using SqlCommand cmd = new SqlCommand(query, con);
                if (filterByUser) cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;
                using SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable table = new DataTable();
                adapter.Fill(table);
                // ne3red el result fel grid
                grid.DataSource = table;
                foreach (string id in new[] { "EventID", "TicketID", "OrderID", "ListingID", "NotificationID", "DisputeID" })
                    if (grid.Columns.Contains(id)) grid.Columns[id]!.Visible = false;
            }
            catch (Exception ex)
            {
                grid.DataSource = null;
                System.Diagnostics.Debug.WriteLine(ex);
                MessageBox.Show("Unable to load data.");
            }
        }

        // ne3red el tickets elly momken neshtereha mn seller tany
        private void LoadMarket()
        {
            pageTitle.Text = "Resale market";
            btnBuy.Text = "Buy resale ticket";
            btnBuy.Visible = true;
            LoadData(@"SELECT l.ListingID, e.Title AS [Event], tt.TierName AS [Ticket type],
                v.Name AS [Venue], u.FullName AS [Seller], l.AskingPrice AS [Price (EGP)]
                FROM dbo.resale_listing l JOIN dbo.ticket t ON t.TicketID = l.TicketID
                JOIN dbo.ticket_tier tt ON tt.TierID = t.TierID
                JOIN dbo.event e ON e.EventID = tt.EventID
                JOIN dbo.venue v ON v.VenueID = e.VenueID
                JOIN dbo.users u ON u.UserID = l.SellerUserID
                LEFT JOIN dbo.seat s ON s.SeatID = t.SeatID
                WHERE l.ListingStatus = 'Active' AND l.SellerUserID <> @UserID
                AND l.BuyerUserID IS NULL AND t.OwnerUserID = l.SellerUserID
                AND u.AccountStatus = 'Active' AND u.Role = 'Buyer'
                AND e.Status = 'Scheduled' AND e.StartTime > SYSDATETIMEOFFSET()
                AND (t.SeatID IS NULL OR s.IsOperational = 1)
                AND l.AskingPrice <= tt.FaceValue * (1 + tt.MaxMarkupPercent / 100.0)
                AND NOT EXISTS (SELECT 1 FROM dbo.check_in c WHERE c.TicketID = t.TicketID)
                ORDER BY e.StartTime, l.AskingPrice;", true);
        }

        // ne3red el listings bta3t el user
        private void LoadListings()
        {
            pageTitle.Text = "My listings";
            btnBuy.Text = "Cancel listing";
            btnBuy.Visible = true;
            LoadData(@"SELECT l.ListingID, e.Title AS [Event], tt.TierName AS [Ticket type],
                l.AskingPrice AS [Price (EGP)], l.ListingStatus AS [Status], l.ListedDate AS [Listed]
                FROM dbo.resale_listing l JOIN dbo.ticket t ON t.TicketID = l.TicketID
                JOIN dbo.ticket_tier tt ON tt.TierID = t.TierID
                JOIN dbo.event e ON e.EventID = tt.EventID
                WHERE l.SellerUserID = @UserID ORDER BY l.ListedDate DESC;", true);
        }

        // kol page leha action mo5talef
        private void PageAction(object? sender, EventArgs e)
        {
            switch (pageTitle.Text)
            {
                case "Explore events": BuySelectedEvent(sender, e); break;
                case "My tickets": ResellSelectedTicket(); break;
                case "Resale market": BuyResaleTicket(); break;
                case "My listings": CancelListing(); break;
                case "My orders": RaiseDispute(); break;
                case "Reviews": WriteReview(); break;
                case "Notifications": OpenNotification(); break;
                case "My disputes": OpenDispute(); break;
            }
        }

        // nakhod el id mn el row elly et5taret
        private int? SelectedID(string column)
        {
            if (grid.CurrentRow == null || !grid.Columns.Contains(column))
            {
                MessageBox.Show(this, "Select a row first.");
                return null;
            }
            return Convert.ToInt32(grid.CurrentRow.Cells[column].Value);
        }

        private static SqlCommand ResaleCommand(SqlConnection con, SqlTransaction? tx, string sql,
            params SqlParameter[] parameters)
        {
            SqlCommand cmd = new SqlCommand(sql, con, tx);
            cmd.Parameters.AddRange(parameters);
            return cmd;
        }

        // net2aked en el account lesa active
        private void RequireActiveBuyer(SqlConnection con, SqlTransaction? tx)
        {
            using SqlCommand cmd = ResaleCommand(con, tx, @"SELECT UserID FROM dbo.users
                WHERE UserID = @user AND Role = 'Buyer' AND AccountStatus = 'Active';", new SqlParameter("@user", userID));
            if (cmd.ExecuteScalar() == null)
                throw new InvalidOperationException("Your buyer account is not active.");
        }

        // ne7seb a3la se3r masmo7 beh
        private decimal ListingLimit(SqlConnection con, SqlTransaction? tx, int ticketID)
        {
            RequireActiveBuyer(con, tx);
            using SqlCommand cmd = ResaleCommand(con, tx, @"SELECT tt.FaceValue, tt.MaxMarkupPercent
                FROM dbo.ticket t WITH (UPDLOCK, HOLDLOCK)
                JOIN dbo.ticket_tier tt ON tt.TierID = t.TierID
                JOIN dbo.event e ON e.EventID = tt.EventID
                LEFT JOIN dbo.seat s ON s.SeatID = t.SeatID
                WHERE t.TicketID = @ticket AND t.OwnerUserID = @user
                AND e.Status = 'Scheduled' AND e.StartTime > SYSDATETIMEOFFSET()
                AND (t.SeatID IS NULL OR s.IsOperational = 1)
                AND NOT EXISTS (SELECT 1 FROM dbo.check_in c WHERE c.TicketID = t.TicketID)
                AND NOT EXISTS (SELECT 1 FROM dbo.resale_listing l WHERE l.TicketID = t.TicketID AND l.ListingStatus = 'Active');",
                new SqlParameter("@ticket", ticketID), new SqlParameter("@user", userID));
            using SqlDataReader r = cmd.ExecuteReader();
            if (!r.Read())
                throw new InvalidOperationException("This ticket cannot be listed. It may already be listed, used, or unavailable.");
            return Math.Min(99999999.99m, Math.Floor(r.GetDecimal(0) * (1 + r.GetDecimal(1) / 100m) * 100m) / 100m);
        }

        private decimal? AskPrice(decimal max)
        {
            using Form form = new Form
            {
                Text = "ResaleTrust - List ticket",
                ClientSize = new Size(420, 245),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };
            Label title = new Label { Text = "Set your resale price", AutoSize = true, Location = new Point(24, 20) };
            Label limit = new Label { Text = $"Maximum allowed: EGP {max:0.00}", AutoSize = true, Location = new Point(26, 76) };
            NumericUpDown price = new NumericUpDown { DecimalPlaces = 2, Minimum = 0, Maximum = max, Value = max, ThousandsSeparator = true };
            price.SetBounds(26, 110, 368, 32);
            Button ok = new Button { Text = "List ticket", DialogResult = DialogResult.OK };
            ok.SetBounds(26, 165, 178, 42);
            Button cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel };
            cancel.SetBounds(216, 165, 178, 42);
            form.Controls.AddRange(new Control[] { title, limit, price, ok, cancel });
            form.AcceptButton = ok; form.CancelButton = cancel;
            if (form.ShowDialog(this) == DialogResult.OK)
                return price.Value;
            return null;
        }

        private void ResellSelectedTicket()
        {
            int? id = SelectedID("TicketID");
            if (!id.HasValue)
                return;
            try
            {
                using SqlConnection con = Database.GetConnection();
                con.Open();
                decimal max = ListingLimit(con, null, id.Value);
                decimal? price = AskPrice(max);
                if (!price.HasValue)
                    return;
                using SqlTransaction tx = con.BeginTransaction(IsolationLevel.Serializable);
                if (price.Value > ListingLimit(con, tx, id.Value))
                    throw new InvalidOperationException("The allowed price changed. Please try again.");
                using SqlCommand cmd = ResaleCommand(con, tx, @"INSERT dbo.resale_listing (TicketID, SellerUserID, AskingPrice)
                    VALUES (@ticket, @user, @price);", new SqlParameter("@ticket", id.Value), new SqlParameter("@user", userID), new SqlParameter("@price", price.Value));
                cmd.ExecuteNonQuery();
                // ne7faz el listing fel database
                tx.Commit();
                MessageBox.Show(this, "Ticket listed successfully!");
                LoadListings();
            }
            catch (Exception ex) { ResaleError(ex); }
        }

        private void CancelListing()
        {
            int? id = SelectedID("ListingID");
            if (!id.HasValue)
                return;
            if (MessageBox.Show(this, "Cancel this resale listing?", "ResaleTrust", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;
            try
            {
                using SqlConnection con = Database.GetConnection();
                con.Open();
                using SqlTransaction tx = con.BeginTransaction(IsolationLevel.Serializable);
                RequireActiveBuyer(con, tx);
                using SqlCommand cmd = ResaleCommand(con, tx, @"UPDATE dbo.resale_listing SET ListingStatus = 'Cancelled'
                    WHERE ListingID = @id AND SellerUserID = @user AND ListingStatus = 'Active' AND BuyerUserID IS NULL;",
                    new SqlParameter("@id", id.Value), new SqlParameter("@user", userID));
                if (cmd.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("Only your active listings can be cancelled.");
                tx.Commit();
                MessageBox.Show(this, "Listing cancelled.");
                LoadListings();
            }
            catch (Exception ex) { ResaleError(ex); }
        }

        private class ResaleQuote
        {
            public int TicketID;
            public int SellerID;
            public int EventID;
            public decimal Price;
            public decimal Fee;
            public decimal Total;

            public ResaleQuote(int ticketID, int sellerID, int eventID, decimal price, decimal fee)
            {
                TicketID = ticketID;
                SellerID = sellerID;
                EventID = eventID;
                Price = price;
                Fee = fee;
                Total = price + fee;
            }
        }

        // net2aked en el listing lesa available w ne7seb el fee
        private ResaleQuote GetResaleQuote(SqlConnection con, SqlTransaction? tx, int listingID)
        {
            RequireActiveBuyer(con, tx);
            int ticket;
            int seller;
            int eventId;
            decimal price;
            using (SqlCommand cmd = ResaleCommand(con, tx, @"SELECT t.TicketID, l.SellerUserID, e.EventID, l.AskingPrice
                FROM dbo.resale_listing l WITH (UPDLOCK, HOLDLOCK)
                JOIN dbo.ticket t WITH (UPDLOCK, HOLDLOCK) ON t.TicketID = l.TicketID
                JOIN dbo.ticket_tier tt ON tt.TierID = t.TierID JOIN dbo.event e ON e.EventID = tt.EventID
                JOIN dbo.users u ON u.UserID = l.SellerUserID LEFT JOIN dbo.seat s ON s.SeatID = t.SeatID
                WHERE l.ListingID = @id AND l.ListingStatus = 'Active' AND l.BuyerUserID IS NULL
                AND l.SellerUserID <> @user AND t.OwnerUserID = l.SellerUserID
                AND u.AccountStatus = 'Active' AND u.Role = 'Buyer'
                AND e.Status = 'Scheduled' AND e.StartTime > SYSDATETIMEOFFSET()
                AND (t.SeatID IS NULL OR s.IsOperational = 1)
                AND l.AskingPrice <= tt.FaceValue * (1 + tt.MaxMarkupPercent / 100.0)
                AND NOT EXISTS (SELECT 1 FROM dbo.check_in c WHERE c.TicketID = t.TicketID);",
                new SqlParameter("@id", listingID), new SqlParameter("@user", userID)))
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                if (!r.Read())
                    throw new InvalidOperationException("This listing is no longer available.");
                ticket = r.GetInt32(0);
                seller = r.GetInt32(1);
                eventId = r.GetInt32(2);
                price = r.GetDecimal(3);
            }
            using SqlCommand feeCmd = ResaleCommand(con, tx, @"SELECT TOP (1) FeePercent FROM dbo.fee_setting
                WHERE SaleType = 'Resale' AND EffectiveDate <= SYSDATETIMEOFFSET() ORDER BY EffectiveDate DESC, FeeID DESC;");
            object? feeRate = feeCmd.ExecuteScalar();
            if (feeRate == null || feeRate == DBNull.Value)
                throw new InvalidOperationException("Resale fee has not been configured.");
            decimal fee = Math.Round(price * Convert.ToDecimal(feeRate) / 100m, 2, MidpointRounding.AwayFromZero);
            if (price + fee > 99999999.99m)
                throw new InvalidOperationException("Total exceeds the supported amount.");
            return new ResaleQuote(ticket, seller, eventId, price, fee);
        }

        // ne3red el se3r w net2aked meno tany abl el purchase
        private void BuyResaleTicket()
        {
            int? id = SelectedID("ListingID");
            if (!id.HasValue)
                return;
            try
            {
                using SqlConnection con = Database.GetConnection();
                con.Open();
                ResaleQuote preview = GetResaleQuote(con, null, id.Value);
                if (MessageBox.Show(this, $"Ticket: EGP {preview.Price:0.00}\nService fee: EGP {preview.Fee:0.00}\nTotal: EGP {preview.Total:0.00}\n\nConfirm demo purchase? No real payment will be collected.",
                    "Confirm resale purchase", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                using SqlTransaction tx = con.BeginTransaction(IsolationLevel.Serializable);
                ResaleQuote q = GetResaleQuote(con, tx, id.Value);
                if (q.TicketID != preview.TicketID || q.SellerID != preview.SellerID ||
                    q.EventID != preview.EventID || q.Price != preview.Price || q.Fee != preview.Fee) throw new InvalidOperationException("The listing or price changed. Please review it again.");
                using (SqlCommand cmd = ResaleCommand(con, tx, @"UPDATE dbo.resale_listing SET ListingStatus = 'Sold', BuyerUserID = @buyer,
                    SoldDate = SYSDATETIMEOFFSET() WHERE ListingID = @id AND ListingStatus = 'Active';", new SqlParameter("@buyer", userID), new SqlParameter("@id", id.Value)))
                    if (cmd.ExecuteNonQuery() != 1)
                        throw new InvalidOperationException("Listing unavailable.");
                string barcode = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
                using (SqlCommand cmd = ResaleCommand(con, tx, @"UPDATE dbo.ticket SET OwnerUserID = @buyer, BarcodeHash = @barcode,
                    BarcodeVersion = BarcodeVersion + 1 WHERE TicketID = @ticket AND OwnerUserID = @seller;",
                    new SqlParameter("@buyer", userID), new SqlParameter("@barcode", barcode), new SqlParameter("@ticket", q.TicketID), new SqlParameter("@seller", q.SellerID)))
                    if (cmd.ExecuteNonQuery() != 1)
                        throw new InvalidOperationException("Ticket ownership changed.");
                int orderID;
                using (SqlCommand cmd = ResaleCommand(con, tx, @"INSERT dbo.orders (BuyerUserID, TotalAmount, ServiceFee, PaymentStatus, EscrowStatus)
                    VALUES (@buyer, @total, @fee, 'Completed', 'Held'); SELECT CONVERT(int, SCOPE_IDENTITY());",
                    new SqlParameter("@buyer", userID), new SqlParameter("@total", q.Total), new SqlParameter("@fee", q.Fee))) orderID = Convert.ToInt32(cmd.ExecuteScalar());
                using (SqlCommand cmd = ResaleCommand(con, tx, @"INSERT dbo.order_item (OrderID, TicketID, ListingID, PurchasePrice, ItemType)
                    VALUES (@order, @ticket, @listing, @price, 'Resale');",
                    new SqlParameter("@order", orderID), new SqlParameter("@ticket", q.TicketID), new SqlParameter("@listing", id.Value), new SqlParameter("@price", q.Price))) cmd.ExecuteNonQuery();
                using (SqlCommand cmd = ResaleCommand(con, tx, @"INSERT dbo.notification (UserID, EventID, Message) VALUES
                    (@buyer, @event, N'Your resale ticket purchase is complete.'),
                    (@seller, @event, N'Your listed ticket has been sold.');",
                    new SqlParameter("@buyer", userID), new SqlParameter("@seller", q.SellerID), new SqlParameter("@event", q.EventID))) cmd.ExecuteNonQuery();
                tx.Commit();
                MessageBox.Show(this, $"Resale ticket purchased successfully!\nTotal: EGP {q.Total:0.00}");
                LoadTickets();
            }
            catch (Exception ex) { ResaleError(ex); }
        }

        private void ResaleError(Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            MessageBox.Show(this, ex is InvalidOperationException ? ex.Message : "Resale operation could not be completed. Refresh and try again.", "ResaleTrust");
        }

        // el review lel buyer elly 7adar el event

        private void LoadReviews()
        {
            pageTitle.Text = "Reviews";
            btnBuy.Text = "Write review";
            btnBuy.Visible = true;

            // ne3red kol el events elly el user ma3ah tickets leha
            string query = @"SELECT e.EventID,
        e.Title AS [Event],
        e.StartTime AS [Date],
        r.Rating,
        r.Comment AS [Your review],

        CASE
            WHEN r.ReviewID IS NOT NULL THEN 'Reviewed'

            WHEN e.Status = 'Cancelled' THEN 'Cancelled'

            WHEN e.StartTime > SYSDATETIMEOFFSET()
                THEN 'Upcoming'

            WHEN EXISTS
            (
                SELECT 1 FROM dbo.ticket t
                JOIN dbo.ticket_tier tt
                    ON t.TierID = tt.TierID
                JOIN dbo.check_in c
                    ON t.TicketID = c.TicketID
                WHERE tt.EventID = e.EventID
                AND t.OwnerUserID = @UserID
            )
                THEN 'Ready for review'

            ELSE 'Not attended'
        END AS [Status]

        FROM dbo.event e

        LEFT JOIN dbo.review r
            ON r.EventID = e.EventID
            AND r.UserID = @UserID

        WHERE r.ReviewID IS NOT NULL
        OR EXISTS
        (
            SELECT 1 FROM dbo.ticket t
            JOIN dbo.ticket_tier tt
                ON t.TierID = tt.TierID
            WHERE tt.EventID = e.EventID
            AND t.OwnerUserID = @UserID
        )

        ORDER BY e.StartTime DESC";

            LoadData(query, true);
        }


        private Form CreateDialog(string title, int height)
        {
            return new Form
            {
                Text = "ResaleTrust - " + title,
                ClientSize = new Size(480, height),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };
        }

        private static void DialogLabel(Form form, string text, int y)
        {
            form.Controls.Add(new Label
            {
                Text = text,
                AutoSize = true,
                Location = new Point(25, y)
            });
        }

        private Button DialogButton(Form form, string text, int y)
        {
            Button button = new Button { Text = text, DialogResult = DialogResult.OK };
            button.SetBounds(25, y, 430, 42);
            form.Controls.Add(button);
            form.AcceptButton = button;
            return button;
        }

        // el user y2dar y3ml review law 7adar el event
        private void WriteReview()
        {
            int? eventID = SelectedID("EventID");
            if (!eventID.HasValue)
                return;
            // net2aked en el user yenfa3 y3ml review
            string status = Convert.ToString(
                grid.CurrentRow!.Cells["Status"].Value) ?? "";

            if (status == "Reviewed")
            {
                MessageBox.Show("You already reviewed this event");
                return;
            }

            if (status != "Ready for review")
            {
                MessageBox.Show("You must attend the event first");
                return;
            }
            using Form form = CreateDialog("Write review", 320);
            DialogLabel(form, "Rating (1 to 5)", 20);
            NumericUpDown rating = new NumericUpDown { Minimum = 1, Maximum = 5, Value = 5 };
            rating.SetBounds(25, 50, 430, 30);
            form.Controls.Add(rating);
            DialogLabel(form, "Comment (optional)", 95);
            TextBox comment = new TextBox { Multiline = true, MaxLength = 2000, ScrollBars = ScrollBars.Vertical };
            comment.SetBounds(25, 125, 430, 110);
            form.Controls.Add(comment);
            DialogButton(form, "Submit review", 255);
            if (form.ShowDialog(this) != DialogResult.OK)
                return;
            try
            {
                using SqlConnection con = Database.GetConnection();
                con.Open();
                using SqlTransaction tx = con.BeginTransaction(IsolationLevel.Serializable);
                RequireActiveBuyer(con, tx);
                using SqlCommand cmd = ResaleCommand(con, tx, @"INSERT dbo.review (EventID, UserID, Rating, Comment)
                    SELECT e.EventID, @user, @rating, @comment FROM dbo.event e
                    WHERE e.EventID = @event AND e.Status <> 'Cancelled' AND e.StartTime <= SYSDATETIMEOFFSET()
                    AND EXISTS (SELECT 1 FROM dbo.ticket t JOIN dbo.ticket_tier tt ON tt.TierID = t.TierID
                        JOIN dbo.check_in c ON c.TicketID = t.TicketID
                        WHERE tt.EventID = e.EventID AND t.OwnerUserID = @user)
                    AND NOT EXISTS (SELECT 1 FROM dbo.review r WHERE r.EventID = e.EventID AND r.UserID = @user);",
                    new SqlParameter("@user", userID), new SqlParameter("@event", eventID.Value), new SqlParameter("@rating", (int)rating.Value), new SqlParameter("@comment", comment.Text.Trim()));
                if (cmd.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("Only attended events can be reviewed, once per event.");
                tx.Commit();
                MessageBox.Show(this, "Review submitted successfully.");
                LoadReviews();
            }
            catch (Exception ex) { AccountError(ex); }
        }

        private void LoadNotifications()
        {
            pageTitle.Text = "Notifications";
            btnBuy.Text = "Open notification";
            btnBuy.Visible = true;
            LoadData(@"SELECT n.NotificationID, COALESCE(e.Title, 'General') AS [Event],
                n.Message, n.SentTime AS [Date], CASE WHEN n.IsRead = 1 THEN 'Read' ELSE 'Unread' END AS [Status]
                FROM dbo.notification n LEFT JOIN dbo.event e ON e.EventID = n.EventID
                WHERE n.UserID = @UserID ORDER BY n.SentTime DESC, n.NotificationID DESC;", true);
        }

        // ne3red el message w ne5aliha read
        private void OpenNotification()
        {
            int? id = SelectedID("NotificationID");
            if (!id.HasValue)
                return;
            try
            {
                using SqlConnection con = Database.GetConnection();
                con.Open();
                using SqlTransaction tx = con.BeginTransaction(IsolationLevel.ReadCommitted);
                RequireActiveBuyer(con, tx);
                string message;
                using (SqlCommand cmd = ResaleCommand(con, tx, "SELECT Message FROM dbo.notification WHERE NotificationID = @id AND UserID = @user;",
                    new SqlParameter("@id", id.Value), new SqlParameter("@user", userID)))
                {
                    object? result = cmd.ExecuteScalar();
                    if (result == null || result == DBNull.Value)
                        throw new InvalidOperationException("Notification unavailable.");
                    message = Convert.ToString(result) ?? "";
                }
                using (SqlCommand cmd = ResaleCommand(con, tx, "UPDATE dbo.notification SET IsRead = 1 WHERE NotificationID = @id AND UserID = @user;",
                    new SqlParameter("@id", id.Value), new SqlParameter("@user", userID))) cmd.ExecuteNonQuery();
                tx.Commit();
                ShowText("Notification", message);
                LoadNotifications();
            }
            catch (Exception ex) { AccountError(ex); }
        }

        private void ShowText(string title, string message)
        {
            using Form form = CreateDialog(title, 340);
            TextBox body = new TextBox { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Text = message };
            body.SetBounds(25, 25, 430, 235);
            form.Controls.Add(body);
            DialogButton(form, "Close", 275);
            form.ShowDialog(this);
        }

        private void LoadDisputes()
        {
            pageTitle.Text = "My disputes";
            btnBuy.Text = "View dispute";
            btnBuy.Visible = true;
            LoadData(@"SELECT d.DisputeID, o.[Timestamp] AS [Order date], o.TotalAmount AS [Order total],
                d.Reason, d.Status, d.Outcome, d.ResolvedDate AS [Resolved date]
                FROM dbo.dispute d JOIN dbo.orders o ON o.OrderID = d.OrderID
                WHERE d.RaisedByUserID = @UserID AND o.BuyerUserID = @UserID ORDER BY d.DisputeID DESC;", true);
        }

        private void OpenDispute()
        {
            if (!SelectedID("DisputeID").HasValue)
                return;
            DataGridViewRow row = grid.CurrentRow!;
            ShowText("Dispute", "Status: " + Convert.ToString(row.Cells["Status"].Value)
                + "\r\n\r\nReason: " + Convert.ToString(row.Cells["Reason"].Value)
                + "\r\n\r\nOutcome: " + (row.Cells["Outcome"].Value == DBNull.Value ? "Not resolved yet." : Convert.ToString(row.Cells["Outcome"].Value)));
        }

        // neta2aked en el order bta3 el user
        private void RaiseDispute()
        {
            int? order = SelectedID("OrderID");
            if (!order.HasValue)
                return;
            using Form form = CreateDialog("Raise dispute", 300);
            DialogLabel(form, "Describe the problem with your order", 20);
            TextBox reason = new TextBox { Multiline = true, MaxLength = 2000, ScrollBars = ScrollBars.Vertical };
            reason.SetBounds(25, 55, 430, 150);
            form.Controls.Add(reason);
            Button submit = DialogButton(form, "Submit dispute", 230);
            submit.DialogResult = DialogResult.None;
            submit.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(reason.Text))
                    MessageBox.Show(form, "Please describe the problem.");
                else
                    form.DialogResult = DialogResult.OK;
            };
            if (form.ShowDialog(this) != DialogResult.OK)
                return;
            try
            {
                using SqlConnection con = Database.GetConnection();
                con.Open();
                using SqlTransaction tx = con.BeginTransaction(IsolationLevel.Serializable);
                RequireActiveBuyer(con, tx);
                using SqlCommand cmd = ResaleCommand(con, tx, @"INSERT dbo.dispute (OrderID, RaisedByUserID, Reason)
                    SELECT o.OrderID, @user, @reason FROM dbo.orders o
                    WHERE o.OrderID = @order AND o.BuyerUserID = @user AND o.PaymentStatus IN ('Completed', 'Refunded')
                    AND NOT EXISTS (SELECT 1 FROM dbo.dispute d WHERE d.OrderID = o.OrderID AND d.RaisedByUserID = @user
                        AND d.Status IN ('Open', 'UnderReview'));",
                    new SqlParameter("@user", userID), new SqlParameter("@order", order.Value), new SqlParameter("@reason", reason.Text.Trim()));
                if (cmd.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("This order is not eligible or already has an open dispute.");
                tx.Commit();
                MessageBox.Show(this, "Dispute submitted successfully.");
                LoadDisputes();
            }
            catch (Exception ex) { AccountError(ex); }
        }

        // net2aked mn el password el adeem abl ma n8ayaro
        private void ChangePassword()
        {
            using Form form = CreateDialog("Change password", 350);
            TextBox oldPassword = new TextBox { UseSystemPasswordChar = true, MaxLength = 128 };
            TextBox newPassword = new TextBox { UseSystemPasswordChar = true, MaxLength = 128 };
            TextBox confirm = new TextBox { UseSystemPasswordChar = true, MaxLength = 128 };
            DialogLabel(form, "Current password", 20);
            oldPassword.SetBounds(25, 48, 430, 30);
            DialogLabel(form, "New password", 95);
            newPassword.SetBounds(25, 123, 430, 30);
            DialogLabel(form, "Confirm new password", 170);
            confirm.SetBounds(25, 198, 430, 30);
            form.Controls.AddRange(new Control[] { oldPassword, newPassword, confirm });
            Button save = DialogButton(form, "Change password", 275);
            save.DialogResult = DialogResult.None;
            save.Click += (s, e) =>
            {
                if (newPassword.Text.Length < 8 || newPassword.Text != confirm.Text || string.IsNullOrWhiteSpace(newPassword.Text))
                {
                    MessageBox.Show(form, "Enter matching new passwords of at least 8 characters.");
                    return;
                }
                if (oldPassword.Text == newPassword.Text)
                {
                    MessageBox.Show(form, "Choose a different new password.");
                    return;
                }
                try
                {
                    using SqlConnection con = Database.GetConnection();
                    con.Open();
                    string hash;
                    using (SqlCommand cmd = ResaleCommand(con, null, @"SELECT PasswordHash FROM dbo.users
                        WHERE UserID = @user AND Role = 'Buyer' AND AccountStatus = 'Active';", new SqlParameter("@user", userID)))
                    {
                        hash = Convert.ToString(cmd.ExecuteScalar()) ?? "";
                    }
                    if (!PasswordHelper.VerifyPassword(oldPassword.Text, hash))
                    {
                        MessageBox.Show(form, "Current password is incorrect.");
                        return;
                    }
                    string replacement = PasswordHelper.HashPassword(newPassword.Text);
                    using SqlCommand update = ResaleCommand(con, null, @"UPDATE dbo.users SET PasswordHash = @new
                        WHERE UserID = @user AND Role = 'Buyer' AND AccountStatus = 'Active'
                        AND PasswordHash COLLATE Latin1_General_100_BIN2 = @old;",
                        new SqlParameter("@new", replacement), new SqlParameter("@user", userID), new SqlParameter("@old", hash));
                    if (update.ExecuteNonQuery() != 1)
                        throw new InvalidOperationException("Account changed. Please sign in again.");
                    MessageBox.Show(form, "Password changed. Please sign in again.");
                    form.DialogResult = DialogResult.OK;
                }
                catch (Exception ex) { AccountError(ex); }
            };
            if (form.ShowDialog(this) == DialogResult.OK) Close();
        }

        private void AccountError(Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            MessageBox.Show(this, ex is InvalidOperationException ? ex.Message : "Could not complete the operation. Please try again.", "ResaleTrust");
        }

        // nefta7 el booking lel event elly et5tar
        private void BuySelectedEvent(object? sender, EventArgs e)
        {
            if (grid.CurrentRow == null || !grid.Columns.Contains("EventID"))
            {
                MessageBox.Show("Select an event first.");
                return;
            }
            int eventID = Convert.ToInt32(grid.CurrentRow.Cells["EventID"].Value);
            string title = Convert.ToString(grid.CurrentRow.Cells["Event"].Value) ?? "Concert";
            using BookingForm booking = new BookingForm(userID, eventID, title);
            if (booking.ShowDialog(this) == DialogResult.OK) LoadTickets();
        }
    }
}
