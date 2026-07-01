using HotelMini.DTOs;
using HotelMini.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using System.Security.Claims;

namespace HotelMini.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UserController : ControllerBase
    {
        private readonly UserRepository _repo =
            new UserRepository();

        [Authorize]
        [HttpGet("me")]
        public IActionResult Me()
        {
            var userIdClaim =
                User.Claims.FirstOrDefault(
                    x =>
                        x.Type == "UserId" ||
                        x.Type == ClaimTypes.NameIdentifier
                );

            if (userIdClaim == null)
            {
                return Unauthorized();
            }

            int userId =
                Convert.ToInt32(
                    userIdClaim.Value
                );

            var user =
                _repo.GetById(userId);

            return Ok(user);
        }

        [Authorize]
        [HttpPut("update-profile")]
        public IActionResult UpdateProfile(UpdateProfileDto dto)
        {
            var userIdClaim =
                User.Claims.FirstOrDefault(
                    x =>
                        x.Type == "UserId" ||
                        x.Type == ClaimTypes.NameIdentifier
                );

            if (userIdClaim == null)
            {
                return Unauthorized();
            }

            dto.UserId =
                Convert.ToInt32(
                    userIdClaim.Value
                );

            _repo.UpdateProfile(dto);

            return Ok(new
            {
                message = "Update success"
            });
        }
    }
}