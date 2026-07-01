using ModelContextProtocol.Server;

using HotelMini.DTOs;
using HotelMini.Repositories;

namespace HotelMini.MCP;

[McpServerToolType]
public class BookingTools
{
    private readonly BookingRepository _bookingRepo =
    new BookingRepository();


private readonly RoomRepository _roomRepo =
    new RoomRepository();

    // =========================================
    // GET ALL ROOMS
    // =========================================

    [McpServerTool]
    public object GetRooms()
    {
        return _roomRepo.GetAll();
    }

    // =========================================
    // GET ROOM DETAIL
    // =========================================

    [McpServerTool]
    public object? GetRoomDetail(
        int roomId
    )
    {
        return _roomRepo.GetById(roomId);
    }

    // =========================================
    // SEARCH AVAILABLE ROOMS
    // =========================================

    [McpServerTool]
    public object SearchAvailableRooms(
        int roomTypeId,
        string checkInDate,
        string checkOutDate
    )
    {
        return _bookingRepo.SearchAvailableRooms(
            roomTypeId,
            DateTime.Parse(checkInDate),
            DateTime.Parse(checkOutDate)
        );
    }

    // =========================================
    // CREATE BOOKING
    // =========================================

    [McpServerTool]
    public string CreateBooking(
        int customerId,
        int roomTypeId,
        string checkInDate,
        string checkOutDate,
        int adults = 1,
        int children = 0,
        int guestCount = 1,

        string? note = ""


        )
    {
        try
        {
            DateTime checkIn =
            DateTime.Parse(checkInDate);


    DateTime checkOut =
        DateTime.Parse(checkOutDate);

            if (checkOut <= checkIn)
            {
                return
                    "BOOKING_ERROR: Check-out date must be after check-in date";
            }

            // =========================
            // GET AVAILABLE ROOMS
            // =========================

            var rooms =
                _bookingRepo.SearchAvailableRooms(
                    roomTypeId,
                    checkIn,
                    checkOut
                );

            dynamic? firstRoom =
                rooms.FirstOrDefault();

            if (firstRoom == null)
            {
                return
                    "BOOKING_ERROR: No available room for selected dates";
            }

            decimal basePrice =
                Convert.ToDecimal(
                    firstRoom.BasePrice
                );

            // =========================
            // CALCULATE TOTAL
            // =========================

            int totalDays =
                (checkOut - checkIn).Days;

            decimal totalAmount =
                totalDays * basePrice;

            // =========================
            // CREATE DTO
            // =========================

            var dto =
                new CreateBookingDto
                {
                    RoomTypeId =
                        roomTypeId,

                    CheckInDate =
                        checkIn,

                    CheckOutDate =
                        checkOut,

                    Adults =
                        adults,

                    Children =
                        children,

                    GuestCount =
                        guestCount,

                    TotalAmount =
                        totalAmount,

                    Note =
                        note,

                    BookingCode =
                        Guid.NewGuid()
                            .ToString()
                            .Substring(0, 8)
                            .ToUpper()
                };

            _bookingRepo.Create(
                customerId,
                dto
            );

            return
                $"Booking created successfully. Total amount: {totalAmount}";
        }
        catch (Exception ex)
        {
            return
                $"BOOKING_ERROR: {ex.Message}";
        }

}


    // =========================================
    // GET MY BOOKINGS
    // =========================================

    [McpServerTool]
    public object GetMyBookings(
        int customerId
    )
    {
        return _bookingRepo.GetByCustomer(
            customerId
        );
    }

    // =========================================
    // SEARCH BOOKINGS
    // =========================================

    [McpServerTool]
    public object SearchBookings(
        string keyword
    )
    {
        return _bookingRepo.Search(
            keyword
        );
    }


}
