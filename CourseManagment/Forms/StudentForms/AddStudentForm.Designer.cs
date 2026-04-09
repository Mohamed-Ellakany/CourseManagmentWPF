namespace CourseManagment.Forms.StudentForms
{
    partial class AddStudentForm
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
            this.PhoneNumberLabel = new Label();
            this.PhoneNumber = new TextBox();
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
            // PhoneNumberLabel
            // 
            this.PhoneNumberLabel.AutoSize = true;
            this.PhoneNumberLabel.Location = new Point(25, 213);
            this.PhoneNumberLabel.Name = "PhoneNumberLabel";
            this.PhoneNumberLabel.Size = new Size(108, 20);
            this.PhoneNumberLabel.TabIndex = 4;
            this.PhoneNumberLabel.Text = "Phone Number";
            // 
            // PhoneNumber
            // 
            this.PhoneNumber.Location = new Point(25, 236);
            this.PhoneNumber.Name = "PhoneNumber";
            this.PhoneNumber.Size = new Size(281, 27);
            this.PhoneNumber.TabIndex = 5;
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
            // AddStudentForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(this.Save);
            Controls.Add(this.Cancel);
            Controls.Add(this.PhoneNumber);
            Controls.Add(this.PhoneNumberLabel);
            Controls.Add(this.LastName);
            Controls.Add(this.LastNameLabel);
            Controls.Add(this.FirstNameLabel);
            Controls.Add(this.FirstName);
            Name = "AddStudentForm";
            Text = "AddStudentForm";
            Load += AddStudentForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox FirstName;
        private Label FirstNameLabel;
        private Label LastNameLabel;
        private TextBox LastName;
        private Label PhoneNumberLabel;
        private TextBox PhoneNumber;
        private Button Cancel;
        private Button Save;
    }
}