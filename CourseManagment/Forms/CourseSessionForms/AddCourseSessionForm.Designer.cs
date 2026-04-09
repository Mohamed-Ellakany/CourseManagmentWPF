namespace CourseManagment.Forms.CourseSessionForms
{
    partial class AddCourseSessionForm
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
            this.SessionTitle = new TextBox();
            this.SessionTitleLabel = new Label();
            this.SessionDateLabel = new Label();
            this.SessionDate = new DateTimePicker();
            this.SessionTimeLabel = new Label();
            this.SessionTime = new DateTimePicker();
            this.InstructorLabel = new Label();
            this.Instructor = new ComboBox();
            this.Cancel = new Button();
            this.Save = new Button();
            SuspendLayout();
            // 
            // SessionTitle
            // 
            this.SessionTitle.Location = new Point(25, 73);
            this.SessionTitle.Name = "SessionTitle";
            this.SessionTitle.Size = new Size(281, 27);
            this.SessionTitle.TabIndex = 0;
            // 
            // SessionTitleLabel
            // 
            this.SessionTitleLabel.AutoSize = true;
            this.SessionTitleLabel.Location = new Point(25, 50);
            this.SessionTitleLabel.Name = "SessionTitleLabel";
            this.SessionTitleLabel.Size = new Size(91, 20);
            this.SessionTitleLabel.TabIndex = 1;
            this.SessionTitleLabel.Text = "Session Title";
            // 
            // SessionDateLabel
            // 
            this.SessionDateLabel.AutoSize = true;
            this.SessionDateLabel.Location = new Point(25, 127);
            this.SessionDateLabel.Name = "SessionDateLabel";
            this.SessionDateLabel.Size = new Size(88, 20);
            this.SessionDateLabel.TabIndex = 2;
            this.SessionDateLabel.Text = "Session Date";
            // 
            // SessionDate
            // 
            this.SessionDate.Location = new Point(25, 150);
            this.SessionDate.Name = "SessionDate";
            this.SessionDate.Size = new Size(281, 27);
            this.SessionDate.TabIndex = 3;
            // 
            // SessionTimeLabel
            // 
            this.SessionTimeLabel.AutoSize = true;
            this.SessionTimeLabel.Location = new Point(25, 213);
            this.SessionTimeLabel.Name = "SessionTimeLabel";
            this.SessionTimeLabel.Size = new Size(87, 20);
            this.SessionTimeLabel.TabIndex = 4;
            this.SessionTimeLabel.Text = "Session Time";
            // 
            // SessionTime
            // 
            this.SessionTime.Location = new Point(25, 236);
            this.SessionTime.Name = "SessionTime";
            this.SessionTime.Size = new Size(281, 27);
            this.SessionTime.TabIndex = 5;
            this.SessionTime.Format = DateTimePickerFormat.Time;
            this.SessionTime.ShowUpDown = true;
            // 
            // InstructorLabel
            // 
            this.InstructorLabel.AutoSize = true;
            this.InstructorLabel.Location = new Point(25, 299);
            this.InstructorLabel.Name = "InstructorLabel";
            this.InstructorLabel.Size = new Size(71, 20);
            this.InstructorLabel.TabIndex = 6;
            this.InstructorLabel.Text = "Instructor";
            // 
            // Instructor
            // 
            this.Instructor.Location = new Point(25, 322);
            this.Instructor.Name = "Instructor";
            this.Instructor.Size = new Size(281, 27);
            this.Instructor.TabIndex = 7;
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
            // AddCourseSessionForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(this.Save);
            Controls.Add(this.Cancel);
            Controls.Add(this.Instructor);
            Controls.Add(this.InstructorLabel);
            Controls.Add(this.SessionTime);
            Controls.Add(this.SessionTimeLabel);
            Controls.Add(this.SessionDate);
            Controls.Add(this.SessionDateLabel);
            Controls.Add(this.SessionTitleLabel);
            Controls.Add(this.SessionTitle);
            Name = "AddCourseSessionForm";
            Text = "AddCourseSessionForm";
            Load += AddCourseSessionForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox SessionTitle;
        private Label SessionTitleLabel;
        private Label SessionDateLabel;
        private DateTimePicker SessionDate;
        private Label SessionTimeLabel;
        private DateTimePicker SessionTime;
        private Label InstructorLabel;
        private ComboBox Instructor;
        private Button Cancel;
        private Button Save;
    }
}
