using HotelMini.Helpers;

using Microsoft.Data.SqlClient;

namespace HotelMini.Repositories
{
    public class DashboardRepository
    {
        public object GetSummary()
        {
            using var connection = DbHelper.GetConnection();

            connection.Open();

            int totalRooms;
            int availableRooms;
            int totalCustomers;
            decimal revenue;

            using (
                var cmd =
                new SqlCommand(
                    "SELECT COUNT(*) FROM Rooms",
                    connection
                )
            )
            {
                totalRooms =
                    Convert.ToInt32(cmd.ExecuteScalar());
            }

            using (
                var cmd =
                new SqlCommand(
                    "SELECT COUNT(*) FROM Rooms WHERE Status='Available'",
                    connection
                )
            )
            {
                availableRooms =
                    Convert.ToInt32(cmd.ExecuteScalar());
            }

            using (
                var cmd =
                new SqlCommand(
                    "SELECT COUNT(*) FROM Users WHERE Role='Customer'",
                    connection
                )
            )
            {
                totalCustomers =
                    Convert.ToInt32(cmd.ExecuteScalar());
            }

            using (
                var cmd =
                new SqlCommand(
                    "SELECT SUM(Amount) FROM Payments",
                    connection
                )
            )
            {
                var result = cmd.ExecuteScalar();
                revenue = result != DBNull.Value ? Convert.ToDecimal(result) : 0;
            }

            return new
            {
                TotalRooms = totalRooms,
                AvailableRooms = availableRooms,
                TotalCustomers = totalCustomers,
                Revenue = revenue
            };
        }

        public object GetRevenueChart()
        {
            List<object> chart = new();

            using var connection =
                DbHelper.GetConnection();

            connection.Open();

            string query = @"
        SELECT
            MONTH(PaidAt) AS Month,
            SUM(Amount) AS Revenue
        FROM Payments
        WHERE PaymentStatus='Paid'
        GROUP BY MONTH(PaidAt)
        ORDER BY Month
    ";

            using var command =
                new SqlCommand(query, connection);

            using var reader =
                command.ExecuteReader();

            while (reader.Read())
            {
                chart.Add(
                    new
                    {
                        month =
                            Convert.ToInt32(
                                reader["Month"]
                            ),

                        revenue =
                            Convert.ToDecimal(
                                reader["Revenue"]
                            )
                    }
                );
            }

            return chart;
        }
    }
}