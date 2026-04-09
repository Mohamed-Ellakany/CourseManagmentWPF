namespace CourseManagment.Forms.AttendanceForms
{
    partial class CourseSessionAttendanceForm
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
            label1 = new Label();
            CourseSelectLabel = new Label();
            CourseSelect = new ComboBox();
            SessionSelectLabel = new Label();
            SessionSelect = new ComboBox();
            AttendanceData = new Panel();
            Add = new Button();
            Update = new Button();
            Delete = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(89, 20);
            label1.TabIndex = 0;
            label1.Text = "Attendance";
            // 
            // CourseSelectLabel
            // 
            CourseSelectLabel.AutoSize = true;
            CourseSelectLabel.Location = new Point(12, 50);
            CourseSelectLabel.Name = "CourseSelectLabel";
            CourseSelectLabel.Size = new Size(56, 20);
            CourseSelectLabel.TabIndex = 1;
            CourseSelectLabel.Text = "Course:";
            // 
            // CourseSelect
            // 
            CourseSelect.Location = new Point(80, 50);
            CourseSelect.Name = "CourseSelect";
            CourseSelect.Size = new Size(300, 27);
            CourseSelect.TabIndex = 2;
            CourseSelect.SelectedIndexChanged += CourseSelect_SelectedIndexChanged;
            // 
            // SessionSelectLabel
            // 
            SessionSelectLabel.AutoSize = true;
            SessionSelectLabel.Location = new Point(430, 50);
            SessionSelectLabel.Name = "SessionSelectLabel";
            SessionSelectLabel.Size = new Size(63, 20);
            SessionSelectLabel.TabIndex = 3;
            SessionSelectLabel.Text = "Session:";
            // 
            // SessionSelect
            // 
            SessionSelect.Location = new Point(500, 50);
            SessionSelect.Name = "SessionSelect";
            SessionSelect.Size = new Size(294, 27);
            SessionSelect.TabIndex = 4;
            SessionSelect.SelectedIndexChanged += SessionSelect_SelectedIndexChanged;
            // 
            // AttendanceData
            // 
            AttendanceData.Location = new Point(12, 96);
            AttendanceData.Name = "AttendanceData";
            AttendanceData.Size = new Size(782, 357);
            AttendanceData.TabIndex = 5;
            // 
            // Add
            // 
            Add.BackColor = Color.FromArgb(192, 192, 255);
            Add.Location = new Point(386, 488);
            Add.Name = "Add";
            Add.Size = new Size(132, 38);
            Add.TabIndex = 6;
            Add.Text = "Add";
            Add.UseVisualStyleBackColor = false;
            // 
            // Update
            // 
            Update.BackColor = Color.FromArgb(192, 192, 255);
            Update.Location = new Point(524, 488);
            Update.Name = "Update";
            Update.Size = new Size(132, 38);
            Update.TabIndex = 7;
            Update.Text = "Update";
            Update.UseVisualStyleBackColor = false;
            // 
            // Delete
            // 
            Delete.BackColor = Color.FromArgb(192, 192, 255);
            Delete.Location = new Point(662, 488);
            Delete.Name = "Delete";
            Delete.Size = new Size(132, 38);
            Delete.TabIndex = 8;
            Delete.Text = "Delete";
            Delete.UseVisualStyleBackColor = false;
            // 
            // CourseSessionAttendanceForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(799, 551);
            Controls.Add(Delete);
            Controls.Add(Update);
            Controls.Add(Add);
            Controls.Add(AttendanceData);
            Controls.Add(SessionSelect);
            Controls.Add(SessionSelectLabel);
            Controls.Add(CourseSelect);
            Controls.Add(CourseSelectLabel);
            Controls.Add(label1);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CourseSessionAttendanceForm";
            Text = "CourseSessionAttendanceForm";
            Load += CourseSessionAttendanceForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label CourseSelectLabel;
        private ComboBox CourseSelect;
        private Label SessionSelectLabel;
        private ComboBox SessionSelect;
        private Panel AttendanceData;
        private Button Add;
        private Button Update;
        private Button Delete;
    }
}
