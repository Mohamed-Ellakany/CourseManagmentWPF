namespace CourseManagment.Forms.DepartmentForms
{
    partial class AddDepartmentForm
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
            this.DepartmentName = new TextBox();
            this.DepartmentNameLabel = new Label();
            this.LocationLabel = new Label();
            this.Location = new TextBox();
            this.ManagerLabel = new Label();
            this.Manager = new ComboBox();
            this.Cancel = new Button();
            this.Save = new Button();
            SuspendLayout();
            // 
            // DepartmentName
            // 
            this.DepartmentName.Location = new Point(25, 73);
            this.DepartmentName.Name = "DepartmentName";
            this.DepartmentName.Size = new Size(281, 27);
            this.DepartmentName.TabIndex = 0;
            // 
            // DepartmentNameLabel
            // 
            this.DepartmentNameLabel.AutoSize = true;
            this.DepartmentNameLabel.Location = new Point(25, 50);
            this.DepartmentNameLabel.Name = "DepartmentNameLabel";
            this.DepartmentNameLabel.Size = new Size(122, 20);
            this.DepartmentNameLabel.TabIndex = 1;
            this.DepartmentNameLabel.Text = "Department Name";
            // 
            // LocationLabel
            // 
            this.LocationLabel.AutoSize = true;
            this.LocationLabel.Location = new Point(25, 127);
            this.LocationLabel.Name = "LocationLabel";
            this.LocationLabel.Size = new Size(61, 20);
            this.LocationLabel.TabIndex = 2;
            this.LocationLabel.Text = "Location";
            // 
            // Location
            // 
            this.Location.Location = new Point(25, 150);
            this.Location.Name = "Location";
            this.Location.Size = new Size(281, 27);
            this.Location.TabIndex = 3;
            // 
            // ManagerLabel
            // 
            this.ManagerLabel.AutoSize = true;
            this.ManagerLabel.Location = new Point(25, 213);
            this.ManagerLabel.Name = "ManagerLabel";
            this.ManagerLabel.Size = new Size(65, 20);
            this.ManagerLabel.TabIndex = 4;
            this.ManagerLabel.Text = "Manager";
            // 
            // Manager
            // 
            this.Manager.Location = new Point(25, 236);
            this.Manager.Name = "Manager";
            this.Manager.Size = new Size(281, 27);
            this.Manager.TabIndex = 5;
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
            // AddDepartmentForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(this.Save);
            Controls.Add(this.Cancel);
            Controls.Add(this.Manager);
            Controls.Add(this.ManagerLabel);
            Controls.Add(this.Location);
            Controls.Add(this.LocationLabel);
            Controls.Add(this.DepartmentNameLabel);
            Controls.Add(this.DepartmentName);
            Name = "AddDepartmentForm";
            Text = "AddDepartmentForm";
            Load += AddDepartmentForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox DepartmentName;
        private Label DepartmentNameLabel;
        private Label LocationLabel;
        private TextBox Location;
        private Label ManagerLabel;
        private ComboBox Manager;
        private Button Cancel;
        private Button Save;
    }
}
