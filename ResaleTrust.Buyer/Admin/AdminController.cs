using System.Data;
using System.Globalization;

namespace ResaleTrust.Buyer.Admin
{
    public class AdminController
    {
        AdminDBManager dbMan;

        public AdminController()
        {
            dbMan = new AdminDBManager();
        }

        private string Q(string text)
        {
            return text.Replace("'", "''");
        }

        public DataTable? GetUserByEmail(string email)
        {
            string query = "SELECT UserID, FullName, PasswordHash, Role, AccountStatus " +
                           "FROM users " +
                           "WHERE Email = '" + Q(email) + "';";
            return dbMan.ExecuteReader(query);
        }

        public DataTable? GetAllUsers()
        {
            string query = "SELECT UserID, FullName, Email, Role, AccountStatus " +
                           "FROM users " +
                           "ORDER BY FullName;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable? GetUsersList()
        {
            string query = "SELECT UserID, FullName + ' (' + Email + ')' AS DisplayName " +
                           "FROM users " +
                           "ORDER BY FullName;";
            return dbMan.ExecuteReader(query);
        }

        public int SetAccountStatus(int userId, string status, int adminId)
        {
            string query = "UPDATE users SET AccountStatus = '" + Q(status) + "' " +
                           "WHERE UserID = " + userId + " AND UserID <> " + adminId + ";";
            return dbMan.ExecuteNonQuery(query);
        }

        public DataTable? GetMarkupViolations()
        {
            string query = "SELECT rl.ListingID, e.Title AS Event, tt.TierName AS Tier, tt.FaceValue, tt.MaxMarkupPercent, rl.AskingPrice, rl.ListingStatus " +
                           "FROM resale_listing rl " +
                           "INNER JOIN ticket t ON rl.TicketID = t.TicketID " +
                           "INNER JOIN ticket_tier tt ON t.TierID = tt.TierID " +
                           "INNER JOIN event e ON tt.EventID = e.EventID " +
                           "WHERE rl.ListingStatus IN ('Active', 'Flagged') " +
                           "AND rl.AskingPrice > tt.FaceValue * (1 + tt.MaxMarkupPercent / 100.0) " +
                           "ORDER BY rl.ListingID;";
            return dbMan.ExecuteReader(query);
        }

        public int FlagListing(int listingId)
        {
            string query = "UPDATE resale_listing SET ListingStatus = 'Flagged' " +
                           "WHERE ListingID = " + listingId + " AND ListingStatus = 'Active';";
            return dbMan.ExecuteNonQuery(query);
        }

        public int CountUsersByEmail(string email)
        {
            string query = "SELECT COUNT(*) FROM users WHERE Email = '" + Q(email) + "';";
            return Convert.ToInt32(dbMan.ExecuteScalar(query));
        }

        public int CreateUser(string fullName, string email, string passwordHash, string role)
        {
            string query = "INSERT INTO users (Email, PasswordHash, FullName, Role) " +
                           "VALUES ('" + Q(email) + "', '" + passwordHash + "', '" + Q(fullName) + "', '" + Q(role) + "');";
            return dbMan.ExecuteNonQuery(query);
        }

        public DataTable? GetAllEvents()
        {
            string query = "SELECT EventID, Title + ' (' + CONVERT(VARCHAR(10), StartTime, 120) + ')' AS DisplayName " +
                           "FROM event " +
                           "ORDER BY StartTime DESC;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable? GetBuyers()
        {
            string query = "SELECT UserID, FullName + ' (' + Email + ')' AS DisplayName " +
                           "FROM users " +
                           "WHERE Role = 'Buyer' " +
                           "ORDER BY FullName;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable? GetTicketsByEvent(int eventId)
        {
            string query = "SELECT t.TicketID, t.OwnerUserID, u.FullName AS Owner, tt.TierName AS Tier, " +
                           "s.SectionName AS Section, s.RowLabel AS [Row], s.SeatNumber AS Seat, t.BarcodeVersion " +
                           "FROM ticket t " +
                           "INNER JOIN users u ON t.OwnerUserID = u.UserID " +
                           "INNER JOIN ticket_tier tt ON t.TierID = tt.TierID " +
                           "LEFT OUTER JOIN seat s ON t.SeatID = s.SeatID " +
                           "WHERE tt.EventID = " + eventId + " " +
                           "ORDER BY u.FullName;";
            return dbMan.ExecuteReader(query);
        }

        public int ReissueBarcode(int ticketId, string newHash)
        {
            string query = "UPDATE ticket SET BarcodeHash = '" + newHash + "', BarcodeVersion = BarcodeVersion + 1 " +
                           "WHERE TicketID = " + ticketId + ";";
            return dbMan.ExecuteNonQuery(query);
        }

        public int TransferTicket(int ticketId, int newOwnerId)
        {
            string query = "UPDATE ticket SET OwnerUserID = " + newOwnerId + " " +
                           "WHERE TicketID = " + ticketId + ";";
            return dbMan.ExecuteNonQuery(query);
        }

        public int CancelTicketListings(int ticketId)
        {
            string query = "UPDATE resale_listing SET ListingStatus = 'Cancelled' " +
                           "WHERE TicketID = " + ticketId + " AND ListingStatus = 'Active';";
            return dbMan.ExecuteNonQuery(query);
        }

        public DataTable? GetOrderSummary()
        {
            string query = "SELECT PaymentStatus, COUNT(*) AS Orders, SUM(TotalAmount) AS TotalAmount, " +
                           "SUM(ServiceFee) AS ServiceFees, SUM(RefundAmount) AS Refunded " +
                           "FROM orders " +
                           "GROUP BY PaymentStatus;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable? GetRevenueByEvent()
        {
            string query = "SELECT e.Title, COUNT(oi.OrderItemID) AS TicketsSold, SUM(oi.PurchasePrice) AS Revenue " +
                           "FROM event e " +
                           "INNER JOIN ticket_tier tt ON tt.EventID = e.EventID " +
                           "INNER JOIN ticket t ON t.TierID = tt.TierID " +
                           "INNER JOIN order_item oi ON oi.TicketID = t.TicketID " +
                           "WHERE oi.ItemType = 'Primary' " +
                           "GROUP BY e.EventID, e.Title " +
                           "ORDER BY Revenue DESC;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable? GetOpenDisputes()
        {
            string query = "SELECT d.DisputeID, u.FullName AS RaisedBy, o.TotalAmount AS OrderTotal, d.Reason, d.Status " +
                           "FROM dispute d " +
                           "INNER JOIN users u ON d.RaisedByUserID = u.UserID " +
                           "INNER JOIN orders o ON d.OrderID = o.OrderID " +
                           "WHERE d.Status IN ('Open', 'UnderReview') " +
                           "ORDER BY d.DisputeID;";
            return dbMan.ExecuteReader(query);
        }

        public int MarkUnderReview(int disputeId)
        {
            string query = "UPDATE dispute SET Status = 'UnderReview' " +
                           "WHERE DisputeID = " + disputeId + " AND Status = 'Open';";
            return dbMan.ExecuteNonQuery(query);
        }

        public int CloseDispute(int disputeId, string status, int adminId, string outcome, string resolvedDate)
        {
            string query = "UPDATE dispute SET Status = '" + Q(status) + "', ResolvedByAdminID = " + adminId + ", " +
                           "Outcome = '" + Q(outcome) + "', ResolvedDate = '" + resolvedDate + "' " +
                           "WHERE DisputeID = " + disputeId + " AND Status IN ('Open', 'UnderReview');";
            return dbMan.ExecuteNonQuery(query);
        }

        public DataTable? GetFeeHistory()
        {
            string query = "SELECT f.SaleType, f.FeePercent, f.EffectiveDate, u.FullName AS SetBy " +
                           "FROM fee_setting f " +
                           "INNER JOIN users u ON f.SetByAdminID = u.UserID " +
                           "ORDER BY f.EffectiveDate DESC;";
            return dbMan.ExecuteReader(query);
        }

        public int AddFee(string saleType, decimal feePercent, int adminId)
        {
            string query = "INSERT INTO fee_setting (SaleType, FeePercent, SetByAdminID) " +
                           "VALUES ('" + Q(saleType) + "', " + feePercent.ToString(CultureInfo.InvariantCulture) + ", " + adminId + ");";
            return dbMan.ExecuteNonQuery(query);
        }

        public string GetPasswordHash(int userId)
        {
            string query = "SELECT PasswordHash FROM users WHERE UserID = " + userId + ";";
            object? result = dbMan.ExecuteScalar(query);
            if (result == null)
                return "";
            return result.ToString()!;
        }

        public int UpdatePassword(int userId, string newHash)
        {
            string query = "UPDATE users SET PasswordHash = '" + newHash + "' WHERE UserID = " + userId + ";";
            return dbMan.ExecuteNonQuery(query);
        }

        public void TerminateConnection()
        {
            dbMan.CloseConnection();
        }
    }
}
