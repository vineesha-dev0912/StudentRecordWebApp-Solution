using System.ComponentModel.DataAnnotations;
namespace StudentRecordWebApp.Models
{
    public class Student
    {
        public int Id { get; set; }

        public int RollNumber { get; set; }

        [Required]
        [StringLength(30)]
        public string Name { get; set; }

        [Range(1, 100, ErrorMessage = "Maths must be between 1 and 100")]
        public int Maths { get; set; }

        [Range(1, 100, ErrorMessage = "Physics must be between 1 and 100")]
        public int Physics { get; set; }

        [Range(1, 100, ErrorMessage = "Chemistry must be between 1 and 100")]
        public int Chemistry { get; set; }

        [Range(1, 100, ErrorMessage = "English must be between 1 and 100")]
        public int English { get; set; }

        [Range(1, 100, ErrorMessage = "Programming must be between 1 and 100")]
        public int Programming { get; set; }

        public bool IsActive { get; set; }
        // ✅ Total Marks
        public int Total => Maths + Physics + Chemistry + English + Programming;

        // ✅ Grade based on Total
        public string Grade
        {
            get
            {
                if (Total >= 470) return "A+";
                else if (Total >= 450) return "A";
                else if (Total >= 400) return "B+";
                else if (Total >= 350) return "B";
                else return "Failed";
            }
        }
        public string? Password { get; set; } // Added for password functionality
    }
}
