using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace StudentAchievementSystem
{
    public partial class frmFollowUpNotes : Form
    {
        private int selectedNoteId = 0;

        public frmFollowUpNotes()
        {
            InitializeComponent();

            LoadStudents();
            LoadNotes();

            dgvFollowUpNotes.CellClick += dgvFollowUpNotes_CellClick;
        }

        // تحميل أسماء الطلاب
        private void LoadStudents()
        {
            try
            {
                using (MySqlConnection connection = DbConnection.GetConnection())
                {
                    string query = "SELECT student_id, student_name FROM students ORDER BY student_name";

                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        cmbFollowUpStudent.DataSource = table;
                        cmbFollowUpStudent.DisplayMember = "student_name";
                        cmbFollowUpStudent.ValueMember = "student_id";
                        cmbFollowUpStudent.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء تحميل الطلاب: " + ex.Message);
            }
        }

        // تحميل ملاحظات المتابعة
        private void LoadNotes(string searchText = "")
        {
            try
            {
                using (MySqlConnection connection = DbConnection.GetConnection())
                {
                    string query = @"
                        SELECT
                            f.note_id,
                            s.student_name,
                            f.note_date,
                            f.note_text,
                            f.student_id
                        FROM followupnotes f
                        INNER JOIN students s
                            ON f.student_id = s.student_id
                        WHERE s.student_name LIKE @search
                           OR f.note_text LIKE @search
                        ORDER BY f.note_date DESC";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@search", "%" + searchText + "%");

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                        {
                            DataTable table = new DataTable();
                            adapter.Fill(table);
                            dgvFollowUpNotes.DataSource = table;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء تحميل الملاحظات: " + ex.Message);
            }
        }

        // زر جديد
        private void btnNewNote_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        // زر حفظ
        private void btnSaveNote_Click(object sender, EventArgs e)
        {
            if (cmbFollowUpStudent.SelectedValue == null ||
                cmbFollowUpStudent.SelectedIndex == -1)
            {
                MessageBox.Show("يرجى اختيار الطالب.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNoteText.Text))
            {
                MessageBox.Show("يرجى كتابة الملاحظة.");
                return;
            }

            try
            {
                using (MySqlConnection connection = DbConnection.GetConnection())
                {
                    string query = @"
                        INSERT INTO followupnotes
                        (student_id, note_date, note_text)
                        VALUES
                        (@studentId, @noteDate, @noteText)";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@studentId",
                            Convert.ToInt32(cmbFollowUpStudent.SelectedValue));

                        command.Parameters.AddWithValue(
                            "@noteDate",
                            dtpNoteDate.Value.Date);

                        command.Parameters.AddWithValue(
                            "@noteText",
                            txtNoteText.Text.Trim());

                        connection.Open();
                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("تم حفظ ملاحظة المتابعة بنجاح.");
                ClearFields();
                LoadNotes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء الحفظ: " + ex.Message);
            }
        }

        // اختيار ملاحظة من الجدول
        private void dgvFollowUpNotes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvFollowUpNotes.Rows[e.RowIndex];

            if (row.Cells["note_id"].Value == null ||
                row.Cells["note_id"].Value == DBNull.Value)
                return;

            selectedNoteId = Convert.ToInt32(row.Cells["note_id"].Value);

            cmbFollowUpStudent.SelectedValue =
                Convert.ToInt32(row.Cells["student_id"].Value);

            dtpNoteDate.Value =
                Convert.ToDateTime(row.Cells["note_date"].Value);

            txtNoteText.Text =
                Convert.ToString(row.Cells["note_text"].Value);
        }

        // زر تعديل
        private void btnEditNote_Click(object sender, EventArgs e)
        {
            if (selectedNoteId == 0)
            {
                MessageBox.Show("يرجى اختيار ملاحظة من الجدول أولاً.");
                return;
            }

            if (cmbFollowUpStudent.SelectedValue == null ||
                cmbFollowUpStudent.SelectedIndex == -1)
            {
                MessageBox.Show("يرجى اختيار الطالب.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNoteText.Text))
            {
                MessageBox.Show("يرجى كتابة الملاحظة.");
                return;
            }

            try
            {
                using (MySqlConnection connection = DbConnection.GetConnection())
                {
                    string query = @"
                        UPDATE followupnotes
                        SET student_id = @studentId,
                            note_date = @noteDate,
                            note_text = @noteText
                        WHERE note_id = @noteId";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@studentId",
                            Convert.ToInt32(cmbFollowUpStudent.SelectedValue));

                        command.Parameters.AddWithValue(
                            "@noteDate",
                            dtpNoteDate.Value.Date);

                        command.Parameters.AddWithValue(
                            "@noteText",
                            txtNoteText.Text.Trim());

                        command.Parameters.AddWithValue("@noteId", selectedNoteId);

                        connection.Open();
                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("تم تعديل الملاحظة بنجاح.");
                ClearFields();
                LoadNotes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء التعديل: " + ex.Message);
            }
        }

        // زر بحث
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtNoteText.Text.Trim();
            LoadNotes(searchText);
        }

        // زر حذف
        private void btnDeleteNote_Click(object sender, EventArgs e)
        {
            if (selectedNoteId == 0)
            {
                MessageBox.Show("يرجى اختيار ملاحظة من الجدول أولاً.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "هل أنت متأكد من حذف هذه الملاحظة؟",
                "تأكيد الحذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (MySqlConnection connection = DbConnection.GetConnection())
                {
                    string query = "DELETE FROM followupnotes WHERE note_id = @noteId";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@noteId", selectedNoteId);

                        connection.Open();
                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("تم حذف الملاحظة بنجاح.");
                ClearFields();
                LoadNotes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء الحذف: " + ex.Message);
            }
        }

        // تفريغ الحقول
        private void ClearFields()
        {
            selectedNoteId = 0;
            cmbFollowUpStudent.SelectedIndex = -1;
            dtpNoteDate.Value = DateTime.Today;
            txtNoteText.Clear();
            dgvFollowUpNotes.ClearSelection();
        }

        private void frmFollowUpNotes_Load(object sender, EventArgs e)
        {

        }
    }
}