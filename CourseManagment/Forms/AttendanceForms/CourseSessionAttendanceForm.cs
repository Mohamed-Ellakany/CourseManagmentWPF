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
using CourseManagment.Forms.AttendanceForms;

namespace CourseManagment.Forms.AttendanceForms
{
    public partial class CourseSessionAttendanceForm : Form
    {
        private AppDbContext context = new AppDbContext();
        private DataGridView dataGrid;
        private int selectedAttendanceId = -1;
        private int selectedSessionId = -1;

        public CourseSessionAttendanceForm()
        {
            InitializeComponent();
            InitializeDataGrid();
        }

        private void InitializeDataGrid()
        {
            dataGrid = new DataGridView();
            dataGrid.Location = new Point(12, 96);
            dataGrid.Size = new Size(782, 357);
            dataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGrid.ReadOnly = true;
            dataGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGrid.CellClick += DataGrid_RowClick;
            AttendanceData.Controls.Add(dataGrid);
        }

        private void DataGrid_RowClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedAttendanceId = (int)dataGrid.Rows[e.RowIndex].Cells[0].Value;
            }
        }

        private void CourseSessionAttendanceForm_Load(object sender, EventArgs e)
        {
            Add.Click += Add_Click;
            Update.Click += Update_Click;
            Delete.Click += Delete_Click;
            CourseSelect.SelectedIndexChanged += CourseSelect_SelectedIndexChanged;
            SessionSelect.SelectedIndexChanged += SessionSelect_SelectedIndexChanged;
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
                LoadSessions(courseId);
            }
            else
            {
                SessionSelect.DataSource = null;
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
                        .ToList();
                    SessionSelect.DataSource = sessions;
                    SessionSelect.DisplayMember = "Title";
                    SessionSelect.ValueMember = "Id";
                    if (SessionSelect.Items.Count == 0)
                        SessionSelect.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading sessions: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SessionSelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (SessionSelect.SelectedValue != null && int.TryParse(SessionSelect.SelectedValue.ToString(), out int sessionId))
            {
                selectedSessionId = sessionId;
                LoadAttendance(sessionId);
            }
            else
            {
                dataGrid.DataSource = null;
            }
        }

        private void LoadAttendance(int sessionId)
        {
            try
            {
                using (AppDbContext freshContext = new AppDbContext())
                {
                    var attendances = freshContext.CourseSessionAttendances
                        .Where(a => a.CourseSessionId == sessionId)
                        .Include("Student")
                        .ToList();
                    dataGrid.DataSource = attendances.Select(a => new
                    {
                        a.Id,
                        StudentName = a.Student != null ? $"{a.Student.FirstName} {a.Student.LastName}" : "N/A",
                        a.Grade,
                        a.Notes
                    }).ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading attendance: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Add_Click(object sender, EventArgs e)
        {
            if (selectedSessionId == -1)
            {
                MessageBox.Show("Please select a course session first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AddCourseSessionAttendanceForm form = new AddCourseSessionAttendanceForm(selectedSessionId);
            form.ShowDialog();
            LoadAttendance(selectedSessionId);
        }

        private void Update_Click(object sender, EventArgs e)
        {
            if (selectedAttendanceId == -1)
            {
                MessageBox.Show("Please select an attendance record to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var attendance = context.CourseSessionAttendances.FirstOrDefault(a => a.Id == selectedAttendanceId);
            if (attendance != null)
            {
                AddCourseSessionAttendanceForm form = new AddCourseSessionAttendanceForm(attendance);
                form.ShowDialog();
                LoadAttendance(selectedSessionId);
            }
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            if (selectedAttendanceId == -1)
            {
                MessageBox.Show("Please select an attendance record to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Are you sure you want to delete this attendance record?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    var attendance = context.CourseSessionAttendances.FirstOrDefault(a => a.Id == selectedAttendanceId);
                    if (attendance != null)
                    {
                        context.CourseSessionAttendances.Remove(attendance);
                        context.SaveChanges();
                        LoadAttendance(selectedSessionId);
                        MessageBox.Show("Attendance record deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting attendance: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
