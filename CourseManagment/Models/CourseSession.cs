using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CourseManagment.Models
{
    public class CourseSession
    {
        [Key]
        public int Id { get; set; }

        public int CourseID { get; set; }
        public int? InstructorID { get; set; }

        public DateTime? Date { get; set; }

        [MaxLength(255)]
        public string? Title { get; set; }

        // Navigation
        [ForeignKey(nameof(CourseID))]
        public Course? Course { get; set; }

        [ForeignKey(nameof(InstructorID))]
        public Instructor? Instructor { get; set; }

        public ICollection<CourseSessionAttendance> Attendances { get; set; } = new List<CourseSessionAttendance>();

        public override string ToString() => Title ?? $"Session {Id}";
    }
}
