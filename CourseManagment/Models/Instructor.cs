using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CourseManagment.Models
{
    public class Instructor
    {
        [Key]
        public int ID { get; set; }

        public int DepartmentID { get; set; }

        [Required, MaxLength(255)]
        public string FirstName { get; set; } = "";

        [Required, MaxLength(255)]
        public string LastName { get; set; } = "";

        [Required, MaxLength(255)]
        public string Phone { get; set; } = "";

        // Navigation
        [ForeignKey(nameof(DepartmentID))]
        public Department? Department { get; set; }

        public ICollection<Course> Courses { get; set; } = new List<Course>();
        public ICollection<CourseSession> CourseSessions { get; set; } = new List<CourseSession>();

        public override string ToString() => $"{FirstName} {LastName}";
    }
}
