namespace Examination_System_Blazor.Models
{
    public class Question
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public int Points { get; set; }
        public int TestId { get; set; }
        public Test Test { get; set; } = null!;
        public ICollection<Option> Options { get; set; } = new List<Option>();
 
    }
}
