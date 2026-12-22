namespace StudentAchievementSystem
{
    partial class frmFollowUpNotes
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
            lblFollowUpTitle = new Label();
            lblFollowUpStudent = new Label();
            cmbFollowUpStudent = new ComboBox();
            lblNoteDate = new Label();
            dtpNoteDate = new DateTimePicker();
            lblNoteText = new Label();
            txtNoteText = new TextBox();
            btnNewNote = new Button();
            btnSaveNote = new Button();
            btnEditNote = new Button();
            btnDeleteNote = new Button();
            dgvFollowUpNotes = new DataGridView();
            btnSearch = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvFollowUpNotes).BeginInit();
            SuspendLayout();
            // 
            // lblFollowUpTitle
            // 
            lblFollowUpTitle.AutoSize = true;
            lblFollowUpTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblFollowUpTitle.Location = new Point(24, 25);
            lblFollowUpTitle.Name = "lblFollowUpTitle";
            lblFollowUpTitle.Size = new Size(167, 21);
            lblFollowUpTitle.TabIndex = 0;
            lblFollowUpTitle.Text = "ملاحظات متابعة الطلاب ";
            // 
            // lblFollowUpStudent
            // 
            lblFollowUpStudent.AutoSize = true;
            lblFollowUpStudent.Location = new Point(77, 68);
            lblFollowUpStudent.Name = "lblFollowUpStudent";
            lblFollowUpStudent.Size = new Size(65, 15);
            lblFollowUpStudent.TabIndex = 1;
            lblFollowUpStudent.Text = "اسم الطالب";
            // 
            // cmbFollowUpStudent
            // 
            cmbFollowUpStudent.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFollowUpStudent.FormattingEnabled = true;
            cmbFollowUpStudent.Location = new Point(248, 65);
            cmbFollowUpStudent.Name = "cmbFollowUpStudent";
            cmbFollowUpStudent.Size = new Size(162, 23);
            cmbFollowUpStudent.TabIndex = 2;
            // 
            // lblNoteDate
            // 
            lblNoteDate.AutoSize = true;
            lblNoteDate.Location = new Point(77, 113);
            lblNoteDate.Name = "lblNoteDate";
            lblNoteDate.Size = new Size(75, 15);
            lblNoteDate.TabIndex = 3;
            lblNoteDate.Text = "تاريخ المتابعة ";
            // 
            // dtpNoteDate
            // 
            dtpNoteDate.Location = new Point(248, 105);
            dtpNoteDate.Name = "dtpNoteDate";
            dtpNoteDate.Size = new Size(172, 23);
            dtpNoteDate.TabIndex = 4;
            // 
            // lblNoteText
            // 
            lblNoteText.AutoSize = true;
            lblNoteText.Location = new Point(77, 155);
            lblNoteText.Name = "lblNoteText";
            lblNoteText.Size = new Size(77, 15);
            lblNoteText.TabIndex = 5;
            lblNoteText.Text = "نص الملاحظة ";
            // 
            // txtNoteText
            // 
            txtNoteText.Location = new Point(223, 155);
            txtNoteText.Multiline = true;
            txtNoteText.Name = "txtNoteText";
            txtNoteText.Size = new Size(237, 49);
            txtNoteText.TabIndex = 6;
            // 
            // btnNewNote
            // 
            btnNewNote.Location = new Point(95, 241);
            btnNewNote.Name = "btnNewNote";
            btnNewNote.Size = new Size(72, 32);
            btnNewNote.TabIndex = 7;
            btnNewNote.Text = "جديد";
            btnNewNote.UseVisualStyleBackColor = true;
            btnNewNote.Click += btnNewNote_Click;
            // 
            // btnSaveNote
            // 
            btnSaveNote.Location = new Point(199, 237);
            btnSaveNote.Name = "btnSaveNote";
            btnSaveNote.Size = new Size(64, 32);
            btnSaveNote.TabIndex = 8;
            btnSaveNote.Text = "حفظ";
            btnSaveNote.UseVisualStyleBackColor = true;
            btnSaveNote.Click += btnSaveNote_Click;
            // 
            // btnEditNote
            // 
            btnEditNote.Location = new Point(287, 237);
            btnEditNote.Name = "btnEditNote";
            btnEditNote.Size = new Size(66, 32);
            btnEditNote.TabIndex = 9;
            btnEditNote.Text = "تعديل";
            btnEditNote.UseVisualStyleBackColor = true;
            btnEditNote.Click += btnEditNote_Click;
            // 
            // btnDeleteNote
            // 
            btnDeleteNote.Location = new Point(485, 237);
            btnDeleteNote.Name = "btnDeleteNote";
            btnDeleteNote.Size = new Size(68, 32);
            btnDeleteNote.TabIndex = 10;
            btnDeleteNote.Text = "حذف";
            btnDeleteNote.UseVisualStyleBackColor = true;
            btnDeleteNote.Click += btnDeleteNote_Click;
            // 
            // dgvFollowUpNotes
            // 
            dgvFollowUpNotes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFollowUpNotes.Location = new Point(115, 279);
            dgvFollowUpNotes.Name = "dgvFollowUpNotes";
            dgvFollowUpNotes.Size = new Size(444, 145);
            dgvFollowUpNotes.TabIndex = 11;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(391, 237);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(58, 32);
            btnSearch.TabIndex = 12;
            btnSearch.Text = "بحث";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // frmFollowUpNotes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSearch);
            Controls.Add(dgvFollowUpNotes);
            Controls.Add(btnDeleteNote);
            Controls.Add(btnEditNote);
            Controls.Add(btnSaveNote);
            Controls.Add(btnNewNote);
            Controls.Add(txtNoteText);
            Controls.Add(lblNoteText);
            Controls.Add(dtpNoteDate);
            Controls.Add(lblNoteDate);
            Controls.Add(cmbFollowUpStudent);
            Controls.Add(lblFollowUpStudent);
            Controls.Add(lblFollowUpTitle);
            Name = "frmFollowUpNotes";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ملاحظات المتابعة ";
            Load += frmFollowUpNotes_Load;
            ((System.ComponentModel.ISupportInitialize)dgvFollowUpNotes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFollowUpTitle;
        private Label lblFollowUpStudent;
        private ComboBox cmbFollowUpStudent;
        private Label lblNoteDate;
        private DateTimePicker dtpNoteDate;
        private Label lblNoteText;
        private TextBox txtNoteText;
        private Button btnNewNote;
        private Button btnSaveNote;
        private Button btnEditNote;
        private Button btnDeleteNote;
        private DataGridView dgvFollowUpNotes;
        private Button btnSearch;
    }
}