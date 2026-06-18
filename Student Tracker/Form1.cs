using MySql.Data.MySqlClient;
using System.Data;
using System.Xml.Linq;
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
    }
}
