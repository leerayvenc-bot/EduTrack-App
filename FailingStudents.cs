
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace FinalProject
{
    public partial class FailingStudents : Form
    {
        public FailingStudents()
        {
            InitializeComponent();
            if (!string.IsNullOrEmpty(CurrentUser.AdvisoryGrade) && !string.IsNullOrEmpty(CurrentUser.AdvisorySection))
            {
                lblAdvisoryInfo.Text = $"Advisory: {CurrentUser.AdvisoryGrade} - {CurrentUser.AdvisorySection}";
            }
            else
            {
                lblAdvisoryInfo.Text = "No Advisory Assigned";
                btnGenerate.Enabled = false;
            }

            cmbQuarter.Items.Clear();
            cmbQuarter.Items.AddRange(new string[] { "Overall", "Quarter 1", "Quarter 2", "Quarter 3", "Quarter 4" });
            cmbQuarter.SelectedIndex = 0;
        }

        private void FailingStudents_Load(object sender, EventArgs e)
        {

        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            int selectedQuarter = 0;
            if (cmbQuarter.Text == "Quarter 1") selectedQuarter = 1;
            else if (cmbQuarter.Text == "Quarter 2") selectedQuarter = 2;
            else if (cmbQuarter.Text == "Quarter 3") selectedQuarter = 3;
            else if (cmbQuarter.Text == "Quarter 4") selectedQuarter = 4;

            Dictionary<int, StudentAverage> studentLedger = new Dictionary<int, StudentAverage>();

            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            st.StudentID, st.FullName, st.GradeLevel, st.Section, su.SubjectName,
                            IFNULL((SUM(CASE WHEN a.AssessmentType = 'Quiz' THEN a.RawScore ELSE 0 END) / NULLIF(SUM(CASE WHEN a.AssessmentType = 'Quiz' THEN a.MaxScore ELSE 0 END), 0)) * 100, 0) AS 'QuizAvg',
                            IFNULL((SUM(CASE WHEN a.AssessmentType = 'Activity' THEN a.RawScore ELSE 0 END) / NULLIF(SUM(CASE WHEN a.AssessmentType = 'Activity' THEN a.MaxScore ELSE 0 END), 0)) * 100, 0) AS 'ActivityAvg',
                            IFNULL((SUM(CASE WHEN a.AssessmentType = 'PT' THEN a.RawScore ELSE 0 END) / NULLIF(SUM(CASE WHEN a.AssessmentType = 'PT' THEN a.MaxScore ELSE 0 END), 0)) * 100, 0) AS 'PTAvg',
                            IFNULL((SUM(CASE WHEN a.AssessmentType = 'Exam' THEN a.RawScore ELSE 0 END) / NULLIF(SUM(CASE WHEN a.AssessmentType = 'Exam' THEN a.MaxScore ELSE 0 END), 0)) * 100, 0) AS 'ExamAvg'
                        FROM Students st
                        INNER JOIN GradeLevelSubjects gls ON st.GradeLevel = gls.GradeLevel
                        INNER JOIN Subjects su ON gls.SubjectID = su.SubjectID
                        LEFT JOIN AssessmentScores a ON st.StudentID = a.StudentID AND su.SubjectID = a.SubjectID 
                            AND (@Quarter = 0 OR a.Quarter = @Quarter)
                        WHERE st.GradeLevel = @Grade AND st.Section = @Section
                        GROUP BY st.StudentID, st.FullName, st.GradeLevel, st.Section, su.SubjectName";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Quarter", selectedQuarter);
                        cmd.Parameters.AddWithValue("@Grade", CurrentUser.AdvisoryGrade);
                        cmd.Parameters.AddWithValue("@Section", CurrentUser.AdvisorySection);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int id = Convert.ToInt32(reader["StudentID"]);

                                if (!studentLedger.ContainsKey(id))
                                {
                                    studentLedger[id] = new StudentAverage
                                    {
                                        StudentID = id,
                                        Name = reader["FullName"].ToString(),
                                        GradeLevel = reader["GradeLevel"].ToString(),
                                        Section = reader["Section"].ToString()
                                    };
                                }

                                double quiz = Convert.ToDouble(reader["QuizAvg"]);
                                double act = Convert.ToDouble(reader["ActivityAvg"]);
                                double pt = Convert.ToDouble(reader["PTAvg"]);
                                double exam = Convert.ToDouble(reader["ExamAvg"]);
                                double subjectFinal = 0;

                                if (act > 0)
                                {
                                    subjectFinal = (quiz * 0.20) + (act * 0.20) + (pt * 0.20) + (exam * 0.40);
                                }
                                else if (quiz > 0 || pt > 0 || exam > 0)
                                {
                                    subjectFinal = (quiz * 0.30) + (pt * 0.30) + (exam * 0.40);
                                }

                                if (subjectFinal > 0)
                                {
                                    studentLedger[id].TotalSubjectGrades += subjectFinal;
                                    studentLedger[id].SubjectCount++;
                                }
                            }
                        }
                    }
                }

                var failingList = studentLedger.Values
                    .Where(s => s.GeneralAverage > 0 && s.GeneralAverage < 75)
                    .OrderBy(s => s.Name) 
                    .ToList();

                DataTable dt = new DataTable();
                dt.Columns.Add("Student Name", typeof(string));
                dt.Columns.Add("General Average", typeof(string));
                dt.Columns.Add("Remarks", typeof(string)); 

                foreach (var student in failingList)
                {
                    dt.Rows.Add(student.Name, $"{student.GeneralAverage:F2}", "FAILED");
                }

                dgvFailing.DataSource = dt;

                if (failingList.Count == 0)
                {
                    MessageBox.Show("Great news! No students are currently failing in this criteria.", "No Failing Students", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating report: " + ex.Message);
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (dgvFailing.Rows.Count == 0 || dgvFailing.DataSource == null)
            {
                MessageBox.Show("Please generate the report first.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV Excel File (*.csv)|*.csv";

            string cleanGrade = CurrentUser.AdvisoryGrade.Replace(" ", "");
            string cleanSection = CurrentUser.AdvisorySection.Replace(" ", "");
            sfd.FileName = $"FailingStudents_{cleanGrade}_{cleanSection}_{cmbQuarter.Text}.csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamWriter sw = new StreamWriter(sfd.FileName))
                    {
                        sw.WriteLine("Student Name,General Average,Remarks");

                        foreach (DataGridViewRow row in dgvFailing.Rows)
                        {
                            if (row.IsNewRow) continue;

                            string name = row.Cells[0].Value.ToString().Replace(",", "");
                            string average = row.Cells[1].Value.ToString();
                            string remarks = row.Cells[2].Value.ToString();

                            sw.WriteLine($"{name},{average},{remarks}");
                        }
                    }
                    MessageBox.Show("Failing report successfully exported!", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error saving file: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
    
}
