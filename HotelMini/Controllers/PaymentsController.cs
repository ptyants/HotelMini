using HotelMini.DTOs;
using HotelMini.Models;
using HotelMini.Repositories;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelMini.Controllers
{
    [ApiController]
    [Route("api/payments")]
    public class PaymentsController : ControllerBase
    {
        private readonly PaymentRepository _repository;

        public PaymentsController()
        {
            _repository = new PaymentRepository();
        }

        // =========================================
        // ADMIN - GET ALL PAYMENTS
        // =========================================

        [Authorize(Roles = "Admin,Staff")]
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(
                new ApiResponse<object>
                {
                    Success = true,

                    Data =
                        _repository.GetAll()
                }
            );
        }

        // =========================================
        // GET PAYMENT DETAIL
        // =========================================

        [Authorize]
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var payment =
                _repository.GetById(id);

            if (payment == null)
            {
                return NotFound(
                    new ApiResponse<string>
                    {
                        Success = false,

                        Message =
                            "Payment not found"
                    }
                );
            }

            return Ok(
                new ApiResponse<object>
                {
                    Success = true,

                    Data = payment
                }
            );
        }

        // =========================================
        // CREATE PAYMENT
        // =========================================

        [Authorize]
        [HttpPost]
        public IActionResult Create(
            CreatePaymentDto dto
        )
        {
            _repository.Create(dto);

            return Ok(
                new ApiResponse<string>
                {
                    Success = true,

                    Message =
                        "Payment created"
                }
            );
        }

        // =========================================
        // UPDATE PAYMENT STATUS
        // =========================================

        [Authorize(Roles = "Admin,Staff")]
        [HttpPut("{paymentId}/status")]
        public IActionResult UpdateStatus(
            int paymentId,

            [FromQuery]
            string status
        )
        {
            var validStatuses =
                new[]
                {
                    "Pending",
                    "Paid",
                    "Failed",
                    "Refunded"
                };

            if (
                !validStatuses.Contains(status)
            )
            {
                return BadRequest(
                    new ApiResponse<string>
                    {
                        Success = false,

                        Message =
                            "Invalid payment status"
                    }
                );
            }

            _repository.UpdateStatus(
                paymentId,
                status
            );

            return Ok(
                new ApiResponse<string>
                {
                    Success = true,

                    Message =
                        "Payment updated"
                }
            );
        }

        // =========================================
        // DELETE PAYMENT
        // =========================================

        [Authorize(Roles = "Admin")]
        [HttpDelete("{paymentId}")]
        public IActionResult Delete(
            int paymentId
        )
        {
            _repository.Delete(
                paymentId
            );

            return Ok(
                new ApiResponse<string>
                {
                    Success = true,

                    Message =
                        "Payment deleted"
                }
            );
        }

        // =========================================
        // GET UNPAID BOOKINGS
        // =========================================

        [Authorize(Roles = "Admin,Staff")]
        [HttpGet("unpaid")]
        public IActionResult GetUnpaid()
        {
            return Ok(
                new ApiResponse<object>
                {
                    Success = true,

                    Data =
                        _repository
                            .GetUnpaidBookings()
                }
            );
        }

        // =========================================
        // TOTAL REVENUE
        // =========================================

        [Authorize(Roles = "Admin")]
        [HttpGet("revenue")]
        public IActionResult Revenue()
        {
            return Ok(
                new ApiResponse<object>
                {
                    Success = true,

                    Data = new
                    {
                        totalRevenue =
                            _repository
                                .GetTotalRevenue()
                    }
                }
            );
        }

        [Authorize]
        [HttpGet("my")]
        public IActionResult MyPayments()
        {
            int customerId =
                int.Parse(
                    User.FindFirst("UserId")!.Value
                );

            return Ok(
                new ApiResponse<object>
                {
                    Success = true,

                    Data =
                        _repository
                            .GetMyPayments(customerId)
                }
            );
        }
    }
}