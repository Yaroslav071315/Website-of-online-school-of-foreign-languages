using System.ComponentModel.DataAnnotations;
using Website_of_online_school_of_foreign_languages.Models;

namespace Website_of_online_school_of_foreign_languages.ViewModels
{
    public class PaymentViewModel
    {
        [Required]
        public int EnrollmentId { get; set; }

        [Required]
        public decimal Amount { get; set; }

        [Required]
        [Display(Name = "Метод оплати")]
        public string PaymentMethod { get; set; }

        public Course Course { get; set; }
    }

    public class PaymentHistoryViewModel
    {
        public List<Payment> Payments { get; set; }
        public decimal TotalPaid { get; set; }
    }
}