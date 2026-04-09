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
using CourseManagment.Forms.StudentForms;

namespace CourseManagment.Forms
{
    public partial class StudentForm : Form
    {
        private AppDbContext context = new AppDbContext();
        private DataGridView dataGrid;
        private int selectedStudentId = -1;

        public StudentForm()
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
            StudentsData.Controls.Add(dataGrid);
        }

        private void DataGrid_RowClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedStudentId = (int)dataGrid.Rows[e.RowIndex].Cells[0].Value;
            }
        }

        private void StudentForm_Load(object sender, EventArgs e)
        {
            Add.Click += Add_Click;
            Update.Click += Update_Click;
            Delete.Click += Delete_Click;
            LoadStudents();
        }

        private void LoadStudents()
        {
            try
            {
                using (AppDbContext freshContext = new AppDbContext())
                {
                    var students = freshContext.Students.ToList();
                    dataGrid.DataSource = students.Select(s => new
                    {
                        s.ID,
                        s.FirstName,
                        s.LastName,
                        s.Phone
                    }).ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading students: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Add_Click(object sender, EventArgs e)
        {
            AddStudentForm form = new AddStudentForm();
            form.ShowDialog();
            LoadStudents();
        }

        private void Update_Click(object sender, EventArgs e)
        {
            if (selectedStudentId == -1)
            {
                MessageBox.Show("Please select a student to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var student = context.Students.FirstOrDefault(s => s.ID == selectedStudentId);
            if (student != null)
            {
                AddStudentForm form = new AddStudentForm(student);
                form.ShowDialog();
                LoadStudents();
            }
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            if (selectedStudentId == -1)
            {
                MessageBox.Show("Please select a student to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Are you sure you want to delete this student?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    var student = context.Students.FirstOrDefault(s => s.ID == selectedStudentId);
                    if (student != null)
                    {
                        context.Students.Remove(student);
                        context.SaveChanges();
                        LoadStudents();
                        MessageBox.Show("Student deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting student: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
