using HotelMini.DTOs;
using HotelMini.Models;
using HotelMini.Repositories;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelMini.Controllers
{
    [ApiController]
    [Route("api/rooms")]
    public class RoomController : ControllerBase
    {
        private readonly RoomRepository _repo =
            new RoomRepository();

        // =========================================
        // PUBLIC
        // =========================================

        [AllowAnonymous]
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(
                new ApiResponse<object>
                {
                    Success = true,
                    Data = _repo.GetAll()
                }
            );
        }

        [AllowAnonymous]
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var room = _repo.GetById(id);

            if (room == null)
            {
                return NotFound(
                    new ApiResponse<string>
                    {
                        Success = false,
                        Message = "Room not found"
                    }
                );
            }

            return Ok(
                new ApiResponse<object>
                {
                    Success = true,
                    Data = room
                }
            );
        }

        // =========================================
        // ADMIN / STAFF
        // =========================================

        [Authorize(Roles = "Admin,Staff")]
        [HttpPost]
        public IActionResult Create(
            CreateRoomDto dto
        )
        {
            _repo.Create(dto);

            return Ok(
                new ApiResponse<string>
                {
                    Success = true,
                    Message = "Create room success"
                }
            );
        }

        [Authorize(Roles = "Admin,Staff")]
        [HttpPut("{id}")]
        public IActionResult Update(
            int id,
            UpdateRoomDto dto
        )
        {
            _repo.Update(id, dto);

            return Ok(
                new ApiResponse<string>
                {
                    Success = true,
                    Message = "Update room success"
                }
            );
        }

        [Authorize(Roles = "Admin,Staff")]
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _repo.Delete(id);

            return Ok(
                new ApiResponse<string>
                {
                    Success = true,
                    Message = "Delete room success"
                }
            );
        }
    }
}