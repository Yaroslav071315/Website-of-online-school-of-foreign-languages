using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Website_of_online_school_of_foreign_languages.Models
{
    public class BlogPost
    {
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; }

    [Required]
    public string Content { get; set; }

    public string ImageUrl { get; set; }

    public DateTime PublishedAt { get; set; } = DateTime.UtcNow;

    public bool IsPublished { get; set; } = true;

    // Foreign Keys
    [Required]
    public string AuthorId { get; set; }

    // Navigation properties
    public virtual ApplicationUser Author { get; set; }
    }
}