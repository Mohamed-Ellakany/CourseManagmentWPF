namespace CourseManagment.Forms.CourseForms
{
    partial class AddCourseForm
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
            this.CourseName = new TextBox();
            this.CourseNameLabel = new Label();
            this.DepartmentLabel = new Label();
            this.Department = new ComboBox();
            this.InstructorLabel = new Label();
            this.Instructor = new ComboBox();
            this.DurationLabel = new Label();
            this.Duration = new TextBox();
            this.Cancel = new Button();
            this.Save = new Button();
            SuspendLayout();
            // 
            // CourseName
            // 
            this.CourseName.Location = new Point(25, 73);
            this.CourseName.Name = "CourseName";
            this.CourseName.Size = new Size(281, 27);
            this.CourseName.TabIndex = 0;
            // 
            // CourseNameLabel
            // 
            this.CourseNameLabel.AutoSize = true;
            this.CourseNameLabel.Location = new Point(25, 50);
            this.CourseNameLabel.Name = "CourseNameLabel";
            this.CourseNameLabel.Size = new Size(91, 20);
            this.CourseNameLabel.TabIndex = 1;
            this.CourseNameLabel.Text = "Course Name";
            // 
            // DepartmentLabel
            // 
            this.DepartmentLabel.AutoSize = true;
            this.DepartmentLabel.Location = new Point(25, 127);
            this.DepartmentLabel.Name = "DepartmentLabel";
            this.DepartmentLabel.Size = new Size(86, 20);
            this.DepartmentLabel.TabIndex = 2;
            this.DepartmentLabel.Text = "Department";
            // 
            // Department
            // 
            this.Department.Location = new Point(25, 150);
            this.Department.Name = "Department";
            this.Department.Size = new Size(281, 27);
            this.Department.TabIndex = 3;
            // 
            // InstructorLabel
            // 
            this.InstructorLabel.AutoSize = true;
            this.InstructorLabel.Location = new Point(25, 213);
            this.InstructorLabel.Name = "InstructorLabel";
            this.InstructorLabel.Size = new Size(71, 20);
            this.InstructorLabel.TabIndex = 4;
            this.InstructorLabel.Text = "Instructor";
            // 
            // Instructor
            // 
            this.Instructor.Location = new Point(25, 236);
            this.Instructor.Name = "Instructor";
            this.Instructor.Size = new Size(281, 27);
            this.Instructor.TabIndex = 5;
            // 
            // DurationLabel
            // 
            this.DurationLabel.AutoSize = true;
            this.DurationLabel.Location = new Point(25, 299);
            this.DurationLabel.Name = "DurationLabel";
            this.DurationLabel.Size = new Size(64, 20);
            this.DurationLabel.TabIndex = 6;
            this.DurationLabel.Text = "Duration";
            // 
            // Duration
            // 
            this.Duration.Location = new Point(25, 322);
            this.Duration.Name = "Duration";
            this.Duration.Size = new Size(281, 27);
            this.Duration.TabIndex = 7;
            // 
            // Cancel
            // 
            this.Cancel.Location = new Point(642, 383);
            this.Cancel.Name = "Cancel";
            this.Cancel.Size = new Size(135, 44);
            this.Cancel.TabIndex = 8;
            this.Cancel.Text = "Cancel";
            this.Cancel.UseVisualStyleBackColor = true;
            // 
            // Save
            // 
            this.Save.Location = new Point(482, 383);
            this.Save.Name = "Save";
            this.Save.Size = new Size(135, 44);
            this.Save.TabIndex = 9;
            this.Save.Text = "Save";
            this.Save.UseVisualStyleBackColor = true;
            // 
            // AddCourseForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(this.Save);
            Controls.Add(this.Cancel);
            Controls.Add(this.Duration);
            Controls.Add(this.DurationLabel);
            Controls.Add(this.Instructor);
            Controls.Add(this.InstructorLabel);
            Controls.Add(this.Department);
            Controls.Add(this.DepartmentLabel);
            Controls.Add(this.CourseNameLabel);
            Controls.Add(this.CourseName);
            Name = "AddCourseForm";
            Text = "AddCourseForm";
            Load += AddCourseForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox CourseName;
        private Label CourseNameLabel;
        private Label DepartmentLabel;
        private ComboBox Department;
        private Label InstructorLabel;
        private ComboBox Instructor;
        private Label DurationLabel;
        private TextBox Duration;
        private Button Cancel;
        private Button Save;
    }
}
