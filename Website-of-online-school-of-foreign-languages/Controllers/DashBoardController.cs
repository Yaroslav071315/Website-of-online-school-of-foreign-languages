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
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DashboardController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var user = await _userManager.GetUserAsync(User);
            var roles = await _userManager.GetRolesAsync(user);

            if (roles.Contains("Admin"))
            {
                return RedirectToAction("Index", "Admin");
            }
            else if (roles.Contains("Instructor"))
            {
                return RedirectToAction("Index", "Instructor");
            }
            else
            {
                return RedirectToAction("Index", "Student");
            }
        }
    }

    // Controllers/StudentController.cs
    [Authorize(Roles = "Student")]
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public StudentController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var enrollments = await _context.Enrollments
                .Include(e => e.Course)
                    .ThenInclude(c => c.Instructor)
                .Where(e => e.StudentId == userId)
                .OrderByDescending(e => e.EnrollmentDate)
                .ToListAsync();

            return View(enrollments);
        }

        public async Task<IActionResult> MyCourses()
        {
            var userId = _userManager.GetUserId(User);

            var activeCourses = await _context.Enrollments
                .Include(e => e.Course)
                    .ThenInclude(c => c.Lessons)
                .Where(e => e.StudentId == userId && e.Status == "Active")
                .ToListAsync();

            return View(activeCourses);
        }

        public async Task<IActionResult> Schedule()
        {
            var userId = _userManager.GetUserId(User);

            var lessons = await _context.Enrollments
                .Where(e => e.StudentId == userId && e.Status == "Active")
                .SelectMany(e => e.Course.Lessons)
                .Where(l => l.ScheduledDate != null)
                .OrderBy(l => l.ScheduledDate)
                .ToListAsync();

            return View(lessons);
        }

        public async Task<IActionResult> Materials(int lessonId)
        {
            var materials = await _context.LessonMaterials
                .Where(m => m.LessonId == lessonId)
                .ToListAsync();

            return View(materials);
        }

        public async Task<IActionResult> Tests()
        {
            var userId = _userManager.GetUserId(User);

            var testResults = await _context.TestResults
                .Include(tr => tr.Test)
                    .ThenInclude(t => t.Lesson)
                        .ThenInclude(l => l.Course)
                .Where(tr => tr.StudentId == userId)
                .OrderByDescending(tr => tr.CompletedAt)
                .ToListAsync();

            return View(testResults);
        }

        public async Task<IActionResult> Payments()
        {
            var userId = _userManager.GetUserId(User);

            var payments = await _context.Payments
                .Include(p => p.Enrollment)
                    .ThenInclude(e => e.Course)
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return View(payments);
        }
    }
}