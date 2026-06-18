using MySql.Data.MySqlClient;
using System.Data;

namespace Student_Tracker
{
    public partial class ReportsForm : Form
    {
        private string connStr =
            "server=localhost;port=3306;" +
            "database=student_db;" +
            "uid=root;password=admin;";

        private DataTable studentsTable = new DataTable();

        public ReportsForm()
        {
            InitializeComponent();
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            LoadData();
            DrawAvgChart();
            DrawAllChart();
            LoadTop5();
        }

        // ── Load students from DB ──────────────────────────────────────
        private void LoadData()
        {
            using var conn = new MySqlConnection(connStr);
            conn.Open();
            var adapter = new MySqlDataAdapter("SELECT * FROM students", conn);
            adapter.Fill(studentsTable);
        }

        // ── Chart 1: Average grade per subject ─────────────────────────
        private void DrawAvgChart()
        {
            var groups = studentsTable.AsEnumerable()
                .GroupBy(r => r["subject"].ToString())
                .Select(g => new
                {
                    Subject = g.Key!,
                    Avg = g.Average(r => Convert.ToDouble(r["grade"]))
                })
                .OrderBy(g => g.Subject)
                .ToList();

            if (groups.Count == 0) return;

            var plot = chartAvg.Plot;
            plot.Clear();

            double[] values = groups.Select(g => g.Avg).ToArray();
            string[] labels = groups.Select(g => g.Subject).ToArray();

            var bars = plot.Add.Bars(values);
            bars.ValueLabelStyle.Bold = true;
            bars.ValueLabelStyle.FontSize = 11;

            // Color each bar differently
            var colors = new[]
            {
                ScottPlot.Color.FromHex("#4e79a7"),
                ScottPlot.Color.FromHex("#f28e2b"),
                ScottPlot.Color.FromHex("#e15759"),
                ScottPlot.Color.FromHex("#76b7b2"),
                ScottPlot.Color.FromHex("#59a14f"),
                ScottPlot.Color.FromHex("#edc948"),
            };
            for (int i = 0; i < bars.Bars.Count; i++)
                bars.Bars[i].FillColor = colors[i % colors.Length];

            plot.Axes.Bottom.TickGenerator =
                new ScottPlot.TickGenerators.NumericManual(
                    Enumerable.Range(0, labels.Length).Select(i => (double)i).ToArray(),
                    labels);

            plot.Title("Average Grade per Subject");
            plot.YLabel("Average Grade");
            plot.XLabel("Subject");
            plot.Axes.SetLimitsY(0, 100);

            chartAvg.Refresh();
        }

        // ── Chart 2: All student grades ────────────────────────────────
        private void DrawAllChart()
        {
            if (studentsTable.Rows.Count == 0) return;

            var plot = chartAll.Plot;
            plot.Clear();

            double[] grades = studentsTable.AsEnumerable()
                .Select(r => Convert.ToDouble(r["grade"]))
                .ToArray();

            string[] names = studentsTable.AsEnumerable()
                .Select(r => r["full_name"].ToString()!)
                .ToArray();

            var bars = plot.Add.Bars(grades);

            // Color by grade: green = 90+, orange = 75-89, red = below 75
            for (int i = 0; i < bars.Bars.Count; i++)
            {
                double g = grades[i];
                bars.Bars[i].FillColor = g >= 90
                    ? ScottPlot.Color.FromHex("#59a14f")
                    : g >= 75
                        ? ScottPlot.Color.FromHex("#f28e2b")
                        : ScottPlot.Color.FromHex("#e15759");
                bars.Bars[i].Label = grades[i].ToString("F1");
            }

            plot.Axes.Bottom.TickGenerator =
                new ScottPlot.TickGenerators.NumericManual(
                    Enumerable.Range(0, names.Length).Select(i => (double)i).ToArray(),
                    names);

            plot.Axes.Bottom.TickLabelStyle.Rotation = 15;
            plot.Title("All Student Grades");
            plot.YLabel("Grade");
            plot.XLabel("Student");
            plot.Axes.SetLimitsY(0, 100);

            chartAll.Refresh();
        }
        // ── Top 5 Students by Grade ────────────────────────────────────
        private void LoadTop5()
        {
            using var conn = new MySqlConnection(connStr);
            conn.Open();

            var cmd = new MySqlCommand(
                "SELECT full_name AS FullName, subject AS Subject, " +
                "grade AS Grade " +
                "FROM students " +
                "ORDER BY grade DESC " +
                "LIMIT 5", conn);

            var adapter = new MySqlDataAdapter(cmd);
            var table = new DataTable();
            adapter.Fill(table);

            dgvTop5.DataSource = table;

            // Style the header row
            dgvTop5.EnableHeadersVisualStyles = false;
            dgvTop5.ColumnHeadersDefaultCellStyle.BackColor = Color.SteelBlue;
            dgvTop5.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvTop5.ColumnHeadersDefaultCellStyle.Font =
                new Font("Century Gothic", 9.5F, FontStyle.Bold);

            // Highlight top 1 row in gold
            if (dgvTop5.Rows.Count > 0)
                dgvTop5.Rows[0].DefaultCellStyle.BackColor = Color.Gold;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}