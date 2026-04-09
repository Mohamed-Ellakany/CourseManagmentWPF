namespace CourseManagment.Forms.InstructorForms
{
    partial class AddInstructorForm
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
            this.FirstName = new TextBox();
            this.FirstNameLabel = new Label();
            this.LastNameLabel = new Label();
            this.LastName = new TextBox();
            this.DepartmentLabel = new Label();
            this.Department = new ComboBox();
            this.Cancel = new Button();
            this.Save = new Button();
            SuspendLayout();
            // 
            // FirstName
            // 
            this.FirstName.Location = new Point(25, 73);
            this.FirstName.Name = "FirstName";
            this.FirstName.Size = new Size(281, 27);
            this.FirstName.TabIndex = 0;
            // 
            // FirstNameLabel
            // 
            this.FirstNameLabel.AutoSize = true;
            this.FirstNameLabel.Location = new Point(25, 50);
            this.FirstNameLabel.Name = "FirstNameLabel";
            this.FirstNameLabel.Size = new Size(76, 20);
            this.FirstNameLabel.TabIndex = 1;
            this.FirstNameLabel.Text = "FirstName";
            // 
            // LastNameLabel
            // 
            this.LastNameLabel.AutoSize = true;
            this.LastNameLabel.Location = new Point(25, 127);
            this.LastNameLabel.Name = "LastNameLabel";
            this.LastNameLabel.Size = new Size(79, 20);
            this.LastNameLabel.TabIndex = 2;
            this.LastNameLabel.Text = "Last Name";
            // 
            // LastName
            // 
            this.LastName.Location = new Point(25, 150);
            this.LastName.Name = "LastName";
            this.LastName.Size = new Size(281, 27);
            this.LastName.TabIndex = 3;
            // 
            // DepartmentLabel
            // 
            this.DepartmentLabel.AutoSize = true;
            this.DepartmentLabel.Location = new Point(25, 213);
            this.DepartmentLabel.Name = "DepartmentLabel";
            this.DepartmentLabel.Size = new Size(86, 20);
            this.DepartmentLabel.TabIndex = 4;
            this.DepartmentLabel.Text = "Department";
            // 
            // Department
            // 
            this.Department.Location = new Point(25, 236);
            this.Department.Name = "Department";
            this.Department.Size = new Size(281, 27);
            this.Department.TabIndex = 5;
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
            // AddInstructorForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(this.Save);
            Controls.Add(this.Cancel);
            Controls.Add(this.Department);
            Controls.Add(this.DepartmentLabel);
            Controls.Add(this.LastName);
            Controls.Add(this.LastNameLabel);
            Controls.Add(this.FirstNameLabel);
            Controls.Add(this.FirstName);
            Name = "AddInstructorForm";
            Text = "AddInstructorForm";
            Load += AddInstructorForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox FirstName;
        private Label FirstNameLabel;
        private Label LastNameLabel;
        private TextBox LastName;
        private Label DepartmentLabel;
        private ComboBox Department;
        private Button Cancel;
        private Button Save;
    }
}
