using HotelMini.DTOs;
using HotelMini.Helpers;
using HotelMini.Models;

using Microsoft.Data.SqlClient;

namespace HotelMini.Repositories
{
    public class BookingRepository
    {
        public List<object> GetAll()
        {
            List<object> list = new();

            using var connection =
                DbHelper.GetConnection();

            connection.Open();

            string query = @"
        SELECT
            b.BookingId,
            b.BookingCode,
            b.BookingStatus,
            b.TotalAmount,

            u.FullName,

            r.RoomCode

        FROM Bookings b

        LEFT JOIN Users u
            ON b.CustomerId = u.UserId

        LEFT JOIN Rooms r
            ON b.RoomId = r.RoomId

        ORDER BY b.CreatedAt DESC
    ";

            using var command =
                new SqlCommand(query, connection);

            using var reader =
                command.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new
                {
                    bookingId =
                        Convert.ToInt32(
                            reader["BookingId"]
                        ),

                    bookingCode =
                        reader["BookingCode"]
                        .ToString(),

                    fullName =
                        reader["FullName"]
                        .ToString(),

                    roomCode =
                        reader["RoomCode"]
                        .ToString(),

                    bookingStatus =
                        reader["BookingStatus"]
                        .ToString(),

                    totalAmount =
                        Convert.ToDecimal(
                            reader["TotalAmount"]
                        )
                });
            }

