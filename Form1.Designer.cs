namespace StudentAchievementSystem
{
    partial class frmMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            btnStudents = new Button();
            btnClasses = new Button();
            btnSubjects = new Button();
            btnAssessments = new Button();
            btnGrades = new Button();
            btnRemedialSupport = new Button();
            btnFollowUpNotes = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Location = new Point(377, 48);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(303, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "نظام متابعة التحصيل الدراسي";
            lblTitle.Click += label1_Click;
            // 
            // btnStudents
            // 
            btnStudents.BackColor = Color.Blue;
            btnStudents.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold);
            btnStudents.ForeColor = Color.White;
            btnStudents.Location = new Point(121, 83);
            btnStudents.Name = "btnStudents";
            btnStudents.Size = new Size(220, 60);
            btnStudents.TabIndex = 1;
            btnStudents.Text = "إدارة الطلاب ";
            btnStudents.UseVisualStyleBackColor = false;
            btnStudents.Click += btnStudents_Click;
            // 
            // btnClasses
            // 
            btnClasses.BackColor = Color.Blue;
            btnClasses.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold);
            btnClasses.ForeColor = Color.White;
            btnClasses.Location = new Point(121, 148);
            btnClasses.Name = "btnClasses";
            btnClasses.Size = new Size(220, 60);
            btnClasses.TabIndex = 2;
            btnClasses.Text = "ادارة الصفوف والشعب";
            btnClasses.UseVisualStyleBackColor = false;
            btnClasses.Click += btnClasses_Click;
            // 
            // btnSubjects
            // 
            btnSubjects.BackColor = Color.Blue;
            btnSubjects.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold);
            btnSubjects.ForeColor = Color.White;
            btnSubjects.Location = new Point(121, 214);
            btnSubjects.Name = "btnSubjects";
            btnSubjects.Size = new Size(220, 60);
            btnSubjects.TabIndex = 3;
            btnSubjects.Text = "ادارة المواد الدراسية ";
            btnSubjects.UseVisualStyleBackColor = false;
            btnSubjects.Click += btnSubjects_Click;
            // 
            // btnAssessments
            // 
            btnAssessments.BackColor = Color.Blue;
            btnAssessments.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold);
            btnAssessments.ForeColor = Color.White;
            btnAssessments.Location = new Point(121, 280);
            btnAssessments.Name = "btnAssessments";
            btnAssessments.Size = new Size(220, 60);
            btnAssessments.TabIndex = 4;
            btnAssessments.Text = "إدارة التقييمات";
            btnAssessments.UseVisualStyleBackColor = false;
            btnAssessments.Click += btnAssessments_Click;
            // 
            // btnGrades
            // 
            btnGrades.BackColor = Color.Blue;
            btnGrades.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold);
            btnGrades.ForeColor = Color.White;
            btnGrades.Location = new Point(121, 361);
            btnGrades.Name = "btnGrades";
            btnGrades.Size = new Size(220, 60);
            btnGrades.TabIndex = 6;
            btnGrades.Text = "إدارة الدرجات ";
            btnGrades.UseVisualStyleBackColor = false;
            btnGrades.Click += btnGrades_Click;
            // 
            // btnRemedialSupport
            // 
            btnRemedialSupport.BackColor = Color.Blue;
            btnRemedialSupport.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold);
            btnRemedialSupport.ForeColor = Color.White;
            btnRemedialSupport.Location = new Point(121, 427);
            btnRemedialSupport.Name = "btnRemedialSupport";
            btnRemedialSupport.Size = new Size(220, 60);
            btnRemedialSupport.TabIndex = 7;
            btnRemedialSupport.Text = "الطلاب المحتاجين للدعم العلاجي";
            btnRemedialSupport.UseVisualStyleBackColor = false;
            btnRemedialSupport.Click += btnRemedialSupport_Click;
            // 
            // btnFollowUpNotes
            // 
            btnFollowUpNotes.BackColor = Color.Blue;
            btnFollowUpNotes.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold);
            btnFollowUpNotes.ForeColor = Color.White;
            btnFollowUpNotes.Location = new Point(121, 502);
            btnFollowUpNotes.Name = "btnFollowUpNotes";
            btnFollowUpNotes.Size = new Size(220, 60);
            btnFollowUpNotes.TabIndex = 8;
            btnFollowUpNotes.Text = "ملاحظات المتابعة ";
            btnFollowUpNotes.UseVisualStyleBackColor = false;
            btnFollowUpNotes.Click += btnFollowUpNotes_Click;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 601);
            Controls.Add(btnFollowUpNotes);
            Controls.Add(btnRemedialSupport);
            Controls.Add(btnGrades);
            Controls.Add(btnAssessments);
            Controls.Add(btnSubjects);
            Controls.Add(btnClasses);
            Controls.Add(btnStudents);
            Controls.Add(lblTitle);
            Name = "frmMain";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "نظام متابعة التحصيل الدراسي ";
            WindowState = FormWindowState.Maximized;
            Load += frmMain_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Button btnStudents;
        private Button btnClasses;
        private Button btnSubjects;
        private Button btnAssessments;
        private Button btnGrades;
        private Button btnRemedialSupport;
        private Button btnFollowUpNotes;
    }
}
