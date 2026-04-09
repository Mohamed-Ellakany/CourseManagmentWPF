using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using CourseManagment.Data;
using CourseManagment.Models;
using CourseManagment.Forms.CourseForms;

namespace CourseManagment.Forms.CourseForms
{
    public partial class CourseForm : Form
    {
        private AppDbContext context = new AppDbContext();
        private DataGridView dataGrid;
        private int selectedCourseId = -1;

        public CourseForm()
        {
            InitializeComponent();
            InitializeDataGrid();
        }

        private void InitializeDataGrid()
        {
            dataGrid = new DataGridView();
            dataGrid.Location = new Point(12, 41);
            dataGrid.Size = new Size(782, 412);
            dataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGrid.ReadOnly = true;
            dataGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGrid.CellClick += DataGrid_RowClick;
            CoursesData.Controls.Add(dataGrid);
        }

        private void DataGrid_RowClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedCourseId = (int)dataGrid.Rows[e.RowIndex].Cells[0].Value;
            }
        }

        private void CourseForm_Load(object sender, EventArgs e)
        {
            Add.Click += Add_Click;
            Update.Click += Update_Click;
            Delete.Click += Delete_Click;
            LoadCourses();
        }

        private void LoadCourses()
        {
            try
            {
                using (AppDbContext freshContext = new AppDbContext())
                {
                    var courses = freshContext.Courses
                        .Include("Department")
                        .Include("Instructor")
                        .ToList();
                    dataGrid.DataSource = courses.Select(c => new
                    {
                        c.ID,
                        CourseName = c.Name,
                        DepartmentName = c.Department?.Name ?? "N/A",
                        InstructorName = c.Instructor != null ? $"{c.Instructor.FirstName} {c.Instructor.LastName}" : "N/A",
                        c.Duration
                    }).ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading courses: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Add_Click(object sender, EventArgs e)
        {
            AddCourseForm form = new AddCourseForm();
            form.ShowDialog();
            LoadCourses();
        }

        private void Update_Click(object sender, EventArgs e)
        {
            if (selectedCourseId == -1)
            {
                MessageBox.Show("Please select a course to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var course = context.Courses.FirstOrDefault(c => c.ID == selectedCourseId);
            if (course != null)
            {
                AddCourseForm form = new AddCourseForm(course);
                form.ShowDialog();
                LoadCourses();
            }
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            if (selectedCourseId == -1)
            {
                MessageBox.Show("Please select a course to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Are you sure you want to delete this course?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    var course = context.Courses.FirstOrDefault(c => c.ID == selectedCourseId);
                    if (course != null)
                    {
                        context.Courses.Remove(course);
                        context.SaveChanges();
                        LoadCourses();
                        MessageBox.Show("Course deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting course: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
