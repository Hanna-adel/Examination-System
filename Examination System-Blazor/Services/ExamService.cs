using Examination_System_Blazor.Data;
using Examination_System_Blazor.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace Examination_System_Blazor.Services
{
    public class ExamService
    {
        private readonly AppDbContext _context;

        public ExamService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Test>> GetTestsBySubjectAsync(int subjectId)
        {
            return await _context.Tests
                .Include(t=>t.Questions)
                .ThenInclude(t=>t.Options)
                .Where(t => t.SubjectId == subjectId)
                .ToListAsync();
        }

        public async Task<Test?> GetTestByIdAsync(int testId)
        {
            return await _context.Tests
                .Include(t => t.Questions)
                .ThenInclude(q => q.Options)
                .FirstOrDefaultAsync(t => t.Id == testId);
        }
         public async Task AddTestAsync(Test test)
        {
            _context.Tests.Add(test);
            await _context.SaveChangesAsync();
        }

       public async Task UpdateTestAsync(Test test)
       {   
            _context.Tests.Update(test);
            await _context.SaveChangesAsync();
       }

        public async Task DeleteTestAsync(int id)
        {
            var test = await _context.Tests.FindAsync(id);
            if (test != null)
            {
                _context.Tests.Remove(test);
                await _context.SaveChangesAsync();
            }
        }

        public async Task AddQuestionAsync(Question question)
        {
            _context.Questions.Add(question);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateQuestionAsync(Question question)
        {
            _context.Questions.Update(question);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteQuestionAsync(int id)
        {
            var question = await _context.Questions.FindAsync(id);
            if (question != null)
            {
                _context.Questions.Remove(question);
                await _context.SaveChangesAsync();
            }
        }

         public async Task<StudentExam> StartExamAsync(string userId, int testId)
        {
            var exam = new StudentExam
            {
                UserId = userId,
                TestId = testId,
                StartedAt = DateTime.Now,
            };
            _context.StudentExams.Add(exam);
            await _context.SaveChangesAsync();
            return exam;
        }

        public async Task<StudentExam> SubmitExamAsync(int studentExamId, Dictionary<int,int?> answers)
        {
            var exam = await _context.StudentExams
                .Include(se => se.Test)
                .ThenInclude(t => t.Questions)
                .ThenInclude(q => q.Options)
                .FirstOrDefaultAsync(se => se.Id == studentExamId);

            if(exam == null) throw new Exception("Exam not found");

            int totalPoints = 0;
            int earnedPoints = 0;

            foreach (var question in exam.Test.Questions)
            {
                totalPoints += question.Points;
                answers.TryGetValue(question.Id, out int? selectedOptionId);


                    var correctOption = question.Options.FirstOrDefault(o => o.IsCorrect);
                bool isCorrect = selectedOptionId.HasValue && selectedOptionId == correctOption?.Id;
                if (isCorrect)
                {
                    earnedPoints += question.Points;
                }

                _context.StudentAnswers.Add(new StudentAnswer
                {
                    StudentExamId = studentExamId,
                    QuestionId = question.Id,
                    SelectedOptionId = selectedOptionId,
                    IsCorrect = isCorrect
                });
            }

           exam.Score = earnedPoints;
           exam.TotalPoints = totalPoints;
           exam.Passed = totalPoints > 0 && ((double)earnedPoints / totalPoints * 100) >= exam.Test.PassingScore; // Pass if score is 60% or higher
           exam.FinishedAt = DateTime.Now;

           await _context.SaveChangesAsync();
           return exam; 
        }

        public async Task<StudentExam?> GetExamResultAsync(int studentExamId)
        {
            return await _context.StudentExams
                .Include(se => se.Test)
                .ThenInclude(t => t.Questions)
                .ThenInclude(q => q.Options)
                .Include(se => se.StudentAnswers)
                .ThenInclude(sa => sa.SelectedOption)
                .FirstOrDefaultAsync(se => se.Id == studentExamId);
        }

        public async Task<List<StudentExam>> GetStudentExamsAsync(string userId)
        {
            return await _context.StudentExams
                .Include(se => se.Test)
                .ThenInclude(t => t.Subject)
                .Where(se => se.UserId == userId)
                .OrderByDescending(se => se.FinishedAt ?? se.StartedAt)
                .ToListAsync();
        }

        public async Task<List<StudentExam>> GetExamsByTestIdAsync(int testId)
        {
            return await _context.StudentExams
                .Include(se => se.User)
                .Where(se => se.TestId == testId && se.FinishedAt != null)
                .OrderByDescending(se => se.FinishedAt)
                .ToListAsync();
        }
    }
}
