using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace StudentAchievementSystem
{
    public partial class frmClasses : Form
    {
        public frmClasses()
        {
            InitializeComponent();

            // ربط أزرار الصفوف
            btnSaveClass.Click -= btnSaveClass_Click;
            btnSaveClass.Click += btnSaveClass_Click;

            btnNewClass.Click -= btnNewClass_Click;
            btnNewClass.Click += btnNewClass_Click;

            btnEditClass.Click -= btnEditClass_Click;
            btnEditClass.Click += btnEditClass_Click;

            btnDeleteClass.Click -= btnDeleteClass_Click;
            btnDeleteClass.Click += btnDeleteClass_Click;

            // ربط أزرار الشعب
            btnSaveSection.Click -= btnSaveSection_Click;
            btnSaveSection.Click += btnSaveSection_Click;

            btnNewSection.Click -= btnNewSection_Click;
            btnNewSection.Click += btnNewSection_Click;

            btnEditSection.Click -= btnEditSection_Click;
            btnEditSection.Click += btnEditSection_Click;

            btnDeleteSection.Click -= btnDeleteSection_Click;
            btnDeleteSection.Click += btnDeleteSection_Click;

            // ربط قائمتَي الاختيار
            cmbSelectClass.SelectedIndexChanged -=
                cmbSelectClass_SelectedIndexChanged;
            cmbSelectClass.SelectedIndexChanged +=
                cmbSelectClass_SelectedIndexChanged;

            cmbSelectSection.SelectedIndexChanged -=
                cmbSelectSection_SelectedIndexChanged;
            cmbSelectSection.SelectedIndexChanged +=
                cmbSelectSection_SelectedIndexChanged;

            LoadClasses();
            LoadSections();
        }

        // تحميل الصفوف في القائمتين
        private void LoadClasses()
        {
            try
            {
                using (MySqlConnection connection =
                       DbConnection.GetConnection())
                {
                    connection.Open();

                    string query =
                        "SELECT class_id, class_name FROM classes ORDER BY class_id";

                    MySqlDataAdapter adapter =
                        new MySqlDataAdapter(query, connection);

                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    DataTable tableForSelection = table.Copy();

                    cmbClass.DataSource = null;
                    cmbSelectClass.DataSource = null;

                    cmbClass.DataSource = table;
                    cmbClass.DisplayMember = "class_name";
                    cmbClass.ValueMember = "class_id";
                    cmbClass.SelectedIndex = -1;

                    cmbSelectClass.DataSource = tableForSelection;
                    cmbSelectClass.DisplayMember = "class_name";
                    cmbSelectClass.ValueMember = "class_id";
                    cmbSelectClass.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "حدث خطأ أثناء تحميل الصفوف: " + ex.Message);
            }
        }

        // تحميل الشعب
        private void LoadSections()
        {
            try
            {
                using (MySqlConnection connection =
                       DbConnection.GetConnection())
                {
                    connection.Open();

                    string query =
                        "SELECT section_id, section_name, class_id " +
                        "FROM sections ORDER BY section_id";

                    MySqlDataAdapter adapter =
                        new MySqlDataAdapter(query, connection);

                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    cmbSelectSection.DataSource = null;
                    cmbSelectSection.DataSource = table;
                    cmbSelectSection.DisplayMember = "section_name";
                    cmbSelectSection.ValueMember = "section_id";
                    cmbSelectSection.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "حدث خطأ أثناء تحميل الشعب: " + ex.Message);
            }
        }

        // اختيار صف من القائمة
        private void cmbSelectClass_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (cmbSelectClass.SelectedItem is DataRowView row)
            {
                txtClassName.Text =
                    Convert.ToString(row["class_name"]);
            }
        }

        // اختيار شعبة من القائمة
        private void cmbSelectSection_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (cmbSelectSection.SelectedItem is DataRowView row)
            {
                txtSectionName.Text =
                    Convert.ToString(row["section_name"]);

                cmbClass.SelectedValue =
                    Convert.ToInt32(row["class_id"]);
            }
        }

        // حفظ صف جديد
        private void btnSaveClass_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtClassName.Text))
            {
                MessageBox.Show("يرجى إدخال اسم الصف");
                return;
            }

            try
            {
                using (MySqlConnection connection =
                       DbConnection.GetConnection())
                {
                    connection.Open();

                    string query =
                        "INSERT INTO classes (class_name) VALUES (@class_name)";

                    using (MySqlCommand command =
                           new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@class_name", txtClassName.Text.Trim());

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("تم حفظ الصف بنجاح");

                ClearClassFields();
                LoadClasses();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "حدث خطأ أثناء حفظ الصف: " + ex.Message);
            }
        }

        // تجهيز حقل صف جديد
        private void btnNewClass_Click(object sender, EventArgs e)
        {
            ClearClassFields();
        }

        // تعديل الصف المحدد
        private void btnEditClass_Click(object sender, EventArgs e)
        {
            if (cmbSelectClass.SelectedIndex == -1)
            {
                MessageBox.Show("يرجى اختيار الصف المراد تعديله");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtClassName.Text))
            {
                MessageBox.Show("يرجى إدخال اسم الصف");
                return;
            }

            try
            {
                int classId =
                    Convert.ToInt32(cmbSelectClass.SelectedValue);

                using (MySqlConnection connection =
                       DbConnection.GetConnection())
                {
                    connection.Open();

                    string query =
                        "UPDATE classes SET class_name = @name " +
                        "WHERE class_id = @id";

                    using (MySqlCommand command =
                           new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@name", txtClassName.Text.Trim());

                        command.Parameters.AddWithValue("@id", classId);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("تم تعديل الصف بنجاح");

                ClearClassFields();
                LoadClasses();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "حدث خطأ أثناء تعديل الصف: " + ex.Message);
            }
        }

        // حذف الصف المحدد
        private void btnDeleteClass_Click(object sender, EventArgs e)
        {
            if (cmbSelectClass.SelectedIndex == -1)
            {
                MessageBox.Show("يرجى اختيار الصف المراد حذفه");
                return;
            }

            DialogResult result = MessageBox.Show(
                "هل أنت متأكد من حذف هذا الصف؟",
                "تأكيد الحذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                int classId =
                    Convert.ToInt32(cmbSelectClass.SelectedValue);

                using (MySqlConnection connection =
                       DbConnection.GetConnection())
                {
                    connection.Open();

                    string query =
                        "DELETE FROM classes WHERE class_id = @id";

                    using (MySqlCommand command =
                           new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", classId);
                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("تم حذف الصف بنجاح");

                ClearClassFields();
                LoadClasses();
                LoadSections();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "تعذر حذف الصف. قد توجد شعب مرتبطة به.\n" +
                    ex.Message);
            }
        }

        // حفظ شعبة جديدة وربطها بالصف
        private void btnSaveSection_Click(object sender, EventArgs e)
        {
            if (cmbClass.SelectedIndex == -1)
            {
                MessageBox.Show("يرجى اختيار الصف أولاً");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSectionName.Text))
            {
                MessageBox.Show("يرجى إدخال اسم الشعبة");
                return;
            }

            try
            {
                using (MySqlConnection connection =
                       DbConnection.GetConnection())
                {
                    connection.Open();

                    string query =
                        "INSERT INTO sections (section_name, class_id) " +
                        "VALUES (@section_name, @class_id)";

                    using (MySqlCommand command =
                           new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@section_name", txtSectionName.Text.Trim());

                        command.Parameters.AddWithValue(
                            "@class_id",
                            Convert.ToInt32(cmbClass.SelectedValue));

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("تم حفظ الشعبة وربطها بالصف بنجاح");

                ClearSectionFields();
                LoadSections();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "حدث خطأ أثناء حفظ الشعبة: " + ex.Message);
            }
        }

        // تجهيز شعبة جديدة
        private void btnNewSection_Click(object sender, EventArgs e)
        {
            ClearSectionFields();
        }

        // تعديل الشعبة المحددة
        private void btnEditSection_Click(object sender, EventArgs e)
        {
            if (cmbSelectSection.SelectedIndex == -1)
            {
                MessageBox.Show("يرجى اختيار الشعبة المراد تعديلها");
                return;
            }

            if (cmbClass.SelectedIndex == -1)
            {
                MessageBox.Show("يرجى اختيار الصف");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSectionName.Text))
            {
                MessageBox.Show("يرجى إدخال اسم الشعبة");
                return;
            }

            try
            {
                int sectionId =
                    Convert.ToInt32(cmbSelectSection.SelectedValue);

                using (MySqlConnection connection =
                       DbConnection.GetConnection())
                {
                    connection.Open();

                    string query =
                        "UPDATE sections SET section_name = @name, " +
                        "class_id = @classId WHERE section_id = @id";

                    using (MySqlCommand command =
                           new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@name", txtSectionName.Text.Trim());

                        command.Parameters.AddWithValue(
                            "@classId",
                            Convert.ToInt32(cmbClass.SelectedValue));

                        command.Parameters.AddWithValue("@id", sectionId);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("تم تعديل الشعبة بنجاح");

                ClearSectionFields();
                LoadSections();
                LoadClasses();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "حدث خطأ أثناء تعديل الشعبة: " + ex.Message);
            }
        }

        // حذف الشعبة المحددة
        private void btnDeleteSection_Click(object sender, EventArgs e)
        {
            if (cmbSelectSection.SelectedIndex == -1)
            {
                MessageBox.Show("يرجى اختيار الشعبة المراد حذفها");
                return;
            }

            DialogResult result = MessageBox.Show(
                "هل أنت متأكد من حذف هذه الشعبة؟",
                "تأكيد الحذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                int sectionId =
                    Convert.ToInt32(cmbSelectSection.SelectedValue);

                using (MySqlConnection connection =
                       DbConnection.GetConnection())
                {
                    connection.Open();

                    string query =
                        "DELETE FROM sections WHERE section_id = @id";

                    using (MySqlCommand command =
                           new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", sectionId);
                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("تم حذف الشعبة بنجاح");

                ClearSectionFields();
                LoadSections();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "تعذر حذف الشعبة. قد توجد طلبة مرتبطون بها.\n" +
                    ex.Message);
            }
        }

        // تفريغ حقول الصف
        private void ClearClassFields()
        {
            txtClassName.Clear();
            cmbSelectClass.SelectedIndex = -1;
            txtClassName.Focus();
        }

        // تفريغ حقول الشعبة
        private void ClearSectionFields()
        {
            txtSectionName.Clear();
            cmbSelectSection.SelectedIndex = -1;
            cmbClass.SelectedIndex = -1;
            txtSectionName.Focus();
        }

        private void lblTitleClasses_Click(object sender, EventArgs e)
        {
        }

        private void grpSections_Enter(object sender, EventArgs e)
        {
        }

        private void lblClassSection_Click(object sender, EventArgs e)
        {
        }
    }
}