using Microsoft.Data.SqlClient;

namespace ResaleTrust.Buyer
{
    public static class Database
    {
        private static string connectionString =
            @"Server=(local)\MSSQLSERVER01;
              Database=ResaleTrust;
              Integrated Security=True;
              TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}