using HotelMini.Helpers;

using Microsoft.Data.SqlClient;

namespace HotelMini.Repositories
{
    public class CheckoutRepository
    {
        public void Checkout(int bookingId)
        {
            using var connection =
                DbHelper.GetConnection();

            connection.Open();

            decimal totalAmount = 0;
            decimal paidAmount = 0;

            string amountQuery = @"
        SELECT TotalAmount
        FROM Bookings
        WHERE BookingId=@BookingId
    ";

            using (
                var command =
                new SqlCommand(amountQuery, connection)
            )
            {
                command.Parameters.AddWithValue(
                    "@BookingId",
                    bookingId
                );

                totalAmount =
                    Convert.ToDecimal(
                        command.ExecuteScalar()
                    );
            }

            string paidQuery = @"
        SELECT ISNULL(SUM(Amount),0)
        FROM Payments
        WHERE BookingId=@BookingId
        AND PaymentStatus='Paid'
    ";

            using (
                var command =
                new SqlCommand(paidQuery, connection)
            )
            {
                command.Parameters.AddWithValue(
                    "@BookingId",
                    bookingId
                );

                paidAmount =
                    Convert.ToDecimal(
                        command.ExecuteScalar()
                    );
            }

            if (paidAmount < totalAmount)
            {
                throw new Exception(
                    "Booking still unpaid"
                );
            }

            using var transaction =
                connection.BeginTransaction();

            try
            {
                // =========================
                // UPDATE BOOKING
                // =========================

                string bookingQuery = @"
            UPDATE Bookings
            SET
                BookingStatus='CheckedOut',
                ActualCheckOutAt=GETDATE()

            WHERE BookingId=@BookingId
            AND BookingStatus='CheckedIn'
        ";

                using var bookingCommand =
                    new SqlCommand(
                        bookingQuery,
                        connection,
                        transaction
                    );

                bookingCommand.Parameters.AddWithValue(
                    "@BookingId",
                    bookingId
                );

                int affected =
                    bookingCommand.ExecuteNonQuery();

                if (affected == 0)
                {
                    throw new Exception(
                        "Booking is not checked in"
                    );
                }

                // =========================
                // UPDATE ROOM
                // =========================

                string roomQuery = @"
            UPDATE Rooms
            SET Status='Available'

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
                    bookingId
                );

                roomCommand.ExecuteNonQuery();

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}