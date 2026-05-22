using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;
using ClosedXML.Excel;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace ScheduleApp
{
    public partial class MainForm : Form
    {
        private DatabaseHelper dbHelper;

        public MainForm()
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();
            LoadData();

            btnAdd.Click += BtnAdd_Click;
            btnExportExcel.Click += BtnExportExcel_Click;
            btnExportPdf.Click += BtnExportPdf_Click;
        }

        private void LoadData()
        {
            using (var connection = dbHelper.GetConnection())
            {
                connection.Open();
                string query = "SELECT Id, DayOfWeek AS 'วัน', TimeSlot AS 'เวลา/คาบ', CourseName AS 'รายวิชา', TeacherName AS 'ชื่อครู' FROM Schedule";
                using (var command = new SQLiteCommand(query, connection))
                {
                    using (var adapter = new SQLiteDataAdapter(command))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvSchedule.DataSource = dt;
                    }
                }
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cmbDay.Text) || string.IsNullOrWhiteSpace(cmbTimeSlot.Text) ||
                string.IsNullOrWhiteSpace(txtCourseName.Text) || string.IsNullOrWhiteSpace(txtTeacherName.Text))
            {
                MessageBox.Show("กรุณากรอกข้อมูลให้ครบถ้วน", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var connection = dbHelper.GetConnection())
            {
                connection.Open();
                string query = "INSERT INTO Schedule (DayOfWeek, TimeSlot, CourseName, TeacherName) VALUES (@Day, @Time, @Course, @Teacher)";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Day", cmbDay.Text);
                    command.Parameters.AddWithValue("@Time", cmbTimeSlot.Text);
                    command.Parameters.AddWithValue("@Course", txtCourseName.Text);
                    command.Parameters.AddWithValue("@Teacher", txtTeacherName.Text);
                    command.ExecuteNonQuery();
                }
            }

            MessageBox.Show("บันทึกข้อมูลเรียบร้อยแล้ว", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Clear inputs
            cmbDay.SelectedIndex = -1;
            cmbTimeSlot.SelectedIndex = -1;
            txtCourseName.Clear();
            txtTeacherName.Clear();

            LoadData();
        }

        private void BtnExportExcel_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel Workbook|*.xlsx", FileName = "Schedule.xlsx" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (XLWorkbook workbook = new XLWorkbook())
                        {
                            DataTable dt = (DataTable)dgvSchedule.DataSource;
                            workbook.Worksheets.Add(dt, "Schedule");
                            workbook.SaveAs(sfd.FileName);
                        }
                        MessageBox.Show("ส่งออก Excel สำเร็จ", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("เกิดข้อผิดพลาด: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnExportPdf_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "PDF File|*.pdf", FileName = "Schedule.pdf" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 10f, 0f);
                        PdfWriter.GetInstance(pdfDoc, new FileStream(sfd.FileName, FileMode.Create));
                        pdfDoc.Open();

                        // Register font that supports Thai characters
                        string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "tahoma.ttf");
                        BaseFont bf;
                        if (File.Exists(fontPath))
                        {
                            bf = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                        }
                        else
                        {
                            bf = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                        }
                        iTextSharp.text.Font font = new iTextSharp.text.Font(bf, 12, iTextSharp.text.Font.NORMAL);

                        PdfPTable pdfTable = new PdfPTable(dgvSchedule.Columns.Count);
                        pdfTable.WidthPercentage = 100;

                        foreach (DataGridViewColumn column in dgvSchedule.Columns)
                        {
                            PdfPCell cell = new PdfPCell(new Phrase(column.HeaderText, font));
                            pdfTable.AddCell(cell);
                        }

                        foreach (DataGridViewRow row in dgvSchedule.Rows)
                        {
                            if (row.IsNewRow) continue;
                            foreach (DataGridViewCell cell in row.Cells)
                            {
                                string cellValue = cell.Value != null ? cell.Value.ToString() : "";
                                pdfTable.AddCell(new Phrase(cellValue, font));
                            }
                        }

                        pdfDoc.Add(pdfTable);
                        pdfDoc.Close();

                        MessageBox.Show("ส่งออก PDF สำเร็จ", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("เกิดข้อผิดพลาด: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
