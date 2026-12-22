namespace StudentAchievementSystem
{
    partial class frmAssessments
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
            lblAssessmentsTitle = new Label();
            lblAssessmentName = new Label();
            txtAssessmentName = new TextBox();
            lblAssessmentType = new Label();
            cmbAssessmentType = new ComboBox();
            dtpAssessmentDate = new DateTimePicker();
            lblAssessmentDate = new Label();
            lblTotalMarks = new Label();
            txtTotalMarks = new TextBox();
            label1 = new Label();
            lblMasteryThreshold = new Label();
            txtMasteryThreshold = new TextBox();
            btnSave = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            btnNew = new Button();
            lblSubject = new Label();
            cmbSubject = new ComboBox();
            dgvAssessments = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvAssessments).BeginInit();
            SuspendLayout();
            // 
            // lblAssessmentsTitle
            // 
            lblAssessmentsTitle.AutoSize = true;
            lblAssessmentsTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblAssessmentsTitle.Location = new Point(34, 39);
            lblAssessmentsTitle.Name = "lblAssessmentsTitle";
            lblAssessmentsTitle.Size = new Size(104, 21);
            lblAssessmentsTitle.TabIndex = 0;
            lblAssessmentsTitle.Text = "ادارة التقييمات";
            // 
            // lblAssessmentName
            // 
            lblAssessmentName.AutoSize = true;
            lblAssessmentName.Location = new Point(57, 99);
            lblAssessmentName.Name = "lblAssessmentName";
            lblAssessmentName.Size = new Size(61, 15);
            lblAssessmentName.TabIndex = 1;
            lblAssessmentName.Text = "اسم التقيم ";
            // 
            // txtAssessmentName
            // 
            txtAssessmentName.Location = new Point(170, 95);
            txtAssessmentName.Name = "txtAssessmentName";
            txtAssessmentName.Size = new Size(236, 23);
            txtAssessmentName.TabIndex = 2;
            txtAssessmentName.StyleChanged += txtAssessmentName_StyleChanged;
            // 
            // lblAssessmentType
            // 
            lblAssessmentType.AutoSize = true;
            lblAssessmentType.Location = new Point(59, 157);
            lblAssessmentType.Name = "lblAssessmentType";
            lblAssessmentType.Size = new Size(62, 15);
            lblAssessmentType.TabIndex = 3;
            lblAssessmentType.Text = "نوع التقييم ";
            // 
            // cmbAssessmentType
            // 
            cmbAssessmentType.FormattingEnabled = true;
            cmbAssessmentType.Items.AddRange(new object[] { "اختبار ", "واجب ", "نشاط", "مشاركة صفية " });
            cmbAssessmentType.Location = new Point(170, 154);
            cmbAssessmentType.Name = "cmbAssessmentType";
            cmbAssessmentType.Size = new Size(236, 23);
            cmbAssessmentType.TabIndex = 4;
            // 
            // dtpAssessmentDate
            // 
            dtpAssessmentDate.Location = new Point(204, 208);
            dtpAssessmentDate.Name = "dtpAssessmentDate";
            dtpAssessmentDate.Size = new Size(157, 23);
            dtpAssessmentDate.TabIndex = 5;
            // 
            // lblAssessmentDate
            // 
            lblAssessmentDate.AutoSize = true;
            lblAssessmentDate.Location = new Point(54, 208);
            lblAssessmentDate.Name = "lblAssessmentDate";
            lblAssessmentDate.Size = new Size(69, 15);
            lblAssessmentDate.TabIndex = 6;
            lblAssessmentDate.Text = "تاريخ التقييم ";
            // 
            // lblTotalMarks
            // 
            lblTotalMarks.AutoSize = true;
            lblTotalMarks.Location = new Point(75, 306);
            lblTotalMarks.Name = "lblTotalMarks";
            lblTotalMarks.Size = new Size(71, 15);
            lblTotalMarks.TabIndex = 7;
            lblTotalMarks.Text = "الدرجة الكلية ";
            // 
            // txtTotalMarks
            // 
            txtTotalMarks.Location = new Point(215, 304);
            txtTotalMarks.Name = "txtTotalMarks";
            txtTotalMarks.Size = new Size(93, 23);
            txtTotalMarks.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(75, 321);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 9;
            // 
            // lblMasteryThreshold
            // 
            lblMasteryThreshold.AutoSize = true;
            lblMasteryThreshold.Location = new Point(81, 364);
            lblMasteryThreshold.Name = "lblMasteryThreshold";
            lblMasteryThreshold.Size = new Size(57, 15);
            lblMasteryThreshold.TabIndex = 10;
            lblMasteryThreshold.Text = "حد الاتقان ";
            // 
            // txtMasteryThreshold
            // 
            txtMasteryThreshold.Location = new Point(204, 356);
            txtMasteryThreshold.Name = "txtMasteryThreshold";
            txtMasteryThreshold.Size = new Size(116, 23);
            txtMasteryThreshold.TabIndex = 11;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(59, 406);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(109, 39);
            btnSave.TabIndex = 12;
            btnSave.Text = "حفظ";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(204, 402);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(110, 36);
            btnEdit.TabIndex = 13;
            btnEdit.Text = "تعديل";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(341, 403);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(104, 35);
            btnDelete.TabIndex = 14;
            btnDelete.Text = "حذف";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(481, 403);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(120, 38);
            btnSearch.TabIndex = 15;
            btnSearch.Text = "بحث";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnNew
            // 
            btnNew.Location = new Point(629, 406);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(122, 35);
            btnNew.TabIndex = 16;
            btnNew.Text = "جديد";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // lblSubject
            // 
            lblSubject.AutoSize = true;
            lblSubject.Location = new Point(69, 248);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new Size(82, 15);
            lblSubject.TabIndex = 17;
            lblSubject.Text = "المادة الدراسية ";
            // 
            // cmbSubject
            // 
            cmbSubject.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSubject.FormattingEnabled = true;
            cmbSubject.Location = new Point(215, 242);
            cmbSubject.Name = "cmbSubject";
            cmbSubject.Size = new Size(154, 23);
            cmbSubject.TabIndex = 18;
            // 
            // dgvAssessments
            // 
            dgvAssessments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAssessments.Location = new Point(461, 157);
            dgvAssessments.Name = "dgvAssessments";
            dgvAssessments.Size = new Size(303, 189);
            dgvAssessments.TabIndex = 19;
            // 
            // frmAssessments
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvAssessments);
            Controls.Add(cmbSubject);
            Controls.Add(lblSubject);
            Controls.Add(btnNew);
            Controls.Add(btnSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnSave);
            Controls.Add(txtMasteryThreshold);
            Controls.Add(lblMasteryThreshold);
            Controls.Add(label1);
            Controls.Add(txtTotalMarks);
            Controls.Add(lblTotalMarks);
            Controls.Add(lblAssessmentDate);
            Controls.Add(dtpAssessmentDate);
            Controls.Add(cmbAssessmentType);
            Controls.Add(lblAssessmentType);
            Controls.Add(txtAssessmentName);
            Controls.Add(lblAssessmentName);
            Controls.Add(lblAssessmentsTitle);
            Name = "frmAssessments";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ادارة التقيمات ";
            Load += frmAssessments_Load;
            ((System.ComponentModel.ISupportInitialize)dgvAssessments).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAssessmentsTitle;
        private Label lblAssessmentName;
        private TextBox txtAssessmentName;
        private Label lblAssessmentType;
        private ComboBox cmbAssessmentType;
        private DateTimePicker dtpAssessmentDate;
        private Label lblAssessmentDate;
        private Label lblTotalMarks;
        private TextBox txtTotalMarks;
        private Label label1;
        private Label lblMasteryThreshold;
        private TextBox txtMasteryThreshold;
        private Button btnSave;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnNew;
        private Label lblSubject;
        private ComboBox cmbSubject;
        private DataGridView dgvAssessments;
    }
}