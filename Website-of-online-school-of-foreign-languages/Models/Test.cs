using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Website_of_online_school_of_foreign_languages.Models
{
    public class Test
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; }

        public string Description { get; set; }

        public int TimeLimit { get; set; } // minutes

        public int PassingScore { get; set; }

        public bool IsActive { get; set; } = true;

        // Foreign Keys
        public int LessonId { get; set; }

        // Navigation properties
        public virtual Lesson Lesson { get; set; }
        public virtual ICollection<Question> Questions { get; set; }
        public virtual ICollection<TestResult> TestResults { get; set; }
    }
}