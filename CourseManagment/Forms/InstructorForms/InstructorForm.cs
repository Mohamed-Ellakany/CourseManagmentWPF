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
using CourseManagment.Forms.InstructorForms;

namespace CourseManagment.Forms.InstructorForms
{
    public partial class InstructorForm : Form
    {
        private AppDbContext context = new AppDbContext();
        private DataGridView dataGrid;
        private int selectedInstructorId = -1;

        public InstructorForm()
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
            InstructorsData.Controls.Add(dataGrid);
        }

        private void DataGrid_RowClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedInstructorId = (int)dataGrid.Rows[e.RowIndex].Cells[0].Value;
            }
        }

        private void InstructorForm_Load(object sender, EventArgs e)
        {
            Add.Click += Add_Click;
            Update.Click += Update_Click;
            Delete.Click += Delete_Click;
            LoadInstructors();
        }

        private void LoadInstructors()
        {
            try
            {
                using (AppDbContext freshContext = new AppDbContext())
                {
                    var instructors = freshContext.Instructors
                        .Include("Department")
                        .ToList();
                    dataGrid.DataSource = instructors.Select(i => new
                    {
                        i.ID,
                        i.FirstName,
                        i.LastName,
                        DepartmentName = i.Department?.Name ?? "N/A"
                    }).ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading instructors: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Add_Click(object sender, EventArgs e)
        {
            AddInstructorForm form = new AddInstructorForm();
            form.ShowDialog();
            LoadInstructors();
        }

        private void Update_Click(object sender, EventArgs e)
        {
            if (selectedInstructorId == -1)
            {
                MessageBox.Show("Please select an instructor to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var instructor = context.Instructors.FirstOrDefault(i => i.ID == selectedInstructorId);
            if (instructor != null)
            {
                AddInstructorForm form = new AddInstructorForm(instructor);
                form.ShowDialog();
                LoadInstructors();
            }
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            if (selectedInstructorId == -1)
            {
                MessageBox.Show("Please select an instructor to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Are you sure you want to delete this instructor?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    var instructor = context.Instructors.FirstOrDefault(i => i.ID == selectedInstructorId);
                    if (instructor != null)
                    {
                        context.Instructors.Remove(instructor);
                        context.SaveChanges();
                        LoadInstructors();
                        MessageBox.Show("Instructor deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting instructor: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
