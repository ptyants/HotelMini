using HotelMini.Helpers;

using Microsoft.Data.SqlClient;

namespace HotelMini.Repositories
{
    public class CheckinRepository
    {
        public string Checkin(int bookingId)
        {
            using var connection =
                DbHelper.GetConnection();

            connection.Open();

            using var transaction =
                connection.BeginTransaction();

            try
            {
                string bookingQuery = @"
            UPDATE Bookings
            SET
                BookingStatus='CheckedIn',
                ActualCheckInAt=GETDATE()

            WHERE BookingId=@BookingId
            AND BookingStatus='Confirmed'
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
                    transaction.Rollback();

                    return "Booking already checked in or invalid";
                }

                string roomQuery = @"
            UPDATE Rooms
            SET Status='Occupied'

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

                return "Check in success";
            }
            catch
            {
                transaction.Rollback();

                return "Server error";
            }
        }
    }
}