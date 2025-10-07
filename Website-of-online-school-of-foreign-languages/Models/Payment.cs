using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Website_of_online_school_of_foreign_languages.Models
{
    public class Payment
    {
        public int Id { get; set; }

        [Required]
        public decimal Amount { get; set; }

        [Required]
        public string Currency { get; set; } = "UAH";

        [Required]
        public string Status { get; set; } // Pending, Success, Failed, Refunded

        public string TransactionId { get; set; }

        public string PaymentMethod { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? CompletedAt { get; set; }

        // Foreign Keys
        [Required]
        public string UserId { get; set; }

        public int EnrollmentId { get; set; }

        // Navigation properties
        public virtual ApplicationUser User { get; set; }
        public virtual Enrollment Enrollment { get; set; }
    }
}