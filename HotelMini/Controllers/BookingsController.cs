using HotelMini.DTOs;
using HotelMini.Models;
using HotelMini.Repositories;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelMini.Controllers
{
    [ApiController]
    [Route("api/bookings")]
    public class BookingsController : ControllerBase
    {
        private readonly BookingRepository _repository;

        public BookingsController()
        {
            _repository = new BookingRepository();
        }

        [Authorize]
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(
                new ApiResponse<object>
                {
                    Success = true,
                    Data = _repository.GetAll()
                }
            );
        }

        [Authorize]
        [HttpPost]
        public IActionResult Create(CreateBookingDto dto)
        {
            try
            {
                int customerId =
                    int.Parse(
                        User.FindFirst("UserId")!.Value
                    );

                _repository.Create(
                    customerId,
                    dto
                );

                return Ok(
                    new ApiResponse<string>
                    {
                        Success = true,
                        Message = "Booking success"
                    }
                );
            }
            catch (Exception ex)
            {
                return BadRequest(
                    new ApiResponse<string>
                    {
                        Success = false,
                        Message = ex.Message
                    }
                );
            }
        }

        [Authorize]
        [HttpGet("my")]
        public IActionResult GetMyBookings()
        {
            int customerId =
                int.Parse(
                    User.FindFirst("UserId")!.Value
                );

            return Ok(
                new ApiResponse<object>
                {
                    Success = true,
                    Data = _repository.GetByCustomer(customerId)
                }
            );
        }

        [Authorize(Roles = "Admin,Staff")]
        [HttpGet("search")]
        public IActionResult Search([FromQuery] string keyword)
        {
            return Ok(
                new ApiResponse<object>
                {
                    Success = true,

                    Data =
                        _repository.Search(keyword)
                }
            );
        }
    }
}