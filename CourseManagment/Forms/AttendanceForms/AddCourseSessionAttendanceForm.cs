using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using CourseManagment.Data;
using CourseManagment.Models;

namespace CourseManagment.Forms.AttendanceForms
{
    public partial class AddCourseSessionAttendanceForm : Form
    {
        private AppDbContext context = new AppDbContext();
        private CourseSessionAttendance attendance;
        private int sessionId;
        private bool isEditMode = false;

        public AddCourseSessionAttendanceForm(int sessionId)
        {
            InitializeComponent();
            this.sessionId = sessionId;
            attendance = null;
            isEditMode = false;
        }

        public AddCourseSessionAttendanceForm(CourseSessionAttendance existingAttendance)
        {
            InitializeComponent();
            attendance = existingAttendance;
            sessionId = existingAttendance.CourseSessionId;
            isEditMode = true;
        }

        private void AddCourseSessionAttendanceForm_Load(object sender, EventArgs e)
        {
            Save.Click += Save_Click;
            Cancel.Click += Cancel_Click;

            LoadStudents();

            if (isEditMode && attendance != null)
            {
                this.Text = "Edit Attendance";
                Student.SelectedValue = attendance.StudentID;
                Grade.Text = attendance.Grade?.ToString() ?? "";
                Notes.Text = attendance.Notes;
            }
            else
            {
                this.Text = "Add Attendance";
            }
        }

        private void LoadStudents()
        {
            try
            {
                var students = context.Students.ToList();
                var studentList = students.Select(s => new { ID = s.ID, Name = $"{s.FirstName} {s.LastName}" }).ToList();
                Student.DataSource = studentList;
                Student.DisplayMember = "Name";
                Student.ValueMember = "ID";
                if (Student.Items.Count == 0)
                    Student.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading students: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Save_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            try
            {
                int? grade = null;
                if (!string.IsNullOrWhiteSpace(Grade.Text) && int.TryParse(Grade.Text, out int gradeValue))
                    grade = gradeValue;

                if (isEditMode && attendance != null)
                {
                    using (AppDbContext updateContext = new AppDbContext())
                    {
                        var existingAttendance = updateContext.CourseSessionAttendances.Find(attendance.Id);
                        if (existingAttendance != null)
                        {
                            existingAttendance.StudentID = (int)Student.SelectedValue;
                            existingAttendance.Grade = grade;
                            existingAttendance.Notes = Notes.Text;
                            updateContext.SaveChanges();
                            MessageBox.Show("Attendance updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                else
                {
                    var newAttendance = new CourseSessionAttendance
                    {
                        CourseSessionId = sessionId,
                        StudentID = (int)Student.SelectedValue,
                        Grade = grade,
                        Notes = Notes.Text
                    };
                    context.CourseSessionAttendances.Add(newAttendance);
                    context.SaveChanges();
                    MessageBox.Show("Attendance added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving attendance: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool ValidateInputs()
        {
            if (Student.SelectedValue == null)
            {
                MessageBox.Show("Student is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
    }
}
