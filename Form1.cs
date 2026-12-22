using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace StudentAchievementSystem
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
            MessageBox.Show(DbConnection.TestConnection());
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
        }

        // فتح شاشة إدارة المواد الدراسية
        private void btnSubjects_Click(object sender, EventArgs e)
        {
            frmSubjects subjectsForm = new frmSubjects();
            subjectsForm.Show();
        }

        // اختبار الاتصال بقاعدة البيانات
        private void TestDatabaseConnection()
        {
            string result = DbConnection.TestConnection();
            MessageBox.Show(result);
        }

        // فتح شاشة إدارة الطلاب
        private void btnStudents_Click(object sender, EventArgs e)
        {
            frmStudents studentsForm = new frmStudents();
            studentsForm.Show();
        }

        // فتح شاشة إدارة الصفوف والشعب
        private void btnClasses_Click(object sender, EventArgs e)
        {
            frmClasses classesForm = new frmClasses();
            classesForm.Show();
        }

        // فتح شاشة إدارة التقييمات
        private void btnAssessments_Click(object sender, EventArgs e)
        {
            frmAssessments assessmentsForm = new frmAssessments();
            assessmentsForm.Show();
        }

        // فتح شاشة إدارة الدرجات
        private void btnGrades_Click(object sender, EventArgs e)
        {
            frmGrades gradesForm = new frmGrades();
            gradesForm.Show();
        }

        // فتح شاشة الطلاب المحتاجين للدعم العلاجي
        private void btnRemedialSupport_Click(object sender, EventArgs e)
        {
            frmRemedialSupport supportForm = new frmRemedialSupport();
            supportForm.Show();
        }

        // فتح شاشة ملاحظات المتابعة
        private void btnFollowUpNotes_Click(object sender, EventArgs e)
        {
            frmFollowUpNotes notesForm = new frmFollowUpNotes();
            notesForm.Show();
        }
    }
}