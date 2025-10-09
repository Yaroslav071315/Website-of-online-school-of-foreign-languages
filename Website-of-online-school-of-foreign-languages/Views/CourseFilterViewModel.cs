using System.ComponentModel.DataAnnotations;
using Website_of_online_school_of_foreign_languages.Models;

namespace Website_of_online_school_of_foreign_languages.ViewModels
{
    public class CourseFilterViewModel
    {
        public string SearchString { get; set; }
        public string Language { get; set; }
        public string Level { get; set; }
        public string Format { get; set; }
        public List<Course> Courses { get; set; }
    }

    public class CourseDetailsViewModel
    {
        public Course Course { get; set; }
        public bool IsEnrolled { get; set; }
        public int AvailableSeats { get; set; }
        public double AverageRating { get; set; }
        public int TotalReviews { get; set; }
    }

    public class EnrollmentViewModel
    {
        [Required]
        public int CourseId { get; set; }

        [Required]
        [Display(Name = "Дата початку")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        public Course Course { get; set; }
    }
}