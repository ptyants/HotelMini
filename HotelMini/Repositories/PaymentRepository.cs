using HotelMini.DTOs;
using HotelMini.Helpers;

using Microsoft.Data.SqlClient;

namespace HotelMini.Repositories
{
    public class PaymentRepository
    {
        // =========================================
        // GET ALL PAYMENTS
        // =========================================

        public List<object> GetAll()
        {
            List<object> payments = new();

            using var connection =
                DbHelper.GetConnection();

            connection.Open();

            string query = @"
                SELECT
                    p.PaymentId,
                    p.BookingId,
                    p.Amount,
                    p.Provider,
                    p.PaymentMethod,
                    p.TransactionCode,
                    p.PaymentStatus,
                    p.PaidAt,
                    p.CreatedAt,

                    u.FullName,

                    b.BookingCode

                FROM Payments p

                INNER JOIN Bookings b
                    ON p.BookingId = b.BookingId

                INNER JOIN Users u
                    ON b.CustomerId = u.UserId

                ORDER BY p.PaymentId DESC
            ";

            using var command =
                new SqlCommand(query, connection);

            using var reader =
                command.ExecuteReader();

            while (reader.Read())
            {
                payments.Add(
                    new
                    {
                        paymentId =
                            Convert.ToInt32(
                                reader["PaymentId"]
                            ),

                        bookingId =
                            Convert.ToInt32(
                                reader["BookingId"]
                            ),

                        bookingCode =
                            reader["BookingCode"]
                                .ToString(),

                        customerName =
                            reader["FullName"]
                                .ToString(),

                        amount =
                            Convert.ToDecimal(
                                reader["Amount"]
                            ),

                        provider =
                            reader["Provider"]
                                .ToString(),

                        paymentMethod =
                            reader["PaymentMethod"]
                                .ToString(),

                        transactionCode =
                            reader["TransactionCode"]
                                .ToString(),

                        paymentStatus =
                            reader["PaymentStatus"]
                                .ToString(),

                        paidAt =
                            reader["PaidAt"],

                        createdAt =
                            reader["CreatedAt"]
                    }
                );
            }

            return payments;
        }

        // =========================================
        // GET BY ID
        // =========================================

        public object? GetById(int paymentId)
        {
            using var connection =
                DbHelper.GetConnection();

            connection.Open();

            string query = @"
                SELECT
                    p.*,
                    b.BookingCode,
                    u.FullName

                FROM Payments p

                INNER JOIN Bookings b
                    ON p.BookingId = b.BookingId

                INNER JOIN Users u
                    ON b.CustomerId = u.UserId

                WHERE p.PaymentId=@PaymentId
            ";

            using var command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@PaymentId",
                paymentId
            );

            using var reader =
                command.ExecuteReader();

            if (reader.Read())
            {
                return new
                {
                    paymentId =
                        Convert.ToInt32(
                            reader["PaymentId"]
                        ),

                    bookingId =
                        Convert.ToInt32(
                            reader["BookingId"]
                        ),

                    bookingCode =
                        reader["BookingCode"]
                            .ToString(),

                    customerName =
                        reader["FullName"]
                            .ToString(),

                    amount =
                        Convert.ToDecimal(
                            reader["Amount"]
                        ),

                    provider =
                        reader["Provider"]
                            .ToString(),

                    paymentMethod =
                        reader["PaymentMethod"]
                            .ToString(),

                    transactionCode =
                        reader["TransactionCode"]
                            .ToString(),

                    paymentStatus =
                        reader["PaymentStatus"]
                            .ToString(),

                    paidAt =
                        reader["PaidAt"],

                    createdAt =
                        reader["CreatedAt"]
                };
            }

            return null;
        }

        // =========================================
        // CUSTOMER - MY PAYMENTS
        // =========================================

