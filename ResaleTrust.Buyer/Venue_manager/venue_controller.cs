using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Windows.Forms;

namespace ResaleTrust.Buyer.Venue_manager
{
    public class venue_controller
    {
        DBManager dbMan;

        public venue_controller()
        {
            dbMan = new DBManager();
        }

        // ====================================================================
        // 1. VENUE DASHBOARD & LOOKUPS
        // ====================================================================
        public DataTable GetVenuesByManager(int managerId)
        {
            string query = "SELECT VenueID, Name, StreetAddress, MaxCapacity, GateCount " +
                           "FROM venue " +
                           "WHERE ManagerID = " + managerId + " " +
                           "ORDER BY VenueID DESC;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable GetEventsForManagerVenues(int managerId)
        {
            string query = "SELECT e.EventID, e.Title + ' (' + v.Name + ')' AS DisplayTitle, e.Status, v.GateCount " +
                           "FROM event e " +
                           "INNER JOIN venue v ON e.VenueID = v.VenueID " +
                           "WHERE v.ManagerID = " + managerId + " " +
                           "ORDER BY e.StartTime DESC;";
            return dbMan.ExecuteReader(query);
        }

        // ====================================================================
        // 2. CONFIGURE VENUE & SEATING SCHEMA
        // ====================================================================
        public int CreateVenue(string name, string address, int maxCapacity, int gateCount, int managerId)
        {
            string query = "INSERT INTO venue (Name, StreetAddress, MaxCapacity, GateCount, ManagerID) " +
                           "OUTPUT INSERTED.VenueID " +
                           "VALUES ('" + name + "', '" + address + "', " + maxCapacity + ", " + gateCount + ", " + managerId + ");";
            return (int)dbMan.ExecuteScalar(query);
        }

        public int InsertSeat(int venueId, string sectionName, string floorLevel, string entryGate, string rowLabel, string seatNumber)
        {
            string query = "INSERT INTO seat (VenueID, SectionName, FloorLevel, EntryGate, RowLabel, SeatNumber, IsOperational) " +
                           "VALUES (" + venueId + ", '" + sectionName + "', '" + floorLevel + "', '" + entryGate + "', '" + rowLabel + "', '" + seatNumber + "', 1);";
            return dbMan.ExecuteNonQuery(query);
        }

        public int BulkAddSeats(int venueId, string sectionName, string floorLevel, string entryGate, int rowCount, int seatsPerRow)
        {
            int insertedCount = 0;

            for (int r = 0; r < rowCount; r++)
            {
                string rowLabel = GetRowLabel(r);
                for (int s = 1; s <= seatsPerRow; s++)
                {
                    insertedCount += InsertSeat(venueId, sectionName, floorLevel, entryGate, rowLabel, s.ToString());
                }
            }

            return insertedCount;
        }

        private string GetRowLabel(int index)
        {
            string label = "";
            while (index >= 0)
            {
                label = (char)('A' + (index % 26)) + label;
                index = (index / 26) - 1;
            }
            return label;
        }

        // ====================================================================
        // 3. SEAT MAINTENANCE (MARK DAMAGED SEATING)
        // ====================================================================
        public DataTable GetSeatsByVenue(int venueId)
        {
            string query = "SELECT SeatID, SectionName, FloorLevel, EntryGate, RowLabel, SeatNumber, IsOperational " +
                           "FROM seat " +
                           "WHERE VenueID = " + venueId + " " +
                           "ORDER BY SectionName, RowLabel, LEN(SeatNumber), SeatNumber;";
            return dbMan.ExecuteReader(query);
        }

        public int UpdateSeatOperationalStatus(int seatId, bool isOperational)
        {
            int bitVal = isOperational ? 1 : 0;
            string query = "UPDATE seat SET IsOperational = " + bitVal + " WHERE SeatID = " + seatId + ";";
            return dbMan.ExecuteNonQuery(query);
        }

        // ====================================================================
        // 4. GATE CHECK-IN & THROUGHPUT MONITOR
        // ====================================================================
        public DataTable GetTicketByBarcode(string barcodeHash)
        {
            string query = "SELECT t.TicketID, e.EventID, e.Status AS EventStatus, u.FullName AS OwnerName, " +
                           "tt.TierName, s.SectionName, s.RowLabel, s.SeatNumber, " +
                           "ci.CheckInID, ci.CheckInTime, ci.GateNumber AS CheckedInGate " +
                           "FROM ticket t " +
                           "INNER JOIN ticket_tier tt ON t.TierID = tt.TierID " +
                           "INNER JOIN event e ON tt.EventID = e.EventID " +
                           "INNER JOIN users u ON t.OwnerUserID = u.UserID " +
                           "LEFT OUTER JOIN seat s ON t.SeatID = s.SeatID " +
                           "LEFT OUTER JOIN check_in ci ON t.TicketID = ci.TicketID " +
                           "WHERE t.BarcodeHash = '" + barcodeHash + "';";
            return dbMan.ExecuteReader(query);
        }

        public int InsertCheckIn(int ticketId, string gateNumber, int managerId)
        {
            string query = "INSERT INTO check_in (TicketID, GateNumber, ValidatedBy) " +
                           "VALUES (" + ticketId + ", '" + gateNumber + "', " + managerId + ");";
            return dbMan.ExecuteNonQuery(query);
        }

        public (bool Success, string Message) ValidateAndCheckIn(int eventId, string barcodeHash, string gateNumber, int managerId)
        {
            DataTable dt = GetTicketByBarcode(barcodeHash);

            if (dt == null || dt.Rows.Count == 0)
                return (false, "INVALID BARCODE: Ticket not found.");

            DataRow row = dt.Rows[0];

            if (Convert.ToInt32(row["EventID"]) != eventId)
                return (false, "WRONG EVENT: Ticket belongs to a different concert.");

            if (row["EventStatus"].ToString() == "Cancelled")
                return (false, "REJECTED: This event has been cancelled.");

            if (row["CheckInID"] != DBNull.Value)
            {
                DateTimeOffset time = ((DateTimeOffset)row["CheckInTime"]).ToLocalTime();
                string prevGate = row["CheckedInGate"].ToString();
                return (false, "ALREADY SCANNED at Gate " + prevGate + " (" + time.ToString("g") + ").");
            }

            int ticketId = Convert.ToInt32(row["TicketID"]);
            string owner = row["OwnerName"].ToString();
            string tier = row["TierName"].ToString();
            string seatInfo = row["SeatNumber"] == DBNull.Value
                ? "General Admission"
                : "Sec " + row["SectionName"] + " Row " + row["RowLabel"] + " Seat " + row["SeatNumber"];

            int inserted = InsertCheckIn(ticketId, gateNumber, managerId);
            if (inserted <= 0)
                return (false, "ERROR: Could not record check-in in database.");

            return (true, "VALID — Checked In: " + owner + " | " + tier + " (" + seatInfo + ")");
        }

        public DataTable GetGateThroughput(int eventId)
        {
            string query = "SELECT ci.GateNumber, COUNT(*) AS TotalScans, " +
                           "MIN(ci.CheckInTime) AS FirstScan, MAX(ci.CheckInTime) AS LastScan " +
                           "FROM check_in ci " +
                           "INNER JOIN ticket t ON ci.TicketID = t.TicketID " +
                           "INNER JOIN ticket_tier tt ON t.TierID = tt.TierID " +
                           "WHERE tt.EventID = " + eventId + " " +
                           "GROUP BY ci.GateNumber " +
                           "ORDER BY ci.GateNumber;";
            return dbMan.ExecuteReader(query);
        }

        public void TerminateConnection()
        {
            dbMan.CloseConnection();
        }
    }
}