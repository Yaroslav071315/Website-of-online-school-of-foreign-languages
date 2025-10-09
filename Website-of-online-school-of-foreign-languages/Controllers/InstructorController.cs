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
    [Authorize(Roles = "Instructor")]
    public class InstructorController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public InstructorController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var courses = await _context.Courses
                .Include(c => c.Enrollments)
                .Where(c => c.InstructorId == userId)
                .ToListAsync();

            return View(courses);
        }

        // GET: Instructor/CreateCourse
        public IActionResult CreateCourse()
        {
            return View();
        }

        // POST: Instructor/CreateCourse
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCourse(Course course)
        {
            if (ModelState.IsValid)
            {
                course.InstructorId = _userManager.GetUserId(User);
                _context.Add(course);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(course);
        }

        // GET: Instructor/EditCourse/5
        public async Task<IActionResult> EditCourse(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = _userManager.GetUserId(User);
            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.Id == id && c.InstructorId == userId);

            if (course == null)
            {
                return NotFound();
            }

            return View(course);
        }

        // POST: Instructor/EditCourse/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCourse(int id, Course course)
        {
            if (id != course.Id)
            {
                return NotFound();
            }

            var userId = _userManager.GetUserId(User);
            var existingCourse = await _context.Courses
                .FirstOrDefaultAsync(c => c.Id == id && c.InstructorId == userId);

            if (existingCourse == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                existingCourse.Title = course.Title;
                existingCourse.Description = course.Description;
                existingCourse.Price = course.Price;
                existingCourse.Language = course.Language;
                existingCourse.Level = course.Level;
                existingCourse.Format = course.Format;
                existingCourse.MaxStudents = course.MaxStudents;
                existingCourse.ImageUrl = course.ImageUrl;

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(course);
        }

        // GET: Instructor/ManageLessons/5
        public async Task<IActionResult> ManageLessons(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = _userManager.GetUserId(User);
            var course = await _context.Courses
                .Include(c => c.Lessons)
                .FirstOrDefaultAsync(c => c.Id == id && c.InstructorId == userId);

            if (course == null)
            {
                return NotFound();
            }

            return View(course);
        }

        // GET: Instructor/CreateLesson/5
        public IActionResult CreateLesson(int courseId)
        {
            ViewBag.CourseId = courseId;
            return View();
        }

        // POST: Instructor/CreateLesson
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateLesson(Lesson lesson)
        {
            if (ModelState.IsValid)
            {
                _context.Add(lesson);
                await _context.SaveChangesAsync();
                return RedirectToAction("ManageLessons", new { id = lesson.CourseId });
            }
            return View(lesson);
        }

        // GET: Instructor/UploadMaterial/5
        public IActionResult UploadMaterial(int lessonId)
        {
            ViewBag.LessonId = lessonId;
            return View();
        }

        // POST: Instructor/UploadMaterial
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadMaterial(LessonMaterial material, IFormFile file)
        {
            if (file != null && ModelState.IsValid)
            {
                var fileName = Path.GetFileName(file.FileName);
                var filePath = Path.Combine("wwwroot/materials", fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                material.FileUrl = "/materials/" + fileName;
                material.FileSize = file.Length;
                material.FileType = Path.GetExtension(fileName);

                _context.Add(material);
                await _context.SaveChangesAsync();

                return RedirectToAction("ManageLessons", new { id = material.Lesson.CourseId });
            }
            return View(material);
        }

        public async Task<IActionResult> Students(int courseId)
        {
            var userId = _userManager.GetUserId(User);
            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.Id == courseId && c.InstructorId == userId);

            if (course == null)
            {
                return NotFound();
            }

            var students = await _context.Enrollments
                .Include(e => e.Student)
                .Where(e => e.CourseId == courseId && e.Status == "Active")
                .ToListAsync();

            ViewBag.CourseName = course.Title;
            return View(students);
        }
    }
}