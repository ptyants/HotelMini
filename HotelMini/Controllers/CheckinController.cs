using HotelMini.Models;
using HotelMini.Repositories;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelMini.Controllers
{
    [ApiController]
    [Authorize(Roles = "Admin,Staff")]
    [Route("api/checkin")]
    public class CheckinController : ControllerBase
    {
        private readonly CheckinRepository _repository;

        public CheckinController()
        {
            _repository = new CheckinRepository();
        }

        [HttpPut("{bookingId}")]
        public IActionResult Checkin(int bookingId)
        {
            _repository.Checkin(bookingId);

            return Ok(
                new ApiResponse<string>
                {
                    Success = true,
                    Message = "Checkin success"
                }
            );
        }
    }
}