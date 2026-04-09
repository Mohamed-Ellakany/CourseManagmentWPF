using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CourseManagment.Models
{
    public class CourseSessionAttendance
    {
        [Key]
        public int Id { get; set; }

        public int CourseSessionId { get; set; }
        public int StudentID { get; set; }

        public int? Grade { get; set; }

        [MaxLength]
        public string? Notes { get; set; }

        // Navigation
        [ForeignKey(nameof(CourseSessionId))]
        public CourseSession? CourseSession { get; set; }

        [ForeignKey(nameof(StudentID))]
        public Student? Student { get; set; }
    }
}
