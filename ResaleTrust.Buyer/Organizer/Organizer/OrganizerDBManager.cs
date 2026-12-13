using Microsoft.Data.SqlClient;
using System.Data;

namespace ResaleTrust.Buyer.Organizer
{
    // Same idea as DBManager in Lab 4: one class talks to SQL Server.
    // The connection string comes from Database.cs, so there is only ONE place to change it.
    public class OrganizerDBManager
    {
        SqlConnection myConnection;

        public OrganizerDBManager()
        {
            myConnection = Database.GetConnection();
            try
            {
                myConnection.Open();
            }
            catch (Exception)
            {
                MessageBox.Show("Cannot connect to the database");
            }
        }

        // INSERT, UPDATE, DELETE: returns the number of rows affected (0 = failed)
        public int ExecuteNonQuery(string query)
        {
            try
            {
                SqlCommand myCommand = new SqlCommand(query, myConnection);
                return myCommand.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return 0;
            }
        }

        // SELECT that returns a table: returns a DataTable, or null if no rows
        public DataTable? ExecuteReader(string query)
        {
            try
            {
                SqlCommand myCommand = new SqlCommand(query, myConnection);
                SqlDataReader reader = myCommand.ExecuteReader();
                if (reader.HasRows)
                {
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    reader.Close();
                    return dt;
                }
                else
                {
                    reader.Close();
                    return null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return null;
            }
        }

        // SELECT that returns ONE value (like COUNT): you must cast it
        public object? ExecuteScalar(string query)
        {
            try
            {
                SqlCommand myCommand = new SqlCommand(query, myConnection);
                return myCommand.ExecuteScalar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return 0;
            }
        }

        public void CloseConnection()
        {
            try
            {
                myConnection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
