using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace StudentAchievementSystem
{
    public partial class frmRemedialSupport : Form
    {
        private PrintDocument printDocument;
        private int currentRow;

        public frmRemedialSupport()
        {
            InitializeComponent();

            LoadRemedialSupport();

            printDocument = new PrintDocument();
            printDocument.DefaultPageSettings.Landscape = true;
            printDocument.BeginPrint += PrintDocument_BeginPrint;
            printDocument.PrintPage += PrintDocument_PrintPage;
        }

        // تحميل الطلاب الذين يحتاجون إلى دعم علاجي
        private void LoadRemedialSupport()
        {
            try
            {
                using (MySqlConnection connection =
                       DbConnection.GetConnection())
                {
                    string query = @"
                        SELECT
                            s.student_name,
                            sub.subject_name,
                            a.assessment_name,
                            g.score,
                            a.mastery_threshold
                        FROM grades g
                        INNER JOIN students s
                            ON g.student_id = s.student_id
                        INNER JOIN assessments a
                            ON g.assessment_id = a.assessment_id
                        INNER JOIN subjects sub
                            ON a.subject_id = sub.subject_id
                        WHERE g.score < a.mastery_threshold
                        ORDER BY s.student_name";

                    using (MySqlDataAdapter adapter =
                           new MySqlDataAdapter(query, connection))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        dgvRemedialSupport.DataSource = table;

                        dgvRemedialSupport.AutoSizeColumnsMode =
                            DataGridViewAutoSizeColumnsMode.Fill;

                        dgvRemedialSupport.RightToLeft =
                            RightToLeft.Yes;

                        dgvRemedialSupport.Columns["student_name"].HeaderText =
                            "اسم الطالب";

                        dgvRemedialSupport.Columns["subject_name"].HeaderText =
                            "المادة";

                        dgvRemedialSupport.Columns["assessment_name"].HeaderText =
                            "التقييم";

                        dgvRemedialSupport.Columns["score"].HeaderText =
                            "الدرجة";

                        dgvRemedialSupport.Columns["mastery_threshold"].HeaderText =
                            "حد الإتقان";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "حدث خطأ أثناء تحميل قائمة الدعم العلاجي: " +
                    ex.Message);
            }
        }

        private void dgvRemedialSupport_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
        }

        // زر تحديث القائمة
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadRemedialSupport();
        }

        // بداية الطباعة
        private void PrintDocument_BeginPrint(
            object sender, PrintEventArgs e)
        {
            currentRow = 0;
        }

        // تنسيق وطباعة التقرير
        private void PrintDocument_PrintPage(
            object sender, PrintPageEventArgs e)
        {
            Graphics graphics = e.Graphics;

            using (Font titleFont =
                   new Font("Arial", 18, FontStyle.Bold))
            using (Font headerFont =
                   new Font("Arial", 11, FontStyle.Bold))
            using (Font textFont =
                   new Font("Arial", 10))
            using (Pen pen = new Pen(Color.Black))
            using (Brush brush = new SolidBrush(Color.Black))
            using (StringFormat format = new StringFormat())
            {
                format.Alignment = StringAlignment.Center;
                format.LineAlignment = StringAlignment.Center;
                format.FormatFlags =
                    StringFormatFlags.DirectionRightToLeft;

                int left = e.MarginBounds.Left;
                int right = e.MarginBounds.Right;
                int top = e.MarginBounds.Top;
                int bottom = e.MarginBounds.Bottom;

                // عنوان التقرير
                string title =
                    "تقرير الطلاب المحتاجين للدعم العلاجي";

                graphics.DrawString(
                    title,
                    titleFont,
                    brush,
                    new RectangleF(left, top, right - left, 40),
                    format);

                top += 50;

                graphics.DrawString(
                    "تاريخ التقرير: " +
                    DateTime.Now.ToString("dd/MM/yyyy"),
                    textFont,
                    brush,
                    new RectangleF(left, top, right - left, 25),
                    format);

                top += 40;

                // ترتيب الأعمدة حسب ترتيب ظهورها
                List<DataGridViewColumn> columns =
                    new List<DataGridViewColumn>();

                foreach (DataGridViewColumn column
                         in dgvRemedialSupport.Columns)
                {
                    if (column.Visible)
                    {
                        columns.Add(column);
                    }
                }

                columns.Sort(
                    (a, b) => a.DisplayIndex.CompareTo(b.DisplayIndex));

                if (columns.Count == 0)
                {
                    e.HasMorePages = false;
                    return;
                }

                int columnWidth =
                    (right - left) / columns.Count;

                int rowHeight = 35;
                int x = right;

                // طباعة عناوين الأعمدة
                foreach (DataGridViewColumn column in columns)
                {
                    x -= columnWidth;

                    Rectangle headerRect =
                        new Rectangle(x, top, columnWidth, rowHeight);

                    graphics.DrawRectangle(pen, headerRect);

                    graphics.DrawString(
                        column.HeaderText,
                        headerFont,
                        brush,
                        headerRect,
                        format);
                }

                top += rowHeight;

                // طباعة بيانات الطلاب
                while (currentRow < dgvRemedialSupport.Rows.Count)
                {
                    DataGridViewRow row =
                        dgvRemedialSupport.Rows[currentRow];

                    if (row.IsNewRow)
                    {
                        currentRow++;
                        continue;
                    }

                    if (top + rowHeight > bottom)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    x = right;

                    foreach (DataGridViewColumn column in columns)
                    {
                        x -= columnWidth;

                        Rectangle cellRect =
                            new Rectangle(x, top, columnWidth, rowHeight);

                        graphics.DrawRectangle(pen, cellRect);

                        object cellValue =
                            row.Cells[column.Index].Value;

                        string cellText =
                            cellValue == null ||
                            cellValue == DBNull.Value
                            ? ""
                            : Convert.ToString(cellValue);

                        graphics.DrawString(
                            cellText,
                            textFont,
                            brush,
                            cellRect,
                            format);
                    }

                    top += rowHeight;
                    currentRow++;
                }

                e.HasMorePages = false;
            }
        }

        // زر طباعة التقرير
        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dgvRemedialSupport.Rows.Count == 0 ||
                (dgvRemedialSupport.Rows.Count == 1 &&
                 dgvRemedialSupport.Rows[0].IsNewRow))
            {
                MessageBox.Show(
                    "لا توجد بيانات لطباعة التقرير.");
                return;
            }

            try
            {
                using (PrintPreviewDialog preview =
                       new PrintPreviewDialog())
                {
                    preview.Document = printDocument;
                    preview.WindowState = FormWindowState.Maximized;
                    preview.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "حدث خطأ أثناء الطباعة: " + ex.Message);
            }
        }

        private void frmRemedialSupport_Load(object sender, EventArgs e)
        {

        }
    }
}