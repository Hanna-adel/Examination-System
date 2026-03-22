namespace Examination_System_Blazor.Models
{
    public class StudentExam
    {
        public int Id { get; set; }
        public DateTime StartedAt { get; set; } = DateTime.UtcNow;
        public DateTime? FinishedAt { get; set; }
        public int Score { get; set; }
        public int TotalPoints { get; set; }
        public bool Passed { get; set; }

        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        public int TestId { get; set; }
        public Test? Test { get; set; }

        public ICollection<StudentAnswer> StudentAnswers { get; set; } = new List<StudentAnswer>();
    }
}