        public List<object> GetMyPayments(
            int customerId
        )
        {
            List<object> list = new();

            using var connection =
                DbHelper.GetConnection();

            connection.Open();

            string query = @"
        SELECT
            p.PaymentId,
            p.BookingId,
            b.BookingCode,
            p.Amount,
            p.Provider,
            p.PaymentMethod,
            p.TransactionCode,
            p.PaymentStatus,
            p.PaidAt,
            p.CreatedAt

        FROM Payments p

        INNER JOIN Bookings b
            ON p.BookingId = b.BookingId

        WHERE b.CustomerId=@CustomerId

        ORDER BY p.PaymentId DESC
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
                list.Add(
                    new
                    {
                        paymentId =
                            Convert.ToInt32(
                                reader["PaymentId"]
                            ),

                        bookingId =
                            Convert.ToInt32(
                                reader["BookingId"]
                            ),

                        bookingCode =
                            reader["BookingCode"]
                                .ToString(),

                        amount =
                            Convert.ToDecimal(
                                reader["Amount"]
                            ),

                        provider =
                            reader["Provider"]
                                .ToString(),

                        paymentMethod =
                            reader["PaymentMethod"]
                                .ToString(),

                        transactionCode =
                            reader["TransactionCode"]
                                .ToString(),

                        paymentStatus =
                            reader["PaymentStatus"]
                                .ToString(),

                        paidAt =
                            reader["PaidAt"]
                    }
                );
            }

