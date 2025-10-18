using System.ComponentModel.DataAnnotations;
namespace student_aspnet.Models
{
    public class Direction
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public List<Group>? Groups { get; set; }
        public List<Test> Tests { get; set; } = new List<Test>();
    }
}