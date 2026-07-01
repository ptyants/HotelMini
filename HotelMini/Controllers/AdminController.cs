using HotelMini.DTOs;
using HotelMini.Models;
using HotelMini.Repositories;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelMini.Controllers
{
    [ApiController]
    [Authorize(Roles = "Admin")]
    [Route("api/admin")]
    public class AdminController : ControllerBase
    {
        private readonly DashboardRepository _dashboard;
        private readonly UserRepository _users;
        private readonly RoomRepository _rooms;
        private readonly RoomTypeRepository _roomTypes;
        private readonly BookingRepository _bookings;
        private readonly PaymentRepository _payments;
        private readonly ReviewRepository _reviews;

        public AdminController()
        {
            _dashboard = new DashboardRepository();

            _users = new UserRepository();

            _rooms = new RoomRepository();

            _roomTypes = new RoomTypeRepository();

            _bookings = new BookingRepository();

            _payments = new PaymentRepository();

            _reviews = new ReviewRepository();
        }

        // =========================================
        // DASHBOARD
        // =========================================

        [HttpGet("dashboard")]
        public IActionResult Dashboard()
        {
            return Ok(
                new ApiResponse<object>
                {
                    Success = true,
                    Data = _dashboard.GetSummary()
                }
            );
        }

        [HttpGet("revenue-chart")]
        public IActionResult RevenueChart()
        {
            return Ok(
                new ApiResponse<object>
                {
                    Success = true,
                    Data = _dashboard.GetRevenueChart()
                }
            );
        }

        // =========================================
        // USERS CRUD
        // =========================================

        [HttpGet("users")]
        public IActionResult GetUsers()
        {
            return Ok(
                new ApiResponse<object>
                {
                    Success = true,
                    Data = _users.GetAll()
                }
            );
        }

        [HttpGet("users/{id}")]
        public IActionResult GetUser(int id)
        {
            return Ok(
                new ApiResponse<object>
                {
                    Success = true,
                    Data = _users.GetById(id)
                }
            );
        }

        [HttpPost("users")]
        public IActionResult CreateUser(
            RegisterDto dto
        )
        {
            _users.Create(dto);

            return Ok(
                new ApiResponse<string>
                {
                    Success = true,
                    Message = "User created"
                }
            );
        }

        [HttpPut("users/{id}")]
        public IActionResult UpdateUser(
            int id,
            UpdateUserDto dto
        )
        {
            _users.Update(id, dto);

            return Ok(
                new ApiResponse<string>
                {
                    Success = true,
                    Message = "User updated"
                }
            );
        }

        [HttpDelete("users/{id}")]
        public IActionResult DeleteUser(int id)
        {
            _users.Delete(id);

            return Ok(
                new ApiResponse<string>
                {
                    Success = true,
                    Message = "User deleted"
                }
            );
        }

        // =========================================
        // ROOM TYPES CRUD
        // =========================================

        [HttpGet("room-types")]
        public IActionResult GetRoomTypes()
        {
            return Ok(
                new ApiResponse<object>
                {
                    Success = true,
                    Data = _roomTypes.GetAll()
                }
            );
        }

        [HttpPost("room-types")]
        public IActionResult CreateRoomType(
            CreateRoomTypeDto dto
        )
        {
            _roomTypes.Create(dto);

            return Ok(
                new ApiResponse<string>
                {
                    Success = true,
                    Message = "Room type created"
                }
            );
        }

        [HttpPut("room-types/{id}")]
        public IActionResult UpdateRoomType(
            int id,
            UpdateRoomTypeDto dto
        )
        {
            _roomTypes.Update(id, dto);

            return Ok(
                new ApiResponse<string>
                {
                    Success = true,
                    Message = "Room type updated"
                }
            );
        }

        [HttpDelete("room-types/{id}")]
        public IActionResult DeleteRoomType(int id)
        {
            _roomTypes.Delete(id);

            return Ok(
                new ApiResponse<string>
                {
                    Success = true,
                    Message = "Room type deleted"
                }
            );
        }

        // =========================================
        // ROOMS CRUD
        // =========================================

        [HttpGet("rooms")]
        public IActionResult GetRooms()
        {
            return Ok(
                new ApiResponse<object>
                {
                    Success = true,
                    Data = _rooms.GetAll()
                }
            );
        }

        [HttpGet("rooms/{id}")]
        public IActionResult GetRoom(int id)
        {
            return Ok(
                new ApiResponse<object>
                {
                    Success = true,
                    Data = _rooms.GetById(id)
                }
            );
        }

        [HttpPost("rooms")]
        public IActionResult CreateRoom(
            CreateRoomDto dto
        )
        {
            _rooms.Create(dto);

            return Ok(
                new ApiResponse<string>
                {
                    Success = true,
                    Message = "Room created"
                }
            );
        }

        [HttpPut("rooms/{id}")]
        public IActionResult UpdateRoom(
            int id,
            UpdateRoomDto dto
        )
        {
            _rooms.Update(id, dto);

            return Ok(
                new ApiResponse<string>
                {
                    Success = true,
                    Message = "Room updated"
                }
            );
        }

        [HttpDelete("rooms/{id}")]
        public IActionResult DeleteRoom(int id)
        {
            _rooms.Delete(id);

            return Ok(
                new ApiResponse<string>
                {
                    Success = true,
                    Message = "Room deleted"
                }
            );
        }

        // =========================================
        // BOOKINGS CRUD
        // =========================================

        [HttpGet("bookings")]
        public IActionResult GetBookings()
        {
            return Ok(
                new ApiResponse<object>
                {
                    Success = true,
                    Data = _bookings.GetAll()
                }
            );
        }

        [HttpGet("bookings/{id}")]
        public IActionResult GetBooking(int id)
        {
            return Ok(
                new ApiResponse<object>
                {
                    Success = true,
                    Data = _bookings.GetById(id)
                }
            );
        }

        [HttpDelete("bookings/{id}")]
        public IActionResult DeleteBooking(int id)
        {
            _bookings.Delete(id);

            return Ok(
                new ApiResponse<string>
                {
                    Success = true,
                    Message = "Booking deleted"
                }
            );
        }

        // =========================================
        // PAYMENTS CRUD
        // =========================================

        [HttpGet("payments")]
        public IActionResult GetPayments()
        {
            return Ok(
                new ApiResponse<object>
                {
                    Success = true,
                    Data = _payments.GetAll()
                }
            );
        }

        [HttpGet("payments/{id}")]
        public IActionResult GetPayment(int id)
        {
            return Ok(
                new ApiResponse<object>
                {
                    Success = true,
                    Data = _payments.GetById(id)
                }
            );
        }

        [HttpPut("payments/{id}/status")]
        public IActionResult UpdatePaymentStatus(
            int id,
            [FromQuery] string status
        )
        {
            _payments.UpdateStatus(id, status);

            return Ok(
                new ApiResponse<string>
                {
                    Success = true,
                    Message = "Payment updated"
                }
            );
        }

        // =========================================
        // REVIEWS CRUD
        // =========================================

        [HttpGet("reviews")]
        public IActionResult GetReviews()
        {
            return Ok(
                new ApiResponse<object>
                {
                    Success = true,
                    Data = _reviews.GetAll()
                }
            );
        }

        [HttpDelete("reviews/{id}")]
        public IActionResult DeleteReview(int id)
        {
            _reviews.Delete(id);

            return Ok(
                new ApiResponse<string>
                {
                    Success = true,
                    Message = "Review deleted"
                }
            );
        }

        [HttpPut("reviews/{id}/reply")]
        public IActionResult ReplyReview(
            int id,
            [FromBody] string reply
        )
        {
            _reviews.Reply(id, reply);

            return Ok(
                new ApiResponse<string>
                {
                    Success = true,
                    Message = "Reply success"
                }
            );
        }
    }
}