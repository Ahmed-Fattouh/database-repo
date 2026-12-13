using Microsoft.Data.SqlClient;
using System.Data;

namespace ResaleTrust.Buyer.Organizer
{
    public class OrganizerDBManager
    {
        SqlConnection myConnection;

        public OrganizerDBManager()
        {
            // el connection string gaya mn Database.cs fa mafesh 8er makan wa7ed ne3'ayar feh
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

        // lel INSERT / UPDATE / DELETE: bterga3 3add el sofouf elly et3'ayaret, w law rga3at 0 yb2a el amr fashal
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

        // lel SELECT elly bterga3 gadwal: bterga3 DataTable, aw null law mafesh ay sofouf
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

        // lel SELECT elly bterga3 value wa7da bas zay COUNT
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
