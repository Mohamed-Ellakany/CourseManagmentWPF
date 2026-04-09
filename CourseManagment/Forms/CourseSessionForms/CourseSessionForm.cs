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
using CourseManagment.Forms.CourseSessionForms;

namespace CourseManagment.Forms.CourseSessionForms
{
    public partial class CourseSessionForm : Form
    {
        private AppDbContext context = new AppDbContext();
        private DataGridView dataGrid;
        private int selectedSessionId = -1;
        private int selectedCourseId = -1;

        public CourseSessionForm()
        {
            InitializeComponent();
            InitializeDataGrid();
        }

        private void InitializeDataGrid()
        {
            dataGrid = new DataGridView();
            dataGrid.Location = new Point(12, 41);
            dataGrid.Size = new Size(782, 357);
            dataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGrid.ReadOnly = true;
            dataGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGrid.CellClick += DataGrid_RowClick;
            SessionsData.Controls.Add(dataGrid);
        }

        private void DataGrid_RowClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedSessionId = (int)dataGrid.Rows[e.RowIndex].Cells[0].Value;
            }
        }

        private void CourseSessionForm_Load(object sender, EventArgs e)
        {
            Add.Click += Add_Click;
            Update.Click += Update_Click;
            Delete.Click += Delete_Click;
            CourseSelect.SelectedIndexChanged += CourseSelect_SelectedIndexChanged;
            LoadCourses();
        }

        private void LoadCourses()
        {
            try
            {
                using (AppDbContext freshContext = new AppDbContext())
                {
                    var courses = freshContext.Courses.ToList();
                    CourseSelect.DataSource = courses;
                    CourseSelect.DisplayMember = "Name";
                    CourseSelect.ValueMember = "ID";
                    if (CourseSelect.Items.Count == 0)
                        CourseSelect.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading courses: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CourseSelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CourseSelect.SelectedValue != null && int.TryParse(CourseSelect.SelectedValue.ToString(), out int courseId))
            {
                selectedCourseId = courseId;
                LoadSessions(courseId);
            }
            else
            {
                dataGrid.DataSource = null;
            }
        }

        private void LoadSessions(int courseId)
        {
            try
            {
                using (AppDbContext freshContext = new AppDbContext())
                {
                    var sessions = freshContext.CourseSessions
                        .Where(s => s.CourseID == courseId)
                        .Include("Instructor")
                        .ToList();
                    dataGrid.DataSource = sessions.Select(s => new
                    {
                        s.Id,
                        s.Title,
                        Date = s.Date?.ToString("yyyy-MM-dd") ?? "N/A",
                        Time = s.Date?.ToString("HH:mm") ?? "N/A",
                        InstructorName = s.Instructor != null ? $"{s.Instructor.FirstName} {s.Instructor.LastName}" : "N/A"
                    }).ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading sessions: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Add_Click(object sender, EventArgs e)
        {
            if (selectedCourseId == -1)
            {
                MessageBox.Show("Please select a course first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AddCourseSessionForm form = new AddCourseSessionForm(selectedCourseId);
            form.ShowDialog();
            LoadSessions(selectedCourseId);
        }

        private void Update_Click(object sender, EventArgs e)
        {
            if (selectedSessionId == -1)
            {
                MessageBox.Show("Please select a session to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var session = context.CourseSessions.FirstOrDefault(s => s.Id == selectedSessionId);
            if (session != null)
            {
                AddCourseSessionForm form = new AddCourseSessionForm(session);
                form.ShowDialog();
                LoadSessions(selectedCourseId);
            }
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            if (selectedSessionId == -1)
            {
                MessageBox.Show("Please select a session to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Are you sure you want to delete this session?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    var session = context.CourseSessions.FirstOrDefault(s => s.Id == selectedSessionId);
                    if (session != null)
                    {
                        context.CourseSessions.Remove(session);
                        context.SaveChanges();
                        LoadSessions(selectedCourseId);
                        MessageBox.Show("Session deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting session: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
