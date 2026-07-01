using BCrypt.Net;

using HotelMini.DTOs;
using HotelMini.Helpers;
using HotelMini.Models;

using Microsoft.Data.SqlClient;

namespace HotelMini.Repositories
{
    public class AuthRepository
    {
        // =========================================
        // GET USER BY EMAIL
        // =========================================

        public User? GetByEmail(
            string email
        )
        {
            using var connection =
                DbHelper.GetConnection();

            connection.Open();

            string query = @"
                SELECT *
                FROM Users
                WHERE Email=@Email
            ";

            using var command =
                new SqlCommand(
                    query,
                    connection
                );

            command.Parameters.AddWithValue(
                "@Email",
                email
            );

            using var reader =
                command.ExecuteReader();

            if (!reader.Read())
                return null;

            return new User
            {
                UserId =
                    Convert.ToInt32(
                        reader["UserId"]
                    ),

                FullName =
                    reader["FullName"]
                        .ToString(),

                Email =
                    reader["Email"]
                        .ToString(),

                PasswordHash =
                    reader["PasswordHash"]
                        .ToString(),

                Role =
                    reader["Role"]
                        .ToString()
            };
        }

        // =========================================
        // REGISTER
        // =========================================

        public void Register(
     RegisterDto dto
 )
        {
            using var connection =
                DbHelper.GetConnection();

            connection.Open();

            string checkQuery = @"
    SELECT COUNT(*)
    FROM Users
    WHERE Email=@Email
       OR Phone=@Phone
";

            using var checkCommand =
                new SqlCommand(
                    checkQuery,
                    connection
                );

            checkCommand.Parameters.AddWithValue(
                "@Email",
                dto.Email
            );

            checkCommand.Parameters.AddWithValue(
                "@Phone",
                dto.Phone ?? ""
            );

            int exists =
                Convert.ToInt32(
                    checkCommand.ExecuteScalar()
                );

            if (exists > 0)
            {
                throw new Exception(
                    "Email or phone already exists"
                );
            }

            string passwordHash =
                BCrypt.Net.BCrypt.HashPassword(
                    dto.Password
                );

            // RANDOM AVATAR
            Random random = new Random();

            int avatarId =
                random.Next(1, 71);

            string avatarUrl =
                $"https://i.pravatar.cc/300?img={avatarId}";

            string query = @"
        INSERT INTO Users
        (
            FullName,
            Email,
            Phone,
            PasswordHash,
            Role,
            AvatarUrl,
            IsActive
        )
        VALUES
        (
            @FullName,
            @Email,
            @Phone,
            @PasswordHash,
            'Customer',
            @AvatarUrl,
            1
        )
    ";

            using var command =
                new SqlCommand(
                    query,
                    connection
                );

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
                dto.Phone ?? ""
            );

            command.Parameters.AddWithValue(
                "@PasswordHash",
                passwordHash
            );

            command.Parameters.AddWithValue(
                "@AvatarUrl",
                avatarUrl
            );

            command.ExecuteNonQuery();
        }

        // =========================================
        // SAVE RESET TOKEN
        // =========================================

        public void SaveResetToken(
            int userId,
            string token
        )
        {
            using var connection =
                DbHelper.GetConnection();

            connection.Open();

            string query = @"
                UPDATE Users
                SET
                    ResetToken=@Token,
                    ResetTokenExpiry=
                        DATEADD(
                            MINUTE,
                            30,
                            GETDATE()
                        )
                WHERE UserId=@UserId
            ";

            using var command =
                new SqlCommand(
                    query,
                    connection
                );

            command.Parameters.AddWithValue(
                "@Token",
                token
            );

            command.Parameters.AddWithValue(
                "@UserId",
                userId
            );

            command.ExecuteNonQuery();
        }

        // =========================================
        // VALIDATE RESET TOKEN
        // =========================================

        public bool ValidateResetToken(
            string token
        )
        {
            using var connection =
                DbHelper.GetConnection();

            connection.Open();

            string query = @"
                SELECT COUNT(*)
                FROM Users
                WHERE
                    ResetToken=@Token
                    AND ResetTokenExpiry > GETDATE()
            ";

            using var command =
                new SqlCommand(
                    query,
                    connection
                );

            command.Parameters.AddWithValue(
                "@Token",
                token
            );

            int count =
                Convert.ToInt32(
                    command.ExecuteScalar()
                );

            return count > 0;
        }

        // =========================================
        // RESET PASSWORD
        // =========================================

        public void ResetPassword(
            string token,
            string newPassword
        )
        {
            using var connection =
                DbHelper.GetConnection();

            connection.Open();

            string passwordHash =
                BCrypt.Net.BCrypt.HashPassword(
                    newPassword
                );

            string query = @"
                UPDATE Users
                SET
                    PasswordHash=@PasswordHash,
                    ResetToken=NULL,
                    ResetTokenExpiry=NULL
                WHERE ResetToken=@Token
            ";

            using var command =
                new SqlCommand(
                    query,
                    connection
                );

            command.Parameters.AddWithValue(
                "@PasswordHash",
                passwordHash
            );

            command.Parameters.AddWithValue(
                "@Token",
                token
            );

            command.ExecuteNonQuery();
        }

        // =========================================
        // SAVE REFRESH TOKEN
        // =========================================

        public void UpdateRefreshToken(
            int userId,
            string refreshToken
        )
        {
            using var connection =
                DbHelper.GetConnection();

            connection.Open();

            string query = @"
                UPDATE Users
                SET RefreshToken=@RefreshToken
                WHERE UserId=@UserId
            ";

            using var command =
                new SqlCommand(
                    query,
                    connection
                );

            command.Parameters.AddWithValue(
                "@RefreshToken",
                refreshToken
            );

            command.Parameters.AddWithValue(
                "@UserId",
                userId
            );

            command.ExecuteNonQuery();
        }

        // =========================================
        // GET USER BY REFRESH TOKEN
        // =========================================

        public User? GetByRefreshToken(
            string refreshToken
        )
        {
            using var connection =
                DbHelper.GetConnection();

            connection.Open();

            string query = @"
                SELECT *
                FROM Users
                WHERE RefreshToken=@RefreshToken
            ";

            using var command =
                new SqlCommand(
                    query,
                    connection
                );

            command.Parameters.AddWithValue(
                "@RefreshToken",
                refreshToken
            );

            using var reader =
                command.ExecuteReader();

            if (!reader.Read())
                return null;

            return new User
            {
                UserId =
                    Convert.ToInt32(
                        reader["UserId"]
                    ),

                FullName =
                    reader["FullName"]
                        .ToString(),

                Email =
                    reader["Email"]
                        .ToString(),

                PasswordHash =
                    reader["PasswordHash"]
                        .ToString(),

                Role =
                    reader["Role"]
                        .ToString()
            };
        }
    }
}