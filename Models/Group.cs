using System.ComponentModel.DataAnnotations;
namespace student_aspnet.Models
{
    public class Group
    {
        public int Id { get; set; }
        public required string? Name { get; set; }

        public required int DirectionId { get; set; }
        public required int CourseId { get; set; }
        public required int ProjectId { get; set; }

        public Direction? Directions { get; set; }
        public Course? Courses { get; set; }
        public Project? Projects { get; set; }
        public List<Student>? Students { get; set; }
        public List<Test> Tests { get; set; } = new List<Test>();
    }
}