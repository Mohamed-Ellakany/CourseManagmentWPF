namespace CourseManagment.Forms.AttendanceForms
{
    partial class AddCourseSessionAttendanceForm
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
            this.StudentLabel = new Label();
            this.Student = new ComboBox();
            this.GradeLabel = new Label();
            this.Grade = new TextBox();
            this.NotesLabel = new Label();
            this.Notes = new TextBox();
            this.Cancel = new Button();
            this.Save = new Button();
            SuspendLayout();
            // 
            // StudentLabel
            // 
            this.StudentLabel.AutoSize = true;
            this.StudentLabel.Location = new Point(25, 50);
            this.StudentLabel.Name = "StudentLabel";
            this.StudentLabel.Size = new Size(61, 20);
            this.StudentLabel.TabIndex = 0;
            this.StudentLabel.Text = "Student";
            // 
            // Student
            // 
            this.Student.Location = new Point(25, 73);
            this.Student.Name = "Student";
            this.Student.Size = new Size(281, 27);
            this.Student.TabIndex = 1;
            // 
            // GradeLabel
            // 
            this.GradeLabel.AutoSize = true;
            this.GradeLabel.Location = new Point(25, 127);
            this.GradeLabel.Name = "GradeLabel";
            this.GradeLabel.Size = new Size(47, 20);
            this.GradeLabel.TabIndex = 2;
            this.GradeLabel.Text = "Grade";
            // 
            // Grade
            // 
            this.Grade.Location = new Point(25, 150);
            this.Grade.Name = "Grade";
            this.Grade.Size = new Size(281, 27);
            this.Grade.TabIndex = 3;
            // 
            // NotesLabel
            // 
            this.NotesLabel.AutoSize = true;
            this.NotesLabel.Location = new Point(25, 213);
            this.NotesLabel.Name = "NotesLabel";
            this.NotesLabel.Size = new Size(47, 20);
            this.NotesLabel.TabIndex = 4;
            this.NotesLabel.Text = "Notes";
            // 
            // Notes
            // 
            this.Notes.Location = new Point(25, 236);
            this.Notes.Name = "Notes";
            this.Notes.Size = new Size(281, 100);
            this.Notes.Multiline = true;
            this.Notes.TabIndex = 5;
            // 
            // Cancel
            // 
            this.Cancel.Location = new Point(642, 383);
            this.Cancel.Name = "Cancel";
            this.Cancel.Size = new Size(135, 44);
            this.Cancel.TabIndex = 6;
            this.Cancel.Text = "Cancel";
            this.Cancel.UseVisualStyleBackColor = true;
            // 
            // Save
            // 
            this.Save.Location = new Point(482, 383);
            this.Save.Name = "Save";
            this.Save.Size = new Size(135, 44);
            this.Save.TabIndex = 7;
            this.Save.Text = "Save";
            this.Save.UseVisualStyleBackColor = true;
            // 
            // AddCourseSessionAttendanceForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(this.Save);
            Controls.Add(this.Cancel);
            Controls.Add(this.Notes);
            Controls.Add(this.NotesLabel);
            Controls.Add(this.Grade);
            Controls.Add(this.GradeLabel);
            Controls.Add(this.Student);
            Controls.Add(this.StudentLabel);
            Name = "AddCourseSessionAttendanceForm";
            Text = "AddCourseSessionAttendanceForm";
            Load += AddCourseSessionAttendanceForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label StudentLabel;
        private ComboBox Student;
        private Label GradeLabel;
        private TextBox Grade;
        private Label NotesLabel;
        private TextBox Notes;
        private Button Cancel;
        private Button Save;
    }
}
