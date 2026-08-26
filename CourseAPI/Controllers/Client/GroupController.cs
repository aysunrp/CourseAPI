using CourseAPI.Data;
using CourseAPI.Helpers.DTOs.Group;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CourseAPI.Controllers.Client
{
    [Route("api/client/[controller]/[action]")]
    [ApiController]
    public class GroupController : ControllerBase
    {
        private readonly AppDbContext _context;

        public GroupController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var groups = await _context.Groups.Select(m => new GroupDto
            {
                Id = m.Id,
                Name = m.Name
            }).ToListAsync();

            return Ok(groups);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var group = await _context.Groups.FindAsync(id);

            if (group == null)
                return NotFound();

            var groupDto = new GroupDto
            {
                Id = group.Id,
                Name = group.Name
            };

            return Ok(groupDto);
        }
        [HttpGet]
        public async Task<IActionResult> SearchByName([FromQuery] string searchText)
        {
            var groups = await _context.Groups
                .Where(g => g.Name.Contains(searchText))
                .Select(g => new GroupDto
                {
                    Id = g.Id,
                    Name = g.Name
                })
                .ToListAsync();

            return Ok(groups);
        }
    }
}
