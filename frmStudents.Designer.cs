namespace StudentAchievementSystem
{
    partial class frmStudents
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
            lblStudentNumber = new Label();
            txtStudentId = new TextBox();
            lblStudentName = new Label();
            txtStudentName = new TextBox();
            lblGender = new Label();
            cmbGender = new ComboBox();
            lblDateOfBirth = new Label();
            dtpDateOfBirth = new DateTimePicker();
            btnSave = new Button();
            btnDelete = new Button();
            btnEdit = new Button();
            btnSearch = new Button();
            lblSection = new Label();
            btnNew = new Button();
            cmbSection = new ComboBox();
            dgvStudents = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();
            // 
            // lblStudentNumber
            // 
            lblStudentNumber.AutoSize = true;
            lblStudentNumber.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblStudentNumber.Location = new Point(636, 48);
            lblStudentNumber.Name = "lblStudentNumber";
            lblStudentNumber.Size = new Size(104, 25);
            lblStudentNumber.TabIndex = 0;
            lblStudentNumber.Text = "رقم الطالب ";
            // 
            // txtStudentId
            // 
            txtStudentId.Location = new Point(400, 50);
            txtStudentId.Name = "txtStudentId";
            txtStudentId.Size = new Size(194, 23);
            txtStudentId.TabIndex = 1;
            // 
            // lblStudentName
            // 
            lblStudentName.AutoSize = true;
            lblStudentName.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblStudentName.Location = new Point(636, 122);
            lblStudentName.Name = "lblStudentName";
            lblStudentName.Size = new Size(104, 25);
            lblStudentName.TabIndex = 2;
            lblStudentName.Text = "اسم الطالب";
            // 
            // txtStudentName
            // 
            txtStudentName.Location = new Point(400, 124);
            txtStudentName.Name = "txtStudentName";
            txtStudentName.Size = new Size(194, 23);
            txtStudentName.TabIndex = 3;
            // 
            // lblGender
            // 
            lblGender.AutoSize = true;
            lblGender.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblGender.Location = new Point(661, 187);
            lblGender.Name = "lblGender";
            lblGender.Size = new Size(62, 25);
            lblGender.TabIndex = 5;
            lblGender.Text = "الجنس";
            // 
            // cmbGender
            // 
            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGender.FormattingEnabled = true;
            cmbGender.Items.AddRange(new object[] { "ذكر", "انثي" });
            cmbGender.Location = new Point(400, 192);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(194, 23);
            cmbGender.TabIndex = 6;
            // 
            // lblDateOfBirth
            // 
            lblDateOfBirth.AutoSize = true;
            lblDateOfBirth.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblDateOfBirth.Location = new Point(636, 254);
            lblDateOfBirth.Name = "lblDateOfBirth";
            lblDateOfBirth.Size = new Size(109, 25);
            lblDateOfBirth.TabIndex = 7;
            lblDateOfBirth.Text = "تاريخ الميلاد ";
            // 
            // dtpDateOfBirth
            // 
            dtpDateOfBirth.Format = DateTimePickerFormat.Custom;
            dtpDateOfBirth.Location = new Point(490, 247);
            dtpDateOfBirth.Name = "dtpDateOfBirth";
            dtpDateOfBirth.Size = new Size(101, 23);
            dtpDateOfBirth.TabIndex = 9;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(644, 365);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(96, 32);
            btnSave.TabIndex = 10;
            btnSave.Text = "حفظ";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(363, 365);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(96, 32);
            btnDelete.TabIndex = 11;
            btnDelete.Text = "الحذف";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(506, 365);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(96, 32);
            btnEdit.TabIndex = 12;
            btnEdit.Text = "تعديل";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(223, 365);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(96, 32);
            btnSearch.TabIndex = 13;
            btnSearch.Text = "البحث";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // lblSection
            // 
            lblSection.AutoSize = true;
            lblSection.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblSection.Location = new Point(661, 312);
            lblSection.Name = "lblSection";
            lblSection.Size = new Size(66, 25);
            lblSection.TabIndex = 14;
            lblSection.Text = "الشعبة";
            // 
            // btnNew
            // 
            btnNew.Location = new Point(81, 365);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(96, 32);
            btnNew.TabIndex = 16;
            btnNew.Text = "جديد";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // cmbSection
            // 
            cmbSection.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSection.FormattingEnabled = true;
            cmbSection.Location = new Point(468, 298);
            cmbSection.Name = "cmbSection";
            cmbSection.Size = new Size(121, 23);
            cmbSection.TabIndex = 17;
            // 
            // dgvStudents
            // 
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new Point(4, 67);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.Size = new Size(390, 270);
            dgvStudents.TabIndex = 18;
            // 
            // frmStudents
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvStudents);
            Controls.Add(cmbSection);
            Controls.Add(btnNew);
            Controls.Add(lblSection);
            Controls.Add(btnSearch);
            Controls.Add(btnEdit);
            Controls.Add(btnDelete);
            Controls.Add(btnSave);
            Controls.Add(dtpDateOfBirth);
            Controls.Add(lblDateOfBirth);
            Controls.Add(cmbGender);
            Controls.Add(lblGender);
            Controls.Add(txtStudentName);
            Controls.Add(lblStudentName);
            Controls.Add(txtStudentId);
            Controls.Add(lblStudentNumber);
            Name = "frmStudents";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ادارة الطلاب ";
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblStudentNumber;
        private TextBox txtStudentId;
        private Label lblStudentName;
        private TextBox txtStudentName;
        private Label lblGender;
        private ComboBox cmbGender;
        private Label lblDateOfBirth;
        private DateTimePicker dtpDateOfBirth;
        private Button btnSave;
        private Button btnDelete;
        private Button btnEdit;
        private Button btnSearch;
        private Label lblSection;
        private Button btnNew;
        private ComboBox cmbSection;
        private DataGridView dgvStudents;
    }
}