using HotelMini.DTOs;
using HotelMini.Models;
using HotelMini.Repositories;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelMini.Controllers
{
    [ApiController]
    [Route("api/reviews")]
    public class ReviewsController : ControllerBase
    {
        private readonly ReviewRepository _repository;

        public ReviewsController()
        {
            _repository = new ReviewRepository();
        }

        // =========================
        // CREATE REVIEW
        // =========================

        [Authorize]
        [HttpPost]
        public IActionResult Create(
            CreateReviewDto dto
        )
        {
            int customerId =
                int.Parse(
                    User.FindFirst("UserId")!.Value
                );

            dto.CustomerId =
                customerId;

            try
            {
                _repository.Create(dto);

                return Ok(
                    new ApiResponse<string>
                    {
                        Success = true,
                        Message = "Review created"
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

        // =========================
        // MY REVIEWS
        // =========================

        [Authorize]
        [HttpGet("my")]
        public IActionResult MyReviews()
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
                            .GetMyReviews(customerId)
                }
            );
        }

        // =========================
        // GET ALL
        // =========================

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
    }
}