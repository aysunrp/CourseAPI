namespace CourseAPI.Models
{
    public class Room:BaseEntity
    {
        public string Name { get; set; }
        public int Capacity { get; set; }
        public int GroupId { get; set; }
        public Group Group { get; set; }


    }
}
