using System.Data;
using System.Globalization;

namespace ResaleTrust.Buyer.Organizer
{
    public class OrganizerController
    {
        OrganizerDBManager dbMan;

        public OrganizerController()
        {
            dbMan = new OrganizerDBManager();
        }

        // bnegeeb el user bel email, law el email mesh mawgood byrga3 null
        public DataTable? GetUserByEmail(string email)
        {
            string query = "SELECT UserID, FullName, PasswordHash, Role, AccountStatus " +
                           "FROM users " +
                           "WHERE Email = '" + email.Replace("'", "''") + "';";
            return dbMan.ExecuteReader(query);
        }

        // bt3'ayar kol ' le '' 3shan law el esm feh ' (zay O'Brien) el query mayetkasarsh
        private string Q(string text)
        {
            return text.Replace("'", "''");
        }

        // el combobox hay3red el Name bas, w el VenueID mestakhbi gowah
        public DataTable? GetVenues()
        {
            string query = "SELECT VenueID, Name FROM venue ORDER BY Name;";
            return dbMan.ExecuteReader(query);
        }

        public int CreateEvent(string title, string artist, string genre,
                               string startTime, int venueId, int organizerId)
        {
            // el Genre ekhtyari: law fadi bnektb NULL bdal ma nektb ''
            string genreValue;
            if (genre == "")
                genreValue = "NULL";
            else
                genreValue = "'" + Q(genre) + "'";

            string query = "INSERT INTO event (Title, ArtistName, Genre, StartTime, Status, VenueID, OrganizerID) " +
                           "VALUES ('" + Q(title) + "', '" + Q(artist) + "', " + genreValue + ", '" +
                           startTime + "', 'Scheduled', " + venueId + ", " + organizerId + ");";
            return dbMan.ExecuteNonQuery(query);
        }

        // INNER JOIN 3shan negeeb esm el venue, w WHERE OrganizerID 3shan ne3red events el organizer da bas
        public DataTable? GetMyEvents(int organizerId)
        {
            string query = "SELECT e.Title, e.ArtistName, e.Genre, e.StartTime, e.Status, v.Name AS Venue " +
                           "FROM event e " +
                           "INNER JOIN venue v ON e.VenueID = v.VenueID " +
                           "WHERE e.OrganizerID = " + organizerId + " " +
                           "ORDER BY e.StartTime DESC;";
            return dbMan.ExecuteReader(query);
        }

        // CONVERT(VARCHAR(10), StartTime, 120) bt5ally el tarikh yzhar yyyy-mm-dd, w IN bt5ally el events el Scheduled aw Postponed bas
        public DataTable? GetOpenEvents(int organizerId)
        {
            string query = "SELECT EventID, Title + ' (' + CONVERT(VARCHAR(10), StartTime, 120) + ')' AS DisplayName " +
                           "FROM event " +
                           "WHERE OrganizerID = " + organizerId + " AND Status IN ('Scheduled', 'Postponed') " +
                           "ORDER BY StartTime;";
            return dbMan.ExecuteReader(query);
        }

        public int CreateTier(int eventId, string tierName, decimal faceValue,
                              int quota, decimal maxMarkup, bool isSeated)
        {
            // el IsSeated fel database bit: 1 = aywa, 0 = la
            int seated = 0;
            if (isSeated)
                seated = 1;

            string query = "INSERT INTO ticket_tier (EventID, TierName, FaceValue, QuantityQuota, MaxMarkupPercent, IsSeated) " +
                           "VALUES (" + eventId + ", '" + Q(tierName) + "', " +
                           // InvariantCulture 3shan el raqam yet3'ayar b nokta (10.5) mesh b fasla fa el SQL yefhamo
                           faceValue.ToString(CultureInfo.InvariantCulture) + ", " + quota + ", " +
                           maxMarkup.ToString(CultureInfo.InvariantCulture) + ", " + seated + ");";
            return dbMan.ExecuteNonQuery(query);
        }

        public DataTable? GetTiersByEvent(int eventId)
        {
            string query = "SELECT TierName, FaceValue, QuantityQuota, MaxMarkupPercent, IsSeated " +
                           "FROM ticket_tier " +
                           "WHERE EventID = " + eventId + " " +
                           "ORDER BY FaceValue;";
            return dbMan.ExecuteReader(query);
        }

