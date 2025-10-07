using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Website_of_online_school_of_foreign_languages.Models
{

    public class Answer
    {
        public int Id { get; set; }

        [Required]
        public string AnswerText { get; set; }

        public bool IsCorrect { get; set; }

        // Foreign Keys
        public int QuestionId { get; set; }

        // Navigation properties
        public virtual Question Question { get; set; }
    }
}