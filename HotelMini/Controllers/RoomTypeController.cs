using HotelMini.DTOs;
using HotelMini.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelMini.Controllers
{
    [ApiController]
    [Route("api/room-types")]
    public class RoomTypeController : ControllerBase
    {
        private readonly RoomTypeRepository _repo =
            new RoomTypeRepository();

        [HttpGet]
        [Route("")]
        public IActionResult GetAll()
        {
            return Ok(_repo.GetAll());
        }

        // =========================
        // UPDATE
        // =========================

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Staff")]
        public IActionResult Update(
            int id,
            UpdateRoomTypeDto dto
        )
        {
            try
            {
                _repo.Update(id, dto);

                return Ok(new
                {
                    message = "Update success"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }
    }
}