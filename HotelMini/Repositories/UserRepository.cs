using HotelMini.DTOs;
using HotelMini.Helpers;

using Microsoft.Data.SqlClient;

namespace HotelMini.Repositories
{
    public class UserRepository
    {
        public void UpdateProfile(
    UpdateProfileDto dto
)
        {
            using (SqlConnection conn =
                DbHelper.GetConnection())
            {
                conn.Open();

                string sql = @"
            UPDATE Users
            SET
                FullName=@FullName,
                Phone=@Phone,
                AvatarUrl=@AvatarUrl
            WHERE UserId=@UserId
        ";

                SqlCommand cmd =
                    new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue(
                    "@UserId",
                    dto.UserId
                );

                cmd.Parameters.AddWithValue(
                    "@FullName",
                    dto.FullName
                );

                cmd.Parameters.AddWithValue(
                    "@Phone",
                    dto.Phone
                );

                cmd.Parameters.AddWithValue(
                    "@AvatarUrl",
                    dto.AvatarUrl ?? ""
                );

                cmd.ExecuteNonQuery();
            }
        }

        public void ChangePassword(
            ChangePasswordDto dto
        )
        {
            using (SqlConnection conn =
                DbHelper.GetConnection())
            {
                conn.Open();

                string sql = @"
                    UPDATE Users
                    SET
                        PasswordHash=@PasswordHash
                    WHERE UserId=@UserId
                ";

                SqlCommand cmd =
                    new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue(
                    "@UserId",
                    dto.UserId
                );

                cmd.Parameters.AddWithValue(
                    "@PasswordHash",
                    BCrypt.Net.BCrypt.HashPassword(
                        dto.NewPassword
                    )
                );

                cmd.ExecuteNonQuery();
            }
        }
        public List<object> GetAll()
        {
            List<object> users =
                new List<object>();

            using (SqlConnection conn =
                DbHelper.GetConnection())
            {
                conn.Open();

                string sql = @"
            SELECT
                UserId,
                FullName,
                Email,
                Phone,
                AvatarUrl,
                Role,
                IsActive
            FROM Users
            ORDER BY UserId DESC
        ";

                SqlCommand cmd =
                    new SqlCommand(sql, conn);

                SqlDataReader reader =
                    cmd.ExecuteReader();

                while (reader.Read())
                {
                    users.Add(new
                    {
                        userId =
                            Convert.ToInt32(
                                reader["UserId"]
                            ),

                        fullName =
                            reader["FullName"]
                                ?.ToString(),

                        email =
                            reader["Email"]
                                ?.ToString(),

                        phone =
                            reader["Phone"]
                                ?.ToString(),

                        avatarUrl =
                            reader["AvatarUrl"]
                                ?.ToString(),

                        role =
                            reader["Role"]
                                ?.ToString(),

                        isActive =
                            Convert.ToBoolean(
                                reader["IsActive"]
                            )
                    });
                }
            }

            return users;
        }

        public object GetById(int id)
        {
            using var connection =
                DbHelper.GetConnection();

            connection.Open();

            string query = @"
        SELECT
            UserId,
            FullName,
            Email,
            Phone,
            AvatarUrl,
            Role
        FROM Users
        WHERE UserId=@Id
    ";

            using var command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@Id",
                id
            );

            using var reader =
                command.ExecuteReader();

            if (!reader.Read())
                return null;

            return new
            {
                userId =
                    Convert.ToInt32(
                        reader["UserId"]
                    ),

                fullName =
                    reader["FullName"]
                        ?.ToString(),

                email =
                    reader["Email"]
                        ?.ToString(),

                phone =
                    reader["Phone"]
                        ?.ToString(),

                avatarUrl =
                    reader["AvatarUrl"]
                        ?.ToString(),

                role =
                    reader["Role"]
                        ?.ToString()
            };
        }

        public void Create(RegisterDto dto)
        {
            using var connection =
                DbHelper.GetConnection();

            connection.Open();

            string passwordHash =
                BCrypt.Net.BCrypt.HashPassword(
                    dto.Password
                );

            string query = @"
        INSERT INTO Users
        (
            FullName,
            Email,
            Phone,
            PasswordHash,
            Role
        )
        VALUES
        (
            @FullName,
            @Email,
            @Phone,
            @PasswordHash,
            'Customer'
        )
    ";

            using var command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@FullName",
                dto.FullName
            );

            command.Parameters.AddWithValue(
                "@Email",
                dto.Email
            );

            command.Parameters.AddWithValue(
                "@Phone",
                dto.Phone
            );

            command.Parameters.AddWithValue(
                "@PasswordHash",
                passwordHash
            );

            command.ExecuteNonQuery();
        }

        public void Update(
    int id,
    UpdateUserDto dto
)
        {
            using var connection =
                DbHelper.GetConnection();

            connection.Open();

            string query = @"
        UPDATE Users
        SET
            FullName=@FullName,
            Phone=@Phone,
            AvatarUrl=@AvatarUrl,
            IsActive=@IsActive
        WHERE UserId=@Id
    ";

            using var command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@Id",
                id
            );

            command.Parameters.AddWithValue(
                "@FullName",
                dto.FullName
            );

            command.Parameters.AddWithValue(
                "@Phone",
                dto.Phone
            );

            command.Parameters.AddWithValue(
                "@AvatarUrl",
                dto.AvatarUrl
            );

            command.Parameters.AddWithValue(
                "@IsActive",
                dto.IsActive
            );

            command.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var connection =
                DbHelper.GetConnection();

            connection.Open();

            string query = @"
        DELETE FROM Users
        WHERE UserId=@Id
    ";

            using var command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@Id",
                id
            );

            command.ExecuteNonQuery();
        }
    }
}