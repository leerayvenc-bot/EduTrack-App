using LiveCharts;
using LiveCharts.Wpf;
using MySql.Data.MySqlClient;
using LiveCharts.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinalProject
{
    public partial class PrincipalAttendance : Form
    {
        public PrincipalAttendance()
        {
            InitializeComponent();
            cmbQuarterFilter.Items.AddRange(
                new string[] { "All Quarters", "1", "2", "3", "4" });
            cmbQuarterFilter.SelectedIndex = 0;
            cmbGradeLevelFilter.Items.AddRange(new string[] {
                "All Grades", "Grade 1", "Grade 2", "Grade 3",
                "Grade 4",    "Grade 5", "Grade 6" });
            cmbGradeLevelFilter.SelectedIndex = 0;

            LoadAttendanceRate();
            LoadChronicAbsences();
            LoadAttendanceChart();
        }
        private void LoadAttendanceRate()
        {
            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();

                    string quarterWhere = cmbQuarterFilter.Text != "All Quarters"
                        ? "AND a.Quarter = @Quarter" : "";

                    string gradeWhere = cmbGradeLevelFilter.Text != "All Grades"
               ? "AND s.GradeLevel = @Grade" : "";

                    string query = $@"
                        SELECT 
                            s.GradeLevel                AS 'Grade',
                            s.Section,
                            COUNT(DISTINCT s.StudentID) AS 'Students',
                            COUNT(a.AttendanceID)        AS 'Total Days',
                            SUM(CASE WHEN a.Status = 'Present' 
                                THEN 1 ELSE 0 END)       AS 'Present',
                            SUM(CASE WHEN a.Status = 'Absent'  
                                THEN 1 ELSE 0 END)       AS 'Absent',
                            SUM(CASE WHEN a.Status = 'Late'    
                                THEN 1 ELSE 0 END)       AS 'Late',
                            CONCAT(ROUND(
                                SUM(CASE WHEN a.Status = 'Present' THEN 1 ELSE 0 END)
                                * 100.0 / NULLIF(COUNT(a.AttendanceID), 0), 1
                            ), '%')                      AS 'Rate'
                        FROM students s
                        LEFT JOIN attendance a 
                            ON s.StudentID = a.StudentID {quarterWhere}
                        GROUP BY s.GradeLevel, s.Section
                        ORDER BY s.GradeLevel, s.Section";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        if (cmbQuarterFilter.Text != "All Quarters")
                            cmd.Parameters.AddWithValue(
                                "@Quarter", cmbQuarterFilter.Text);

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dgvAttendanceRate.DataSource = dt;
                            dgvAttendanceRate.ReadOnly = true;
                            dgvAttendanceRate.AllowUserToAddRows = false;
                            dgvAttendanceRate.RowHeadersVisible = false;
                            dgvAttendanceRate.AutoSizeColumnsMode =
                                DataGridViewAutoSizeColumnsMode.Fill;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading attendance: " + ex.Message);
            }
        }

        private void LoadChronicAbsences()
        {
            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();
                    string gradeWhere = cmbGradeLevelFilter.Text != "All Grades"
                ? "AND s.GradeLevel = @Grade" : "";
                    string query = @"
                        SELECT 
                            s.FullName      AS 'Student',
                            s.GradeLevel    AS 'Grade',
                            s.Section,
                            COUNT(a.AttendanceID) AS 'Total Days',
                            SUM(CASE WHEN a.Status = 'Absent' 
                                THEN 1 ELSE 0 END)  AS 'Absences',
                            CONCAT(ROUND(
                                SUM(CASE WHEN a.Status = 'Present' THEN 1 ELSE 0 END)
                                * 100.0 / NULLIF(COUNT(a.AttendanceID), 0), 1
                            ), '%') AS 'Rate'
                        FROM students s
                        INNER JOIN attendance a ON s.StudentID = a.StudentID
                        GROUP BY s.StudentID, s.FullName, s.GradeLevel, s.Section
                        HAVING ROUND(
                            SUM(CASE WHEN a.Status = 'Present' THEN 1 ELSE 0 END)
                            * 100.0 / NULLIF(COUNT(a.AttendanceID), 0), 1
                        ) < 80
                        ORDER BY Rate ASC";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvChronicAbsence.DataSource = dt;
                        dgvChronicAbsence.ReadOnly = true;
                        dgvChronicAbsence.AllowUserToAddRows = false;
                        dgvChronicAbsence.RowHeadersVisible = false;
                        dgvChronicAbsence.AutoSizeColumnsMode =
                            DataGridViewAutoSizeColumnsMode.Fill;

                        lblChronicCount.Text =
                            $"{dt.Rows.Count} student(s) below 80% attendance";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading absences: " + ex.Message);
            }
        }
        private void LoadAttendanceChart()
        {
            var labels = new List<string>();
            var presentValues = new ChartValues<double>();
            var absentValues = new ChartValues<double>();
            var lateValues = new ChartValues<double>();

            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();

                    string quarterWhere = cmbQuarterFilter.Text != "All Quarters"
                        ? "AND a.Quarter = @Quarter" : "";

                    string gradeWhere = cmbGradeLevelFilter.Text != "All Grades"
                ? "AND s.GradeLevel = @Grade" : "";

                    string query = $@"
                        SELECT 
                            CONCAT(s.GradeLevel, ' - ', s.Section) AS ClassLabel,
                            ROUND(
                                SUM(CASE WHEN a.Status = 'Present' THEN 1 ELSE 0 END)
                                * 100.0 / NULLIF(COUNT(a.AttendanceID), 0), 1
                            ) AS PresentRate,
                            ROUND(
                                SUM(CASE WHEN a.Status = 'Absent' THEN 1 ELSE 0 END)
                                * 100.0 / NULLIF(COUNT(a.AttendanceID), 0), 1
                            ) AS AbsentRate,
                            ROUND(
                                SUM(CASE WHEN a.Status = 'Late' THEN 1 ELSE 0 END)
                                * 100.0 / NULLIF(COUNT(a.AttendanceID), 0), 1
                            ) AS LateRate
                        FROM students s
                        LEFT JOIN attendance a 
                            ON s.StudentID = a.StudentID {quarterWhere}
                        GROUP BY s.GradeLevel, s.Section
                        ORDER BY s.GradeLevel, s.Section";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        if (cmbQuarterFilter.Text != "All Quarters")
                            cmd.Parameters.AddWithValue(
                                "@Quarter", cmbQuarterFilter.Text);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                labels.Add(reader["ClassLabel"].ToString());

                                presentValues.Add(reader["PresentRate"] != DBNull.Value
                                    ? Convert.ToDouble(reader["PresentRate"]) : 0);
                                absentValues.Add(reader["AbsentRate"] != DBNull.Value
                                    ? Convert.ToDouble(reader["AbsentRate"]) : 0);
                                lateValues.Add(reader["LateRate"] != DBNull.Value
                                    ? Convert.ToDouble(reader["LateRate"]) : 0);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Attendance chart error: " + ex.Message);
            }

            foreach (Control c in this.Controls)
            {
                if (c is LiveCharts.WinForms.CartesianChart)
                {
                    this.Controls.Remove(c);
                    break;
                }
            }

            LiveCharts.WinForms.CartesianChart chart = new LiveCharts.WinForms.CartesianChart();
            chart.Dock = DockStyle.Fill;
            chart.BackColor = Color.FromArgb(247, 251, 242);

            chart.Series = new SeriesCollection
            {
                new RowSeries
                {
                    Title      = "Present %",
                    Values     = presentValues,
                    Fill       = new System.Windows.Media.SolidColorBrush(
                                     System.Windows.Media.Color.FromRgb(59, 109, 17)),
                    DataLabels = true,
                    LabelPoint = point => $"{point.X:F1}%",
                    FontSize   = 10,
                    Foreground = new System.Windows.Media.SolidColorBrush(
                                     System.Windows.Media.Colors.White)
                },
                new RowSeries
                {
                    Title      = "Absent %",
                    Values     = absentValues,
                    Fill       = new System.Windows.Media.SolidColorBrush(
                                     System.Windows.Media.Color.FromRgb(226, 75, 74)),
                    DataLabels = true,
                    LabelPoint = point => $"{point.X:F1}%",
                    FontSize   = 10,
                    Foreground = new System.Windows.Media.SolidColorBrush(
                                     System.Windows.Media.Colors.White)
                },
                new RowSeries
                {
                    Title      = "Late %",
                    Values     = lateValues,
                    Fill       = new System.Windows.Media.SolidColorBrush(
                                     System.Windows.Media.Color.FromRgb(239, 159, 39)),
                    DataLabels = true,
                    LabelPoint = point => $"{point.X:F1}%",
                    FontSize   = 10,
                    Foreground = new System.Windows.Media.SolidColorBrush(
                                     System.Windows.Media.Colors.White)
                }
            };

            chart.AxisY.Add(new Axis
            {
                Title = "Class",
                Labels = labels
            });

            chart.AxisX.Add(new Axis
            {
                Title = "Percentage (%)",
                MinValue = 0,
                MaxValue = 100,
                LabelFormatter = val => $"{val:F0}%"
            });
            chart.VisualElements.Add(new VisualElement
            {
                X = 80,
                Y = 0,
                UIElement = new System.Windows.Shapes.Line
                {
                    Stroke = new System.Windows.Media.SolidColorBrush(
                                          System.Windows.Media.Color.FromRgb(226, 75, 74)),
                    StrokeThickness = 1.5,
                    StrokeDashArray = new System.Windows.Media.DoubleCollection { 4, 2 },
                    Y2 = 1000
                }
            });

            Label lblTitle = new Label();
            lblTitle.Text = "Attendance Rate per Class (%)";
            lblTitle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(39, 80, 10);
            lblTitle.Location = new Point(10, 340);
            lblTitle.AutoSize = true;
            panelChart.Controls.Clear();
            panelChart.Controls.Add(chart);
        }

        private void cmbQuarterFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadAttendanceRate();
            LoadChronicAbsences();
            LoadAttendanceChart();
        }
        private void cmbGradeFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadAttendanceRate();
            LoadChronicAbsences();
            LoadAttendanceChart();
        }
        private void PrincipalAttendance_Load(object sender, EventArgs e)
        {
            
        }
    }
}