            return list;
        }

        public void Create(int customerId, CreateBookingDto dto)
        {
            using var connection =
                DbHelper.GetConnection();

            connection.Open();

            // =========================
            // AUTO FIND AVAILABLE ROOM
            // =========================

            string findRoomQuery = @"
        SELECT TOP 1 r.RoomId
        FROM Rooms r

        WHERE r.RoomTypeId = @RoomTypeId

        AND r.Status = 'Available'

        AND r.IsDeleted = 0

        AND NOT EXISTS
        (
            SELECT 1
            FROM Bookings b

            WHERE b.RoomId = r.RoomId

            AND b.BookingStatus NOT IN
            (
                'Cancelled',
                'CheckedOut'
            )

            AND
            (
                @CheckInDate < b.CheckOutDate
                AND
                @CheckOutDate > b.CheckInDate
            )
        )

        ORDER BY r.RoomId ASC
    ";

            using var findRoomCommand =
                new SqlCommand(
                    findRoomQuery,
                    connection
                );

            findRoomCommand.Parameters.AddWithValue(
                "@RoomTypeId",
                dto.RoomTypeId
            );

            findRoomCommand.Parameters.AddWithValue(
                "@CheckInDate",
                dto.CheckInDate
            );

            findRoomCommand.Parameters.AddWithValue(
                "@CheckOutDate",
                dto.CheckOutDate
            );

            var roomResult =
                findRoomCommand.ExecuteScalar();

            if (roomResult == null)
            {
                throw new Exception(
                    "No available room for selected dates."
                );
            }

            int roomId =
                Convert.ToInt32(roomResult);

            // =========================
            // INSERT BOOKING
            // =========================

            string query = @"
        INSERT INTO Bookings
        (
            BookingCode,
            CustomerId,
            RoomId,
            CheckInDate,
            CheckOutDate,
            BookingStatus,
            Adults,
            Children,
            GuestCount,
            TotalAmount,
            Note,
            CreatedAt
        )
        VALUES
        (
            @BookingCode,
            @CustomerId,
            @RoomId,
            @CheckInDate,
            @CheckOutDate,
            @BookingStatus,
            @Adults,
            @Children,
            @GuestCount,
            @TotalAmount,
            @Note,
            @CreatedAt
        )
    ";

            using var insertCommand =
                new SqlCommand(query, connection);

            insertCommand.Parameters.AddWithValue(
                "@BookingCode",
                dto.BookingCode
            );

            insertCommand.Parameters.AddWithValue(
                "@CustomerId",
                customerId
            );

            insertCommand.Parameters.AddWithValue(
                "@RoomId",
                roomId
            );

            insertCommand.Parameters.AddWithValue(
                "@CheckInDate",
                dto.CheckInDate
            );

            insertCommand.Parameters.AddWithValue(
                "@CheckOutDate",
                dto.CheckOutDate
            );

            insertCommand.Parameters.AddWithValue(
                "@BookingStatus",
                "PendingPayment"
            );

            insertCommand.Parameters.AddWithValue(
                "@Adults",
                dto.Adults
            );

            insertCommand.Parameters.AddWithValue(
                "@Children",
                dto.Children
            );

            insertCommand.Parameters.AddWithValue(
                "@GuestCount",
                dto.GuestCount
            );

            insertCommand.Parameters.AddWithValue(
                "@TotalAmount",
                dto.TotalAmount
            );

            insertCommand.Parameters.AddWithValue(
                "@Note",
                dto.Note ?? ""
            );

            insertCommand.Parameters.AddWithValue(
                "@CreatedAt",
                DateTime.UtcNow
            );

            insertCommand.ExecuteNonQuery();
        }

        public object GetById(int id)
        {
            using var connection =
                DbHelper.GetConnection();

            connection.Open();

            string query = @"
        SELECT
            b.*,
            u.FullName,
            r.RoomCode
        FROM Bookings b
        INNER JOIN Users u
            ON b.CustomerId = u.UserId
        INNER JOIN Rooms r
            ON b.RoomId = r.RoomId
        WHERE b.BookingId=@Id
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
                bookingId =
                    Convert.ToInt32(
                        reader["BookingId"]
                    ),

                bookingCode =
                    reader["BookingCode"].ToString(),

                customerName =
                    reader["FullName"].ToString(),

                roomCode =
                    reader["RoomCode"].ToString(),

                checkInDate =
                    Convert.ToDateTime(
                        reader["CheckInDate"]
                    ),

                checkOutDate =
                    Convert.ToDateTime(
                        reader["CheckOutDate"]
                    ),

                bookingStatus =
                    reader["BookingStatus"].ToString(),

                totalAmount =
                    Convert.ToDecimal(
                        reader["TotalAmount"]
                    )
            };
        }

        public void Delete(int id)
        {
            using var connection =
                DbHelper.GetConnection();

            connection.Open();

            string query = @"
        DELETE FROM Bookings
        WHERE BookingId=@Id
    ";

            using var command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@Id",
                id
            );

            command.ExecuteNonQuery();
        }

        public object GetByCustomer(int customerId)
        {
            List<object> list = new();

            using var connection =
                DbHelper.GetConnection();

            connection.Open();

            string query = @"
        SELECT
            b.*,
            r.RoomCode
        FROM Bookings b
        INNER JOIN Rooms r
            ON b.RoomId = r.RoomId
        WHERE b.CustomerId = @CustomerId
        ORDER BY b.BookingId DESC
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
                        bookingId =
                            Convert.ToInt32(
                                reader["BookingId"]
                            ),

                        bookingCode =
                            reader["BookingCode"].ToString(),

                        roomCode =
                            reader["RoomCode"].ToString(),

                        bookingStatus =
                            reader["BookingStatus"].ToString(),

                        checkInDate =
                            Convert.ToDateTime(
                                reader["CheckInDate"]
                            ).ToString("dd/MM/yyyy"),

                        checkOutDate =
                            Convert.ToDateTime(
                                reader["CheckOutDate"]
                            ).ToString("dd/MM/yyyy"),

                        totalAmount =
                            Convert.ToDecimal(
                                reader["TotalAmount"]
                            )
                    }
                );
            }

            return list;
        }

        public List<object> Search(string keyword)
        {
            List<object> list = new();

            using var connection =
                DbHelper.GetConnection();

            connection.Open();

            string query = @"
        SELECT
            b.BookingId,
            b.BookingCode,
            b.BookingStatus,
            b.CheckInDate,
            b.CheckOutDate,
            b.TotalAmount,

            r.RoomCode,

            u.FullName

        FROM Bookings b

        INNER JOIN Rooms r
            ON b.RoomId = r.RoomId

        INNER JOIN Users u
            ON b.CustomerId = u.UserId

        WHERE
            b.BookingCode LIKE '%' + @Keyword + '%'

        ORDER BY b.BookingId DESC
    ";

            using var command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@Keyword",
                keyword
            );

            using var reader =
                command.ExecuteReader();

            while (reader.Read())
            {
                list.Add(
                    new
                    {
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

                        roomCode =
                            reader["RoomCode"]
                                .ToString(),

                        bookingStatus =
                            reader["BookingStatus"]
                                .ToString(),

                        totalAmount =
                            Convert.ToDecimal(
                                reader["TotalAmount"]
                            ),

                        checkInDate =
                            reader["CheckInDate"],

                        checkOutDate =
                            reader["CheckOutDate"]
                    }
                );
            }

            return list;
        }
        public List<object> SearchAvailableRooms(
    int roomTypeId,
    DateTime checkInDate,
    DateTime checkOutDate
)
        {
            List<object> list = new();

            using var connection =
                DbHelper.GetConnection();

            connection.Open();

            string query = @"
        SELECT
            r.RoomId,
            r.RoomCode,
            r.Status,

            rt.Name,
            rt.BasePrice

        FROM Rooms r

        INNER JOIN RoomTypes rt
            ON r.RoomTypeId = rt.RoomTypeId

        WHERE r.RoomTypeId = @RoomTypeId

        AND r.Status = 'Available'

        AND r.IsDeleted = 0

        AND NOT EXISTS
        (
            SELECT 1
            FROM Bookings b

            WHERE b.RoomId = r.RoomId

            AND b.BookingStatus NOT IN
            (
                'Cancelled',
                'CheckedOut'
            )

            AND
            (
                @CheckInDate < b.CheckOutDate
                AND
                @CheckOutDate > b.CheckInDate
            )
        )

        ORDER BY r.RoomId ASC
    ";

            using var command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@RoomTypeId",
                roomTypeId
            );

            command.Parameters.AddWithValue(
                "@CheckInDate",
                checkInDate
            );

            command.Parameters.AddWithValue(
                "@CheckOutDate",
                checkOutDate
            );

            using var reader =
                command.ExecuteReader();

            while (reader.Read())
            {
                list.Add(
                    new
                    {
                        RoomId =
                            Convert.ToInt32(
                                reader["RoomId"]
                            ),

                        RoomCode =
                            reader["RoomCode"]
                                .ToString(),

                        RoomType =
                            reader["Name"]
                                .ToString(),

                        BasePrice =
                            Convert.ToDecimal(
                                reader["BasePrice"]
                            ),

                        Status =
                            reader["Status"]
                                .ToString()
                    }
                );
            }

            return list;
        }



    }
}