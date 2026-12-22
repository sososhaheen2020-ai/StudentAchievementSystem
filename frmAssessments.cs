using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace StudentAchievementSystem
{
    public partial class frmAssessments : Form
    {
        private int selectedAssessmentId = 0;

        public frmAssessments()
        {
            InitializeComponent();

            dgvAssessments.CellClick += dgvAssessments_CellClick;

            LoadSubjects();
            LoadAssessments();
        }

        private void frmAssessments_Load(object sender, EventArgs e)
        {
        }

        private void txtAssessmentName_StyleChanged(object sender, EventArgs e)
        {
        }

        private void LoadSubjects()
        {
            try
            {
                using (MySqlConnection connection = DbConnection.GetConnection())
                {
                    connection.Open();

                    string query =
                        "SELECT subject_id, subject_name FROM subjects";

                    MySqlDataAdapter adapter =
                        new MySqlDataAdapter(query, connection);

                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    cmbSubject.DataSource = table;
                    cmbSubject.DisplayMember = "subject_name";
                    cmbSubject.ValueMember = "subject_id";
                    cmbSubject.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل المواد: " + ex.Message);
            }
        }

        private void LoadAssessments()
        {
            try
            {
                using (MySqlConnection connection = DbConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT assessment_id, assessment_name,
                        assessment_type, assessment_date,
                        total_marks, mastery_threshold, subject_id
                        FROM assessments
                        ORDER BY assessment_id";

                    MySqlDataAdapter adapter =
                        new MySqlDataAdapter(query, connection);

                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dgvAssessments.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل التقييمات: " + ex.Message);
            }
        }

        private bool ValidateFields(
            out decimal totalMarks,
            out decimal masteryThreshold)
        {
            totalMarks = 0;
            masteryThreshold = 0;

            if (string.IsNullOrWhiteSpace(txtAssessmentName.Text))
            {
                MessageBox.Show("يرجى إدخال اسم التقييم");
                txtAssessmentName.Focus();
                return false;
            }

            if (cmbAssessmentType.SelectedIndex == -1)
            {
                MessageBox.Show("يرجى اختيار نوع التقييم");
                cmbAssessmentType.Focus();
                return false;
            }

            if (cmbSubject.SelectedIndex == -1 ||
                cmbSubject.SelectedValue == null ||
                cmbSubject.SelectedValue is DataRowView)
            {
                MessageBox.Show("يرجى اختيار المادة الدراسية");
                cmbSubject.Focus();
                return false;
            }

            if (!decimal.TryParse(txtTotalMarks.Text, out totalMarks) ||
                totalMarks <= 0)
            {
                MessageBox.Show("يرجى إدخال الدرجة الكلية بصورة صحيحة");
                txtTotalMarks.Focus();
                return false;
            }

            if (!decimal.TryParse(
                    txtMasteryThreshold.Text, out masteryThreshold) ||
                masteryThreshold < 0 ||
                masteryThreshold > totalMarks)
            {
                MessageBox.Show(
                    "يجب أن يكون حد الإتقان بين صفر والدرجة الكلية");
                txtMasteryThreshold.Focus();
                return false;
            }

            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            decimal totalMarks;
            decimal masteryThreshold;

            if (!ValidateFields(out totalMarks, out masteryThreshold))
                return;

            try
            {
                using (MySqlConnection connection = DbConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        INSERT INTO assessments
                        (assessment_name, assessment_type, assessment_date,
                         total_marks, mastery_threshold, subject_id)
                        VALUES
                        (@name, @type, @date, @total, @threshold, @subject)";

                    using (MySqlCommand command =
                           new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@name", txtAssessmentName.Text.Trim());

                        command.Parameters.AddWithValue(
                            "@type", cmbAssessmentType.Text);

                        command.Parameters.AddWithValue(
                            "@date", dtpAssessmentDate.Value.Date);

                        command.Parameters.AddWithValue(
                            "@total", totalMarks);

                        command.Parameters.AddWithValue(
                            "@threshold", masteryThreshold);

                        command.Parameters.AddWithValue(
                            "@subject",
                            Convert.ToInt32(cmbSubject.SelectedValue));

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("تم حفظ التقييم بنجاح");
                ClearFields();
                LoadAssessments();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء حفظ التقييم: " + ex.Message);
            }
        }

        private void dgvAssessments_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvAssessments.Rows[e.RowIndex];

            selectedAssessmentId =
                Convert.ToInt32(row.Cells["assessment_id"].Value);

            txtAssessmentName.Text =
                Convert.ToString(row.Cells["assessment_name"].Value);

            cmbAssessmentType.Text =
                Convert.ToString(row.Cells["assessment_type"].Value);

            if (row.Cells["assessment_date"].Value != DBNull.Value)
            {
                dtpAssessmentDate.Value =
                    Convert.ToDateTime(row.Cells["assessment_date"].Value);
            }

            txtTotalMarks.Text =
                Convert.ToString(row.Cells["total_marks"].Value);

            txtMasteryThreshold.Text =
                Convert.ToString(row.Cells["mastery_threshold"].Value);

            cmbSubject.SelectedValue =
                Convert.ToInt32(row.Cells["subject_id"].Value);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (selectedAssessmentId == 0)
            {
                MessageBox.Show("يرجى اختيار تقييم من الجدول أولاً");
                return;
            }

            decimal totalMarks;
            decimal masteryThreshold;

            if (!ValidateFields(out totalMarks, out masteryThreshold))
                return;

            try
            {
                using (MySqlConnection connection = DbConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        UPDATE assessments SET
                        assessment_name = @name,
                        assessment_type = @type,
                        assessment_date = @date,
                        total_marks = @total,
                        mastery_threshold = @threshold,
                        subject_id = @subject
                        WHERE assessment_id = @id";

                    using (MySqlCommand command =
                           new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@name", txtAssessmentName.Text.Trim());

                        command.Parameters.AddWithValue(
                            "@type", cmbAssessmentType.Text);

                        command.Parameters.AddWithValue(
                            "@date", dtpAssessmentDate.Value.Date);

                        command.Parameters.AddWithValue(
                            "@total", totalMarks);

                        command.Parameters.AddWithValue(
                            "@threshold", masteryThreshold);

                        command.Parameters.AddWithValue(
                            "@subject",
                            Convert.ToInt32(cmbSubject.SelectedValue));

                        command.Parameters.AddWithValue(
                            "@id", selectedAssessmentId);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("تم تعديل التقييم بنجاح");
                ClearFields();
                LoadAssessments();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء تعديل التقييم: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedAssessmentId == 0)
            {
                MessageBox.Show("يرجى اختيار تقييم من الجدول أولاً");
                return;
            }

            DialogResult result = MessageBox.Show(
                "هل أنت متأكد من حذف هذا التقييم؟",
                "تأكيد الحذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (MySqlConnection connection = DbConnection.GetConnection())
                {
                    connection.Open();

                    string query =
                        "DELETE FROM assessments WHERE assessment_id = @id";

                    using (MySqlCommand command =
                           new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@id", selectedAssessmentId);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("تم حذف التقييم بنجاح");
                ClearFields();
                LoadAssessments();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "تعذر حذف التقييم، قد يكون مرتبطًا بدرجات طلاب: " +
                    ex.Message);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection connection = DbConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT assessment_id, assessment_name,
                        assessment_type, assessment_date,
                        total_marks, mastery_threshold, subject_id
                        FROM assessments
                        WHERE assessment_name LIKE @name";

                    using (MySqlCommand command =
                           new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@name", "%" + txtAssessmentName.Text.Trim() + "%");

                        MySqlDataAdapter adapter =
                            new MySqlDataAdapter(command);

                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        dgvAssessments.DataSource = table;
                    }
                }

                selectedAssessmentId = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء البحث: " + ex.Message);
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearFields();
            LoadAssessments();
        }

        private void ClearFields()
        {
            selectedAssessmentId = 0;

            txtAssessmentName.Clear();
            cmbAssessmentType.SelectedIndex = -1;
            cmbSubject.SelectedIndex = -1;
            txtTotalMarks.Clear();
            txtMasteryThreshold.Clear();
            dtpAssessmentDate.Value = DateTime.Today;

            dgvAssessments.ClearSelection();
            txtAssessmentName.Focus();
        }
    }
}