            return list;
        }

        // =========================================
        // CREATE PAYMENT
        // =========================================

        // =========================================
        // CREATE PAYMENT
        // =========================================

        public void Create(
            CreatePaymentDto dto
        )
        {
            using var connection =
                DbHelper.GetConnection();

            connection.Open();

            using var transaction =
                connection.BeginTransaction();

            try
            {
                // ================================
                // INSERT PAYMENT
                // ================================

                string query = @"
            INSERT INTO Payments
            (
                BookingId,
                Amount,
                Provider,
                PaymentMethod,
                TransactionCode,
                PaymentStatus,
                PaidAt
            )
            VALUES
            (
                @BookingId,
                @Amount,
                @Provider,
                @PaymentMethod,
                @TransactionCode,
                @PaymentStatus,

                CASE
                    WHEN @PaymentStatus='Paid'
                    THEN GETDATE()
                    ELSE NULL
                END
            )
        ";

                using var command =
                    new SqlCommand(
                        query,
                        connection,
                        transaction
                    );

                command.Parameters.AddWithValue(
                    "@BookingId",
                    dto.BookingId
                );

                command.Parameters.AddWithValue(
                    "@Amount",
                    dto.Amount
                );

                command.Parameters.AddWithValue(
                    "@Provider",
                    dto.Provider ?? ""
                );

                command.Parameters.AddWithValue(
                    "@PaymentMethod",
                    dto.PaymentMethod ?? ""
                );

                command.Parameters.AddWithValue(
                    "@TransactionCode",
                    dto.TransactionCode ?? ""
                );

                command.Parameters.AddWithValue(
                    "@PaymentStatus",
                    dto.PaymentStatus
                );

                command.ExecuteNonQuery();

                // ================================
                // AUTO UPDATE BOOKING STATUS
                // ================================

                if (dto.PaymentStatus == "Paid")
                {
                    // =========================
                    // BOOKING -> CONFIRMED
                    // =========================

                    string bookingQuery = @"
                        UPDATE Bookings
                        SET BookingStatus='Confirmed'
                        WHERE BookingId=@BookingId
                        AND BookingStatus='PendingPayment'
                    ";

                    using var bookingCommand =
                        new SqlCommand(
                            bookingQuery,
                            connection,
                            transaction
                        );

                    bookingCommand.Parameters.AddWithValue(
                        "@BookingId",
                        dto.BookingId
                    );

                    bookingCommand.ExecuteNonQuery();

                    // =========================
                    // ROOM -> RESERVED
                    // =========================

                    string roomQuery = @"
                        UPDATE Rooms
                        SET Status='Reserved'

                        WHERE RoomId =
                        (
                            SELECT RoomId
                            FROM Bookings
                            WHERE BookingId=@BookingId
                        )
                    ";

                    using var roomCommand =
                        new SqlCommand(
                            roomQuery,
                            connection,
                            transaction
                        );

                    roomCommand.Parameters.AddWithValue(
                        "@BookingId",
                        dto.BookingId
                    );

                    roomCommand.ExecuteNonQuery();
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();

                throw;
            }
        }

        // =========================================
        // UPDATE PAYMENT STATUS
        // =========================================

        public void UpdateStatus(
            int paymentId,
            string status
        )
        {
            using var connection =
                DbHelper.GetConnection();

            connection.Open();

            using var transaction =
                connection.BeginTransaction();

            try
            {
                string query = @"
                    UPDATE Payments
                    SET
                        PaymentStatus=@Status,

                        PaidAt=
                            CASE
                                WHEN @Status='Paid'
                                THEN GETDATE()
                                ELSE NULL
                            END

                    WHERE PaymentId=@PaymentId
                ";

                using var command =
                    new SqlCommand(
                        query,
                        connection,
                        transaction
                    );

                command.Parameters.AddWithValue(
                    "@Status",
                    status
                );

                command.Parameters.AddWithValue(
                    "@PaymentId",
                    paymentId
                );

                command.ExecuteNonQuery();

                // =================================
                // AUTO UPDATE BOOKING STATUS
                // =================================

                if (status == "Paid")
                {
                    string bookingQuery = @"
                        UPDATE Bookings
                        SET BookingStatus='Confirmed'
                        WHERE BookingId =
                        (
                            SELECT BookingId
                            FROM Payments
                            WHERE PaymentId=@PaymentId
                        )
                        AND BookingStatus='PendingPayment'
                    ";

                    using var bookingCommand =
                        new SqlCommand(
                            bookingQuery,
                            connection,
                            transaction
                        );

                    bookingCommand.Parameters
                        .AddWithValue(
                            "@PaymentId",
                            paymentId
                        );

                    bookingCommand.ExecuteNonQuery();
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();

                throw;
            }
        }

        // =========================================
        // DELETE PAYMENT
        // =========================================

        public void Delete(int paymentId)
        {
            using var connection =
                DbHelper.GetConnection();

            connection.Open();

            string query = @"
                DELETE FROM Payments
                WHERE PaymentId=@PaymentId
            ";

            using var command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@PaymentId",
                paymentId
            );

            command.ExecuteNonQuery();
        }

        // =========================================
        // GET UNPAID BOOKINGS
        // =========================================

        public List<object> GetUnpaidBookings()
        {
            List<object> list = new();

            using var connection =
                DbHelper.GetConnection();

            connection.Open();

            string query = @"
                SELECT
                    p.PaymentId,
                    p.BookingId,
                    b.BookingCode,
                    u.FullName,
                    p.Amount,
                    p.PaymentStatus

                FROM Payments p

                INNER JOIN Bookings b
                    ON p.BookingId = b.BookingId

                INNER JOIN Users u
                    ON b.CustomerId = u.UserId

                WHERE p.PaymentStatus='Pending'

                ORDER BY p.CreatedAt DESC
            ";

            using var command =
                new SqlCommand(query, connection);

            using var reader =
                command.ExecuteReader();

            while (reader.Read())
            {
                list.Add(
                    new
                    {
                        paymentId =
                            Convert.ToInt32(
                                reader["PaymentId"]
                            ),

                        bookingId =
                            Convert.ToInt32(
                                reader["BookingId"]
                            ),

                        bookingCode =
                            reader["BookingCode"]
                                .ToString(),

                        customerName =
                            reader["FullName"]
                                .ToString(),

                        amount =
                            Convert.ToDecimal(
                                reader["Amount"]
                            ),

                        status =
                            reader["PaymentStatus"]
                                .ToString()
                    }
                );
            }

            return list;
        }

        // =========================================
        // TOTAL REVENUE
        // =========================================

        public decimal GetTotalRevenue()
        {
            using var connection =
                DbHelper.GetConnection();

            connection.Open();

            string query = @"
                SELECT
                    ISNULL(SUM(Amount),0)
                FROM Payments
                WHERE PaymentStatus='Paid'
            ";

            using var command =
                new SqlCommand(query, connection);

            return Convert.ToDecimal(
                command.ExecuteScalar()
            );
        }
    }
}