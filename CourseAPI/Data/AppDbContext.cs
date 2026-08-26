using CourseAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace CourseAPI.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Group> Groups { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
 

    }
}
