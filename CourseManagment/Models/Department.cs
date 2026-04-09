using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CourseManagment.Models
{
    public class Department
    {
        [Key]
        public int DepartmentID { get; set; }

        public int? ManagerID { get; set; }   // FK to Instructor

        [Required, MaxLength(255)]
        public string Name { get; set; } = "";

        [MaxLength(255)]
        public string? Location { get; set; }

        // Navigation
        [ForeignKey(nameof(ManagerID))]
        public Instructor? Manager { get; set; }

        public ICollection<Instructor> Instructors { get; set; } = new List<Instructor>();
        public ICollection<Course> Courses { get; set; } = new List<Course>();

        public override string ToString() => Name;
    }
}
