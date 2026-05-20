using LiveCharts;
using LiveCharts.WinForms;
using LiveCharts.Wpf;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Windows.Forms;

namespace FinalProject
{
    public partial class PrincipalRecords : Form
    {
        private DataTable masterTable;
        public PrincipalRecords()
        {
            InitializeComponent();
            PopulateFilters();
            LoadRecords();
            LoadSubjectAverageChart();
        }
        private void PopulateFilters()
        {
            cmbGradeFilter.Items.Clear();
            cmbGradeFilter.Items.Add("All Grades");
            cmbGradeFilter.Items.AddRange(new string[] {
                "Grade 1", "Grade 2", "Grade 3",
                "Grade 4", "Grade 5", "Grade 6" });
            cmbGradeFilter.SelectedIndex = 0;

            cmbSectionFilter.Items.Clear();
            cmbSectionFilter.Items.Add("All Sections");
            cmbSectionFilter.SelectedIndex = 0;

            cmbSubjectFilter.Items.Clear();
            cmbSubjectFilter.Items.Add("All Subjects");

            cmbQuarterFilter.Items.Clear();
            cmbQuarterFilter.Items.Add("All Quarters");
            cmbQuarterFilter.Items.AddRange(new string[] { "1", "2", "3", "4" });
            cmbQuarterFilter.SelectedIndex = 0;

            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT SubjectName FROM subjects ORDER BY SubjectName";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            cmbSubjectFilter.Items.Add(
                                reader["SubjectName"].ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Filter load error: " + ex.Message);
            }

            cmbSubjectFilter.SelectedIndex = 0;
        }

        private void PopulateSections(string grade)
        {
            cmbSectionFilter.Items.Clear();
            cmbSectionFilter.Items.Add("All Sections");

            if (grade == "All Grades")
            {
                cmbSectionFilter.SelectedIndex = 0;
                return;
            }

            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT DISTINCT Section 
                        FROM students 
                        WHERE GradeLevel = @Grade 
                        AND Section IS NOT NULL
                        ORDER BY Section";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Grade", grade);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                                cmbSectionFilter.Items.Add(
                                    reader["Section"].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Section load error: " + ex.Message);
            }

