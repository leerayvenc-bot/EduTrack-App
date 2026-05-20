using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace FinalProject
{
    public partial class PrincipalForm : Form
    {
        private bool _initializingFilters = false;
        public PrincipalForm()
        {
            InitializeComponent();
            customizeDesign();
            InitFilters();
            LoadDashboard();
        }

        private void customizeDesign()
        {
            panelClassRecord.Visible = false;
            panelLessonPlan.Visible = false;
        }
        private void hideSubmenu()
        {
            if (panelClassRecord.Visible == true)
                panelClassRecord.Visible = false;
            if (panelLessonPlan.Visible == true)
                panelLessonPlan.Visible = false;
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
        private void SetActiveButton(Button active)
        {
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

        private void PrincipalForm_Load(object sender, EventArgs e)
        {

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

        private void btnAcademics_Click(object sender, EventArgs e)
        {
            showSubmenu(panelClassRecord);
        }

        private void btnClassRecord_Click(object sender, EventArgs e)
        {
            TitleLabel.Text = btnClassRecord.Text;
            hideSubmenu();
            openChildForm(new PrincipalRecords());
            SetActiveButton(btnClassRecord);

        }

        private void btnAttendance_Click(object sender, EventArgs e)
        {
            TitleLabel.Text = btnAttendance.Text;
            hideSubmenu();
            openChildForm(new PrincipalAttendance());
            SetActiveButton(btnAttendance);
        }

        private void btnManagement_Click(object sender, EventArgs e)
        {
            showSubmenu(panelLessonPlan);

        }

        private void btnTeachers_Click(object sender, EventArgs e)
        {
            TitleLabel.Text = btnTeachers.Text;
            openChildForm(new PrincipalTeachers());
            hideSubmenu();
            SetActiveButton(btnTeachers);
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
                if (today >= q.Start && today <= q.End)
                    return (q.Quarter, q.Name);

            var upcoming = QuarterRanges
                .Where(q => today < q.Start)
                .OrderBy(q => q.Start)
                .FirstOrDefault();

            if (upcoming != default)
                return (upcoming.Quarter, $"{upcoming.Name} (Upcoming)");

            return (4, "Fourth Quarter (Ended)");
        }

        private void InitFilters()
        {
            _initializingFilters = true;

            cmbQuarterFilter.Items.Clear();
            cmbQuarterFilter.Items.AddRange(
                new string[] { "Overall", "Q1", "Q2", "Q3", "Q4" });
            cmbQuarterFilter.SelectedIndex = 0;

            _initializingFilters = false;
        }

        private void LoadDashboard()
        {
            LoadQuarterBadge();
            LoadStatCards();
            LoadGradeChart();
            LoadAlerts();
            LoadTopClasses();
            LoadLowClasses();
        }

        private void LoadQuarterBadge()
        {
            var (quarter, name) = GetCurrentQuarter();
            lblQuarterBadge.Text = $"Q{quarter} — {name}";
        }

        private void LoadStatCards()
        {
            string quarter = cmbQuarterFilter.Text;
            bool filterByQuarter = quarter != "Overall" && !string.IsNullOrEmpty(quarter);
            string quarterWhere = filterByQuarter ? "AND sg.Quarter = @quarter" : "";

            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();

                    using (MySqlCommand cmd = new MySqlCommand(
                        "SELECT COUNT(*) FROM students WHERE Status = 'Active'", conn))
                        ttlStudent.Text = cmd.ExecuteScalar().ToString();

                    using (MySqlCommand cmd = new MySqlCommand(
                        "SELECT COUNT(*) FROM users WHERE Role = 'Teacher'", conn))
                        lblTeacherCount.Text = cmd.ExecuteScalar().ToString();

                    string avgSql = $@"
                        SELECT 
                            s.StudentID,
                            AVG(sg.FinalCalculatedGrade) AS StudentAvg
                        FROM students s
                        INNER JOIN studentgrades sg ON sg.StudentID = s.StudentID
                        WHERE s.Status = 'Active'
                        {quarterWhere}
                        GROUP BY s.StudentID";

                    var allAvgs = new List<double>();
                    using (MySqlCommand cmd = new MySqlCommand(avgSql, conn))
                    {
                        if (filterByQuarter)
                            cmd.Parameters.AddWithValue("@quarter",
                                int.Parse(quarter.Replace("Q", "")));

                        using (MySqlDataReader rdr = cmd.ExecuteReader())
                            while (rdr.Read())
                                if (!rdr.IsDBNull(1))
                                    allAvgs.Add(rdr.GetDouble(1));
                    }

                    if (allAvgs.Count > 0)
                    {
                        lblSchoolAverage.Text = $"{allAvgs.Average():F2}%";
                        lblFailingCount.Text = allAvgs.Count(a => a < 75).ToString();
                    }
                    else
                    {
                        lblSchoolAverage.Text = "N/A";
                        lblFailingCount.Text = "0";
                    }
                    string attendSql = @"
                        SELECT COUNT(*) FROM (
                            SELECT s.StudentID,
                                ROUND(
                                    SUM(CASE WHEN a.Status = 'Present' THEN 1 ELSE 0 END)
                                    * 100.0 / NULLIF(COUNT(a.AttendanceID), 0), 1
                                ) AS Rate
                            FROM students s
                            INNER JOIN attendance a ON a.StudentID = s.StudentID
                            WHERE s.Status = 'Active'
                            GROUP BY s.StudentID
                            HAVING Rate < 80
                        ) AS lowAttend";

                    using (MySqlCommand cmd = new MySqlCommand(attendSql, conn))
                        lblLowAttendance.Text = cmd.ExecuteScalar().ToString();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Principal stat cards error: " + ex.Message);
            }
        }
        private void LoadGradeChart()
        {
            string quarter = cmbQuarterFilter.Text;
            bool filterByQuarter = quarter != "Overall" && !string.IsNullOrEmpty(quarter);
            string quarterWhere = filterByQuarter ? "AND sg.Quarter = @quarter" : "";

            var gradeAverages = new Dictionary<string, double>();

            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();
                    string sql = $@"
                        SELECT s.GradeLevel,
                               ROUND(AVG(sg.FinalCalculatedGrade), 2) AS GradeAvg
                        FROM students s
                        INNER JOIN studentgrades sg ON sg.StudentID = s.StudentID
                        WHERE s.Status = 'Active'
                        {quarterWhere}
                        GROUP BY s.GradeLevel
                        ORDER BY s.GradeLevel";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        if (filterByQuarter)
                            cmd.Parameters.AddWithValue("@quarter",
                                int.Parse(quarter.Replace("Q", "")));

                        using (MySqlDataReader rdr = cmd.ExecuteReader())
                            while (rdr.Read())
                                gradeAverages[rdr.GetString("GradeLevel")] =
                                    rdr.IsDBNull(1) ? 0 : rdr.GetDouble("GradeAvg");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Grade chart error: " + ex.Message);
                return;
            }

            pnlGradeChart.Controls.Clear();
            pnlGradeChart.Paint -= GradeChart_Paint;
            pnlGradeChart.Tag = gradeAverages;
            pnlGradeChart.Paint += GradeChart_Paint;
            pnlGradeChart.Invalidate();
        }

        private void GradeChart_Paint(object sender, PaintEventArgs e)
        {
            if (pnlGradeChart.Tag is not Dictionary<string, double> data) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int panelW = pnlGradeChart.Width;
            int panelH = pnlGradeChart.Height;
            int labelW = 65;
            int valW = 40;
            int barAreaW = panelW - labelW - valW - 20;
            int rowH = (panelH - 20) / Math.Max(data.Count, 1);
            int barH = Math.Min(rowH - 8, 18);
            int y = 10;

            using (Font labelFont = new Font("Segoe UI", 9))
            using (Font valFont = new Font("Segoe UI", 9, FontStyle.Bold))
            using (Brush textBrush = new SolidBrush(Color.FromArgb(39, 80, 10)))
            using (Brush trackBrush = new SolidBrush(Color.FromArgb(230, 235, 225)))
                foreach (var kvp in data)
                {
                    double avg = Math.Min(kvp.Value, 100);
                    float barW = (float)(avg / 100.0 * barAreaW);

                    Color barColor = avg >= 82
                        ? Color.FromArgb(59, 109, 17)
                        : avg >= 75
                            ? Color.FromArgb(186, 117, 23)
                            : Color.FromArgb(226, 75, 74);

                    g.DrawString(kvp.Key, labelFont, textBrush,
                        new RectangleF(0, y, labelW, barH + 4),
                        new StringFormat
                        {
                            Alignment = StringAlignment.Far,
                            LineAlignment = StringAlignment.Center
                        });

                    g.FillRectangle(new SolidBrush(Color.FromArgb(230, 235, 225)),
                        labelW + 8, y, barAreaW, barH);

                    if (barW > 0)
                        g.FillRectangle(new SolidBrush(barColor),
                            labelW + 8, y, barW, barH);

                    g.DrawString($"{avg:F1}%", valFont,
                    new SolidBrush(Color.FromArgb(39, 80, 10)),
                        new RectangleF(labelW + 8 + barAreaW + 4, y, valW, barH),
                        new StringFormat { LineAlignment = StringAlignment.Center });

                    y += rowH;
                }


        }

        private void LoadAlerts()
        {
            ClearPanelControls(pnlAlerts);

            var alerts = new List<(string Name, string Grade, string Section,
                                   string Reason, Color Dot)>();

            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();

                    string failSql = @"
                        SELECT s.FullName, s.GradeLevel, s.Section,
                               ROUND(AVG(sg.FinalCalculatedGrade), 1) AS Avg
                        FROM students s
                        INNER JOIN studentgrades sg ON sg.StudentID = s.StudentID
                        WHERE s.Status = 'Active'
                        GROUP BY s.StudentID, s.FullName, s.GradeLevel, s.Section
                        HAVING Avg < 75
                        ORDER BY Avg ASC
                        LIMIT 5";

                    using (MySqlCommand cmd = new MySqlCommand(failSql, conn))
                    using (MySqlDataReader rdr = cmd.ExecuteReader())
                        while (rdr.Read())
                            alerts.Add((
                                rdr.GetString("FullName"),
                                rdr.GetString("GradeLevel"),
                                rdr.GetString("Section"),
                                $"avg {rdr.GetDouble("Avg"):F1}",
                                Color.FromArgb(226, 75, 74)));

                    string attendSql = @"
                        SELECT s.FullName, s.GradeLevel, s.Section,
                               ROUND(
                                   SUM(CASE WHEN a.Status = 'Present' THEN 1 ELSE 0 END)
                                   * 100.0 / NULLIF(COUNT(a.AttendanceID), 0), 1
                               ) AS Rate
                        FROM students s
                        INNER JOIN attendance a ON a.StudentID = s.StudentID
                        WHERE s.Status = 'Active'
                        GROUP BY s.StudentID, s.FullName, s.GradeLevel, s.Section
                        HAVING Rate < 80
                        ORDER BY Rate ASC
                        LIMIT 5";

                    using (MySqlCommand cmd = new MySqlCommand(attendSql, conn))
                    using (MySqlDataReader rdr = cmd.ExecuteReader())
                        while (rdr.Read())
                            alerts.Add((
                                rdr.GetString("FullName"),
                                rdr.GetString("GradeLevel"),
                                rdr.GetString("Section"),
                                $"attend. {rdr.GetDouble("Rate"):F0}%",
                                Color.FromArgb(239, 159, 39)));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Alerts error: " + ex.Message);
                return;
            }

            if (alerts.Count == 0)
            {
                pnlAlerts.Controls.Add(new Label
                {
                    Text = "No students currently need attention.",
                    ForeColor = Color.Gray,
                    Font = new Font("Segoe UI", 9),
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter
                });
                return;
            }

            int y = 0;
            foreach (var (name, grade, section, reason, dot) in alerts.Take(7))
            {
                var dotLbl = new Label
                {
                    Size = new Size(10, 10),
                    Location = new Point(4, y + 10),
                    BackColor = dot
                };
                var dotPnl = new Panel
                {
                    Size = new Size(10, 10),
                    Location = new Point(4, y + 10),
                    BackColor = dot,
                    Tag = "dot"
                };

                var nameLbl = new Label
                {
                    Text = name,
                    Font = new Font("Segoe UI", 9),
                    ForeColor = Color.FromArgb(30, 30, 30),
                    Location = new Point(20, y + 4),
                    Size = new Size(pnlAlerts.Width - 120, 16),
                    AutoSize = false
                };

                var detailLbl = new Label
                {
                    Text = $"{grade} {section} · {reason}",
                    Font = new Font("Segoe UI", 8),
                    ForeColor = Color.Gray,
                    Location = new Point(20, y + 18),
                    AutoSize = true
                };

                var divider = new Panel
                {
                    Location = new Point(0, y + 34),
                    Size = new Size(pnlAlerts.Width, 1),
                    BackColor = Color.FromArgb(220, 220, 220)
                };

                pnlAlerts.Controls.AddRange(
                    new Control[] { dotPnl, nameLbl, detailLbl, divider });
                y += 36;
            }
        }


        private void LoadTopClasses()
            => LoadClassRankList(pnlTopClasses, ascending: false);

        private void LoadLowClasses()
            => LoadClassRankList(pnlLowClasses, ascending: true);

        private void LoadClassRankList(Panel panel, bool ascending)
        {
            string quarter = cmbQuarterFilter.Text;
            bool filterByQuarter = quarter != "Overall" && !string.IsNullOrEmpty(quarter);
            string quarterWhere = filterByQuarter ? "AND sg.Quarter = @quarter" : "";
            string order = ascending ? "ASC" : "DESC";

            var rows = new List<(string Label, double Avg)>();

            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();
                    string sql = $@"
                        SELECT 
                            CONCAT(s.GradeLevel, ' — ', s.Section) AS ClassLabel,
                            ROUND(AVG(sg.FinalCalculatedGrade), 2)  AS ClassAvg
                        FROM students s
                        INNER JOIN studentgrades sg ON sg.StudentID = s.StudentID
                        WHERE s.Status = 'Active'
                        {quarterWhere}
                        GROUP BY s.GradeLevel, s.Section
                        ORDER BY ClassAvg {order}
                        LIMIT 5";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        if (filterByQuarter)
                            cmd.Parameters.AddWithValue("@quarter",
                                int.Parse(quarter.Replace("Q", "")));

                        using (MySqlDataReader rdr = cmd.ExecuteReader())
                            while (rdr.Read())
                                rows.Add((
                                    rdr.GetString("ClassLabel"),
                                    rdr.IsDBNull(1) ? 0 : rdr.GetDouble("ClassAvg")));
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Class rank error: " + ex.Message);
                return;
            }

            ClearPanelControls(panel);
            int y = 0;

            for (int i = 0; i < rows.Count; i++)
            {
                var (label, avg) = rows[i];
                Color valColor = ascending
                ? Color.FromArgb(255, 120, 120)  
                : Color.FromArgb(180, 240, 140);

                var rankLbl = new Label
                {
                    Text = $"{i + 1}",
                    Font = new Font("Segoe UI", 8),
                    ForeColor = Color.Gray,
                    Location = new Point(0, y + 4),
                    Size = new Size(16, 18),
                    TextAlign = ContentAlignment.MiddleRight
                };

                var classLbl = new Label
                {
                    Text = label,
                    Font = new Font("Segoe UI", 9),
                    ForeColor = Color.FromArgb(30, 30, 30),
                    Location = new Point(22, y + 4),
                    Size = new Size(panel.Width - 80, 18),
                    AutoSize = false
                };

                var avgLbl = new Label
                {
                    Text = $"{avg:F1}%",
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    ForeColor = valColor,
                    Location = new Point(panel.Width - 55, y + 4),
                    Size = new Size(55, 18),
                    TextAlign = ContentAlignment.MiddleRight
                };

                panel.Controls.AddRange(new Control[] { rankLbl, classLbl, avgLbl });
                y += 28;
            }
        }

        private void cmbQuarterFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_initializingFilters) return;
            LoadDashboard();
        }
        private void ClearPanelControls(Panel panel)
        {
            while (panel.Controls.Count > 0)
            {
                Control c = panel.Controls[0];
                panel.Controls.Remove(c);
                c.Dispose(); 
            }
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
    }
}

