using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Website_of_online_school_of_foreign_languages.Models;
using Website_of_online_school_of_foreign_languages.ViewModels;
using Website_of_online_school_of_foreign_languages.Data;
using System.Threading.Tasks;

namespace Website_of_online_school_of_foreign_languages.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AdminController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<IActionResult> Index()
        {
            var stats = new AdminDashboardViewModel
            {
                TotalUsers = await _context.Users.CountAsync(),
                TotalCourses = await _context.Courses.CountAsync(),
                TotalEnrollments = await _context.Enrollments.CountAsync(),
                TotalRevenue = await _context.Payments
                    .Where(p => p.Status == "Success")
                    .SumAsync(p => p.Amount)
            };

            return View(stats);
        }

        // User Management
        public async Task<IActionResult> Users(string searchString)
        {
            var users = _context.Users.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                users = users.Where(u => u.Email.Contains(searchString) ||
                                        u.FirstName.Contains(searchString) ||
                                        u.LastName.Contains(searchString));
            }

            return View(await users.ToListAsync());
        }

        public async Task<IActionResult> UserDetails(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var roles = await _userManager.GetRolesAsync(user);
            ViewBag.Roles = roles;

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleUserStatus(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            user.IsActive = !user.IsActive;
            await _userManager.UpdateAsync(user);

            return RedirectToAction("Users");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignRole(string userId, string roleName)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound();
            }

            if (!await _roleManager.RoleExistsAsync(roleName))
            {
                await _roleManager.CreateAsync(new IdentityRole(roleName));
            }

            var currentRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, currentRoles);
            await _userManager.AddToRoleAsync(user, roleName);

            return RedirectToAction("UserDetails", new { id = userId });
        }

        // Course Management
        public async Task<IActionResult> Courses()
        {
            var courses = await _context.Courses
                .Include(c => c.Instructor)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            return View(courses);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleCourseStatus(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
            {
                return NotFound();
            }

            course.IsActive = !course.IsActive;
            await _context.SaveChangesAsync();

            return RedirectToAction("Courses");
        }

        // Financial Management
        public async Task<IActionResult> Payments(DateTime? startDate, DateTime? endDate)
        {
            var payments = _context.Payments
                .Include(p => p.User)
                .Include(p => p.Enrollment)
                    .ThenInclude(e => e.Course)
                .AsQueryable();

            if (startDate.HasValue)
            {
                payments = payments.Where(p => p.CreatedAt >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                payments = payments.Where(p => p.CreatedAt <= endDate.Value);
            }

            return View(await payments.OrderByDescending(p => p.CreatedAt).ToListAsync());
        }

        // Reports
        public async Task<IActionResult> Reports()
        {
            var report = new ReportsViewModel
            {
                MonthlyRevenue = await GetMonthlyRevenue(),
                TopCourses = await GetTopCourses(),
                StudentActivity = await GetStudentActivity()
            };

            return View(report);
        }

        private async Task<List<MonthlyRevenueDto>> GetMonthlyRevenue()
        {
            var sixMonthsAgo = DateTime.UtcNow.AddMonths(-6);

            return await _context.Payments
                .Where(p => p.Status == "Success" && p.CompletedAt >= sixMonthsAgo)
                .GroupBy(p => new { p.CompletedAt.Value.Year, p.CompletedAt.Value.Month })
                .Select(g => new MonthlyRevenueDto
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    Revenue = g.Sum(p => p.Amount)
                })
                .OrderBy(r => r.Year).ThenBy(r => r.Month)
                .ToListAsync();
        }

        private async Task<List<TopCourseDto>> GetTopCourses()
        {
            return await _context.Courses
                .Select(c => new TopCourseDto
                {
                    CourseTitle = c.Title,
                    EnrollmentCount = c.Enrollments.Count(e => e.Status == "Active"),
                    Revenue = c.Enrollments
                        .Where(e => e.Status == "Active")
                        .Sum(e => e.PaidAmount)
                })
                .OrderByDescending(c => c.EnrollmentCount)
                .Take(10)
                .ToListAsync();
        }

        private async Task<List<StudentActivityDto>> GetStudentActivity()
        {
            return await _context.TestResults
                .GroupBy(tr => tr.StudentId)
                .Select(g => new StudentActivityDto
                {
                    StudentId = g.Key,
                    TestsCompleted = g.Count(),
                    AverageScore = g.Average(tr => (double)tr.Score / tr.MaxScore * 100)
                })
                .OrderByDescending(s => s.TestsCompleted)
                .Take(20)
                .ToListAsync();
        }
    }
}