using System;
using System.Data;

namespace resaletryst.Admin
{
    public class Controller
    {
        DBManager dbMan;

        public Controller()
        {
            dbMan = new DBManager();
        }

        public void TerminateConnection()
        {
            dbMan.CloseConnection();
        }

        // 1. Account Access (Login & Change Password)
        public DataTable AdminLogin(string email)
        {
            string query = "SELECT UserID, FullName, Email, PasswordHash, Role, AccountStatus " +
                           "FROM users " +
                           "WHERE Email = '" + email + "' AND Role = 'Admin';";
            return dbMan.ExecuteReader(query);
        }

        public int ChangeAdminPassword(int adminId, string newPasswordHash)
        {
            string query = "UPDATE users SET PasswordHash = '" + newPasswordHash + "' " +
                           "WHERE UserID = " + adminId + ";";
            return dbMan.ExecuteNonQuery(query);
        }

        // 2. Moderate User Profiles
        public DataTable SelectAllUsers()
        {
            string query = "SELECT UserID, FullName, Email, Role, AccountStatus FROM users;";
            return dbMan.ExecuteReader(query);
        }

        public int UpdateUserStatus(int userId, string newStatus)
        {
            string query = "UPDATE users SET AccountStatus = '" + newStatus + "' " +
                           "WHERE UserID = " + userId + ";";
            return dbMan.ExecuteNonQuery(query);
        }

        // 3 & 4. Create Admin, Organizer, and Venue Manager Accounts
        public int CreateStaffAccount(string fullName, string email, string passwordHash, string role)
        {
            string query = "INSERT INTO users (Email, PasswordHash, FullName, Role, AccountStatus) " +
                           "VALUES ('" + email + "', '" + passwordHash + "', '" + fullName + "', '" + role + "', 'Active');";
            return dbMan.ExecuteNonQuery(query);
        }

        // 5. Audit Markup Violations
        public DataTable SelectMarkupViolations()
        {
            string query = "SELECT RL.ListingID, RL.TicketID, U.FullName AS SellerName, " +
                           "TT.FaceValue, TT.MaxMarkupPercent, " +
                           "(TT.FaceValue * (1 + TT.MaxMarkupPercent / 100.0)) AS MaxAllowedPrice, " +
                           "RL.AskingPrice, RL.ListingStatus " +
                           "FROM resale_listing RL, ticket T, ticket_tier TT, users U " +
                           "WHERE RL.TicketID = T.TicketID " +
                           "AND T.TierID = TT.TierID " +
                           "AND RL.SellerUserID = U.UserID " +
                           "AND RL.AskingPrice > (TT.FaceValue * (1 + TT.MaxMarkupPercent / 100.0));";
            return dbMan.ExecuteReader(query);
        }

        // 6. Reissue Ticket Barcode
        public DataTable SelectAllTickets()
        {
            string query = "SELECT T.TicketID, U.FullName AS OwnerName, E.Title AS EventTitle, " +
                           "T.BarcodeHash, T.BarcodeVersion " +
                           "FROM ticket T, users U, ticket_tier TT, event E " +
                           "WHERE T.OwnerUserID = U.UserID AND T.TierID = TT.TierID AND TT.EventID = E.EventID;";
            return dbMan.ExecuteReader(query);
        }

        public int ReissueTicketBarcode(int ticketId, string newBarcodeHash)
        {
            string query = "UPDATE ticket " +
                           "SET BarcodeHash = '" + newBarcodeHash + "', BarcodeVersion = BarcodeVersion + 1 " +
                           "WHERE TicketID = " + ticketId + ";";
            return dbMan.ExecuteNonQuery(query);
        }

        // 7. Export Financial Summaries
        public DataTable GetFinancialSummary(string startDate, string endDate)
        {
            string query = "SELECT COUNT(OrderID) AS TotalOrders, " +
                           "ISNULL(SUM(TotalAmount), 0) AS GrossSales, " +
                           "ISNULL(SUM(ServiceFee), 0) AS TotalPlatformFees " +
                           "FROM orders " +
                           "WHERE Timestamp BETWEEN '" + startDate + "' AND '" + endDate + "';";
            return dbMan.ExecuteReader(query);
        }

        public double GetTotalRefunds(string startDate, string endDate)
        {
            string query = "SELECT ISNULL(SUM(RefundAmount), 0) FROM orders " +
                           "WHERE RefundDate BETWEEN '" + startDate + "' AND '" + endDate + "';";
            object res = dbMan.ExecuteScalar(query);
            return Convert.ToDouble(res);
        }

        // 8. Resolve Transaction Disputes
        public DataTable SelectOpenDisputes()
        {
            string query = "SELECT D.DisputeID, D.OrderID, U.FullName AS RaisedBy, D.Reason, D.Status, O.TotalAmount " +
                           "FROM dispute D, users U, orders O " +
                           "WHERE D.RaisedByUserID = U.UserID AND D.OrderID = O.OrderID AND D.Status = 'Open';";
            return dbMan.ExecuteReader(query);
        }

        public int ResolveDispute(int disputeId, int orderId, int adminId, string outcome, string escrowAction)
        {
            string q1 = "UPDATE dispute SET Status = 'Resolved', ResolvedByAdminID = " + adminId + ", " +
                        "Outcome = '" + outcome + "', ResolvedDate = SYSDATETIMEOFFSET() " +
                        "WHERE DisputeID = " + disputeId + ";";
            int r1 = dbMan.ExecuteNonQuery(q1);

            string q2 = "UPDATE orders SET EscrowStatus = '" + escrowAction + "' " +
                        "WHERE OrderID = " + orderId + ";";
            dbMan.ExecuteNonQuery(q2);

            return r1;
        }

        // 9. Transfer Ticket Ownership
        public int AdminTransferTicket(int ticketId, int newOwnerId, int adminId, string newBarcodeHash)
        {
            string qUpdate = "UPDATE ticket SET OwnerUserID = " + newOwnerId + ", " +
                             "BarcodeHash = '" + newBarcodeHash + "', BarcodeVersion = BarcodeVersion + 1 " +
                             "WHERE TicketID = " + ticketId + ";";
            return dbMan.ExecuteNonQuery(qUpdate);
        }

        // 10. View Ticket History
        public DataTable SelectTransferHistory(int ticketId)
        {
            string query = "SELECT RL.ListingID, RL.TicketID, U1.FullName AS Seller, U2.FullName AS Buyer, " +
                           "RL.AskingPrice, RL.ListingStatus, RL.ListedDate, RL.SoldDate " +
                           "FROM resale_listing RL " +
                           "JOIN users U1 ON RL.SellerUserID = U1.UserID " +
                           "LEFT JOIN users U2 ON RL.BuyerUserID = U2.UserID " +
                           "WHERE RL.TicketID = " + ticketId + ";";
            return dbMan.ExecuteReader(query);
        }

        // 11. Configure Platform Fees
        public DataTable SelectFeeSettings()
        {
            string query = "SELECT FeeID, SaleType, FeePercent, EffectiveDate, SetByAdminID FROM fee_setting;";
            return dbMan.ExecuteReader(query);
        }

        public int UpdatePlatformFee(string saleType, double newPercent, int adminId)
        {
            string query = "UPDATE fee_setting SET FeePercent = " + newPercent + ", " +
                           "EffectiveDate = SYSDATETIMEOFFSET(), SetByAdminID = " + adminId + " " +
                           "WHERE SaleType = '" + saleType + "';";
            return dbMan.ExecuteNonQuery(query);
        }
    }
}