        public int UpdateSchedule(int eventId, int organizerId, string startTime, string status)
        {
            // UPDATE ... SET ... WHERE: el WHERE lazem yeb2a feh OrganizerID 3shan ma3'ayarsh event ghayr bta3y
            string query = "UPDATE event " +
                           "SET StartTime = '" + startTime + "', Status = '" + Q(status) + "' " +
                           "WHERE EventID = " + eventId + " AND OrganizerID = " + organizerId + ";";
            return dbMan.ExecuteNonQuery(query);
        }

        public DataTable? GetAllMyEvents(int organizerId)
        {
            string query = "SELECT EventID, Title + ' (' + CONVERT(VARCHAR(10), StartTime, 120) + ')' AS DisplayName " +
                           "FROM event " +
                           "WHERE OrganizerID = " + organizerId + " " +
                           "ORDER BY StartTime DESC;";
            return dbMan.ExecuteReader(query);
        }

        public int CountPromoByCode(string code)
        {
            // COUNT bterga3 value wa7da fa bnesta5dem ExecuteScalar, w bn7awelha le int
            string query = "SELECT COUNT(*) FROM promo_code WHERE VoucherCode = '" + Q(code) + "';";
            return Convert.ToInt32(dbMan.ExecuteScalar(query));
        }

        public int CreatePromo(int eventId, string code, decimal discount, string expiry, int usageLimit)
        {
            string query = "INSERT INTO promo_code (EventID, VoucherCode, DiscountPercent, ExpiryDate, UsageLimit) " +
                           "VALUES (" + eventId + ", '" + Q(code) + "', " +
                           discount.ToString(CultureInfo.InvariantCulture) + ", '" + expiry + "', " + usageLimit + ");";
            return dbMan.ExecuteNonQuery(query);
        }

        public DataTable? GetPromosByEvent(int eventId)
        {
            string query = "SELECT VoucherCode, DiscountPercent, ExpiryDate, UsageLimit, UsageCount " +
                           "FROM promo_code " +
                           "WHERE EventID = " + eventId + " " +
                           "ORDER BY ExpiryDate DESC;";
            return dbMan.ExecuteReader(query);
        }

        public int CancelEvent(int eventId, int organizerId)
        {
            string query = "UPDATE event SET Status = 'Cancelled' " +
                           "WHERE EventID = " + eventId + " AND OrganizerID = " + organizerId + ";";
            return dbMan.ExecuteNonQuery(query);
        }

        public DataTable? GetReviewsByEvent(int eventId)
        {
            // JOIN ma3 users 3shan nezhar esm el user mesh el ID
            string query = "SELECT u.FullName AS Reviewer, r.Rating, r.Comment, r.ReviewDate " +
                           "FROM review r " +
                           "INNER JOIN users u ON r.UserID = u.UserID " +
                           "WHERE r.EventID = " + eventId + " " +
                           "ORDER BY r.ReviewDate DESC;";
            return dbMan.ExecuteReader(query);
        }

        public object? GetAverageRating(int eventId)
        {
            // Rating * 1.0 3shan el AVG ma yetqarrabsh le raqam sa7ee7 (zay 4 bdal 4.5)
            string query = "SELECT AVG(Rating * 1.0) FROM review WHERE EventID = " + eventId + ";";
            return dbMan.ExecuteScalar(query);
        }

        public DataTable? GetSalesByEvent(int organizerId)
        {
            // 4 gadawel metwasleen b INNER JOIN, GROUP BY 3shan COUNT w SUM yetsabo le kol event
            // ItemType = 'Primary' ya3ny el beya3 el awal (mesh el resale)
            string query = "SELECT e.Title, COUNT(oi.OrderItemID) AS TicketsSold, SUM(oi.PurchasePrice) AS Revenue " +
                           "FROM event e " +
                           "INNER JOIN ticket_tier tt ON tt.EventID = e.EventID " +
                           "INNER JOIN ticket t ON t.TierID = tt.TierID " +
                           "INNER JOIN order_item oi ON oi.TicketID = t.TicketID " +
                           "WHERE e.OrganizerID = " + organizerId + " AND oi.ItemType = 'Primary' " +
                           "GROUP BY e.EventID, e.Title " +
                           "ORDER BY Revenue DESC;";
            return dbMan.ExecuteReader(query);
        }

