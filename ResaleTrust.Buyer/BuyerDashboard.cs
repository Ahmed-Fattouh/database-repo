using System;
using System.Data;
using System.Drawing;
using System.Security.Cryptography;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace ResaleTrust.Buyer
{
    public class BuyerDashboard : Form
    {
        private readonly int userID;
        private readonly string fullName;
        private readonly Panel sidebar = new Panel();
        private readonly DataGridView grid = new DataGridView();
        private readonly Label pageTitle = new Label();
        private readonly Button btnBuy = new Button();
        private readonly Color accent = Color.FromArgb(117, 88, 237);

        public BuyerDashboard(int id, string name)
        {
            userID = id;
            fullName = name;
            InitializeUI();
            LoadEvents();
        }

        private void InitializeUI()
        {
            Text = "ResaleTrust";
            ClientSize = new Size(1150, 680);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.FromArgb(20, 20, 30);
            Font = new Font("Segoe UI", 10);

            sidebar.SetBounds(0, 0, 245, 680);
            sidebar.BackColor = Color.FromArgb(38, 29, 77);
            Controls.Add(sidebar);
            sidebar.Controls.Add(new Label
            {
                Text = "ResaleTrust",
                Font = new Font("Segoe UI", 23, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 30)
            });
            AddMenuButton("Explore events", 120, LoadEvents);
            AddMenuButton("My tickets", 170, LoadTickets);
            AddMenuButton("My orders", 220, LoadOrders);
            AddMenuButton("Resale market", 270, LoadMarket);
            AddMenuButton("My listings", 320, LoadListings);
            AddMenuButton("Reviews", 370, LoadReviews);
            AddMenuButton("Notifications", 420, LoadNotifications);
            AddMenuButton("My disputes", 470, LoadDisputes);
            AddMenuButton("Change password", 520, ChangePassword);
            AddMenuButton("Logout", 600, Close);

            Label welcome = new Label
            {
                Text = "Welcome, " + fullName,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                AutoEllipsis = true
            };
            welcome.SetBounds(280, 25, 830, 40);
            Controls.Add(welcome);
            pageTitle.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            pageTitle.ForeColor = Color.White;
            pageTitle.AutoSize = true;
            pageTitle.Location = new Point(280, 100);
            Controls.Add(pageTitle);

            btnBuy.Text = "Buy ticket";
            btnBuy.SetBounds(900, 100, 210, 44);
            StyleButton(btnBuy, accent);
            btnBuy.Click += PageAction;
            Controls.Add(btnBuy);

            grid.SetBounds(280, 170, 830, 460);
            grid.BackgroundColor = Color.FromArgb(30, 30, 45);
            grid.BorderStyle = BorderStyle.None;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.RowHeadersVisible = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = accent;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersHeight = 45;
            grid.DefaultCellStyle.BackColor = Color.FromArgb(35, 35, 50);
            grid.DefaultCellStyle.ForeColor = Color.White;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(85, 60, 175);
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(43, 43, 60);
            grid.GridColor = Color.FromArgb(60, 60, 80);
            grid.RowTemplate.Height = 38;
            Controls.Add(grid);
        }

        private static void StyleButton(Button button, Color color)
        {
            button.BackColor = color;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(95, 65, 215);
            button.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
        }

        private void AddMenuButton(string text, int y, Action action)
        {
            Button button = new Button { Text = text };
            button.SetBounds(15, y, 215, 45);
            StyleButton(button, Color.FromArgb(55, 43, 100));
            button.Click += (s, e) => action();
            sidebar.Controls.Add(button);
        }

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
                using var con = Database.GetConnection();
                con.Open();
                using var cmd = new SqlCommand(query, con);
                if (filterByUser) cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;
                using var adapter = new SqlDataAdapter(cmd);
                DataTable table = new DataTable();
                adapter.Fill(table);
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
            params (string Name, object Value)[] parameters)
        {
            var cmd = new SqlCommand(sql, con, tx);
            foreach (var p in parameters) cmd.Parameters.AddWithValue(p.Name, p.Value);
            return cmd;
        }

        private void RequireActiveBuyer(SqlConnection con, SqlTransaction? tx)
        {
            using var cmd = ResaleCommand(con, tx, @"SELECT UserID FROM dbo.users
                WHERE UserID = @user AND Role = 'Buyer' AND AccountStatus = 'Active';", ("@user", userID));
            if (cmd.ExecuteScalar() == null)
                throw new InvalidOperationException("Your buyer account is not active.");
        }

        private decimal ListingLimit(SqlConnection con, SqlTransaction? tx, int ticketID)
        {
            RequireActiveBuyer(con, tx);
            using var cmd = ResaleCommand(con, tx, @"SELECT tt.FaceValue, tt.MaxMarkupPercent
                FROM dbo.ticket t WITH (UPDLOCK, HOLDLOCK)
                JOIN dbo.ticket_tier tt ON tt.TierID = t.TierID
                JOIN dbo.event e ON e.EventID = tt.EventID
                LEFT JOIN dbo.seat s ON s.SeatID = t.SeatID
                WHERE t.TicketID = @ticket AND t.OwnerUserID = @user
                AND e.Status = 'Scheduled' AND e.StartTime > SYSDATETIMEOFFSET()
                AND (t.SeatID IS NULL OR s.IsOperational = 1)
                AND NOT EXISTS (SELECT 1 FROM dbo.check_in c WHERE c.TicketID = t.TicketID)
                AND NOT EXISTS (SELECT 1 FROM dbo.resale_listing l WHERE l.TicketID = t.TicketID AND l.ListingStatus = 'Active');",
                ("@ticket", ticketID), ("@user", userID));
            using var r = cmd.ExecuteReader();
            if (!r.Read()) throw new InvalidOperationException("This ticket cannot be listed. It may already be listed, used, or unavailable.");
            return Math.Min(99999999.99m, Math.Floor(r.GetDecimal(0) * (1 + r.GetDecimal(1) / 100m) * 100m) / 100m);
        }

        private decimal? AskPrice(decimal max)
        {
            using var form = new Form
            {
                Text = "ResaleTrust - List ticket",
                ClientSize = new Size(420, 245),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 10)
            };
            var title = new Label { Text = "Set your resale price", Font = new Font("Segoe UI", 20, FontStyle.Bold), AutoSize = true, Location = new Point(24, 20) };
            var limit = new Label { Text = $"Maximum allowed: EGP {max:0.00}", AutoSize = true, Location = new Point(26, 76) };
            var price = new NumericUpDown { DecimalPlaces = 2, Minimum = 0, Maximum = max, Value = max, ThousandsSeparator = true };
            price.SetBounds(26, 110, 368, 32);
            var ok = new Button { Text = "List ticket", DialogResult = DialogResult.OK };
            ok.SetBounds(26, 165, 178, 42); StyleButton(ok, accent);
            var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel };
            cancel.SetBounds(216, 165, 178, 42);
            form.Controls.AddRange(new Control[] { title, limit, price, ok, cancel });
            form.AcceptButton = ok; form.CancelButton = cancel;
            return form.ShowDialog(this) == DialogResult.OK ? price.Value : null;
        }

        private void ResellSelectedTicket()
        {
            int? id = SelectedID("TicketID");
            if (!id.HasValue) return;
            try
            {
                using var con = Database.GetConnection(); con.Open();
                decimal max = ListingLimit(con, null, id.Value);
                decimal? price = AskPrice(max);
                if (!price.HasValue) return;
                using var tx = con.BeginTransaction(IsolationLevel.Serializable);
                if (price.Value > ListingLimit(con, tx, id.Value))
                    throw new InvalidOperationException("The allowed price changed. Please try again.");
                using var cmd = ResaleCommand(con, tx, @"INSERT dbo.resale_listing (TicketID, SellerUserID, AskingPrice)
                    VALUES (@ticket, @user, @price);", ("@ticket", id.Value), ("@user", userID), ("@price", price.Value));
                cmd.ExecuteNonQuery();
                tx.Commit();
                MessageBox.Show(this, "Ticket listed successfully!");
                LoadListings();
            }
            catch (Exception ex) { ResaleError(ex); }
        }

        private void CancelListing()
        {
            int? id = SelectedID("ListingID");
            if (!id.HasValue) return;
            if (MessageBox.Show(this, "Cancel this resale listing?", "ResaleTrust", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try
            {
                using var con = Database.GetConnection(); con.Open();
                using var tx = con.BeginTransaction(IsolationLevel.Serializable);
                RequireActiveBuyer(con, tx);
                using var cmd = ResaleCommand(con, tx, @"UPDATE dbo.resale_listing SET ListingStatus = 'Cancelled'
                    WHERE ListingID = @id AND SellerUserID = @user AND ListingStatus = 'Active' AND BuyerUserID IS NULL;",
                    ("@id", id.Value), ("@user", userID));
                if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("Only your active listings can be cancelled.");
                tx.Commit();
                MessageBox.Show(this, "Listing cancelled.");
                LoadListings();
            }
            catch (Exception ex) { ResaleError(ex); }
        }

        private sealed record ResaleQuote(int TicketID, int SellerID, int EventID, decimal Price, decimal Fee)
        {
            public decimal Total => Price + Fee;
        }

        private ResaleQuote GetResaleQuote(SqlConnection con, SqlTransaction? tx, int listingID)
        {
            RequireActiveBuyer(con, tx);
            int ticket, seller, eventId; decimal price;
            using (var cmd = ResaleCommand(con, tx, @"SELECT t.TicketID, l.SellerUserID, e.EventID, l.AskingPrice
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
                ("@id", listingID), ("@user", userID)))
            using (var r = cmd.ExecuteReader())
            {
                if (!r.Read()) throw new InvalidOperationException("This listing is no longer available.");
                ticket = r.GetInt32(0); seller = r.GetInt32(1); eventId = r.GetInt32(2); price = r.GetDecimal(3);
            }
            using var feeCmd = ResaleCommand(con, tx, @"SELECT TOP (1) FeePercent FROM dbo.fee_setting
                WHERE SaleType = 'Resale' AND EffectiveDate <= SYSDATETIMEOFFSET() ORDER BY EffectiveDate DESC, FeeID DESC;");
            object? feeRate = feeCmd.ExecuteScalar();
            if (feeRate == null || feeRate == DBNull.Value) throw new InvalidOperationException("Resale fee has not been configured.");
            decimal fee = Math.Round(price * Convert.ToDecimal(feeRate) / 100m, 2, MidpointRounding.AwayFromZero);
            if (price + fee > 99999999.99m) throw new InvalidOperationException("Total exceeds the supported amount.");
            return new ResaleQuote(ticket, seller, eventId, price, fee);
        }

        private void BuyResaleTicket()
        {
            int? id = SelectedID("ListingID");
            if (!id.HasValue) return;
            try
            {
                using var con = Database.GetConnection(); con.Open();
                ResaleQuote preview = GetResaleQuote(con, null, id.Value);
                if (MessageBox.Show(this, $"Ticket: EGP {preview.Price:0.00}\nService fee: EGP {preview.Fee:0.00}\nTotal: EGP {preview.Total:0.00}\n\nConfirm demo purchase? No real payment will be collected.",
                    "Confirm resale purchase", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                using var tx = con.BeginTransaction(IsolationLevel.Serializable);
                ResaleQuote q = GetResaleQuote(con, tx, id.Value);
                if (q != preview) throw new InvalidOperationException("The listing or price changed. Please review it again.");
                using (var cmd = ResaleCommand(con, tx, @"UPDATE dbo.resale_listing SET ListingStatus = 'Sold', BuyerUserID = @buyer,
                    SoldDate = SYSDATETIMEOFFSET() WHERE ListingID = @id AND ListingStatus = 'Active';", ("@buyer", userID), ("@id", id.Value)))
                    if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("Listing unavailable.");
                string barcode = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
                using (var cmd = ResaleCommand(con, tx, @"UPDATE dbo.ticket SET OwnerUserID = @buyer, BarcodeHash = @barcode,
                    BarcodeVersion = BarcodeVersion + 1 WHERE TicketID = @ticket AND OwnerUserID = @seller;",
                    ("@buyer", userID), ("@barcode", barcode), ("@ticket", q.TicketID), ("@seller", q.SellerID)))
                    if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("Ticket ownership changed.");
                int orderID;
                using (var cmd = ResaleCommand(con, tx, @"INSERT dbo.orders (BuyerUserID, TotalAmount, ServiceFee, PaymentStatus, EscrowStatus)
                    VALUES (@buyer, @total, @fee, 'Completed', 'Held'); SELECT CONVERT(int, SCOPE_IDENTITY());",
                    ("@buyer", userID), ("@total", q.Total), ("@fee", q.Fee))) orderID = Convert.ToInt32(cmd.ExecuteScalar());
                using (var cmd = ResaleCommand(con, tx, @"INSERT dbo.order_item (OrderID, TicketID, ListingID, PurchasePrice, ItemType)
                    VALUES (@order, @ticket, @listing, @price, 'Resale');",
                    ("@order", orderID), ("@ticket", q.TicketID), ("@listing", id.Value), ("@price", q.Price))) cmd.ExecuteNonQuery();
                using (var cmd = ResaleCommand(con, tx, @"INSERT dbo.notification (UserID, EventID, Message) VALUES
                    (@buyer, @event, N'Your resale ticket purchase is complete.'),
                    (@seller, @event, N'Your listed ticket has been sold.');",
                    ("@buyer", userID), ("@seller", q.SellerID), ("@event", q.EventID))) cmd.ExecuteNonQuery();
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

        // Reviews are available to buyers who have attended the event.
        private void LoadReviews()
        {
            pageTitle.Text = "Reviews";
            btnBuy.Text = "Write review";
            btnBuy.Visible = true;
            LoadData(@"SELECT e.EventID, e.Title AS [Event], e.StartTime AS [Date],
                r.Rating, r.Comment AS [Your review],
                CASE WHEN r.ReviewID IS NULL THEN 'Not reviewed' ELSE 'Reviewed' END AS [Status]
                FROM dbo.event e
                LEFT JOIN dbo.review r ON r.EventID = e.EventID AND r.UserID = @UserID
                WHERE r.ReviewID IS NOT NULL OR
                    (e.Status <> 'Cancelled' AND e.StartTime <= SYSDATETIMEOFFSET()
                     AND EXISTS (SELECT 1 FROM dbo.ticket t
                        JOIN dbo.ticket_tier tt ON tt.TierID = t.TierID
                        JOIN dbo.check_in c ON c.TicketID = t.TicketID
                        WHERE tt.EventID = e.EventID AND t.OwnerUserID = @UserID))
                ORDER BY e.StartTime DESC;", true);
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
                MinimizeBox = false,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 10)
            };
        }

        private static void DialogLabel(Form form, string text, int y)
        {
            form.Controls.Add(new Label
            {
                Text = text,
                AutoSize = true,
                Location = new Point(25, y),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            });
        }

        private Button DialogButton(Form form, string text, int y)
        {
            var button = new Button { Text = text, DialogResult = DialogResult.OK };
            button.SetBounds(25, y, 430, 42);
            StyleButton(button, accent);
            form.Controls.Add(button);
            form.AcceptButton = button;
            return button;
        }

        private void WriteReview()
        {
            int? eventID = SelectedID("EventID");
            if (!eventID.HasValue) return;
            if (Convert.ToString(grid.CurrentRow!.Cells["Status"].Value) == "Reviewed")
            {
                MessageBox.Show(this, "You have already reviewed this event.");
                return;
            }
            using var form = CreateDialog("Write review", 320);
            DialogLabel(form, "Rating (1 to 5)", 20);
            var rating = new NumericUpDown { Minimum = 1, Maximum = 5, Value = 5 };
            rating.SetBounds(25, 50, 430, 30);
            form.Controls.Add(rating);
            DialogLabel(form, "Comment (optional)", 95);
            var comment = new TextBox { Multiline = true, MaxLength = 2000, ScrollBars = ScrollBars.Vertical };
            comment.SetBounds(25, 125, 430, 110);
            form.Controls.Add(comment);
            DialogButton(form, "Submit review", 255);
            if (form.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                using var con = Database.GetConnection(); con.Open();
                using var tx = con.BeginTransaction(IsolationLevel.Serializable);
                RequireActiveBuyer(con, tx);
                using var cmd = ResaleCommand(con, tx, @"INSERT dbo.review (EventID, UserID, Rating, Comment)
                    SELECT e.EventID, @user, @rating, @comment FROM dbo.event e
                    WHERE e.EventID = @event AND e.Status <> 'Cancelled' AND e.StartTime <= SYSDATETIMEOFFSET()
                    AND EXISTS (SELECT 1 FROM dbo.ticket t JOIN dbo.ticket_tier tt ON tt.TierID = t.TierID
                        JOIN dbo.check_in c ON c.TicketID = t.TicketID
                        WHERE tt.EventID = e.EventID AND t.OwnerUserID = @user)
                    AND NOT EXISTS (SELECT 1 FROM dbo.review r WHERE r.EventID = e.EventID AND r.UserID = @user);",
                    ("@user", userID), ("@event", eventID.Value), ("@rating", (int)rating.Value), ("@comment", comment.Text.Trim()));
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

        private void OpenNotification()
        {
            int? id = SelectedID("NotificationID");
            if (!id.HasValue) return;
            try
            {
                using var con = Database.GetConnection(); con.Open();
                using var tx = con.BeginTransaction(IsolationLevel.ReadCommitted);
                RequireActiveBuyer(con, tx);
                string message;
                using (var cmd = ResaleCommand(con, tx, "SELECT Message FROM dbo.notification WHERE NotificationID = @id AND UserID = @user;",
                    ("@id", id.Value), ("@user", userID)))
                {
                    object? result = cmd.ExecuteScalar();
                    if (result == null || result == DBNull.Value) throw new InvalidOperationException("Notification unavailable.");
                    message = Convert.ToString(result) ?? "";
                }
                using (var cmd = ResaleCommand(con, tx, "UPDATE dbo.notification SET IsRead = 1 WHERE NotificationID = @id AND UserID = @user;",
                    ("@id", id.Value), ("@user", userID))) cmd.ExecuteNonQuery();
                tx.Commit();
                ShowText("Notification", message);
                LoadNotifications();
            }
            catch (Exception ex) { AccountError(ex); }
        }

        private void ShowText(string title, string message)
        {
            using var form = CreateDialog(title, 340);
            var body = new TextBox { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Text = message };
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
            if (!SelectedID("DisputeID").HasValue) return;
            var row = grid.CurrentRow!;
            ShowText("Dispute", "Status: " + Convert.ToString(row.Cells["Status"].Value)
                + "\r\n\r\nReason: " + Convert.ToString(row.Cells["Reason"].Value)
                + "\r\n\r\nOutcome: " + (row.Cells["Outcome"].Value == DBNull.Value ? "Not resolved yet." : Convert.ToString(row.Cells["Outcome"].Value)));
        }

        private void RaiseDispute()
        {
            int? order = SelectedID("OrderID");
            if (!order.HasValue) return;
            using var form = CreateDialog("Raise dispute", 300);
            DialogLabel(form, "Describe the problem with your order", 20);
            var reason = new TextBox { Multiline = true, MaxLength = 2000, ScrollBars = ScrollBars.Vertical };
            reason.SetBounds(25, 55, 430, 150);
            form.Controls.Add(reason);
            var submit = DialogButton(form, "Submit dispute", 230);
            submit.DialogResult = DialogResult.None;
            submit.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(reason.Text))
                    MessageBox.Show(form, "Please describe the problem.");
                else
                    form.DialogResult = DialogResult.OK;
            };
            if (form.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                using var con = Database.GetConnection(); con.Open();
                using var tx = con.BeginTransaction(IsolationLevel.Serializable);
                RequireActiveBuyer(con, tx);
                using var cmd = ResaleCommand(con, tx, @"INSERT dbo.dispute (OrderID, RaisedByUserID, Reason)
                    SELECT o.OrderID, @user, @reason FROM dbo.orders o
                    WHERE o.OrderID = @order AND o.BuyerUserID = @user AND o.PaymentStatus IN ('Completed', 'Refunded')
                    AND NOT EXISTS (SELECT 1 FROM dbo.dispute d WHERE d.OrderID = o.OrderID AND d.RaisedByUserID = @user
                        AND d.Status IN ('Open', 'UnderReview'));",
                    ("@user", userID), ("@order", order.Value), ("@reason", reason.Text.Trim()));
                if (cmd.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("This order is not eligible or already has an open dispute.");
                tx.Commit();
                MessageBox.Show(this, "Dispute submitted successfully.");
                LoadDisputes();
            }
            catch (Exception ex) { AccountError(ex); }
        }

        private void ChangePassword()
        {
            using var form = CreateDialog("Change password", 350);
            var oldPassword = new TextBox { UseSystemPasswordChar = true, MaxLength = 128 };
            var newPassword = new TextBox { UseSystemPasswordChar = true, MaxLength = 128 };
            var confirm = new TextBox { UseSystemPasswordChar = true, MaxLength = 128 };
            DialogLabel(form, "Current password", 20);
            oldPassword.SetBounds(25, 48, 430, 30);
            DialogLabel(form, "New password", 95);
            newPassword.SetBounds(25, 123, 430, 30);
            DialogLabel(form, "Confirm new password", 170);
            confirm.SetBounds(25, 198, 430, 30);
            form.Controls.AddRange(new Control[] { oldPassword, newPassword, confirm });
            var save = DialogButton(form, "Change password", 275);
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
                    using var con = Database.GetConnection(); con.Open();
                    string hash;
                    using (var cmd = ResaleCommand(con, null, @"SELECT PasswordHash FROM dbo.users
                        WHERE UserID = @user AND Role = 'Buyer' AND AccountStatus = 'Active';", ("@user", userID)))
                    {
                        hash = Convert.ToString(cmd.ExecuteScalar()) ?? "";
                    }
                    if (!PasswordHelper.VerifyPassword(oldPassword.Text, hash))
                    {
                        MessageBox.Show(form, "Current password is incorrect.");
                        return;
                    }
                    string replacement = PasswordHelper.HashPassword(newPassword.Text);
                    using var update = ResaleCommand(con, null, @"UPDATE dbo.users SET PasswordHash = @new
                        WHERE UserID = @user AND Role = 'Buyer' AND AccountStatus = 'Active'
                        AND PasswordHash COLLATE Latin1_General_100_BIN2 = @old;",
                        ("@new", replacement), ("@user", userID), ("@old", hash));
                    if (update.ExecuteNonQuery() != 1) throw new InvalidOperationException("Account changed. Please sign in again.");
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

        private void BuySelectedEvent(object? sender, EventArgs e)
        {
            if (grid.CurrentRow == null || !grid.Columns.Contains("EventID"))
            {
                MessageBox.Show("Select an event first.");
                return;
            }
            int eventID = Convert.ToInt32(grid.CurrentRow.Cells["EventID"].Value);
            string title = Convert.ToString(grid.CurrentRow.Cells["Event"].Value) ?? "Concert";
            using var booking = new BookingForm(userID, eventID, title);
            if (booking.ShowDialog(this) == DialogResult.OK) LoadTickets();
        }
    }

    internal sealed class BookingForm : Form
    {
        private readonly int userID;
        private readonly int eventID;
        private readonly ComboBox tiers = new ComboBox();
        private readonly ComboBox seats = new ComboBox();
        private readonly TextBox promo = new TextBox();
        private readonly Label priceLabel = new Label();
        private readonly Button buy = new Button();
        private readonly Color accent = Color.FromArgb(117, 88, 237);

        public BookingForm(int buyer, int eventId, string title)
        {
            userID = buyer;
            eventID = eventId;
            Text = "ResaleTrust - Book ticket";
            ClientSize = new Size(520, 455);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.FromArgb(20, 20, 30);
            Font = new Font("Segoe UI", 10);

            Panel card = new Panel { BackColor = Color.White };
            card.SetBounds(25, 20, 470, 415);
            Controls.Add(card);
            Label heading = new Label { Text = "Book your ticket", Font = new Font("Segoe UI", 22, FontStyle.Bold) };
            heading.SetBounds(25, 16, 420, 40);
            card.Controls.Add(heading);
            Label eventName = new Label { Text = title, ForeColor = accent, AutoEllipsis = true };
            eventName.SetBounds(28, 64, 410, 25);
            card.Controls.Add(eventName);
            AddLabel(card, "Ticket type", 105);
            tiers.DropDownStyle = ComboBoxStyle.DropDownList;
            tiers.SetBounds(28, 130, 414, 32);
            card.Controls.Add(tiers);
            AddLabel(card, "Available seat", 170);
            seats.DropDownStyle = ComboBoxStyle.DropDownList;
            seats.SetBounds(28, 195, 414, 32);
            card.Controls.Add(seats);
            AddLabel(card, "Promo code (optional)", 235);
            promo.SetBounds(28, 260, 414, 32);
            promo.MaxLength = 50;
            promo.PlaceholderText = "Enter promo code";
            card.Controls.Add(promo);
            priceLabel.SetBounds(28, 305, 414, 30);
            priceLabel.ForeColor = Color.FromArgb(45, 45, 60);
            card.Controls.Add(priceLabel);
            buy.Text = "Review & buy ticket";
            buy.SetBounds(28, 350, 414, 42);
            buy.BackColor = accent;
            buy.ForeColor = Color.White;
            buy.FlatStyle = FlatStyle.Flat;
            buy.FlatAppearance.BorderSize = 0;
            buy.FlatAppearance.MouseOverBackColor = Color.FromArgb(95, 65, 215);
            buy.Cursor = Cursors.Hand;
            buy.Click += Buy_Click;
            card.Controls.Add(buy);
            Shown += (s, e) => LoadTiers();
        }

        private static void AddLabel(Panel card, string text, int y)
        {
            card.Controls.Add(new Label
            {
                Text = text,
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(28, y)
            });
        }

        private void LoadTiers()
        {
            try
            {
                using var con = Database.GetConnection();
                con.Open();
                using var cmd = Command(con, null, @"SELECT tt.TierID, tt.TierName, tt.FaceValue, tt.IsSeated,
                    CONCAT(tt.TierName, ' - EGP ', tt.FaceValue, ' (', tt.QuantityQuota-COUNT(t.TicketID), ' left)') AS DisplayName
                    FROM dbo.ticket_tier tt LEFT JOIN dbo.ticket t ON t.TierID = tt.TierID
                    JOIN dbo.event e ON tt.EventID = e.EventID
                    WHERE tt.EventID = @event AND e.Status = 'Scheduled' AND e.StartTime > SYSDATETIMEOFFSET()
                    GROUP BY tt.TierID, tt.TierName, tt.FaceValue, tt.IsSeated, tt.QuantityQuota
                    HAVING COUNT(t.TicketID) < tt.QuantityQuota ORDER BY tt.FaceValue;", ("@event", eventID));
                using var adapter = new SqlDataAdapter(cmd);
                DataTable table = new DataTable();
                adapter.Fill(table);
                tiers.SelectedIndexChanged -= TierChanged;
                tiers.DisplayMember = "DisplayName";
                tiers.ValueMember = "TierID";
                tiers.DataSource = table;
                tiers.SelectedIndexChanged += TierChanged;
                LoadSeats();
            }
            catch (Exception ex)
            {
                buy.Enabled = false;
                System.Diagnostics.Debug.WriteLine(ex);
                MessageBox.Show("Unable to load ticket types.");
            }
        }

        private void TierChanged(object? sender, EventArgs e) => LoadSeats();

        private void LoadSeats()
        {
            buy.Enabled = false;
            seats.DataSource = null;
            seats.DisplayMember = "";
            seats.ValueMember = "";
            seats.Items.Clear();
            if (tiers.SelectedItem is not DataRowView tier)
            {
                priceLabel.Text = "No tickets available.";
                return;
            }
            decimal price = Convert.ToDecimal(tier["FaceValue"]);
            priceLabel.Text = $"Ticket price: EGP {price:0.00} (before fees / discount)";
            if (!Convert.ToBoolean(tier["IsSeated"]))
            {
                seats.Enabled = false;
                seats.Items.Add("General admission - no assigned seat");
                seats.SelectedIndex = 0;
                buy.Enabled = true;
                return;
            }
            seats.Enabled = true;
            try
            {
                using var con = Database.GetConnection();
                con.Open();
                using var cmd = Command(con, null, @"SELECT s.SeatID,
                    CONCAT(s.SectionName, ' / Row ', s.RowLabel, ' / Seat ', s.SeatNumber) AS DisplayName
                    FROM dbo.seat s JOIN dbo.event e ON e.VenueID = s.VenueID
                    WHERE e.EventID = @event AND s.IsOperational = 1
                    AND NOT EXISTS (SELECT 1 FROM dbo.ticket t JOIN dbo.ticket_tier tt ON t.TierID = tt.TierID
                                    WHERE t.SeatID = s.SeatID AND tt.EventID = e.EventID)
                    ORDER BY s.SectionName, s.RowLabel, s.SeatNumber;", ("@event", eventID));
                using var adapter = new SqlDataAdapter(cmd);
                DataTable table = new DataTable();
                adapter.Fill(table);
                seats.DisplayMember = "DisplayName";
                seats.ValueMember = "SeatID";
                seats.DataSource = table;
                buy.Enabled = table.Rows.Count > 0;
                if (!buy.Enabled) priceLabel.Text = "No available seats in this event.";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                MessageBox.Show("Unable to load seats.");
            }
        }

        private sealed record Quote(decimal Price, decimal Discount, decimal Fee, int? PromoID)
        {
            public decimal Net => Price - Discount;
            public decimal Total => Net + Fee;
        }

        private void Buy_Click(object? sender, EventArgs e)
        {
            if (tiers.SelectedItem is not DataRowView tier) return;
            int tierID = Convert.ToInt32(tier["TierID"]);
            bool seated = Convert.ToBoolean(tier["IsSeated"]);
            int? seatID = null;
            if (seated)
            {
                if (seats.SelectedItem is not DataRowView seat) return;
                seatID = Convert.ToInt32(seat["SeatID"]);
            }
            string code = promo.Text.Trim();
            buy.Enabled = false;
            try
            {
                using var con = Database.GetConnection();
                con.Open();
                Quote preview = GetQuote(con, null, tierID, seatID, code);
                var confirm = MessageBox.Show(this,
                    $"Ticket: EGP {preview.Price:0.00}\nDiscount: EGP {preview.Discount:0.00}\n" +
                    $"Service fee: EGP {preview.Fee:0.00}\nTotal: EGP {preview.Total:0.00}\n\n" +
                    "Confirm demo purchase? No real payment will be collected.",
                    "Confirm purchase", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm != DialogResult.Yes) return;

                using var tx = con.BeginTransaction(IsolationLevel.Serializable);
                // Lock the event row to serialize purchases through this workflow.
                using (var gate = Command(con, tx, @"SELECT EventID FROM dbo.event WITH (UPDLOCK, HOLDLOCK)
                    WHERE EventID = @event;", ("@event", eventID)))
                    if (gate.ExecuteScalar() == null) throw new InvalidOperationException("Event is unavailable.");

                Quote current = GetQuote(con, tx, tierID, seatID, code);
                if (preview != current) throw new InvalidOperationException("Price or discount changed. Please review the total again.");
                if (current.PromoID.HasValue)
                {
                    using var usePromo = Command(con, tx, @"UPDATE dbo.promo_code SET UsageCount = UsageCount + 1
                        WHERE CodeID = @id AND UsageCount < UsageLimit AND ExpiryDate > SYSDATETIMEOFFSET();",
                        ("@id", current.PromoID.Value));
                    if (usePromo.ExecuteNonQuery() != 1) throw new InvalidOperationException("Promo code is no longer available.");
                }

                string barcode = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
                using var ticketCmd = Command(con, tx, @"INSERT dbo.ticket (TierID, SeatID, OwnerUserID, BarcodeHash)
                    VALUES (@tier, @seat, @buyer, @barcode); SELECT CONVERT(int, SCOPE_IDENTITY());",
                    ("@tier", tierID), ("@seat", (object?)seatID ?? DBNull.Value), ("@buyer", userID), ("@barcode", barcode));
                int ticketID = Convert.ToInt32(ticketCmd.ExecuteScalar());
                using var orderCmd = Command(con, tx, @"INSERT dbo.orders (BuyerUserID, TotalAmount, ServiceFee, PromoCodeID, PaymentStatus)
                    VALUES (@buyer, @total, @fee, @promo, 'Completed'); SELECT CONVERT(int, SCOPE_IDENTITY());",
                    ("@buyer", userID), ("@total", current.Total), ("@fee", current.Fee), ("@promo", (object?)current.PromoID ?? DBNull.Value));
                int orderID = Convert.ToInt32(orderCmd.ExecuteScalar());
                using var itemCmd = Command(con, tx, @"INSERT dbo.order_item (OrderID, TicketID, PurchasePrice, ItemType)
                    VALUES (@order, @ticket, @price, 'Primary');", ("@order", orderID), ("@ticket", ticketID), ("@price", current.Net));
                itemCmd.ExecuteNonQuery();
                tx.Commit();
                MessageBox.Show(this, "Ticket purchased successfully!\nTotal: EGP " + current.Total.ToString("0.00"), "ResaleTrust");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(this, ex.Message, "Booking");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                MessageBox.Show(this, "Purchase could not be completed. Refresh and try again.", "Booking");
            }
            finally
            {
                if (DialogResult != DialogResult.OK) LoadTiers();
            }
        }

        private Quote GetQuote(SqlConnection con, SqlTransaction? tx, int tierID, int? seatID, string code)
        {
            using (var account = Command(con, tx, @"SELECT UserID FROM dbo.users WHERE UserID = @buyer
                AND Role = 'Buyer' AND AccountStatus = 'Active';", ("@buyer", userID)))
                if (account.ExecuteScalar() == null) throw new InvalidOperationException("Your buyer account is not active.");

            decimal price;
            bool seated;
            int quota, capacity, venueID;
            using (var cmd = Command(con, tx, @"SELECT tt.FaceValue, tt.IsSeated, tt.QuantityQuota, e.VenueID, v.MaxCapacity
                FROM dbo.ticket_tier tt JOIN dbo.event e ON tt.EventID = e.EventID JOIN dbo.venue v ON v.VenueID = e.VenueID
                WHERE tt.TierID = @tier AND e.EventID = @event AND e.Status = 'Scheduled' AND e.StartTime > SYSDATETIMEOFFSET();",
                ("@tier", tierID), ("@event", eventID)))
            using (var reader = cmd.ExecuteReader())
            {
                if (!reader.Read()) throw new InvalidOperationException("This event or ticket type is no longer available.");
                price = reader.GetDecimal(0);
                seated = reader.GetBoolean(1);
                quota = reader.GetInt32(2);
                venueID = reader.GetInt32(3);
                capacity = reader.GetInt32(4);
            }
            using (var cmd = Command(con, tx, "SELECT COUNT(*) FROM dbo.ticket WHERE TierID = @tier;", ("@tier", tierID)))
                if (Convert.ToInt32(cmd.ExecuteScalar()) >= quota) throw new InvalidOperationException("This ticket type is sold out.");
            using (var cmd = Command(con, tx, @"SELECT COUNT(*) FROM dbo.ticket t JOIN dbo.ticket_tier tt ON t.TierID = tt.TierID
                WHERE tt.EventID = @event;", ("@event", eventID)))
                if (Convert.ToInt32(cmd.ExecuteScalar()) >= capacity) throw new InvalidOperationException("This event is sold out.");
            if (seated != seatID.HasValue) throw new InvalidOperationException("Please select a valid seat for this ticket type.");
            if (seatID.HasValue)
            {
                using var cmd = Command(con, tx, @"SELECT s.SeatID FROM dbo.seat s WHERE s.SeatID = @seat AND s.VenueID = @venue
                    AND s.IsOperational = 1 AND NOT EXISTS (SELECT 1 FROM dbo.ticket t JOIN dbo.ticket_tier tt ON t.TierID = tt.TierID
                    WHERE t.SeatID = s.SeatID AND tt.EventID = @event);",
                    ("@seat", seatID.Value), ("@venue", venueID), ("@event", eventID));
                if (cmd.ExecuteScalar() == null) throw new InvalidOperationException("This seat is no longer available.");
            }

            decimal discount = 0;
            int? promoID = null;
            if (code.Length > 0)
            {
                using var cmd = Command(con, tx, @"SELECT CodeID, DiscountPercent FROM dbo.promo_code
                    WHERE VoucherCode = @code AND EventID = @event AND ExpiryDate > SYSDATETIMEOFFSET() AND UsageCount < UsageLimit;",
                    ("@code", code), ("@event", eventID));
                using var reader = cmd.ExecuteReader();
                if (!reader.Read()) throw new InvalidOperationException("Promo code is invalid, expired, or used up.");
                promoID = reader.GetInt32(0);
                discount = Money(price * reader.GetDecimal(1) / 100m);
            }
            using var feeCmd = Command(con, tx, @"SELECT TOP (1) FeePercent FROM dbo.fee_setting
                WHERE SaleType = 'Primary' AND EffectiveDate <= SYSDATETIMEOFFSET() ORDER BY EffectiveDate DESC, FeeID DESC;");
            object? feeRate = feeCmd.ExecuteScalar();
            if (feeRate == null || feeRate == DBNull.Value) throw new InvalidOperationException("Primary sale fee has not been configured.");
            decimal fee = Money((price - discount) * Convert.ToDecimal(feeRate) / 100m);
            return new Quote(price, discount, fee, promoID);
        }

        private static decimal Money(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

        private static SqlCommand Command(SqlConnection con, SqlTransaction? tx, string sql,
            params (string Name, object Value)[] parameters)
        {
            var cmd = new SqlCommand(sql, con, tx);
            foreach (var p in parameters)
            {
                if (p.Value == DBNull.Value)
                    cmd.Parameters.Add(p.Name, SqlDbType.Int).Value = DBNull.Value;
                else
                    cmd.Parameters.AddWithValue(p.Name, p.Value);
            }
            return cmd;
        }
    }
}
