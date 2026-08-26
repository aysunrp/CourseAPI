namespace CourseAPI.Models
{
    public class Group:BaseEntity
    {
        public string Name { get; set; }
        public IEnumerable<Room> Rooms { get; set; }
    }
}
