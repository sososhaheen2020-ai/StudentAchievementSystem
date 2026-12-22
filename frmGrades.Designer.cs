namespace StudentAchievementSystem
{
    partial class frmGrades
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
            lblGradesTitle = new Label();
            lblStudent = new Label();
            lblAssessment = new Label();
            cmbGradeAssessment = new ComboBox();
            lblGrade = new Label();
            txtGrade = new TextBox();
            btnNewGrade = new Button();
            btnSaveGrade = new Button();
            btnEditGrade = new Button();
            btnDeleteGrade = new Button();
            btnSearchGrade = new Button();
            dgvGrades = new DataGridView();
            cmbGradeStudent = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvGrades).BeginInit();
            SuspendLayout();
            // 
            // lblGradesTitle
            // 
            lblGradesTitle.AutoSize = true;
            lblGradesTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblGradesTitle.Location = new Point(12, 9);
            lblGradesTitle.Name = "lblGradesTitle";
            lblGradesTitle.Size = new Size(189, 30);
            lblGradesTitle.TabIndex = 0;
            lblGradesTitle.Text = "إدارة درجات الطلاب";
            // 
            // lblStudent
            // 
            lblStudent.AutoSize = true;
            lblStudent.Location = new Point(154, 92);
            lblStudent.Name = "lblStudent";
            lblStudent.Size = new Size(65, 15);
            lblStudent.TabIndex = 2;
            lblStudent.Text = "اسم الطالب";
            // 
            // lblAssessment
            // 
            lblAssessment.AutoSize = true;
            lblAssessment.Location = new Point(180, 136);
            lblAssessment.Name = "lblAssessment";
            lblAssessment.Size = new Size(39, 15);
            lblAssessment.TabIndex = 4;
            lblAssessment.Text = "التقييم";
            // 
            // cmbGradeAssessment
            // 
            cmbGradeAssessment.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGradeAssessment.FormattingEnabled = true;
            cmbGradeAssessment.Location = new Point(270, 128);
            cmbGradeAssessment.Name = "cmbGradeAssessment";
            cmbGradeAssessment.Size = new Size(171, 23);
            cmbGradeAssessment.TabIndex = 5;
            // 
            // lblGrade
            // 
            lblGrade.AutoSize = true;
            lblGrade.Location = new Point(180, 188);
            lblGrade.Name = "lblGrade";
            lblGrade.Size = new Size(41, 15);
            lblGrade.TabIndex = 6;
            lblGrade.Text = "الدرجة ";
            // 
            // txtGrade
            // 
            txtGrade.Location = new Point(304, 180);
            txtGrade.Name = "txtGrade";
            txtGrade.Size = new Size(90, 23);
            txtGrade.TabIndex = 7;
            // 
            // btnNewGrade
            // 
            btnNewGrade.Location = new Point(30, 220);
            btnNewGrade.Name = "btnNewGrade";
            btnNewGrade.Size = new Size(99, 34);
            btnNewGrade.TabIndex = 8;
            btnNewGrade.Text = "جديد";
            btnNewGrade.UseVisualStyleBackColor = true;
            btnNewGrade.Click += btnNewGrade_Click;
            // 
            // btnSaveGrade
            // 
            btnSaveGrade.Location = new Point(180, 225);
            btnSaveGrade.Name = "btnSaveGrade";
            btnSaveGrade.Size = new Size(90, 34);
            btnSaveGrade.TabIndex = 9;
            btnSaveGrade.Text = "حفظ";
            btnSaveGrade.UseVisualStyleBackColor = true;
            btnSaveGrade.Click += btnSaveGrade_Click;
            // 
            // btnEditGrade
            // 
            btnEditGrade.Location = new Point(360, 225);
            btnEditGrade.Name = "btnEditGrade";
            btnEditGrade.Size = new Size(81, 34);
            btnEditGrade.TabIndex = 10;
            btnEditGrade.Text = "تعديل";
            btnEditGrade.UseVisualStyleBackColor = true;
            btnEditGrade.Click += btnEditGrade_Click;
            // 
            // btnDeleteGrade
            // 
            btnDeleteGrade.Location = new Point(496, 225);
            btnDeleteGrade.Name = "btnDeleteGrade";
            btnDeleteGrade.Size = new Size(94, 34);
            btnDeleteGrade.TabIndex = 11;
            btnDeleteGrade.Text = "حذف";
            btnDeleteGrade.UseVisualStyleBackColor = true;
            btnDeleteGrade.Click += btnDeleteGrade_Click;
            // 
            // btnSearchGrade
            // 
            btnSearchGrade.Location = new Point(642, 224);
            btnSearchGrade.Name = "btnSearchGrade";
            btnSearchGrade.Size = new Size(92, 30);
            btnSearchGrade.TabIndex = 12;
            btnSearchGrade.Text = "بحث";
            btnSearchGrade.UseVisualStyleBackColor = true;
            btnSearchGrade.Click += btnSearchGrade_Click;
            // 
            // dgvGrades
            // 
            dgvGrades.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGrades.Location = new Point(199, 281);
            dgvGrades.Name = "dgvGrades";
            dgvGrades.Size = new Size(403, 146);
            dgvGrades.TabIndex = 13;
            // 
            // cmbGradeStudent
            // 
            cmbGradeStudent.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGradeStudent.FormattingEnabled = true;
            cmbGradeStudent.Location = new Point(269, 84);
            cmbGradeStudent.Name = "cmbGradeStudent";
            cmbGradeStudent.Size = new Size(172, 23);
            cmbGradeStudent.TabIndex = 3;
            // 
            // frmGrades
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvGrades);
            Controls.Add(btnSearchGrade);
            Controls.Add(btnDeleteGrade);
            Controls.Add(btnEditGrade);
            Controls.Add(btnSaveGrade);
            Controls.Add(btnNewGrade);
            Controls.Add(txtGrade);
            Controls.Add(lblGrade);
            Controls.Add(cmbGradeAssessment);
            Controls.Add(lblAssessment);
            Controls.Add(cmbGradeStudent);
            Controls.Add(lblStudent);
            Controls.Add(lblGradesTitle);
            Name = "frmGrades";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "إدارة الدرجات ";
            ((System.ComponentModel.ISupportInitialize)dgvGrades).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblGradesTitle;
        private Label lblStudent;
        private Label lblAssessment;
        private ComboBox cmbGradeAssessment;
        private Label lblGrade;
        private TextBox txtGrade;
        private Button btnNewGrade;
        private Button btnSaveGrade;
        private Button btnEditGrade;
        private Button btnDeleteGrade;
        private Button btnSearchGrade;
        private DataGridView dgvGrades;
        private ComboBox cmbGradeStudent;
    }
}