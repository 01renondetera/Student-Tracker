using MySql.Data.MySqlClient;
using System.Data;
using System.Xml.Linq;
using ClosedXML.Excel;
using System.IO;
using PdfSharpCore.Pdf;
using PdfSharpCore.Drawing;


namespace Student_Tracker
{
    public partial class Form1 : Form
    {
        private string connStr =
        "server=localhost;port=3306;" +
         "database=student_db;" +
         "uid=root;password=admin;";
        public Form1()
        {
            InitializeComponent();
            ResumeLayout(false);

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dataGridView1.Rows[e.RowIndex];
            txtName.Text = row.Cells["full_name"].Value?.ToString();
            txtSubject.Text = row.Cells["subject"].Value?.ToString();
            txtGrade.Text = row.Cells["grade"].Value?.ToString();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadStudents();
        }
        private void LoadStudents()
        {
            using var conn = new MySqlConnection(connStr);
            conn.Open();
            var sql = "SELECT * FROM students";
            var adapter = new MySqlDataAdapter(sql, conn);
            var table = new DataTable();
            adapter.Fill(table);
            dataGridView1.DataSource = table;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string subj = txtSubject.Text.Trim();
            if (!decimal.TryParse(txtGrade.Text, out decimal g)) return;
            using var conn = new MySqlConnection(connStr);
            conn.Open();
            var cmd = new MySqlCommand(
              "INSERT INTO students (full_name,subject,grade)" +
              " VALUES (@n,@s,@g)", conn);
            cmd.Parameters.AddWithValue("@n", name);
            cmd.Parameters.AddWithValue("@s", subj);
            cmd.Parameters.AddWithValue("@g", g);
            cmd.ExecuteNonQuery();
            LoadStudents();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            int id = Convert.ToInt32(
              dataGridView1.CurrentRow.Cells["id"].Value);
            if (!decimal.TryParse(txtGrade.Text, out decimal g)) return;
            using var conn = new MySqlConnection(connStr);
            conn.Open();
            var cmd = new MySqlCommand(
              "UPDATE students SET grade=@g WHERE id=@id", conn);
            cmd.Parameters.AddWithValue("@g", g);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            LoadStudents();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            int id = Convert.ToInt32(
              dataGridView1.CurrentRow.Cells["id"].Value);
            var res = MessageBox.Show("Delete this student?",
              "Confirm", MessageBoxButtons.YesNo);
            if (res != DialogResult.Yes) return;
            using var conn = new MySqlConnection(connStr);
            conn.Open();
            var cmd = new MySqlCommand(
              "DELETE FROM students WHERE id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            LoadStudents();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnExportExce_Click(object sender, EventArgs e)
        {
            {
                // Make sure there is something to export
                if (dataGridView1.Rows.Count == 0)
                {
                    MessageBox.Show("There are no records to export.",
                        "Export to Excel", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Let the user choose where to save the file
                using (SaveFileDialog saveDialog = new SaveFileDialog())
                {
                    saveDialog.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
                    saveDialog.FileName = "GradeList.xlsx";

                    if (saveDialog.ShowDialog() != DialogResult.OK) return;

                    try
                    {
                        using (var workbook = new XLWorkbook())
                        {
                            var worksheet = workbook.Worksheets.Add("Grade");

                            // Write column headers in row 1
                            for (int col = 0; col < dataGridView1.Columns.Count; col++)
                            {
                                worksheet.Cell(1, col + 1).Value = dataGridView1.Columns[col].HeaderText;
                                worksheet.Cell(1, col + 1).Style.Font.Bold = true;
                            }

                            // Write each data row starting from row 2
                            for (int row = 0; row < dataGridView1.Rows.Count; row++)
                            {
                                for (int col = 0; col < dataGridView1.Columns.Count; col++)
                                {
                                    var cellValue = dataGridView1.Rows[row].Cells[col].Value;
                                    worksheet.Cell(row + 2, col + 1).Value = cellValue?.ToString() ?? "";
                                }
                            }

                            // Auto-adjust column widths to fit the content
                            worksheet.Columns().AdjustToContents();

                            workbook.SaveAs(saveDialog.FileName);
                        }

                        MessageBox.Show("Grade list exported successfully to Excel.",
                            "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error exporting to Excel:\n{ex.Message}",
                            "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    }

                }
            }
        }

        private void btnPDF_Click(object sender, EventArgs e)
        {
            // Make sure there is something to export
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("There are no records to export.",
                    "Export to PDF", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "PDF Document (*.pdf)|*.pdf";
                saveDialog.FileName = "GradeList.pdf";

                if (saveDialog.ShowDialog() != DialogResult.OK) return;

                try
                {
                    using (PdfDocument document = new PdfDocument())
                    {
                        // Create a new page set to Landscape orientation
                        PdfPage page = document.AddPage();
                        page.Orientation = PdfSharpCore.PageOrientation.Landscape;

                        using (XGraphics gfx = XGraphics.FromPdfPage(page))
                        {
                            XFont titleFont = new XFont("Arial", 16, XFontStyle.Bold);
                            XFont headerFont = new XFont("Arial", 10, XFontStyle.Bold);
                            XFont cellFont = new XFont("Arial", 9, XFontStyle.Regular);

                            // Title
                            gfx.DrawString("Grade List Report", titleFont, XBrushes.Black,
                                new XRect(0, 20, page.Width, 30), XStringFormats.TopCenter);

                            int columnCount = dataGridView1.Columns.Count;
                            double margin = 30;
                            double tableWidth = page.Width - (margin * 2);
                            double colWidth = tableWidth / columnCount;
                            double rowHeight = 22;
                            double y = 60;

                            // Draw column headers
                            double x = margin;
                            for (int col = 0; col < columnCount; col++)
                            {
                                gfx.DrawString(dataGridView1.Columns[col].HeaderText, headerFont,
                                    XBrushes.Black, new XRect(x, y, colWidth, rowHeight),
                                    XStringFormats.CenterLeft);
                                x += colWidth;
                            }

                            y += rowHeight;
                            gfx.DrawLine(XPens.Black, margin, y, page.Width - margin, y);

                            // Draw each data row
                            foreach (DataGridViewRow row in dataGridView1.Rows)
                            {
                                x = margin;
                                y += rowHeight;

                                // Start a new page if we run out of vertical space
                                if (y > page.Height - margin)
                                {
                                    page = document.AddPage();
                                    page.Orientation = PdfSharpCore.PageOrientation.Landscape;
                                    gfx.Dispose();
                                    y = 40;
                                }

                                for (int col = 0; col < columnCount; col++)
                                {
                                    string text = row.Cells[col].Value?.ToString() ?? "";
                                    gfx.DrawString(text, cellFont, XBrushes.Black,
                                        new XRect(x, y, colWidth, rowHeight),
                                        XStringFormats.CenterLeft);
                                    x += colWidth;
                                }
                            }
                        }

                        document.Save(saveDialog.FileName);
                    }

                    MessageBox.Show("Grade list exported successfully to PDF.",
                        "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error exporting to PDF:\n{ex.Message}",
                        "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);


                }
            }
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            var reports = new ReportsForm();
            reports.ShowDialog(this);
        }
    }
}
