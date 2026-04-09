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

namespace CourseManagment.Forms.InstructorForms
{
    public partial class AddInstructorForm : Form
    {
        private AppDbContext context = new AppDbContext();
        private Instructor instructor;
        private bool isEditMode = false;

        public AddInstructorForm()
        {
            InitializeComponent();
            instructor = null;
            isEditMode = false;
        }

        public AddInstructorForm(Instructor existingInstructor)
        {
            InitializeComponent();
            instructor = existingInstructor;
            isEditMode = true;
        }

        private void AddInstructorForm_Load(object sender, EventArgs e)
        {
            Save.Click += Save_Click;
            Cancel.Click += Cancel_Click;

            LoadDepartments();

            if (isEditMode && instructor != null)
            {
                this.Text = "Edit Instructor";
                FirstName.Text = instructor.FirstName;
                LastName.Text = instructor.LastName;
                Department.SelectedValue = instructor.DepartmentID;
            }
            else
            {
                this.Text = "Add Instructor";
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

        private void Save_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            try
            {
                if (isEditMode && instructor != null)
                {
                    using (AppDbContext updateContext = new AppDbContext())
                    {
                        var existingInstructor = updateContext.Instructors.Find(instructor.ID);
                        if (existingInstructor != null)
                        {
                            existingInstructor.FirstName = FirstName.Text;
                            existingInstructor.LastName = LastName.Text;
                            existingInstructor.DepartmentID = (int)Department.SelectedValue;
                            updateContext.SaveChanges();
                            MessageBox.Show("Instructor updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                else
                {
                    var newInstructor = new Instructor
                    {
                        FirstName = FirstName.Text,
                        LastName = LastName.Text,
                        DepartmentID = (int)Department.SelectedValue
                    };
                    context.Instructors.Add(newInstructor);
                    context.SaveChanges();
                    MessageBox.Show("Instructor added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving instructor: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(FirstName.Text))
            {
                MessageBox.Show("First Name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(LastName.Text))
            {
                MessageBox.Show("Last Name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
