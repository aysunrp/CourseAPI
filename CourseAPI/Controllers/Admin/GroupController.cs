using CourseAPI.Data;
using CourseAPI.Helpers.DTOs.Group;
using CourseAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CourseAPI.Controllers.Admin
{
    [Route("api/admin/[controller]/[action]")]
    [ApiController]
    public class GroupController : ControllerBase
    {
        private readonly AppDbContext _context;

        public GroupController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] GroupCreateDto request)
        {
    

            await _context.Groups.AddAsync(new Group
            {
                Name=request.Name
            });
            await _context.SaveChangesAsync();

            return Ok();
        }
  
        
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var group = await _context.Groups.FindAsync(id);

            if (group == null)
                return NotFound();

            _context.Groups.Remove(group);

            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Edit([FromRoute] int id,[FromBody] GroupEditDto request)
        {
            var group = await _context.Groups.FindAsync(id);

            if (group == null)
                return NotFound();

            group.Name = request.Name;

            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}
