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
    public class CoursesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CoursesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Courses
        public async Task<IActionResult> Index(string searchString, string language, string level, string format)
        {
            var courses = _context.Courses
                .Include(c => c.Instructor)
                .Where(c => c.IsActive)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                courses = courses.Where(c => c.Title.Contains(searchString) ||
                                           c.Description.Contains(searchString));
            }

            if (!string.IsNullOrEmpty(language))
            {
                courses = courses.Where(c => c.Language == language);
            }

            if (!string.IsNullOrEmpty(level))
            {
                courses = courses.Where(c => c.Level == level);
            }

            if (!string.IsNullOrEmpty(format))
            {
                courses = courses.Where(c => c.Format == format);
            }

            return View(await courses.ToListAsync());
        }

        // GET: Courses/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var course = await _context.Courses
                .Include(c => c.Instructor)
                .Include(c => c.Lessons)
                .Include(c => c.Reviews)
                    .ThenInclude(r => r.Student)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (course == null)
            {
                return NotFound();
            }

            return View(course);
        }

        // GET: Courses/Enroll/5
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> Enroll(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var course = await _context.Courses.FindAsync(id);
            if (course == null)
            {
                return NotFound();
            }

            var enrolledCount = await _context.Enrollments
                .CountAsync(e => e.CourseId == id && e.Status == "Active");

            if (enrolledCount >= course.MaxStudents)
            {
                TempData["Error"] = "На жаль, всі місця на курс зайняті.";
                return RedirectToAction("Details", new { id });
            }

            return View(course);
        }

        // POST: Courses/Enroll/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> EnrollConfirm(int id, DateTime startDate)
        {
            var userId = _userManager.GetUserId(User);
            var course = await _context.Courses.FindAsync(id);

            if (course == null)
            {
                return NotFound();
            }

            var existingEnrollment = await _context.Enrollments
                .FirstOrDefaultAsync(e => e.StudentId == userId && e.CourseId == id &&
                                        (e.Status == "Pending" || e.Status == "Active"));

            if (existingEnrollment != null)
            {
                TempData["Error"] = "Ви вже записані на цей курс.";
                return RedirectToAction("Details", new { id });
            }

            var enrollment = new Enrollment
            {
                StudentId = userId,
                CourseId = id,
                StartDate = startDate,
                Status = "Pending",
                PaidAmount = 0
            };

            _context.Enrollments.Add(enrollment);
            await _context.SaveChangesAsync();

            return RedirectToAction("Payment", "Payments", new { enrollmentId = enrollment.Id });
        }
    }
}