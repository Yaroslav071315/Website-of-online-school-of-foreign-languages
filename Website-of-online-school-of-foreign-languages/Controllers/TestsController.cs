using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Website_of_online_school_of_foreign_languages.Models;
using Website_of_online_school_of_foreign_languages.Data;
using Website_of_online_school_of_foreign_languages.ViewModels;
using System.Threading.Tasks;

namespace Website_of_online_school_of_foreign_languages.Controllers
{
    [Authorize]
    public class TestsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public TestsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Tests/Take/5
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> Take(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var test = await _context.Tests
                .Include(t => t.Questions)
                    .ThenInclude(q => q.Answers)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (test == null)
            {
                return NotFound();
            }

            return View(test);
        }

        // POST: Tests/Submit
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> Submit(int testId, Dictionary<int, string> answers, int timeSpent)
        {
            var userId = _userManager.GetUserId(User);
            var test = await _context.Tests
                .Include(t => t.Questions)
                    .ThenInclude(q => q.Answers)
                .FirstOrDefaultAsync(t => t.Id == testId);

            if (test == null)
            {
                return NotFound();
            }

            int score = 0;
            int maxScore = test.Questions.Sum(q => q.Points);

            foreach (var question in test.Questions)
            {
                if (answers.TryGetValue(question.Id, out string userAnswer))
                {
                    if (question.QuestionType == "MultipleChoice")
                    {
                        var correctAnswer = question.Answers.FirstOrDefault(a => a.IsCorrect);
                        if (correctAnswer != null && correctAnswer.Id.ToString() == userAnswer)
                        {
                            score += question.Points;
                        }
                    }
                    else if (question.QuestionType == "OpenText")
                    {
                        // Manual grading needed
                    }
                }
            }

            var testResult = new TestResult
            {
                TestId = testId,
                StudentId = userId,
                Score = score,
                MaxScore = maxScore,
                Passed = score >= test.PassingScore,
                TimeSpent = timeSpent
            };

            _context.TestResults.Add(testResult);
            await _context.SaveChangesAsync();

            return RedirectToAction("Result", new { id = testResult.Id });
        }

        // GET: Tests/Result/5
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> Result(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var result = await _context.TestResults
                .Include(tr => tr.Test)
                .FirstOrDefaultAsync(tr => tr.Id == id);

            if (result == null)
            {
                return NotFound();
            }

            return View(result);
        }
    }
}