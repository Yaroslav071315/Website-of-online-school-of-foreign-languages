using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Website_of_online_school_of_foreign_languages.Models
{
    public class LessonMaterial
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; }

        [Required]
        public string FileUrl { get; set; }

        [Required]
        public string FileType { get; set; } // PDF, Video, Document

        public long FileSize { get; set; }

        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        public DateTime? ExpiryDate { get; set; }

        // Foreign Keys
        public int LessonId { get; set; }

        // Navigation properties
        public virtual Lesson Lesson { get; set; }
    }

}