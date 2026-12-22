using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace StudentAchievementSystem
{
    public partial class frmGrades : Form
    {
        private int selectedGradeId = 0;

        public frmGrades()
        {
            InitializeComponent();

            dgvGrades.CellClick += dgvGrades_CellClick;

            LoadStudents();
            LoadAssessments();
            LoadGrades();
        }

        // تحميل أسماء الطلاب
        private void LoadStudents()
        {
            try
            {
                using (MySqlConnection connection = DbConnection.GetConnection())
                {
                    connection.Open();

                    string query =
                        "SELECT student_id, student_name FROM students ORDER BY student_name";

                    MySqlDataAdapter adapter =
                        new MySqlDataAdapter(query, connection);

                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    cmbGradeStudent.DataSource = table;
                    cmbGradeStudent.DisplayMember = "student_name";
                    cmbGradeStudent.ValueMember = "student_id";
                    cmbGradeStudent.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل الطلاب: " + ex.Message);
            }
        }

        // تحميل التقييمات
        private void LoadAssessments()
        {
            try
            {
                using (MySqlConnection connection = DbConnection.GetConnection())
                {
                    connection.Open();

                    string query =
                        "SELECT assessment_id, assessment_name FROM assessments ORDER BY assessment_name";

                    MySqlDataAdapter adapter =
                        new MySqlDataAdapter(query, connection);

                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    cmbGradeAssessment.DataSource = table;
                    cmbGradeAssessment.DisplayMember = "assessment_name";
                    cmbGradeAssessment.ValueMember = "assessment_id";
                    cmbGradeAssessment.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل التقييمات: " + ex.Message);
            }
        }

        // تحميل الدرجات وعرضها
        private void LoadGrades()
        {
            try
            {
                using (MySqlConnection connection = DbConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT
                            g.grade_id,
                            s.student_name,
                            a.assessment_name,
                            g.score,
                            g.student_id,
                            g.assessment_id
                        FROM grades g
                        INNER JOIN students s
                            ON g.student_id = s.student_id
                        INNER JOIN assessments a
                            ON g.assessment_id = a.assessment_id
                        ORDER BY g.grade_id";

                    MySqlDataAdapter adapter =
                        new MySqlDataAdapter(query, connection);

                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dgvGrades.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل الدرجات: " + ex.Message);
            }
        }

        // التحقق من البيانات
        private bool ValidateGrade(out decimal score)
        {
            score = 0;

            if (cmbGradeStudent.SelectedIndex == -1 ||
                cmbGradeStudent.SelectedValue == null ||
                cmbGradeStudent.SelectedValue is DataRowView)
            {
                MessageBox.Show("يرجى اختيار الطالب");
                cmbGradeStudent.Focus();
                return false;
            }

            if (cmbGradeAssessment.SelectedIndex == -1 ||
                cmbGradeAssessment.SelectedValue == null ||
                cmbGradeAssessment.SelectedValue is DataRowView)
            {
                MessageBox.Show("يرجى اختيار التقييم");
                cmbGradeAssessment.Focus();
                return false;
            }

            if (!decimal.TryParse(txtGrade.Text, out score) || score < 0)
            {
                MessageBox.Show("يرجى إدخال درجة صحيحة");
                txtGrade.Focus();
                return false;
            }

            try
            {
                int assessmentId =
                    Convert.ToInt32(cmbGradeAssessment.SelectedValue);

                using (MySqlConnection connection = DbConnection.GetConnection())
                {
                    connection.Open();

                    string query =
                        "SELECT total_marks FROM assessments WHERE assessment_id = @id";

                    using (MySqlCommand command =
                           new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", assessmentId);

                        object result = command.ExecuteScalar();

                        if (result == null || result == DBNull.Value)
                        {
                            MessageBox.Show("التقييم المحدد غير موجود");
                            return false;
                        }

                        decimal totalMarks = Convert.ToDecimal(result);

                        if (score > totalMarks)
                        {
                            MessageBox.Show(
                                "الدرجة المدخلة أكبر من الدرجة الكلية للتقييم، وهي " +
                                totalMarks);
                            txtGrade.Focus();
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("تعذر التحقق من الدرجة: " + ex.Message);
                return false;
            }

            return true;
        }

        // زر جديد
        private void btnNewGrade_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        // حفظ درجة جديدة
        private void btnSaveGrade_Click(object sender, EventArgs e)
        {
            decimal score;

            if (!ValidateGrade(out score))
                return;

            try
            {
                using (MySqlConnection connection = DbConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        INSERT INTO grades
                        (student_id, assessment_id, score)
                        VALUES
                        (@student, @assessment, @score)";

                    using (MySqlCommand command =
                           new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@student",
                            Convert.ToInt32(cmbGradeStudent.SelectedValue));

                        command.Parameters.AddWithValue(
                            "@assessment",
                            Convert.ToInt32(cmbGradeAssessment.SelectedValue));

                        command.Parameters.AddWithValue("@score", score);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("تم حفظ الدرجة بنجاح");

                ClearFields();
                LoadGrades();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء حفظ الدرجة: " + ex.Message);
            }
        }

        // اختيار درجة من الجدول
        private void dgvGrades_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvGrades.Rows[e.RowIndex];

            selectedGradeId =
                Convert.ToInt32(row.Cells["grade_id"].Value);

            cmbGradeStudent.SelectedValue =
                Convert.ToInt32(row.Cells["student_id"].Value);

            cmbGradeAssessment.SelectedValue =
                Convert.ToInt32(row.Cells["assessment_id"].Value);

            txtGrade.Text =
                Convert.ToString(row.Cells["score"].Value);
        }

        // تعديل الدرجة
        private void btnEditGrade_Click(object sender, EventArgs e)
        {
            if (selectedGradeId == 0)
            {
                MessageBox.Show("يرجى اختيار درجة من الجدول أولاً");
                return;
            }

            decimal score;

            if (!ValidateGrade(out score))
                return;

            try
            {
                using (MySqlConnection connection = DbConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        UPDATE grades SET
                        student_id = @student,
                        assessment_id = @assessment,
                        score = @score
                        WHERE grade_id = @id";

                    using (MySqlCommand command =
                           new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@student",
                            Convert.ToInt32(cmbGradeStudent.SelectedValue));

                        command.Parameters.AddWithValue(
                            "@assessment",
                            Convert.ToInt32(cmbGradeAssessment.SelectedValue));

                        command.Parameters.AddWithValue("@score", score);
                        command.Parameters.AddWithValue("@id", selectedGradeId);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("تم تعديل الدرجة بنجاح");

                ClearFields();
                LoadGrades();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء تعديل الدرجة: " + ex.Message);
            }
        }

        // حذف الدرجة
        private void btnDeleteGrade_Click(object sender, EventArgs e)
        {
            if (selectedGradeId == 0)
            {
                MessageBox.Show("يرجى اختيار درجة من الجدول أولاً");
                return;
            }

            DialogResult result = MessageBox.Show(
                "هل أنت متأكد من حذف هذه الدرجة؟",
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
                        "DELETE FROM grades WHERE grade_id = @id";

                    using (MySqlCommand command =
                           new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", selectedGradeId);
                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("تم حذف الدرجة بنجاح");

                ClearFields();
                LoadGrades();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء حذف الدرجة: " + ex.Message);
            }
        }

        // البحث عن الدرجات
        private void btnSearchGrade_Click(object sender, EventArgs e)
        {
            if (cmbGradeStudent.SelectedIndex == -1 &&
                cmbGradeAssessment.SelectedIndex == -1)
            {
                MessageBox.Show("يرجى اختيار طالب أو تقييم للبحث");
                return;
            }

            try
            {
                using (MySqlConnection connection = DbConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT
                            g.grade_id,
                            s.student_name,
                            a.assessment_name,
                            g.score,
                            g.student_id,
                            g.assessment_id
                        FROM grades g
                        INNER JOIN students s
                            ON g.student_id = s.student_id
                        INNER JOIN assessments a
                            ON g.assessment_id = a.assessment_id
                        WHERE
                            (@student IS NULL OR g.student_id = @student)
                            AND
                            (@assessment IS NULL OR g.assessment_id = @assessment)
                        ORDER BY g.grade_id";

                    using (MySqlCommand command =
                           new MySqlCommand(query, connection))
                    {
                        object studentId =
                            cmbGradeStudent.SelectedIndex == -1
                            ? DBNull.Value
                            : (object)Convert.ToInt32(
                                cmbGradeStudent.SelectedValue);

                        object assessmentId =
                            cmbGradeAssessment.SelectedIndex == -1
                            ? DBNull.Value
                            : (object)Convert.ToInt32(
                                cmbGradeAssessment.SelectedValue);

                        command.Parameters.AddWithValue("@student", studentId);
                        command.Parameters.AddWithValue("@assessment", assessmentId);

                        MySqlDataAdapter adapter =
                            new MySqlDataAdapter(command);

                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        dgvGrades.DataSource = table;
                        selectedGradeId = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء البحث: " + ex.Message);
            }
        }

        // تفريغ الحقول
        private void ClearFields()
        {
            selectedGradeId = 0;

            cmbGradeStudent.SelectedIndex = -1;
            cmbGradeAssessment.SelectedIndex = -1;
            txtGrade.Clear();

            dgvGrades.ClearSelection();
            txtGrade.Focus();
        }
    }
}