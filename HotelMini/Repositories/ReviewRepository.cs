using HotelMini.DTOs;
using HotelMini.Helpers;

using Microsoft.Data.SqlClient;

namespace HotelMini.Repositories
{
    public class ReviewRepository
    {
        public void Create(CreateReviewDto dto)
        {
            using var conn =
                DbHelper.GetConnection();

            conn.Open();

            using var transaction =
                conn.BeginTransaction();

            try
            {
                string reviewSql = @"
            INSERT INTO Reviews
            (
                BookingId,
                CustomerId,
                Rating,
                Comment
            )
            VALUES
            (
                @BookingId,
                @CustomerId,
                @Rating,
                @Comment
            );

            SELECT SCOPE_IDENTITY();
        ";

                using var reviewCmd =
                    new SqlCommand(
                        reviewSql,
                        conn,
                        transaction
                    );

                reviewCmd.Parameters.AddWithValue(
                    "@BookingId",
                    dto.BookingId
                );

                reviewCmd.Parameters.AddWithValue(
                    "@CustomerId",
                    dto.CustomerId
                );

                reviewCmd.Parameters.AddWithValue(
                    "@Rating",
                    dto.Rating
                );

                reviewCmd.Parameters.AddWithValue(
                    "@Comment",
                    dto.Comment
                );

                int reviewId =
                    Convert.ToInt32(
                        reviewCmd.ExecuteScalar()
                    );

                string imageSql = @"
            INSERT INTO ReviewImages
            (
                ReviewId,
                ImageUrl
            )
            VALUES
            (
                @ReviewId,
                @ImageUrl
            )
        ";

                using var imageCmd =
                    new SqlCommand(
                        imageSql,
                        conn,
                        transaction
                    );

                imageCmd.Parameters.AddWithValue(
                    "@ReviewId",
                    reviewId
                );

                imageCmd.Parameters.AddWithValue(
                    "@ImageUrl",
                    dto.ImageUrl
                );

                imageCmd.ExecuteNonQuery();

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public List<object> GetAll()
        {
            List<object> reviews = new();

            using var connection =
                DbHelper.GetConnection();

            connection.Open();

            string query = @"
        SELECT
            r.ReviewId,
            r.Rating,
            r.Comment,
            r.StaffReply,
            r.CreatedAt,

            u.FullName,
            u.AvatarUrl,

            ri.ImageUrl

        FROM Reviews r

        INNER JOIN Users u
            ON r.CustomerId = u.UserId

        LEFT JOIN ReviewImages ri
            ON r.ReviewId = ri.ReviewId

        ORDER BY r.CreatedAt DESC
    ";

            using var command =
                new SqlCommand(query, connection);

            using var reader =
                command.ExecuteReader();

            while (reader.Read())
            {
                reviews.Add(
                    new
                    {
                        reviewId =
                            Convert.ToInt32(
                                reader["ReviewId"]
                            ),

                        fullName =
                            reader["FullName"]
                                ?.ToString(),

                        avatarUrl =
                            reader["AvatarUrl"]
                                ?.ToString(),

                        imageUrl =
                            reader["ImageUrl"]
                                ?.ToString(),

                        rating =
                            Convert.ToInt32(
                                reader["Rating"]
                            ),

                        comment =
                            reader["Comment"]
                                ?.ToString(),

                        staffReply =
                            reader["StaffReply"]
                                ?.ToString(),

                        createdAt =
                            Convert.ToDateTime(
                                reader["CreatedAt"]
                            )
                    }
                );
            }

            return reviews;
        }

        public void Delete(int id)
        {
            using var connection =
                DbHelper.GetConnection();

            connection.Open();

            string query = @"
        DELETE FROM Reviews
        WHERE ReviewId=@Id
    ";

            using var command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@Id",
                id
            );

            command.ExecuteNonQuery();
        }

        public void Reply(int id, string reply)
        {
            using var connection =
                DbHelper.GetConnection();

            connection.Open();

            string query = @"
        UPDATE Reviews
        SET StaffReply=@Reply
        WHERE ReviewId=@Id
    ";

            using var command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@Reply",
                reply
            );

            command.Parameters.AddWithValue(
                "@Id",
                id
            );

            command.ExecuteNonQuery();
        }




        public List<object> GetMyReviews(
    int customerId
)
        {
            List<object> reviews = new();

            using var connection =
                DbHelper.GetConnection();

            connection.Open();

            string query = @"
        SELECT
            r.ReviewId,
            r.Rating,
            r.Comment,
            r.StaffReply,
            r.CreatedAt,

            u.FullName,
            u.AvatarUrl,

            ri.ImageUrl

        FROM Reviews r

        INNER JOIN Users u
            ON r.CustomerId = u.UserId

        LEFT JOIN ReviewImages ri
            ON r.ReviewId = ri.ReviewId

        WHERE r.CustomerId=@CustomerId

        ORDER BY r.CreatedAt DESC
    ";

            using var command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@CustomerId",
                customerId
            );

            using var reader =
                command.ExecuteReader();

            while (reader.Read())
            {
                reviews.Add(
                    new
                    {
                        reviewId =
                            Convert.ToInt32(
                                reader["ReviewId"]
                            ),

                        fullName =
                            reader["FullName"]
                                ?.ToString(),

                        avatarUrl =
                            reader["AvatarUrl"]
                                ?.ToString(),

                        imageUrl =
                            reader["ImageUrl"]
                                ?.ToString(),

                        rating =
                            Convert.ToInt32(
                                reader["Rating"]
                            ),

                        comment =
                            reader["Comment"]
                                ?.ToString(),

                        staffReply =
                            reader["StaffReply"]
                                ?.ToString(),

                        createdAt =
                            Convert.ToDateTime(
                                reader["CreatedAt"]
                            )
                    }
                );
            }

            return reviews;
        }
    }
}