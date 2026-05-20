using LiveCharts;
using LiveCharts.WinForms;
using LiveCharts.Wpf;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.IO;

namespace FinalProject
{
    public partial class MainForm : Form
    {
        private bool _initializingFilters = false;
        private LiveCharts.WinForms.CartesianChart _currentChart = null;

        public MainForm()
        {
            InitializeComponent();
            customizeDesign();
            InitDashboardFilters();
            LoadDashboard();
        }
        private void LoadDashboard()
        {
            LoadQuarterBadge();
            LoadActiveContextLabel();
            LoadStatCards();
            LoadChart();
        }
        private static readonly (DateTime Start, DateTime End, int Quarter, string Name)[] QuarterRanges =
      {
            (new DateTime(2025, 6,  16), new DateTime(2025, 8,  22), 1, "First Quarter"),
            (new DateTime(2025, 8,  26), new DateTime(2025, 10, 24), 2, "Second Quarter"),
            (new DateTime(2025, 11,  3), new DateTime(2026, 1,  23), 3, "Third Quarter"),
            (new DateTime(2026, 1,  26), new DateTime(2026, 3,  20), 4, "Fourth Quarter"),
        };

        private (int Quarter, string Name) GetCurrentQuarter()
        {
            DateTime today = DateTime.Today;
            foreach (var q in QuarterRanges)
            {
                if (today >= q.Start && today <= q.End)
                    return (q.Quarter, q.Name);
            }
            var upcoming = QuarterRanges
                .Where(q => today < q.Start)
                .OrderBy(q => q.Start)
                .FirstOrDefault();
            if (upcoming != default)
                return (upcoming.Quarter, $"{upcoming.Name} (Upcoming)");

            return (4, "Fourth Quarter (Ended)");
        }


        private void LoadSubjectFilter()
        {
            string grade = CurrentUser.ActiveGradeLevel ?? CurrentUser.AdvisoryGrade;
            string section = CurrentUser.ActiveSection ?? CurrentUser.AdvisorySection;

            cmbSubjectFilter.Items.Clear();
            cmbSubjectFilter.Items.Add("All Subjects");

            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();
                    string sql = @"
                        SELECT DISTINCT s.SubjectName
                        FROM teacherclassaccess tca
                        INNER JOIN subjects s ON s.SubjectID = tca.SubjectID
                        WHERE tca.UserID     = @uid
                          AND tca.GradeLevel = @grade
                          AND tca.Section    = @section
                        ORDER BY s.SubjectName";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", CurrentUser.UserID);
                        cmd.Parameters.AddWithValue("@grade", grade);
                        cmd.Parameters.AddWithValue("@section", section);

                        using (MySqlDataReader rdr = cmd.ExecuteReader())
                            while (rdr.Read())
                                cmbSubjectFilter.Items.Add(rdr.GetString("SubjectName"));
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Subject filter error: " + ex.Message);
            }

