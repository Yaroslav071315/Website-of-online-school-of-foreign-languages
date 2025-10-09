using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Website_of_online_school_of_foreign_languages.Models;
using Website_of_online_school_of_foreign_languages.Data;
using Website_of_online_school_of_foreign_languages.Services;
using Website_of_online_school_of_foreign_languages.ViewModels;
using System.Threading.Tasks;

namespace Website_of_online_school_of_foreign_languages.Controllers
{
    [Authorize]
    public class PaymentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IPaymentService _paymentService;

        public PaymentsController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IPaymentService paymentService)
        {
            _context = context;
            _userManager = userManager;
            _paymentService = paymentService;
        }

        public async Task<IActionResult> Payment(int enrollmentId)
        {
            var enrollment = await _context.Enrollments
                .Include(e => e.Course)
                .FirstOrDefaultAsync(e => e.Id == enrollmentId);

            if (enrollment == null)
            {
                return NotFound();
            }

            return View(enrollment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessPayment(int enrollmentId, string paymentMethod)
        {
            var userId = _userManager.GetUserId(User);
            var enrollment = await _context.Enrollments
                .Include(e => e.Course)
                .FirstOrDefaultAsync(e => e.Id == enrollmentId);

            if (enrollment == null)
            {
                return NotFound();
            }

            var payment = new Payment
            {
                UserId = userId,
                EnrollmentId = enrollmentId,
                Amount = enrollment.Course.Price,
                PaymentMethod = paymentMethod,
                Status = "Pending"
            };

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            // Process payment through payment gateway
            var result = await _paymentService.ProcessPaymentAsync(payment);

            if (result.Success)
            {
                payment.Status = "Success";
                payment.TransactionId = result.TransactionId;
                payment.CompletedAt = DateTime.UtcNow;

                enrollment.Status = "Active";
                enrollment.PaidAmount = payment.Amount;

                await _context.SaveChangesAsync();

                return RedirectToAction("PaymentSuccess", new { id = payment.Id });
            }
            else
            {
                payment.Status = "Failed";
                await _context.SaveChangesAsync();

                return RedirectToAction("PaymentFailed", new { id = payment.Id });
            }
        }

        public async Task<IActionResult> PaymentSuccess(int id)
        {
            var payment = await _context.Payments
                .Include(p => p.Enrollment)
                    .ThenInclude(e => e.Course)
                .FirstOrDefaultAsync(p => p.Id == id);

            return View(payment);
        }

        public async Task<IActionResult> PaymentFailed(int id)
        {
            var payment = await _context.Payments
                .Include(p => p.Enrollment)
                    .ThenInclude(e => e.Course)
                .FirstOrDefaultAsync(p => p.Id == id);

            return View(payment);
        }
    }
}