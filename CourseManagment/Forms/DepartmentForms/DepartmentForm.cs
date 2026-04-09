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
using CourseManagment.Forms.DepartmentForms;

namespace CourseManagment.Forms.DepartmentForms
{
    public partial class DepartmentForm : Form
    {
        private AppDbContext context = new AppDbContext();
        private DataGridView dataGrid;
        private int selectedDepartmentId = -1;

        public DepartmentForm()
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
            DepartmentsData.Controls.Add(dataGrid);
        }

        private void DataGrid_RowClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedDepartmentId = (int)dataGrid.Rows[e.RowIndex].Cells[0].Value;
            }
        }

        private void DepartmentForm_Load(object sender, EventArgs e)
        {
            Add.Click += Add_Click;
            Update.Click += Update_Click;
            Delete.Click += Delete_Click;
            LoadDepartments();
        }

        private void LoadDepartments()
        {
            try
            {
                using (AppDbContext freshContext = new AppDbContext())
                {
                    var departments = freshContext.Departments
                        .Include("Manager")
                        .ToList();
                    dataGrid.DataSource = departments.Select(d => new
                    {
                        d.DepartmentID,
                        d.Name,
                        d.Location,
                        ManagerName = d.Manager != null ? $"{d.Manager.FirstName} {d.Manager.LastName}" : "N/A"
                    }).ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading departments: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Add_Click(object sender, EventArgs e)
        {
            AddDepartmentForm form = new AddDepartmentForm();
            form.ShowDialog();
            LoadDepartments();
        }

        private void Update_Click(object sender, EventArgs e)
        {
            if (selectedDepartmentId == -1)
            {
                MessageBox.Show("Please select a department to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var department = context.Departments.FirstOrDefault(d => d.DepartmentID == selectedDepartmentId);
            if (department != null)
            {
                AddDepartmentForm form = new AddDepartmentForm(department);
                form.ShowDialog();
                LoadDepartments();
            }
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            if (selectedDepartmentId == -1)
            {
                MessageBox.Show("Please select a department to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Are you sure you want to delete this department?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    var department = context.Departments.FirstOrDefault(d => d.DepartmentID == selectedDepartmentId);
                    if (department != null)
                    {
                        context.Departments.Remove(department);
                        context.SaveChanges();
                        LoadDepartments();
                        MessageBox.Show("Department deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting department: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
