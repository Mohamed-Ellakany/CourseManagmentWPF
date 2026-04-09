namespace CourseManagment.Forms.DepartmentForms
{
    partial class DepartmentForm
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
            DepartmentsData = new Panel();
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
            label1.Size = new Size(87, 20);
            label1.TabIndex = 0;
            label1.Text = "Departments";
            // 
            // DepartmentsData
            // 
            DepartmentsData.Location = new Point(12, 41);
            DepartmentsData.Name = "DepartmentsData";
            DepartmentsData.Size = new Size(782, 412);
            DepartmentsData.TabIndex = 1;
            // 
            // Add
            // 
            Add.BackColor = Color.FromArgb(192, 192, 255);
            Add.Location = new Point(386, 488);
            Add.Name = "Add";
            Add.Size = new Size(132, 38);
            Add.TabIndex = 2;
            Add.Text = "Add";
            Add.UseVisualStyleBackColor = false;
            // 
            // Update
            // 
            Update.BackColor = Color.FromArgb(192, 192, 255);
            Update.Location = new Point(524, 488);
            Update.Name = "Update";
            Update.Size = new Size(132, 38);
            Update.TabIndex = 3;
            Update.Text = "Update";
            Update.UseVisualStyleBackColor = false;
            // 
            // Delete
            // 
            Delete.BackColor = Color.FromArgb(192, 192, 255);
            Delete.Location = new Point(662, 488);
            Delete.Name = "Delete";
            Delete.Size = new Size(132, 38);
            Delete.TabIndex = 4;
            Delete.Text = "Delete";
            Delete.UseVisualStyleBackColor = false;
            // 
            // DepartmentForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(799, 551);
            Controls.Add(Delete);
            Controls.Add(Update);
            Controls.Add(Add);
            Controls.Add(DepartmentsData);
            Controls.Add(label1);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DepartmentForm";
            Text = "DepartmentForm";
            Load += DepartmentForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Panel DepartmentsData;
        private Button Add;
        private Button Update;
        private Button Delete;
    }
}
