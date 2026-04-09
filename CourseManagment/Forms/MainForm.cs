using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using CourseManagment.Data;
using CourseManagment.Forms;
using CourseManagment.Forms.StudentForms;
using CourseManagment.Forms.CourseForms;
using CourseManagment.Forms.InstructorForms;
using CourseManagment.Forms.DepartmentForms;
using CourseManagment.Forms.CourseSessionForms;
using CourseManagment.Forms.AttendanceForms;

namespace CourseManagment
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void LoadRowCounts()
        {
            try
            {
                using (AppDbContext context = new AppDbContext())
                {
                    StudentNum.Text = context.Students.Count().ToString();
                    InstructorNum.Text = context.Instructors.Count().ToString();
                    CourseNum.Text = context.Courses.Count().ToString();
                    DepartmentNum.Text = context.Departments.Count().ToString();
                    CourseSessionNum.Text = context.CourseSessions.Count().ToString();
                    AttendanceNum.Text = context.CourseSessionAttendances.Count().ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading row counts: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            Students.Click += Students_Click;
            Instructors.Click += Instructors_Click;
            Courses.Click += Courses_Click;
            Departments.Click += Departments_Click;
            CourseSessions.Click += CourseSessions_Click;
            Attendance.Click += Attendance_Click;
            LoadRowCounts();
        }

        private void Students_Click(object sender, EventArgs e)
        {
            StudentForm form = new StudentForm();
            form.Show();
        }

        private void Instructors_Click(object sender, EventArgs e)
        {
            InstructorForm form = new InstructorForm();
            form.Show();
        }

        private void Courses_Click(object sender, EventArgs e)
        {
            CourseForm form = new CourseForm();
            form.Show();
        }

        private void Departments_Click(object sender, EventArgs e)
        {
            DepartmentForm form = new DepartmentForm();
            form.Show();
        }

        private void CourseSessions_Click(object sender, EventArgs e)
        {
            CourseSessionForm form = new CourseSessionForm();
            form.Show();
        }

        private void Attendance_Click(object sender, EventArgs e)
        {
            CourseSessionAttendanceForm form = new CourseSessionAttendanceForm();
            form.Show();
        }

        private void Enrollment_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Enrollment form not yet implemented.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
