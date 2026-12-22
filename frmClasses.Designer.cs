namespace StudentAchievementSystem
{
    partial class frmClasses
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
            lblTitleClasses = new Label();
            groupBox1 = new GroupBox();
            btnDeleteClass = new Button();
            btnEditClass = new Button();
            btnSaveClass = new Button();
            btnNewClass = new Button();
            txtClassName = new TextBox();
            lblClassName = new Label();
            grpSections = new GroupBox();
            btnDeleteSection = new Button();
            btnEditSection = new Button();
            btnSaveSection = new Button();
            btnNewSection = new Button();
            txtSectionName = new TextBox();
            lblSectionName = new Label();
            lblClassSection = new Label();
            cmbClass = new ComboBox();
            cmbSelectClass = new ComboBox();
            cmbSelectSection = new ComboBox();
            groupBox1.SuspendLayout();
            grpSections.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitleClasses
            // 
            lblTitleClasses.AutoSize = true;
            lblTitleClasses.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitleClasses.Location = new Point(69, 59);
            lblTitleClasses.Name = "lblTitleClasses";
            lblTitleClasses.Size = new Size(247, 32);
            lblTitleClasses.TabIndex = 0;
            lblTitleClasses.Text = "إدارة الصفوف والشعب ";
            lblTitleClasses.Click += lblTitleClasses_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnDeleteClass);
            groupBox1.Controls.Add(cmbSelectClass);
            groupBox1.Controls.Add(btnEditClass);
            groupBox1.Controls.Add(btnSaveClass);
            groupBox1.Controls.Add(btnNewClass);
            groupBox1.Controls.Add(txtClassName);
            groupBox1.Controls.Add(lblClassName);
            groupBox1.Location = new Point(52, 121);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(243, 224);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "إدارة الصفوف ";
            // 
            // btnDeleteClass
            // 
            btnDeleteClass.Location = new Point(166, 165);
            btnDeleteClass.Name = "btnDeleteClass";
            btnDeleteClass.Size = new Size(67, 34);
            btnDeleteClass.TabIndex = 5;
            btnDeleteClass.Text = "حذف";
            btnDeleteClass.UseVisualStyleBackColor = true;
            // 
            // btnEditClass
            // 
            btnEditClass.Location = new Point(166, 128);
            btnEditClass.Name = "btnEditClass";
            btnEditClass.Size = new Size(67, 31);
            btnEditClass.TabIndex = 4;
            btnEditClass.Text = "تعديل";
            btnEditClass.UseVisualStyleBackColor = true;
            // 
            // btnSaveClass
            // 
            btnSaveClass.Location = new Point(166, 97);
            btnSaveClass.Name = "btnSaveClass";
            btnSaveClass.Size = new Size(67, 25);
            btnSaveClass.TabIndex = 3;
            btnSaveClass.Text = "حفظ";
            btnSaveClass.UseVisualStyleBackColor = true;
            // 
            // btnNewClass
            // 
            btnNewClass.Location = new Point(166, 58);
            btnNewClass.Name = "btnNewClass";
            btnNewClass.Size = new Size(65, 33);
            btnNewClass.TabIndex = 2;
            btnNewClass.Text = "جديد";
            btnNewClass.UseVisualStyleBackColor = true;
            // 
            // txtClassName
            // 
            txtClassName.Location = new Point(35, 31);
            txtClassName.Name = "txtClassName";
            txtClassName.Size = new Size(100, 23);
            txtClassName.TabIndex = 1;
            // 
            // lblClassName
            // 
            lblClassName.AutoSize = true;
            lblClassName.Location = new Point(187, 31);
            lblClassName.Name = "lblClassName";
            lblClassName.Size = new Size(38, 15);
            lblClassName.TabIndex = 0;
            lblClassName.Text = "الصف";
            // 
            // grpSections
            // 
            grpSections.Controls.Add(cmbSelectSection);
            grpSections.Controls.Add(btnDeleteSection);
            grpSections.Controls.Add(btnEditSection);
            grpSections.Controls.Add(btnSaveSection);
            grpSections.Controls.Add(btnNewSection);
            grpSections.Controls.Add(txtSectionName);
            grpSections.Controls.Add(lblSectionName);
            grpSections.Controls.Add(lblClassSection);
            grpSections.Controls.Add(cmbClass);
            grpSections.Location = new Point(551, 121);
            grpSections.Name = "grpSections";
            grpSections.Size = new Size(254, 231);
            grpSections.TabIndex = 2;
            grpSections.TabStop = false;
            grpSections.Text = "إدارة الشعب ";
            grpSections.Enter += grpSections_Enter;
            // 
            // btnDeleteSection
            // 
            btnDeleteSection.Location = new Point(175, 182);
            btnDeleteSection.Name = "btnDeleteSection";
            btnDeleteSection.Size = new Size(62, 29);
            btnDeleteSection.TabIndex = 7;
            btnDeleteSection.Text = "حذف";
            btnDeleteSection.UseVisualStyleBackColor = true;
            // 
            // btnEditSection
            // 
            btnEditSection.Location = new Point(175, 148);
            btnEditSection.Name = "btnEditSection";
            btnEditSection.Size = new Size(64, 28);
            btnEditSection.TabIndex = 6;
            btnEditSection.Text = "تعديل";
            btnEditSection.UseVisualStyleBackColor = true;
            // 
            // btnSaveSection
            // 
            btnSaveSection.Location = new Point(177, 115);
            btnSaveSection.Name = "btnSaveSection";
            btnSaveSection.Size = new Size(62, 27);
            btnSaveSection.TabIndex = 5;
            btnSaveSection.Text = "حفظ";
            btnSaveSection.UseVisualStyleBackColor = true;
            // 
            // btnNewSection
            // 
            btnNewSection.Location = new Point(175, 85);
            btnNewSection.Name = "btnNewSection";
            btnNewSection.Size = new Size(64, 24);
            btnNewSection.TabIndex = 4;
            btnNewSection.Text = "جديد";
            btnNewSection.UseVisualStyleBackColor = true;
            // 
            // txtSectionName
            // 
            txtSectionName.Location = new Point(42, 58);
            txtSectionName.Name = "txtSectionName";
            txtSectionName.Size = new Size(85, 23);
            txtSectionName.TabIndex = 3;
            // 
            // lblSectionName
            // 
            lblSectionName.AutoSize = true;
            lblSectionName.Location = new Point(172, 66);
            lblSectionName.Name = "lblSectionName";
            lblSectionName.Size = new Size(67, 15);
            lblSectionName.TabIndex = 2;
            lblSectionName.Text = "اسم الشعبة ";
            // 
            // lblClassSection
            // 
            lblClassSection.AutoSize = true;
            lblClassSection.Location = new Point(74, 28);
            lblClassSection.Name = "lblClassSection";
            lblClassSection.Size = new Size(41, 15);
            lblClassSection.TabIndex = 1;
            lblClassSection.Text = "الصف ";
            lblClassSection.Click += lblClassSection_Click;
            // 
            // cmbClass
            // 
            cmbClass.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbClass.FormattingEnabled = true;
            cmbClass.Location = new Point(169, 25);
            cmbClass.Name = "cmbClass";
            cmbClass.Size = new Size(73, 23);
            cmbClass.TabIndex = 0;
            // 
            // cmbSelectClass
            // 
            cmbSelectClass.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSelectClass.FormattingEnabled = true;
            cmbSelectClass.Location = new Point(2, 68);
            cmbSelectClass.Name = "cmbSelectClass";
            cmbSelectClass.Size = new Size(158, 23);
            cmbSelectClass.TabIndex = 3;
            cmbSelectClass.SelectedIndexChanged += cmbSelectClass_SelectedIndexChanged;
            // 
            // cmbSelectSection
            // 
            cmbSelectSection.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSelectSection.FormattingEnabled = true;
            cmbSelectSection.Location = new Point(6, 97);
            cmbSelectSection.Name = "cmbSelectSection";
            cmbSelectSection.Size = new Size(144, 23);
            cmbSelectSection.TabIndex = 4;
            cmbSelectSection.SelectedIndexChanged += cmbSelectSection_SelectedIndexChanged;
            // 
            // frmClasses
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 611);
            Controls.Add(grpSections);
            Controls.Add(groupBox1);
            Controls.Add(lblTitleClasses);
            Name = "frmClasses";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "إدارة الصفوف والشعب";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            grpSections.ResumeLayout(false);
            grpSections.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitleClasses;
        private GroupBox groupBox1;
        private TextBox txtClassName;
        private Label lblClassName;
        private Button btnNewClass;
        private Button btnDeleteClass;
        private Button btnEditClass;
        private Button btnSaveClass;
        private GroupBox grpSections;
        private ComboBox cmbClass;
        private Label lblClassSection;
        private TextBox txtSectionName;
        private Label lblSectionName;
        private Button btnDeleteSection;
        private Button btnEditSection;
        private Button btnSaveSection;
        private Button btnNewSection;
        private ComboBox cmbSelectClass;
        private ComboBox cmbSelectSection;
    }
}