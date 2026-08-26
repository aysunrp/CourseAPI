using CourseAPI.Data;
using CourseAPI.Helpers.DTOs.Room;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CourseAPI.Controllers.Client
{
    [Route("api/client/[controller]/[action]")]
    [ApiController]
    public class RoomController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RoomController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var rooms = await _context.Rooms.Select(r => new RoomDto
                {
                    Id = r.Id,
                    Name = r.Name,
                    Capacity = r.Capacity,
                    GroupId = r.GroupId
                }).ToListAsync();

            return Ok(rooms);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var room = await _context.Rooms.FindAsync(id);

            if (room == null) return NotFound();

            var roomDto = new RoomDto
            {
                Id = room.Id,
                Name = room.Name,
                Capacity = room.Capacity,
                GroupId = room.GroupId
            };

            return Ok(roomDto);
        }

        [HttpGet]
        public async Task<IActionResult> SearchByName(
            [FromQuery] string searchText)
        {
            var rooms = await _context.Rooms
                .Where(r => r.Name.Contains(searchText))
                .Select(r => new RoomDto
                {
                    Id = r.Id,
                    Name = r.Name,
                    Capacity = r.Capacity,
                    GroupId = r.GroupId
                })
                .ToListAsync();

            return Ok(rooms);
        }
    }
}