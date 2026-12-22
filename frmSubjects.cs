using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace StudentAchievementSystem
{
    public partial class frmSubjects : Form
    {
        private int selectedSubjectId = 0;

        public frmSubjects()
        {
            InitializeComponent();

            btnNewSubject.Click += btnNewSubject_Click;
            btnSaveSubject.Click += btnSaveSubject_Click;
            btnEditSubject.Click += btnEditSubject_Click;
            btnDeleteSubject.Click += btnDeleteSubject_Click;
            dgvSubjects.CellClick += dgvSubjects_CellClick;

            LoadSubjects();
        }

        // تحميل المواد من قاعدة البيانات
        private void LoadSubjects()
        {
            try
            {
                using (MySqlConnection connection =
                       DbConnection.GetConnection())
                {
                    connection.Open();

                    string query =
                        "SELECT subject_id, subject_name FROM subjects";

                    MySqlDataAdapter adapter =
                        new MySqlDataAdapter(query, connection);

                    DataTable table = new DataTable();

                    adapter.Fill(table);

                    dgvSubjects.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "حدث خطأ أثناء تحميل المواد: " + ex.Message);
            }
        }

        // حفظ مادة جديدة
        private void btnSaveSubject_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSubjectName.Text))
            {
                MessageBox.Show("يرجى إدخال اسم المادة");
                txtSubjectName.Focus();
                return;
            }

            try
            {
                using (MySqlConnection connection =
                       DbConnection.GetConnection())
                {
                    connection.Open();

                    string query =
                        "INSERT INTO subjects (subject_name) VALUES (@name)";

                    using (MySqlCommand command =
                           new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@name", txtSubjectName.Text.Trim());

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("تم حفظ المادة بنجاح");

                ClearFields();
                LoadSubjects();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "حدث خطأ أثناء حفظ المادة: " + ex.Message);
            }
        }

        // اختيار مادة من الجدول
        private void dgvSubjects_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvSubjects.Rows[e.RowIndex];

            if (row.Cells["subject_id"].Value == null)
                return;

            selectedSubjectId =
                Convert.ToInt32(row.Cells["subject_id"].Value);

            txtSubjectName.Text =
                row.Cells["subject_name"].Value.ToString();
        }

        // تعديل المادة
        private void btnEditSubject_Click(object sender, EventArgs e)
        {
            if (selectedSubjectId == 0)
            {
                MessageBox.Show("يرجى اختيار مادة من الجدول أولاً");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSubjectName.Text))
            {
                MessageBox.Show("يرجى إدخال اسم المادة");
                txtSubjectName.Focus();
                return;
            }

            try
            {
                using (MySqlConnection connection =
                       DbConnection.GetConnection())
                {
                    connection.Open();

                    string query =
                        "UPDATE subjects SET subject_name = @name " +
                        "WHERE subject_id = @id";

                    using (MySqlCommand command =
                           new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@name", txtSubjectName.Text.Trim());

                        command.Parameters.AddWithValue(
                            "@id", selectedSubjectId);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("تم تعديل المادة بنجاح");

                ClearFields();
                LoadSubjects();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "حدث خطأ أثناء تعديل المادة: " + ex.Message);
            }
        }

        // حذف المادة
        private void btnDeleteSubject_Click(object sender, EventArgs e)
        {
            if (selectedSubjectId == 0)
            {
                MessageBox.Show("يرجى اختيار مادة من الجدول أولاً");
                return;
            }

            DialogResult result = MessageBox.Show(
                "هل أنت متأكد من حذف هذه المادة؟",
                "تأكيد الحذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (MySqlConnection connection =
                       DbConnection.GetConnection())
                {
                    connection.Open();

                    string query =
                        "DELETE FROM subjects WHERE subject_id = @id";

                    using (MySqlCommand command =
                           new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@id", selectedSubjectId);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("تم حذف المادة بنجاح");

                ClearFields();
                LoadSubjects();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "تعذر حذف المادة. قد تكون مرتبطة بتقييمات مسجلة.\n" +
                    ex.Message);
            }
        }

        // زر جديد
        private void btnNewSubject_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        // تفريغ الحقول
        private void ClearFields()
        {
            txtSubjectName.Clear();
            selectedSubjectId = 0;
            dgvSubjects.ClearSelection();
            txtSubjectName.Focus();
        }
    }
}
