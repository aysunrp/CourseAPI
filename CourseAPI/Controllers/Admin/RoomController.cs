using CourseAPI.Data;
using CourseAPI.Helpers.DTOs.Room;
using CourseAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace CourseAPI.Controllers.Admin
{
    [Route("api/admin/[controller]/[action]")]
    [ApiController]
    public class RoomController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RoomController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] RoomCreateDto request)
        {
            var group = await _context.Groups.FindAsync(request.GroupId);

            if (group == null)
                return NotFound("Group not found");

            var room = new Room
            {
                Name = request.Name,
                Capacity = request.Capacity,
                GroupId = request.GroupId
            };

            await _context.Rooms.AddAsync(room);
            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Edit(
            [FromRoute] int id,
            [FromBody] RoomEditDto request)
        {
            var room = await _context.Rooms.FindAsync(id);

            if (room == null)
                return NotFound();

            var group = await _context.Groups.FindAsync(request.GroupId);

            if (group == null)
                return NotFound("Group not found");

            room.Name = request.Name;
            room.Capacity = request.Capacity;
            room.GroupId = request.GroupId;

            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var room = await _context.Rooms.FindAsync(id);

            if (room == null)
                return NotFound();

            _context.Rooms.Remove(room);

            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}
