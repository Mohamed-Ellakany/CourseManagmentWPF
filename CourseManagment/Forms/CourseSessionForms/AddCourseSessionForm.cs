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

namespace CourseManagment.Forms.CourseSessionForms
{
    public partial class AddCourseSessionForm : Form
    {
        private AppDbContext context = new AppDbContext();
        private CourseSession session;
        private int courseId;
        private bool isEditMode = false;

        public AddCourseSessionForm(int courseId)
        {
            InitializeComponent();
            this.courseId = courseId;
            session = null;
            isEditMode = false;
        }

        public AddCourseSessionForm(CourseSession existingSession)
        {
            InitializeComponent();
            session = existingSession;
            courseId = existingSession.CourseID;
            isEditMode = true;
        }

        private void AddCourseSessionForm_Load(object sender, EventArgs e)
        {
            Save.Click += Save_Click;
            Cancel.Click += Cancel_Click;

            SessionTime.Format = DateTimePickerFormat.Time;
            SessionTime.ShowUpDown = true;

            LoadInstructors();

            if (isEditMode && session != null)
            {
                this.Text = "Edit Course Session";
                SessionTitle.Text = session.Title;
                if (session.Date.HasValue)
                {
                    SessionDate.Value = session.Date.Value;
                    SessionTime.Value = session.Date.Value;
                }
                if (session.InstructorID.HasValue)
                    Instructor.SelectedValue = session.InstructorID.Value;
            }
            else
            {
                this.Text = "Add Course Session";
                SessionDate.Value = DateTime.Now;
                SessionTime.Value = DateTime.Now;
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
                DateTime combinedDateTime = SessionDate.Value.Date.Add(SessionTime.Value.TimeOfDay);

                if (isEditMode && session != null)
                {
                    using (AppDbContext updateContext = new AppDbContext())
                    {
                        var existingSession = updateContext.CourseSessions.Find(session.Id);
                        if (existingSession != null)
                        {
                            existingSession.Title = SessionTitle.Text;
                            existingSession.Date = combinedDateTime;
                            existingSession.InstructorID = Instructor.SelectedValue != null ? (int?)Instructor.SelectedValue : null;
                            updateContext.SaveChanges();
                            MessageBox.Show("Session updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                else
                {
                    var newSession = new CourseSession
                    {
                        CourseID = courseId,
                        Title = SessionTitle.Text,
                        Date = combinedDateTime,
                        InstructorID = Instructor.SelectedValue != null ? (int?)Instructor.SelectedValue : null
                    };
                    context.CourseSessions.Add(newSession);
                    context.SaveChanges();
                    MessageBox.Show("Session added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving session: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(SessionTitle.Text))
            {
                MessageBox.Show("Session Title is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
    }
}
