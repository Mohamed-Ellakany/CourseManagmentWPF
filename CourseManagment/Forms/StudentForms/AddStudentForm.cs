using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using CourseManagment.Data;
using CourseManagment.Models;

namespace CourseManagment.Forms.StudentForms
{
    public partial class AddStudentForm : Form
    {
        private AppDbContext context = new AppDbContext();
        private Student student;
        private bool isEditMode = false;

        public AddStudentForm()
        {
            InitializeComponent();
            student = null;
            isEditMode = false;
        }

        public AddStudentForm(Student existingStudent)
        {
            InitializeComponent();
            student = existingStudent;
            isEditMode = true;
        }

        private void AddStudentForm_Load(object sender, EventArgs e)
        {
            Save.Click += Save_Click;
            Cancel.Click += Cancel_Click;

            if (isEditMode && student != null)
            {
                this.Text = "Edit Student";
                FirstName.Text = student.FirstName;
                LastName.Text = student.LastName;
                PhoneNumber.Text = student.Phone;
            }
            else
            {
                this.Text = "Add Student";
            }
        }

        private void Save_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            try
            {
                if (isEditMode && student != null)
                {
                    using (AppDbContext updateContext = new AppDbContext())
                    {
                        var existingStudent = updateContext.Students.Find(student.ID);
                        if (existingStudent != null)
                        {
                            existingStudent.FirstName = FirstName.Text;
                            existingStudent.LastName = LastName.Text;
                            existingStudent.Phone = PhoneNumber.Text;
                            updateContext.SaveChanges();
                            MessageBox.Show("Student updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                else
                {
                    var newStudent = new Student
                    {
                        FirstName = FirstName.Text,
                        LastName = LastName.Text,
                        Phone = PhoneNumber.Text
                    };
                    context.Students.Add(newStudent);
                    context.SaveChanges();
                    MessageBox.Show("Student added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving student: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

            if (string.IsNullOrWhiteSpace(PhoneNumber.Text))
            {
                MessageBox.Show("Phone Number is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
    }
}
