using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CourseManagment.Models
{
    public class Course_Student
    {
        [Key, Column(Order = 0)]
        public int CourseID { get; set; }

        [Key, Column(Order = 1)]
        public int StudentID { get; set; }

        // Navigation
        [ForeignKey(nameof(CourseID))]
        public Course? Course { get; set; }

        [ForeignKey(nameof(StudentID))]
        public Student? Student { get; set; }
    }
}
