using System.Data;

namespace Examination_System_Blazor.Models
{
    public class Subject
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<Test> Tests { get; set; } = new List<Test>();

    }
}
