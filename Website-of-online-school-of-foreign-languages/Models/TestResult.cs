using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Website_of_online_school_of_foreign_languages.Models
{
    public class TestResult
    {
        public int Id { get; set; }

        public DateTime CompletedAt { get; set; } = DateTime.UtcNow;

        public int Score { get; set; }

        public int MaxScore { get; set; }

        public bool Passed { get; set; }

        public int TimeSpent { get; set; } // seconds

        // Foreign Keys
        [Required]
        public string StudentId { get; set; }

        public int TestId { get; set; }

        // Navigation properties
        public virtual ApplicationUser Student { get; set; }
        public virtual Test Test { get; set; }
    }
}