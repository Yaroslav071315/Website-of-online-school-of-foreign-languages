using System.ComponentModel.DataAnnotations;
using Website_of_online_school_of_foreign_languages.Models;

namespace Website_of_online_school_of_foreign_languages.ViewModels
{
    public class TakeTestViewModel
    {
        public Test Test { get; set; }
        public Dictionary<int, string> Answers { get; set; } = new Dictionary<int, string>();
        public DateTime StartTime { get; set; } = DateTime.UtcNow;
    }

    public class TestResultViewModel
    {
        public TestResult Result { get; set; }
        public double Percentage { get; set; }
        public string Grade { get; set; }
    }
}
