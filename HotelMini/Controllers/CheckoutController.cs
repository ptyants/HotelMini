using HotelMini.Models;
using HotelMini.Repositories;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelMini.Controllers
{
    [ApiController]
    [Authorize(Roles = "Admin,Staff")]
    [Route("api/checkout")]
    public class CheckoutController : ControllerBase
    {
        private readonly CheckoutRepository _repository;

        public CheckoutController()
        {
            _repository = new CheckoutRepository();
        }

        [HttpPut("{bookingId}")]
        public IActionResult Checkout(int bookingId)
        {
            _repository.Checkout(bookingId);

            return Ok(
                new ApiResponse<string>
                {
                    Success = true,
                    Message = "Checkout success"
                }
            );
        }
    }
}