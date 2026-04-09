using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CourseManagment.Models
{
    public class Course
    {
        [Key]
        public int ID { get; set; }

        public int DepartmentID { get; set; }
        public int? InstructorID { get; set; }

        public int? Duration { get; set; }

        [MaxLength(255)]
        public string? Name { get; set; }

        // Navigation
        [ForeignKey(nameof(DepartmentID))]
        public Department? Department { get; set; }

        [ForeignKey(nameof(InstructorID))]
        public Instructor? Instructor { get; set; }

        public ICollection<CourseSession> CourseSessions { get; set; } = new List<CourseSession>();
        public ICollection<Course_Student> CourseStudents { get; set; } = new List<Course_Student>();

        public override string ToString() => Name ?? $"Course {ID}";
    }
}
