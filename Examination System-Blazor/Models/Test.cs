namespace Examination_System_Blazor.Models
{
    public class Test
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int DurationMinutes { get; set; } = 30;
        public int PassingScore { get; set; } = 60;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int SubjectId { get; set; }
        public Subject Subject { get; set; } = null!;
        public ICollection<Question> Questions { get; set; } = new List<Question>();
    }
}
