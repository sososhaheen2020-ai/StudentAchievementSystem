using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace StudentAchievementSystem
{
    public partial class frmStudents : Form
    {
        public frmStudents()
        {
            InitializeComponent();

            LoadStudents();
            LoadSections();

            dgvStudents.CellClick += dgvStudents_CellClick;
        }

        // تحميل بيانات الطلاب من قاعدة البيانات
        private void LoadStudents()
        {
            try
            {
                using (MySqlConnection connection = DbConnection.GetConnection())
                {
                    connection.Open();

                    string query = "SELECT * FROM students";

                    MySqlDataAdapter adapter =
                        new MySqlDataAdapter(query, connection);

                    DataTable table = new DataTable();

                    adapter.Fill(table);

                    dgvStudents.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء تحميل الطلاب: " + ex.Message);
            }
        }

        // تحميل الشعب في قائمة اختيار الشعبة
        private void LoadSections()
        {
            try
            {
                using (MySqlConnection connection = DbConnection.GetConnection())
                {
                    connection.Open();

                    string query =
                        "SELECT section_id, section_name FROM sections";

                    MySqlDataAdapter adapter =
                        new MySqlDataAdapter(query, connection);

                    DataTable table = new DataTable();

                    adapter.Fill(table);

                    cmbSection.DataSource = table;
                    cmbSection.DisplayMember = "section_name";
                    cmbSection.ValueMember = "section_id";
                    cmbSection.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء تحميل الشعب: " + ex.Message);
            }
        }

        // حفظ طالب جديد
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStudentName.Text))
            {
                MessageBox.Show("يرجى إدخال اسم الطالب");
                return;
            }

            if (cmbSection.SelectedIndex == -1)
            {
                MessageBox.Show("يرجى اختيار الشعبة");
                return;
            }

            try
            {
                using (MySqlConnection connection = DbConnection.GetConnection())
                {
                    connection.Open();

                    string query =
                        "INSERT INTO students " +
                        "(student_name, gender, date_of_birth, section_id) " +
                        "VALUES (@name, @gender, @dob, @section)";

                    using (MySqlCommand command =
                        new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@name", txtStudentName.Text.Trim());

                        command.Parameters.AddWithValue(
                            "@gender",
                            string.IsNullOrWhiteSpace(cmbGender.Text)
                                ? (object)DBNull.Value
                                : cmbGender.Text);

                        command.Parameters.AddWithValue(
                            "@dob", dtpDateOfBirth.Value.Date);

                        command.Parameters.AddWithValue(
                            "@section", cmbSection.SelectedValue);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("تم حفظ بيانات الطالب بنجاح");

                LoadStudents();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء حفظ الطالب: " + ex.Message);
            }
        }

        // تعديل بيانات طالب
        private void btnEdit_Click(object sender, EventArgs e)
        {
            int studentId;

            if (!int.TryParse(txtStudentId.Text, out studentId))
            {
                MessageBox.Show("يرجى اختيار طالب من الجدول أولاً");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtStudentName.Text))
            {
                MessageBox.Show("يرجى إدخال اسم الطالب");
                return;
            }

            if (cmbSection.SelectedIndex == -1)
            {
                MessageBox.Show("يرجى اختيار الشعبة");
                return;
            }

            try
            {
                using (MySqlConnection connection = DbConnection.GetConnection())
                {
                    connection.Open();

                    string query =
                        "UPDATE students SET " +
                        "student_name = @name, " +
                        "gender = @gender, " +
                        "date_of_birth = @dob, " +
                        "section_id = @section " +
                        "WHERE student_id = @id";

                    using (MySqlCommand command =
                        new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@name", txtStudentName.Text.Trim());

                        command.Parameters.AddWithValue(
                            "@gender",
                            string.IsNullOrWhiteSpace(cmbGender.Text)
                                ? (object)DBNull.Value
                                : cmbGender.Text);

                        command.Parameters.AddWithValue(
                            "@dob", dtpDateOfBirth.Value.Date);

                        command.Parameters.AddWithValue(
                            "@section", cmbSection.SelectedValue);

                        command.Parameters.AddWithValue("@id", studentId);

                        int result = command.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show("تم تعديل بيانات الطالب بنجاح");
                        }
                        else
                        {
                            MessageBox.Show("لم يتم العثور على الطالب");
                        }
                    }
                }

                LoadStudents();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء تعديل الطالب: " + ex.Message);
            }
        }

        // حذف طالب
        private void btnDelete_Click(object sender, EventArgs e)
        {
            int studentId;

            if (!int.TryParse(txtStudentId.Text, out studentId))
            {
                MessageBox.Show("يرجى اختيار طالب من الجدول أولاً");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "هل أنت متأكد من حذف هذا الطالب؟",
                "تأكيد الحذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (MySqlConnection connection = DbConnection.GetConnection())
                {
                    connection.Open();

                    string query =
                        "DELETE FROM students WHERE student_id = @id";

                    using (MySqlCommand command =
                        new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", studentId);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("تم حذف الطالب بنجاح");

                LoadStudents();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "تعذر حذف الطالب. قد تكون له درجات أو ملاحظات متابعة مرتبطة به.\n"
                    + ex.Message);
            }
        }

        // البحث عن طالب برقم الطالب أو اسمه
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection connection = DbConnection.GetConnection())
                {
                    connection.Open();

                    string query;
                    MySqlCommand command;

                    int studentId;

                    if (int.TryParse(txtStudentId.Text, out studentId))
                    {
                        query =
                            "SELECT * FROM students WHERE student_id = @id";

                        command = new MySqlCommand(query, connection);
                        command.Parameters.AddWithValue("@id", studentId);
                    }
                    else if (!string.IsNullOrWhiteSpace(txtStudentName.Text))
                    {
                        query =
                            "SELECT * FROM students WHERE student_name LIKE @name";

                        command = new MySqlCommand(query, connection);
                        command.Parameters.AddWithValue(
                            "@name", "%" + txtStudentName.Text.Trim() + "%");
                    }
                    else
                    {
                        MessageBox.Show("أدخل رقم الطالب أو اسمه للبحث");
                        return;
                    }

                    MySqlDataAdapter adapter =
                        new MySqlDataAdapter(command);

                    DataTable table = new DataTable();

                    adapter.Fill(table);

                    dgvStudents.DataSource = table;

                    if (table.Rows.Count == 0)
                    {
                        MessageBox.Show("لم يتم العثور على الطالب");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء البحث: " + ex.Message);
            }
        }

        // تفريغ الحقول وتجهيز الشاشة لطالب جديد
        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearFields();
            dgvStudents.ClearSelection();
        }

        // تفريغ بيانات الحقول
        private void ClearFields()
        {
            txtStudentId.Clear();
            txtStudentName.Clear();
            cmbGender.SelectedIndex = -1;
            cmbSection.SelectedIndex = -1;
            dtpDateOfBirth.Value = DateTime.Today;
        }

        // عرض بيانات الطالب عند اختياره من الجدول
        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvStudents.Rows[e.RowIndex];

            txtStudentId.Text =
                row.Cells["student_id"].Value.ToString();

            txtStudentName.Text =
                row.Cells["student_name"].Value.ToString();

            cmbGender.Text =
                row.Cells["gender"].Value == DBNull.Value
                    ? ""
                    : row.Cells["gender"].Value.ToString();

            if (row.Cells["date_of_birth"].Value != DBNull.Value)
            {
                dtpDateOfBirth.Value =
                    Convert.ToDateTime(row.Cells["date_of_birth"].Value);
            }

            if (row.Cells["section_id"].Value != DBNull.Value)
            {
                cmbSection.SelectedValue =
                    Convert.ToInt32(row.Cells["section_id"].Value);
            }
        }
    }
}