            cmbSectionFilter.SelectedIndex = 0;
        }

        private void LoadRecords()
        {
            string grade = cmbGradeFilter.Text;
            string section = cmbSectionFilter.Text;
            string subject = cmbSubjectFilter.Text;
            string quarter = cmbQuarterFilter.Text;
            string search = txtSearchStudent.Text.Trim();

            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();

                    string where = "WHERE 1=1";
                    if (grade != "All Grades")
                        where += " AND s.GradeLevel   = @Grade";
                    if (section != "All Sections")
                        where += " AND s.Section      = @Section";
                    if (subject != "All Subjects")
                        where += " AND su.SubjectName = @Subject";
                    if (quarter != "All Quarters")
                        where += " AND sg.Quarter     = @Quarter";
                    if (!string.IsNullOrEmpty(search))
                        where += " AND (s.FullName LIKE @Search OR s.LRN LIKE @Search)";

                    string query = $@"
                        SELECT 
                            s.LRN                           AS 'LRN',
                            s.FullName                      AS 'Student',
                            s.GradeLevel                    AS 'Grade',
                            s.Section,
                            su.SubjectName                  AS 'Subject',
                            CONCAT('Q', sg.Quarter)         AS 'Quarter',
                            sg.QuizAverage                  AS 'Quiz %',
                            sg.ActivityAverage              AS 'Activity %',
                            sg.PerformanceTaskAverage       AS 'PT %',
                            sg.ExamScore                    AS 'Exam %',
                            sg.FinalCalculatedGrade         AS 'Final Grade'
                        FROM studentgrades sg
                        INNER JOIN students s  ON sg.StudentID = s.StudentID
                        INNER JOIN subjects su ON sg.SubjectID = su.SubjectID
                        {where}
                        ORDER BY s.GradeLevel, s.Section,
                                 s.FullName, su.SubjectName, sg.Quarter";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        if (grade != "All Grades")
                            cmd.Parameters.AddWithValue("@Grade", grade);
                        if (section != "All Sections")
                            cmd.Parameters.AddWithValue("@Section", section);
                        if (subject != "All Subjects")
                            cmd.Parameters.AddWithValue("@Subject", subject);
                        if (quarter != "All Quarters")
                            cmd.Parameters.AddWithValue("@Quarter", quarter);
                        if (!string.IsNullOrEmpty(search))
                            cmd.Parameters.AddWithValue("@Search", $"%{search}%");

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            masterTable = new DataTable();
                            adapter.Fill(masterTable);

                            dgvAllRecords.DataSource = masterTable;
                            dgvAllRecords.ReadOnly = true;
                            dgvAllRecords.AllowUserToAddRows = false;
                            dgvAllRecords.RowHeadersVisible = false;
                            dgvAllRecords.AutoSizeColumnsMode =
                                DataGridViewAutoSizeColumnsMode.Fill;
                            dgvAllRecords.SelectionMode =
                                DataGridViewSelectionMode.FullRowSelect;
                            dgvAllRecords.AlternatingRowsDefaultCellStyle
                                .BackColor = Color.FromArgb(234, 243, 222);

                            lblRecordCount.Text =
                                $"Showing {masterTable.Rows.Count} records";

                            ColorFinalGradeCells();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading records: " + ex.Message);
            }
        }
        private void ColorFinalGradeCells()
        {
            foreach (DataGridViewRow row in dgvAllRecords.Rows)
            {
                var cell = row.Cells["Final Grade"];
                if (cell?.Value == null || cell.Value == DBNull.Value) continue;

                if (double.TryParse(cell.Value.ToString(), out double grade))
                {
                    if (grade < 75)
                    {
                        cell.Style.BackColor = Color.FromArgb(252, 235, 235);
                        cell.Style.ForeColor = Color.FromArgb(163, 45, 45);
                        cell.Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                    }
                    else if (grade >= 90)
                    {
                        cell.Style.BackColor = Color.FromArgb(234, 243, 222);
                        cell.Style.ForeColor = Color.FromArgb(39, 80, 10);
                        cell.Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                    }
                }
            }
        }

        private void LoadSubjectAverageChart()
        {
            var labels = new List<string>();
            var values = new ChartValues<double>();

            string grade = cmbGradeFilter.Text;
            string section = cmbSectionFilter.Text;
            string quarter = cmbQuarterFilter.Text;

            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();

                    string where = "WHERE 1=1";
                    if (grade != "All Grades")
                        where += " AND s.GradeLevel = @Grade";
                    if (section != "All Sections")
                        where += " AND s.Section    = @Section";
                    if (quarter != "All Quarters")
                        where += " AND sg.Quarter   = @Quarter";

                    string query = $@"
                        SELECT 
                            su.SubjectName,
                            ROUND(AVG(sg.FinalCalculatedGrade), 1) AS Avg
                        FROM studentgrades sg
                        INNER JOIN students s  ON sg.StudentID = s.StudentID
                        INNER JOIN subjects su ON sg.SubjectID = su.SubjectID
                        {where}
                        GROUP BY su.SubjectName
                        ORDER BY Avg DESC";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        if (grade != "All Grades")
                            cmd.Parameters.AddWithValue("@Grade", grade);
                        if (section != "All Sections")
                            cmd.Parameters.AddWithValue("@Section", section);
                        if (quarter != "All Quarters")
                            cmd.Parameters.AddWithValue("@Quarter", quarter);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                labels.Add(reader["SubjectName"].ToString());
                                values.Add(reader["Avg"] != DBNull.Value
                                    ? Convert.ToDouble(reader["Avg"]) : 0);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Chart error: " + ex.Message);
            }

            Control toRemove = null;
            foreach (Control c in this.Controls)
            {
                if (c is LiveCharts.WinForms.CartesianChart) { toRemove = c; break; }
            }
            if (toRemove != null) this.Controls.Remove(toRemove);

            if (labels.Count == 0) return;

            LiveCharts.WinForms.CartesianChart chart = new LiveCharts.WinForms.CartesianChart();
            chart.Size = new Size(860, 200);
            chart.Location = new Point(10, 430);
            chart.BackColor = Color.FromArgb(247, 251, 242);

            chart.Series = new SeriesCollection
            {
                new ColumnSeries
                {
                    Title      = "Subject Average",
                    Values     = values,
                    Fill       = new System.Windows.Media.SolidColorBrush(
                                     System.Windows.Media.Color.FromRgb(59, 109, 17)),
                    DataLabels = true,
                    LabelPoint = point => $"{point.Y:F1}",
                    FontSize   = 10,
                    Foreground = new System.Windows.Media.SolidColorBrush(
                                     System.Windows.Media.Color.FromRgb(39, 80, 10))
                }
            };

            chart.AxisX.Add(new Axis
            {
                Labels = labels,
                Separator = new LiveCharts.Wpf.Separator { IsEnabled = false }
            });

            chart.AxisY.Add(new Axis
            {
                Title = "Average (%)",
                MinValue = 0,
                MaxValue = 100,
                LabelFormatter = val => $"{val:F0}"
            });

            Label lblChartTitle = new Label();
            lblChartTitle.Text = "Subject Average (filtered view)";
            lblChartTitle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblChartTitle.ForeColor = Color.FromArgb(39, 80, 10);
            lblChartTitle.Location = new Point(10, 410);
            lblChartTitle.AutoSize = true;
            this.Controls.Add(lblChartTitle);

            this.Controls.Add(chart);
        }

        private void PrincipalRecords_Load(object sender, EventArgs e)
        {

        }

        private void btnExportCSV_Click(object sender, EventArgs e)
        {
            if (masterTable == null || masterTable.Rows.Count == 0)
            {
                MessageBox.Show("No records to export.", "Empty",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV File (*.csv)|*.csv";
            sfd.FileName = $"SchoolRecords_{DateTime.Now:yyyyMMdd_HHmm}.csv";

            if (sfd.ShowDialog() != DialogResult.OK) return;

            var sb = new StringBuilder();

            sb.AppendLine(string.Join(",",
                masterTable.Columns
                    .Cast<DataColumn>()
                    .Select(c => c.ColumnName)));

            foreach (DataRow row in masterTable.Rows)
                sb.AppendLine(string.Join(",",
                    row.ItemArray.Select(v => $"\"{v}\"")));

            File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);

            MessageBox.Show("Exported successfully!",
                "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void cmbGradeFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopulateSections(cmbGradeFilter.Text);
            LoadRecords();
            LoadSubjectAverageChart();
        }

        private void cmbSectionFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadRecords();
            LoadSubjectAverageChart();
        }

        private void cmbSubjectFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadRecords();
            LoadSubjectAverageChart();
        }

        private void cmbQuarterFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadRecords();
            LoadSubjectAverageChart();
        }

        private void txtSearchRecord_TextChanged(object sender, EventArgs e)
        {
            LoadRecords();
        }

        private void dgvAllRecords_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void dgvAllRecords_DataBindingComplete(object sender,
            DataGridViewBindingCompleteEventArgs e)
        {
            ColorFinalGradeCells();
        }
    }
}
