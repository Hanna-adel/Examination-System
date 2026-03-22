namespace Examination_System_Blazor.Models
{
    public class Option
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public bool IsCorrect { get; set; } = false;

        public int QuestionId { get; set; }
        public Question? Question { get; set; }
    }
}
