using System.ComponentModel.DataAnnotations;

namespace Website_of_online_school_of_foreign_languages.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalCourses { get; set; }
        public int TotalEnrollments { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class ReportsViewModel
    {
        public List<MonthlyRevenueDto> MonthlyRevenue { get; set; }
        public List<TopCourseDto> TopCourses { get; set; }
        public List<StudentActivityDto> StudentActivity { get; set; }
    }

    public class MonthlyRevenueDto
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal Revenue { get; set; }

        public string MonthName => new DateTime(Year, Month, 1).ToString("MMMM yyyy");
    }

    public class TopCourseDto
    {
        public string CourseTitle { get; set; }
        public int EnrollmentCount { get; set; }
        public decimal Revenue { get; set; }
    }

    public class StudentActivityDto
    {
        public string StudentId { get; set; }
        public string StudentName { get; set; }
        public int TestsCompleted { get; set; }
        public double AverageScore { get; set; }
    }
}