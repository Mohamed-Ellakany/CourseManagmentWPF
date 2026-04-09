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

namespace CourseManagment.Forms.CourseForms
{
    public partial class AddCourseForm : Form
    {
        private AppDbContext context = new AppDbContext();
        private Course course;
        private bool isEditMode = false;

        public AddCourseForm()
        {
            InitializeComponent();
            course = null;
            isEditMode = false;
        }

        public AddCourseForm(Course existingCourse)
        {
            InitializeComponent();
            course = existingCourse;
            isEditMode = true;
        }

        private void AddCourseForm_Load(object sender, EventArgs e)
        {
            Save.Click += Save_Click;
            Cancel.Click += Cancel_Click;

            LoadDepartments();
            LoadInstructors();

            if (isEditMode && course != null)
            {
                this.Text = "Edit Course";
                CourseName.Text = course.Name;
                Department.SelectedValue = course.DepartmentID;
                if (course.InstructorID.HasValue)
                    Instructor.SelectedValue = course.InstructorID.Value;
                Duration.Text = course.Duration?.ToString() ?? "";
            }
            else
            {
                this.Text = "Add Course";
            }
        }

        private void LoadDepartments()
        {
            try
            {
                var departments = context.Departments.ToList();
                Department.DataSource = departments;
                Department.DisplayMember = "Name";
                Department.ValueMember = "DepartmentID";
                if (Department.Items.Count == 0)
                    Department.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading departments: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadInstructors()
        {
            try
            {
                var instructors = context.Instructors.ToList();
                var instructorList = instructors.Select(i => new { ID = i.ID, Name = $"{i.FirstName} {i.LastName}" }).ToList();
                Instructor.DataSource = instructorList;
                Instructor.DisplayMember = "Name";
                Instructor.ValueMember = "ID";
                if (Instructor.Items.Count == 0)
                    Instructor.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading instructors: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Save_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            try
            {
                if (isEditMode && course != null)
                {
                    using (AppDbContext updateContext = new AppDbContext())
                    {
                        var existingCourse = updateContext.Courses.Find(course.ID);
                        if (existingCourse != null)
                        {
                            existingCourse.Name = CourseName.Text;
                            existingCourse.DepartmentID = (int)Department.SelectedValue;
                            existingCourse.InstructorID = Instructor.SelectedValue != null ? (int?)Instructor.SelectedValue : null;
                            if (int.TryParse(Duration.Text, out int duration))
                                existingCourse.Duration = duration;
                            updateContext.SaveChanges();
                            MessageBox.Show("Course updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                else
                {
                    var newCourse = new Course
                    {
                        Name = CourseName.Text,
                        DepartmentID = (int)Department.SelectedValue,
                        InstructorID = Instructor.SelectedValue != null ? (int?)Instructor.SelectedValue : null,
                        Duration = int.TryParse(Duration.Text, out int d) ? d : (int?)null
                    };
                    context.Courses.Add(newCourse);
                    context.SaveChanges();
                    MessageBox.Show("Course added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving course: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(CourseName.Text))
            {
                MessageBox.Show("Course Name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (Department.SelectedValue == null)
            {
                MessageBox.Show("Department is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
    }
}
