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

namespace CourseManagment.Forms.DepartmentForms
{
    public partial class AddDepartmentForm : Form
    {
        private AppDbContext context = new AppDbContext();
        private Department department;
        private bool isEditMode = false;

        public AddDepartmentForm()
        {
            InitializeComponent();
            department = null;
            isEditMode = false;
        }

        public AddDepartmentForm(Department existingDepartment)
        {
            InitializeComponent();
            department = existingDepartment;
            isEditMode = true;
        }

        private void AddDepartmentForm_Load(object sender, EventArgs e)
        {
            Save.Click += Save_Click;
            Cancel.Click += Cancel_Click;

            LoadManagers();

            if (isEditMode && department != null)
            {
                this.Text = "Edit Department";
                DepartmentName.Text = department.Name;
                Location.Text = department.Location;
                if (department.ManagerID.HasValue)
                    Manager.SelectedValue = department.ManagerID.Value;
            }
            else
            {
                this.Text = "Add Department";
            }
        }

        private void LoadManagers()
        {
            try
            {
                var managers = context.Instructors.ToList();
                var managerList = managers.Select(m => new { ID = m.ID, Name = $"{m.FirstName} {m.LastName}" }).ToList();
                Manager.DataSource = managerList;
                Manager.DisplayMember = "Name";
                Manager.ValueMember = "ID";
                if (Manager.Items.Count == 0)
                    Manager.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading managers: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Save_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            try
            {
                if (isEditMode && department != null)
                {
                    using (AppDbContext updateContext = new AppDbContext())
                    {
                        var existingDepartment = updateContext.Departments.Find(department.DepartmentID);
                        if (existingDepartment != null)
                        {
                            existingDepartment.Name = DepartmentName.Text;
                            existingDepartment.Location = Location.Text;
                            existingDepartment.ManagerID = Manager.SelectedValue != null ? (int?)Manager.SelectedValue : null;
                            updateContext.SaveChanges();
                            MessageBox.Show("Department updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                else
                {
                    var newDepartment = new Department
                    {
                        Name = DepartmentName.Text,
                        Location = Location.Text,
                        ManagerID = Manager.SelectedValue != null ? (int?)Manager.SelectedValue : null
                    };
                    context.Departments.Add(newDepartment);
                    context.SaveChanges();
                    MessageBox.Show("Department added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving department: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(DepartmentName.Text))
            {
                MessageBox.Show("Department Name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
    }
}