        public object? GetTotalRevenue(int organizerId)
        {
            string query = "SELECT SUM(oi.PurchasePrice) " +
                           "FROM event e " +
                           "INNER JOIN ticket_tier tt ON tt.EventID = e.EventID " +
                           "INNER JOIN ticket t ON t.TierID = tt.TierID " +
                           "INNER JOIN order_item oi ON oi.TicketID = t.TicketID " +
                           "WHERE e.OrganizerID = " + organizerId + " AND oi.ItemType = 'Primary';";
            return dbMan.ExecuteScalar(query);
        }

        public DataTable? GetTierSales(int eventId)
        {
            // LEFT OUTER JOIN 3shan el tier yzhar 7atta law mafesh tickets etba3at (TicketsSold = 0)
            string query = "SELECT tt.TierName, tt.FaceValue, tt.QuantityQuota, COUNT(t.TicketID) AS TicketsSold " +
                           "FROM ticket_tier tt " +
                           "LEFT OUTER JOIN ticket t ON t.TierID = tt.TierID " +
                           "WHERE tt.EventID = " + eventId + " " +
                           "GROUP BY tt.TierID, tt.TierName, tt.FaceValue, tt.QuantityQuota " +
                           "ORDER BY tt.FaceValue;";
            return dbMan.ExecuteReader(query);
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
            // bnektb el hash fel database, mesh el password nafso
            string query = "UPDATE users SET PasswordHash = '" + newHash + "' WHERE UserID = " + userId + ";";
            return dbMan.ExecuteNonQuery(query);
        }

        public string GetEventTitle(int eventId)
        {
            string query = "SELECT Title FROM event WHERE EventID = " + eventId + ";";
            object? result = dbMan.ExecuteScalar(query);
            if (result == null)
                return "";
            return result.ToString()!;
        }

        public DataTable? GetTicketOwners(int eventId)
        {
            // DISTINCT 3shan el user elly 3ando aktar men ticket yege mara wa7da bas
            string query = "SELECT DISTINCT t.OwnerUserID " +
                           "FROM ticket t " +
                           "INNER JOIN ticket_tier tt ON t.TierID = tt.TierID " +
                           "WHERE tt.EventID = " + eventId + ";";
            return dbMan.ExecuteReader(query);
        }

        public int AddNotification(int userId, int eventId, string message)
        {
            string query = "INSERT INTO notification (UserID, EventID, Message) " +
                           "VALUES (" + userId + ", " + eventId + ", '" + Q(message) + "');";
            return dbMan.ExecuteNonQuery(query);
        }

        public int RefundEventOrders(int eventId, string refundDate)
        {
            // 3 nested queries gowa ba3d: tiers bta3t el event -> tickets bta3etha -> orders elly feha el tickets de
            // RefundAmount = TotalAmount ya3ny nerga3 el flous kolaha
            string query = "UPDATE orders " +
                           "SET PaymentStatus = 'Refunded', RefundAmount = TotalAmount, RefundDate = '" + refundDate + "' " +
                           "WHERE PaymentStatus = 'Completed' AND OrderID IN " +
                           "(SELECT oi.OrderID FROM order_item oi WHERE oi.TicketID IN " +
                           "(SELECT t.TicketID FROM ticket t WHERE t.TierID IN " +
                           "(SELECT tt.TierID FROM ticket_tier tt WHERE tt.EventID = " + eventId + ")));";
            return dbMan.ExecuteNonQuery(query);
        }

        public int CancelEventListings(int eventId)
        {
            // el tickets bta3t el event el malghy matetbash tany fel resale
            string query = "UPDATE resale_listing SET ListingStatus = 'Cancelled' " +
                           "WHERE ListingStatus = 'Active' AND TicketID IN " +
                           "(SELECT t.TicketID FROM ticket t WHERE t.TierID IN " +
                           "(SELECT tt.TierID FROM ticket_tier tt WHERE tt.EventID = " + eventId + "));";
            return dbMan.ExecuteNonQuery(query);
        }

        public void NotifyTicketHolders(int eventId, string message)
        {
            DataTable? owners = GetTicketOwners(eventId);
            if (owners == null)
                return;
            foreach (DataRow row in owners.Rows)
            {
                int userId = Convert.ToInt32(row["OwnerUserID"]);
                AddNotification(userId, eventId, message);
            }
        }

        public void TerminateConnection()
        {
            dbMan.CloseConnection();
        }

    }
}
