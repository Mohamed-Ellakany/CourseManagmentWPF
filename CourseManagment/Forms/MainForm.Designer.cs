namespace CourseManagment
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Students = new Button();
            Instructors = new Button();
            Courses = new Button();
            Departments = new Button();
            CourseSessions = new Button();
            Attendance = new Button();
            StudentNum = new TextBox();
            InstructorNum = new TextBox();
            CourseNum = new TextBox();
            DepartmentNum = new TextBox();
            CourseSessionNum = new TextBox();
            AttendanceNum = new TextBox();
            SuspendLayout();
            // 
            // Students
            // 
            Students.BackColor = Color.FromArgb(192, 192, 255);
            Students.Location = new Point(154, 40);
            Students.Name = "Students";
            Students.Size = new Size(305, 49);
            Students.TabIndex = 0;
            Students.Text = "Students";
            Students.UseVisualStyleBackColor = false;
            // 
            // Instructors
            // 
            Instructors.BackColor = Color.FromArgb(192, 192, 255);
            Instructors.Location = new Point(154, 95);
            Instructors.Name = "Instructors";
            Instructors.Size = new Size(305, 49);
            Instructors.TabIndex = 1;
            Instructors.Text = "Instructors";
            Instructors.UseVisualStyleBackColor = false;
            // 
            // Courses
            // 
            Courses.BackColor = Color.FromArgb(192, 192, 255);
            Courses.Location = new Point(154, 150);
            Courses.Name = "Courses";
            Courses.Size = new Size(305, 49);
            Courses.TabIndex = 2;
            Courses.Text = "Courses";
            Courses.UseVisualStyleBackColor = false;
            // 
            // Departments
            // 
            Departments.BackColor = Color.FromArgb(192, 192, 255);
            Departments.Location = new Point(154, 205);
            Departments.Name = "Departments";
            Departments.Size = new Size(305, 49);
            Departments.TabIndex = 3;
            Departments.Text = "Departments";
            Departments.UseVisualStyleBackColor = false;
            // 
            // CourseSessions
            // 
            CourseSessions.BackColor = Color.FromArgb(192, 192, 255);
            CourseSessions.Location = new Point(154, 260);
            CourseSessions.Name = "CourseSessions";
            CourseSessions.Size = new Size(305, 49);
            CourseSessions.TabIndex = 4;
            CourseSessions.Text = "Course Sessions";
            CourseSessions.UseVisualStyleBackColor = false;
            // 
            // Attendance
            // 
            Attendance.BackColor = Color.FromArgb(192, 192, 255);
            Attendance.Location = new Point(154, 315);
            Attendance.Name = "Attendance";
            Attendance.Size = new Size(305, 49);
            Attendance.TabIndex = 5;
            Attendance.Text = "Attendance";
            Attendance.UseVisualStyleBackColor = false;
            // 
            // StudentNum
            // 
            StudentNum.Enabled = false;
            StudentNum.Location = new Point(411, 51);
            StudentNum.Name = "StudentNum";
            StudentNum.Size = new Size(37, 27);
            StudentNum.TabIndex = 7;
            // 
            // InstructorNum
            // 
            InstructorNum.Enabled = false;
            InstructorNum.Location = new Point(411, 106);
            InstructorNum.Name = "InstructorNum";
            InstructorNum.Size = new Size(37, 27);
            InstructorNum.TabIndex = 8;
            // 
            // CourseNum
            // 
            CourseNum.Enabled = false;
            CourseNum.Location = new Point(411, 161);
            CourseNum.Name = "CourseNum";
            CourseNum.Size = new Size(37, 27);
            CourseNum.TabIndex = 9;
            // 
            // DepartmentNum
            // 
            DepartmentNum.Enabled = false;
            DepartmentNum.Location = new Point(411, 216);
            DepartmentNum.Name = "DepartmentNum";
            DepartmentNum.Size = new Size(37, 27);
            DepartmentNum.TabIndex = 10;
            // 
            // CourseSessionNum
            // 
            CourseSessionNum.Enabled = false;
            CourseSessionNum.Location = new Point(411, 271);
            CourseSessionNum.Name = "CourseSessionNum";
            CourseSessionNum.Size = new Size(37, 27);
            CourseSessionNum.TabIndex = 11;
            // 
            // AttendanceNum
            // 
            AttendanceNum.Enabled = false;
            AttendanceNum.Location = new Point(411, 326);
            AttendanceNum.Name = "AttendanceNum";
            AttendanceNum.Size = new Size(37, 27);
            AttendanceNum.TabIndex = 12;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(617, 408);
            Controls.Add(AttendanceNum);
            Controls.Add(CourseSessionNum);
            Controls.Add(DepartmentNum);
            Controls.Add(CourseNum);
            Controls.Add(InstructorNum);
            Controls.Add(StudentNum);
            Controls.Add(Attendance);
            Controls.Add(CourseSessions);
            Controls.Add(Departments);
            Controls.Add(Courses);
            Controls.Add(Instructors);
            Controls.Add(Students);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MainForm";
            Text = "MainForm";
            Load += MainForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Students;
        private Button Instructors;
        private Button Courses;
        private Button Departments;
        private Button CourseSessions;
        private Button Attendance;
        private TextBox StudentNum;
        private TextBox InstructorNum;
        private TextBox CourseNum;
        private TextBox DepartmentNum;
        private TextBox CourseSessionNum;
        private TextBox AttendanceNum;
    }
}