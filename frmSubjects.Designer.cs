namespace StudentAchievementSystem
{
    partial class frmSubjects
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
            lblSubjectsTitle = new Label();
            lblSubjectName = new Label();
            txtSubjectName = new TextBox();
            btnNewSubject = new Button();
            btnSaveSubject = new Button();
            btnEditSubject = new Button();
            btnDeleteSubject = new Button();
            dgvSubjects = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvSubjects).BeginInit();
            SuspendLayout();
            // 
            // lblSubjectsTitle
            // 
            lblSubjectsTitle.AutoSize = true;
            lblSubjectsTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblSubjectsTitle.Location = new Point(26, 32);
            lblSubjectsTitle.Name = "lblSubjectsTitle";
            lblSubjectsTitle.Size = new Size(143, 21);
            lblSubjectsTitle.TabIndex = 0;
            lblSubjectsTitle.Text = "ادارة المواد الدراسية ";
            // 
            // lblSubjectName
            // 
            lblSubjectName.AutoSize = true;
            lblSubjectName.Location = new Point(45, 76);
            lblSubjectName.Name = "lblSubjectName";
            lblSubjectName.Size = new Size(62, 15);
            lblSubjectName.TabIndex = 1;
            lblSubjectName.Text = "اسم المادة ";
            // 
            // txtSubjectName
            // 
            txtSubjectName.Location = new Point(268, 68);
            txtSubjectName.Name = "txtSubjectName";
            txtSubjectName.Size = new Size(170, 23);
            txtSubjectName.TabIndex = 2;
            // 
            // btnNewSubject
            // 
            btnNewSubject.Location = new Point(63, 129);
            btnNewSubject.Name = "btnNewSubject";
            btnNewSubject.Size = new Size(105, 42);
            btnNewSubject.TabIndex = 3;
            btnNewSubject.Text = "جديد";
            btnNewSubject.UseVisualStyleBackColor = true;
            // 
            // btnSaveSubject
            // 
            btnSaveSubject.Location = new Point(63, 191);
            btnSaveSubject.Name = "btnSaveSubject";
            btnSaveSubject.Size = new Size(105, 39);
            btnSaveSubject.TabIndex = 4;
            btnSaveSubject.Text = "حفظ";
            btnSaveSubject.UseVisualStyleBackColor = true;
            // 
            // btnEditSubject
            // 
            btnEditSubject.Location = new Point(56, 246);
            btnEditSubject.Name = "btnEditSubject";
            btnEditSubject.Size = new Size(112, 43);
            btnEditSubject.TabIndex = 5;
            btnEditSubject.Text = "تعديل";
            btnEditSubject.UseVisualStyleBackColor = true;
            // 
            // btnDeleteSubject
            // 
            btnDeleteSubject.Location = new Point(56, 308);
            btnDeleteSubject.Name = "btnDeleteSubject";
            btnDeleteSubject.Size = new Size(112, 36);
            btnDeleteSubject.TabIndex = 6;
            btnDeleteSubject.Text = "حذف ";
            btnDeleteSubject.UseVisualStyleBackColor = true;
            // 
            // dgvSubjects
            // 
            dgvSubjects.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSubjects.Location = new Point(304, 117);
            dgvSubjects.Name = "dgvSubjects";
            dgvSubjects.Size = new Size(193, 172);
            dgvSubjects.TabIndex = 7;
            // 
            // frmSubjects
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvSubjects);
            Controls.Add(btnDeleteSubject);
            Controls.Add(btnEditSubject);
            Controls.Add(btnSaveSubject);
            Controls.Add(btnNewSubject);
            Controls.Add(txtSubjectName);
            Controls.Add(lblSubjectName);
            Controls.Add(lblSubjectsTitle);
            Name = "frmSubjects";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ادارة المواد الدراسية ";
            ((System.ComponentModel.ISupportInitialize)dgvSubjects).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSubjectsTitle;
        private Label lblSubjectName;
        private TextBox txtSubjectName;
        private Button btnNewSubject;
        private Button btnSaveSubject;
        private Button btnEditSubject;
        private Button btnDeleteSubject;
        private DataGridView dgvSubjects;
    }
}