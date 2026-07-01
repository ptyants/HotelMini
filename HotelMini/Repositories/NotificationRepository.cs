using HotelMini.Helpers;

using Microsoft.Data.SqlClient;

namespace HotelMini.Repositories
{
    public class NotificationRepository
    {
        public List<object> GetByUser(int userId)
        {
            List<object> list = new();

            using var connection = DbHelper.GetConnection();

            connection.Open();

            string query = @"
                SELECT *
                FROM Notifications
                WHERE UserId=@UserId
                ORDER BY CreatedAt DESC
            ";

            using var command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@UserId",
                userId
            );

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                list.Add(
                    new
                    {
                        id = Convert.ToInt32(reader["NotificationId"]),
                        title = reader["Title"].ToString(),
                        content = reader["Content"].ToString(),
                        isRead = Convert.ToBoolean(reader["IsRead"])
                    }
                );
            }

            return list;
        }
    }
}