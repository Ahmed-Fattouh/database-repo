using System.Data;

namespace ResaleTrust.Buyer.Organizer
{
    // The Controller builds the SQL text and calls the DBManager (Lab 4).
    public class OrganizerController
    {
        OrganizerDBManager dbMan;

        public OrganizerController()
        {
            dbMan = new OrganizerDBManager();
        }

        // ---------- Login ----------
        // Gets the user row with this email (null if the email does not exist)
        public DataTable? GetUserByEmail(string email)
        {
            string query = "SELECT UserID, FullName, PasswordHash, Role, AccountStatus " +
                           "FROM users " +
                           "WHERE Email = '" + email.Replace("'", "''") + "';";
            return dbMan.ExecuteReader(query);
        }

        public void TerminateConnection()
        {
            dbMan.CloseConnection();
        }

        // The 8 functions will be added here one by one:
        // CreateEvent, DefineTier, UpdateSchedule, IssuePromo,
        // CancelEvent, GetReviews, GetSalesReport
    }
}