            cmbSubjectFilter.SelectedIndex = 0;
        }
        private void InitDashboardFilters()
        {
            _initializingFilters = true;

            // Quarter filter
            cmbQuarterFilter.Items.Clear();
            cmbQuarterFilter.Items.AddRange(
                new string[] { "Overall", "Q1", "Q2", "Q3", "Q4" });
            cmbQuarterFilter.SelectedIndex = 0;

            LoadSubjectFilter();

            _initializingFilters = false;
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            
        }
        private void customizeDesign()
        {
            panelClassRecord.Visible = false;
            panelLessonPlan.Visible = false;
            panelAnalytics.Visible = false;
        }
        private void hideSubmenu()
        {
            if (panelClassRecord.Visible == true)
                panelClassRecord.Visible = false;
            if (panelLessonPlan.Visible == true)
                panelLessonPlan.Visible = false;
            if (panelAnalytics.Visible == true)
                panelAnalytics.Visible = false;
        }
        private void showSubmenu(Panel submenu)
        {
            if (submenu.Visible == false)
            {
                hideSubmenu();
                submenu.Visible = true;
            }
            else
                submenu.Visible = false;
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            CurrentUser.Logout();
            LogIn form = new LogIn();

            this.Hide();
            form.Show();
        }
        private Form activeForm = null;
        private void openChildForm(Form childForm)
        {
            if (activeForm != null)
                activeForm.Close();
            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panelMain.Controls.Add(childForm);
            panelMain.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();

        }
        private void SetActiveButton(Button active)
        {
            // Reset all buttons
            foreach (Control c in panelSlide.Controls)
            {
                if (c is Button btn)
                {
                    btn.BackColor = Color.FromArgb(26, 45, 18);
                    btn.ForeColor = Color.FromArgb(122, 170, 74);
                }
            }
            active.BackColor = Color.FromArgb(59, 109, 17);
            active.ForeColor = Color.FromArgb(234, 243, 222);
        }

        private void btnClassRecord_Click(object sender, EventArgs e)
        {
            showSubmenu(panelClassRecord);
        }

        private void btnGradeEntry_Click(object sender, EventArgs e)
        {
            openChildForm(new Gradebook());
            TitleLabel.Text = btnGradeEntry.Text;
            hideSubmenu();
            SetActiveButton(btnGradeEntry);
        }


        private void btnStudentList_Click(object sender, EventArgs e)
        {
            openChildForm(new StudentList());
            TitleLabel.Text = btnStudentList.Text;
            hideSubmenu();
            SetActiveButton(btnStudentList);
        }

        private void btnLessonPlan_Click(object sender, EventArgs e)
        {
            showSubmenu(panelLessonPlan);
        }



        private void btnViewLesson_Click(object sender, EventArgs e)
        {
            hideSubmenu();
            TitleLabel.Text = btnViewLesson.Text;
            openChildForm(new LessonManager());
            SetActiveButton(btnViewLesson);
        }


        private void btnAnalytics_Click(object sender, EventArgs e)
        {
            showSubmenu(panelAnalytics);
        }

        private void btnTop10_Click(object sender, EventArgs e)
        {
            TitleLabel.Text = btnTop10.Text;
            hideSubmenu();
            openChildForm(new Ranking());
            SetActiveButton(btnTop10);
        }

        private void btnFailing_Click(object sender, EventArgs e)
        {
            hideSubmenu();
            TitleLabel.Text = btnFailing.Text;
            openChildForm(new FailingStudents());
            SetActiveButton(btnFailing);
        }

        private void btnQuaSummary_Click(object sender, EventArgs e)
        {
            hideSubmenu();
            TitleLabel.Text = btnQuaSummary.Text;
            openChildForm(new QuarterSummary());
            SetActiveButton(btnQuaSummary);
        }


        private void dashboard_Click(object sender, EventArgs e)
        {
            if (activeForm != null)
            {
                activeForm.Close();
                activeForm = null;
            }
            TitleLabel.Text = dashboard.Text;
            SetActiveButton(dashboard);
            LoadDashboard();
            
            
        }

        private void btnTeacherProf_Click(object sender, EventArgs e)
        {
            TitleLabel.Text = btnTeacherProf.Text;
            SetActiveButton(btnTeacherProf);
            openChildForm(new TeacherProfileForm());
        }
        private void LoadQuarterBadge()
        {
            var (quarter, name) = GetCurrentQuarter();
            lblQuarterBadge.Text = $"Q{quarter} — {name}";
        }

        private void LoadActiveContextLabel()
        {
            string grade = CurrentUser.ActiveGradeLevel ?? CurrentUser.AdvisoryGrade ?? "—";
            string section = CurrentUser.ActiveSection ?? CurrentUser.AdvisorySection ?? "—";
            string subject = CurrentUser.ActiveSubjectName ?? "All Subjects";

            lblActiveContext.Text = $"Viewing: {grade} — {section} — {subject}";
        }

        private void LoadStatCards()
        {
            string grade = CurrentUser.ActiveGradeLevel ?? CurrentUser.AdvisoryGrade;
            string section = CurrentUser.ActiveSection ?? CurrentUser.AdvisorySection;
            string quarter = cmbQuarterFilter.Text;

            bool filterByQuarter = quarter != "Overall" && !string.IsNullOrEmpty(quarter);
            string quarterWhere = filterByQuarter ? "AND sg.Quarter = @quarter" : "";

            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();

                    // 1. Total students
                    int total = 0;
                    using (MySqlCommand cmd = new MySqlCommand(@"
                SELECT COUNT(*) FROM students 
                WHERE GradeLevel = @grade AND Section = @section 
                  AND Status = 'Active'", conn))
                    {
                        cmd.Parameters.AddWithValue("@grade", grade);
                        cmd.Parameters.AddWithValue("@section", section);
                        total = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                    ttlStudent.Text = total.ToString();

                    // 2. Per-student averages
                    string avgSql = $@"
                SELECT 
                    s.StudentID,
                    s.FullName,
                    AVG(sg.FinalCalculatedGrade) AS StudentAvg
                FROM students s
                INNER JOIN studentgrades sg ON sg.StudentID = s.StudentID
                INNER JOIN teacherclassaccess tca 
                    ON tca.SubjectID  = sg.SubjectID
                   AND tca.GradeLevel = s.GradeLevel
                   AND tca.Section    = s.Section
                   AND tca.UserID     = @uid
                WHERE s.GradeLevel = @grade
                  AND s.Section    = @section
                  AND s.Status     = 'Active'
                  {quarterWhere}
                GROUP BY s.StudentID, s.FullName
                ORDER BY StudentAvg DESC";

                    using (MySqlCommand cmd = new MySqlCommand(avgSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", CurrentUser.UserID);
                        cmd.Parameters.AddWithValue("@grade", grade);
                        cmd.Parameters.AddWithValue("@section", section);
                        if (filterByQuarter)
                            cmd.Parameters.AddWithValue("@quarter",
                                int.Parse(quarter.Replace("Q", "")));

                        var studentAvgs = new List<(string Name, double Avg)>();
                        using (MySqlDataReader rdr = cmd.ExecuteReader())
                            while (rdr.Read())
                                studentAvgs.Add((
                                    rdr.GetString("FullName"),
                                    rdr.IsDBNull(rdr.GetOrdinal("StudentAvg"))
                                        ? 0 : rdr.GetDouble("StudentAvg")));

                        if (studentAvgs.Count == 0)
                        {
                            lblPassing.Text = "N/A";
                            ttlClassAverage.Text = "N/A";
                            lblHighest.Text = "N/A";
                            lblLowest.Text = "N/A";
                            return;
                        }

                        int passingCount = studentAvgs.Count(x => x.Avg >= 75);
                        double classAvg = studentAvgs.Average(x => x.Avg);
                        var highest = studentAvgs.First();
                        var lowest = studentAvgs.Last();

                        string highLastName = highest.Name.Split(',')[0].Trim();
                        string lowLastName = lowest.Name.Split(',')[0].Trim();

                        lblPassing.Text = $"{passingCount}/{studentAvgs.Count}";
                        ttlClassAverage.Text = $"{classAvg:F2}%";
                        lblHighest.Text = $"{highLastName} ({highest.Avg:F1})";
                        lblLowest.Text = $"{lowLastName} ({lowest.Avg:F1})";
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Stat card error: " + ex.Message);
            }
        }
        private void LoadChart()
        {
            if (_currentChart != null)
            {
                pnlChart.Controls.Remove(_currentChart);
                _currentChart.Dispose();
                _currentChart = null;
            }

            bool subjectSelected = cmbSubjectFilter.SelectedIndex > 0;

            if (subjectSelected)
                LoadDistributionChart(cmbSubjectFilter.Text);
            else
                LoadSubjectAverageChart();
        }
        private void LoadSubjectAverageChart()
        {
            string grade = CurrentUser.ActiveGradeLevel ?? CurrentUser.AdvisoryGrade;
            string section = CurrentUser.ActiveSection ?? CurrentUser.AdvisorySection;
            string quarter = cmbQuarterFilter.Text;

            string quarterWhere = quarter != "Overall"
                ? $"AND sg.Quarter = {quarter.Replace("Q", "")}" : "";

            var labels = new List<string>();
            var values = new ChartValues<double>();

            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();
                    string sql = $@"
                        SELECT 
                            su.SubjectName,
                            ROUND(AVG(sg.FinalCalculatedGrade), 2) AS SubjectAvg
                        FROM studentgrades sg
                        INNER JOIN students s  ON s.StudentID  = sg.StudentID
                        INNER JOIN subjects su ON su.SubjectID = sg.SubjectID
                        INNER JOIN teacherclassaccess tca
                            ON tca.SubjectID  = sg.SubjectID
                           AND tca.GradeLevel = s.GradeLevel
                           AND tca.Section    = s.Section
                           AND tca.UserID     = @uid
                        WHERE s.GradeLevel = @grade
                          AND s.Section    = @section
                          AND s.Status     = 'Active'
                          {quarterWhere}
                        GROUP BY su.SubjectID, su.SubjectName
                        ORDER BY su.SubjectName";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", CurrentUser.UserID);
                        cmd.Parameters.AddWithValue("@grade", grade);
                        cmd.Parameters.AddWithValue("@section", section);

                        using (MySqlDataReader rdr = cmd.ExecuteReader())
                        {
                            while (rdr.Read())
                            {
                                labels.Add(rdr.GetString("SubjectName"));
                                values.Add(rdr.IsDBNull(1) ? 0 : rdr.GetDouble("SubjectAvg"));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Chart A error: " + ex.Message);
                return;
            }

            var chart = new LiveCharts.WinForms.CartesianChart
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(247, 251, 242)
            };

            chart.Series = new SeriesCollection
            {
                new ColumnSeries
                {
                    Title      = "Class Average",
                    Values     = values,
                    Fill       = new System.Windows.Media.SolidColorBrush(
                                     System.Windows.Media.Color.FromRgb(59, 109, 17)),
                    DataLabels = true,
                    LabelPoint = p => $"{p.Y:F1}%",
                    FontSize   = 10,
                    Foreground = new System.Windows.Media.SolidColorBrush(
                                     System.Windows.Media.Colors.White)
                }
            };

            chart.AxisX.Add(new Axis
            {
                Title = "Subject",
                Labels = labels,
                Separator = new LiveCharts.Wpf.Separator { Step = 1 }
            });

            chart.AxisY.Add(new Axis
            {
                Title = "Class Average (%)",
                MinValue = 0,
                MaxValue = 100,
                LabelFormatter = val => $"{val:F0}%",
             
                Sections = new SectionsCollection
                {
                    new AxisSection
                    {
                        Value = 75,
                        Stroke = new System.Windows.Media.SolidColorBrush(
                                     System.Windows.Media.Color.FromRgb(226, 75, 74)),
                        StrokeThickness = 2,
                        StrokeDashArray =
                            new System.Windows.Media.DoubleCollection { 4, 2 },
                        Label = "Passing (75)"
                    }
                }
            });

            pnlChart.Controls.Add(chart);
            _currentChart = chart;
        }

        private void LoadDistributionChart(string subjectName)
        {
            string grade = CurrentUser.ActiveGradeLevel ?? CurrentUser.AdvisoryGrade;
            string section = CurrentUser.ActiveSection ?? CurrentUser.AdvisorySection;
            string quarter = cmbQuarterFilter.Text;

            string quarterWhere = quarter != "Overall"
                ? $"AND sg.Quarter = {quarter.Replace("Q", "")}" : "";

            // DepEd buckets
            int outstanding = 0, satisfactory = 0, fairlySatisfactory = 0,
                didNotMeet = 0, failed = 0;

            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();
                    string sql = $@"
                        SELECT sg.FinalCalculatedGrade
                        FROM studentgrades sg
                        INNER JOIN students s  ON s.StudentID  = sg.StudentID
                        INNER JOIN subjects su ON su.SubjectID = sg.SubjectID
                        INNER JOIN teacherclassaccess tca
                            ON tca.SubjectID  = sg.SubjectID
                           AND tca.GradeLevel = s.GradeLevel
                           AND tca.Section    = s.Section
                           AND tca.UserID     = @uid
                        WHERE s.GradeLevel    = @grade
                          AND s.Section       = @section
                          AND s.Status        = 'Active'
                          AND su.SubjectName  = @subject
                          {quarterWhere}";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", CurrentUser.UserID);
                        cmd.Parameters.AddWithValue("@grade", grade);
                        cmd.Parameters.AddWithValue("@section", section);
                        cmd.Parameters.AddWithValue("@subject", subjectName);

                        using (MySqlDataReader rdr = cmd.ExecuteReader())
                        {
                            while (rdr.Read())
                            {
                                if (rdr.IsDBNull(0)) continue;
                                double g = rdr.GetDouble(0);

                                if (g >= 90) outstanding++;
                                else if (g >= 85) satisfactory++;
                                else if (g >= 80) fairlySatisfactory++;
                                else if (g >= 75) didNotMeet++;
                                else failed++;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Chart B error: " + ex.Message);
                return;
            }

            var chart = new LiveCharts.WinForms.CartesianChart
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(247, 251, 242)
            };

            chart.Series = new SeriesCollection
            {
                new ColumnSeries
                {
                    Title      = subjectName,
                    Values     = new ChartValues<int>
                    {
                        outstanding, satisfactory, fairlySatisfactory,
                        didNotMeet,  failed
                    },
                    PointGeometry = null,
                    DataLabels    = true,
                    LabelPoint    = p => p.Y.ToString()
                }
            };

            chart.AxisX.Add(new Axis
            {
                Title = "DepEd Grade Descriptor",
                Labels = new List<string>
                {
                    "Outstanding\n(90–100)",
                    "Satisfactory\n(85–89)",
                    "Fairly Satisfactory\n(80–84)",
                    "Did Not Meet\n(75–79)",
                    "Failed\n(<75)"
                },
                Separator = new LiveCharts.Wpf.Separator { Step = 1 }
            });

            chart.AxisY.Add(new Axis
            {
                Title = "Number of Students",
                MinValue = 0,
                LabelFormatter = val => ((int)val).ToString()
            });

            pnlChart.Controls.Add(chart);
            _currentChart = chart;
        }

       
        private void cmbSubjectFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_initializingFilters) return;
            LoadStatCards();
            LoadChart();
        }

        private void cmbQuarterFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_initializingFilters) return;
            LoadStatCards();
            LoadChart();
        }
        private void btnAttendance_Click(object sender, EventArgs e)
        {
            hideSubmenu();
            openChildForm(new frmAttendance());
            TitleLabel.Text = btnAttendance.Text;
        }
    }
}
