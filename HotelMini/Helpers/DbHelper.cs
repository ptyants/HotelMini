using Microsoft.Data.SqlClient;

namespace HotelMini.Helpers
{
    public class DbHelper
    {
        private static string _connectionString;

        public static void SetConnectionString(string connectionString)
        {
            _connectionString = connectionString;
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}