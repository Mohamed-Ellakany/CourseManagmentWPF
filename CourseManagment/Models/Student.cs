using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CourseManagment.Models
{
    public class Student
    {
        [Key]
        public int ID { get; set; }

        [Required, MaxLength(255)]
        public string FirstName { get; set; } = "";

        [Required, MaxLength(255)]
        public string LastName { get; set; } = "";

        [Required, MaxLength(255)]
        public string Phone { get; set; } = "";

        // Navigation
        public ICollection<Course_Student> CourseStudents { get; set; } = new List<Course_Student>();
        public ICollection<CourseSessionAttendance> Attendances { get; set; } = new List<CourseSessionAttendance>();

        public override string ToString() => $"{FirstName} {LastName}";
    }
}
