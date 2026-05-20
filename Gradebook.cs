using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinalProject
{
    public partial class Gradebook : Form
    {
        private int selectedStudentId = 0;
        private string selectedStudentName = "";
        private DataTable masterRecordTable;

        private bool _loadingClasses = false;

        public Gradebook()
        {
            InitializeComponent();
            cmbAssesment.Items.Clear();
            cmbAssesment.Items.AddRange(new string[] { "Quiz", "Activity", "PT", "Exam" });
            LoadClassSwitcher();     // NEW: load the top switcher dropdown
            LoadStudentList();
            LoadAcademicRecord();
            LoadFilterDropdown();
        }
        private void LoadClassSwitcher()
        {
            _loadingClasses = true;
            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();
                    string sql = @"
                        SELECT tca.AccessID,
                               tca.GradeLevel,
                               tca.Section,
                               s.SubjectID,
                               s.SubjectName,
                               tca.IsActive
                        FROM teacherclassaccess tca
                        INNER JOIN subjects s ON s.SubjectID = tca.SubjectID
                        WHERE tca.UserID = @uid
                        ORDER BY tca.GradeLevel, tca.Section, s.SubjectName";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", CurrentUser.UserID);

                        cmbClassSwitcher.Items.Clear();
                        int activeIndex = 0;
                        int i = 0;

                        using (MySqlDataReader rdr = cmd.ExecuteReader())
                        {
                            while (rdr.Read())
                            {
                                string grade = rdr.GetString("GradeLevel");
                                string section = rdr.GetString("Section");
                                string subject = rdr.GetString("SubjectName");
                                int subID = rdr.GetInt32("SubjectID");
                                int accessID = rdr.GetInt32("AccessID");
                                bool isActive = rdr.GetInt32("IsActive") == 1;

                                string label = $"{grade} — {section} · {subject}";
                                cmbClassSwitcher.Items.Add(
                                    new ClassSwitcherItem(label, accessID, subID,
                                                          grade, section, subject));

                                if (isActive) activeIndex = i;
                                i++;
                            }
                        }

                        if (cmbClassSwitcher.Items.Count > 0)
                            cmbClassSwitcher.SelectedIndex = activeIndex;
                    }
                }

                RefreshCurrentClassLabel();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading class switcher: " + ex.Message);
            }
            finally
            {
                _loadingClasses = false;
            }
        }
        private void LoadStudentList()
        {
            string grade = CurrentUser.ActiveGradeLevel ?? CurrentUser.AdvisoryGrade;
            string section = CurrentUser.ActiveSection ?? CurrentUser.AdvisorySection;

            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT StudentID, LRN, FullName, GradeLevel, Section, Status 
                        FROM Students 
                        WHERE GradeLevel = @Grade AND Section = @Section
                          AND Status = 'Active'
                        ORDER BY FullName";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Grade", grade);
                        cmd.Parameters.AddWithValue("@Section", section);

                        DataTable dt = new DataTable();
                        new MySqlDataAdapter(cmd).Fill(dt);
                        dgvStudents.DataSource = dt;
                    }
                }

                lblSelectedStudent.Text = $"Showing: {grade} — {section}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading students: " + ex.Message);
            }
        }

        private void txtSearchStudent_TextChanged(object sender, EventArgs e)
        {
            string grade = CurrentUser.ActiveGradeLevel ?? CurrentUser.AdvisoryGrade;
            string section = CurrentUser.ActiveSection ?? CurrentUser.AdvisorySection;

            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT StudentID, LRN, FullName, GradeLevel, Section, Status 
                        FROM Students 
                        WHERE (FullName LIKE @Search OR LRN LIKE @Search)
                          AND GradeLevel = @Grade AND Section = @Section
                          AND Status = 'Active'
                        ORDER BY FullName";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Search", "%" + txtSearchStudent.Text + "%");
                        cmd.Parameters.AddWithValue("@Grade", grade);
                        cmd.Parameters.AddWithValue("@Section", section);

                        DataTable dt = new DataTable();
                        new MySqlDataAdapter(cmd).Fill(dt);
                        dgvStudents.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Search error: " + ex.Message);
            }
        }



        private void dgvStudents_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvStudents.Rows[e.RowIndex];
            selectedStudentId = Convert.ToInt32(row.Cells["StudentID"].Value);
            selectedStudentName = row.Cells["FullName"].Value.ToString();
            string lrn = row.Cells["LRN"]?.Value.ToString() ?? "N/A";

            lblSelectedStudent.Text = "Selected: " + selectedStudentName;
            lblLRN.Text = lrn;

            LoadSubjects();
            LoadQuarterAssessments();
            LoadAcademicRecord();
            ApplyRecordFilters();
        }
        private void LoadSubjects()
        {
            string grade = CurrentUser.ActiveGradeLevel ?? CurrentUser.AdvisoryGrade;
            string section = CurrentUser.ActiveSection ?? CurrentUser.AdvisorySection;

            try
            {
                cmbSubject.DataSource = null;
                cmbSubject.Items.Clear();

                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        SELECT DISTINCT tca.SubjectID, s.SubjectName
                        FROM teacherclassaccess tca
                        INNER JOIN subjects s ON s.SubjectID = tca.SubjectID
                        WHERE tca.UserID     = @uid
                          AND tca.GradeLevel = @grade
                          AND tca.Section    = @section
                        ORDER BY s.SubjectName";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", CurrentUser.UserID);
                        cmd.Parameters.AddWithValue("@grade", grade);
                        cmd.Parameters.AddWithValue("@section", section);

                        DataTable dt = new DataTable();
                        new MySqlDataAdapter(cmd).Fill(dt);

                        if (dt.Rows.Count > 0)
                        {
                            cmbSubject.DataSource = dt;
                            cmbSubject.DisplayMember = "SubjectName";
                            cmbSubject.ValueMember = "SubjectID";

                            if (CurrentUser.ActiveSubjectID.HasValue)
                            {
                                foreach (DataRowView drv in dt.DefaultView)
                                {
                                    if (Convert.ToInt32(drv["SubjectID"])
                                        == CurrentUser.ActiveSubjectID.Value)
                                    {
                                        cmbSubject.SelectedValue =
                                            CurrentUser.ActiveSubjectID.Value;
                                        break;
                                    }
                                }
                            }
                        }
                        else
                        {
                            cmbSubject.Text = "No subjects assigned";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading subjects: " + ex.Message);
            }
        }

        private void btnSaveAssessment_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedStudentId == 0)
                {
                    MessageBox.Show("Please select a student from the list first.");
                    return;
                }
                if (cmbSubject.SelectedValue == null || string.IsNullOrWhiteSpace(cmbQuarter.Text) || string.IsNullOrWhiteSpace(cmbAssesment.Text))
                {
                    MessageBox.Show("Please select a subject, quarter, and assessment type.");
                    return;
                }

                double raw = Convert.ToDouble(txtScore.Text);
                double max = Convert.ToDouble(txtMaxScore.Text);

                if (max <= 0)
                {
                    MessageBox.Show("Max score must be greater than zero.");
                    return;
                }

                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        INSERT INTO AssessmentScores 
                        (StudentID, SubjectID, Quarter, AssessmentType, AssesmentName, RawScore, MaxScore) 
                        VALUES (@Student, @Subject, @Quarter, @Type, @Name, @Raw, @Max)";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Student", selectedStudentId);
                        cmd.Parameters.AddWithValue("@Subject", Convert.ToInt32(cmbSubject.SelectedValue));
                        cmd.Parameters.AddWithValue("@Quarter", Convert.ToInt32(cmbQuarter.Text));
                        cmd.Parameters.AddWithValue("@Type", cmbAssesment.Text);
                        cmd.Parameters.AddWithValue("@Name", $"Q{cmbQuarter.Text} {cmbAssesment.Text}");
                        cmd.Parameters.AddWithValue("@Raw", raw);
                        cmd.Parameters.AddWithValue("@Max", max);

                        cmd.ExecuteNonQuery();

                    }
                    UpdateStudentGradeCache(
                    selectedStudentId,
                    Convert.ToInt32(cmbSubject.SelectedValue),
                    Convert.ToInt32(cmbQuarter.Text),
                    conn 
               );
                }
                MessageBox.Show("Assessment added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtScore.Clear();
                txtMaxScore.Clear();

                LoadQuarterAssessments(); 
                LoadAcademicRecord();

            }
            catch (FormatException)
            {
                MessageBox.Show("Please ensure scores are valid numbers.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving assessment: " + ex.Message);
            }
        }
        private void LoadQuarterAssessments()
        {
            if (selectedStudentId == 0 || cmbSubject.SelectedValue == null || string.IsNullOrEmpty(cmbQuarter.Text))
            {
                return;
            }

            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT AssessmentType AS 'Type', RawScore AS 'Score', MaxScore AS 'Max', DateAdded AS 'Date'
                        FROM AssessmentScores 
                        WHERE StudentID = @Student 
                          AND SubjectID = @Subject 
                          AND Quarter = @Quarter
                        ORDER BY DateAdded DESC";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Student", selectedStudentId);
                        cmd.Parameters.AddWithValue("@Subject", Convert.ToInt32(cmbSubject.SelectedValue));
                        cmd.Parameters.AddWithValue("@Quarter", Convert.ToInt32(cmbQuarter.Text));

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dgvData.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading assessments: " + ex.Message);
            }
        }
        private void cmbSubject_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadQuarterAssessments();
        }

        private void cmbQuarter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadQuarterAssessments();
        }
        private void LoadAcademicRecord()
        {
            string grade = CurrentUser.ActiveGradeLevel ?? CurrentUser.AdvisoryGrade;
            string section = CurrentUser.ActiveSection ?? CurrentUser.AdvisorySection;

            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            s.StudentID,
                            s.FullName         AS 'Student Name',
                            su.SubjectName     AS 'Subject',
                            sg.Quarter         AS 'Quarter',
                            sg.QuizAverage     AS 'Quiz %',
                            sg.ActivityAverage AS 'Activity %',
                            sg.PerformanceTaskAverage AS 'PT %',
                            sg.ExamScore       AS 'Exam %',
                            sg.FinalCalculatedGrade   AS 'Final Grade'
                        FROM studentgrades sg
                        INNER JOIN students s  ON sg.StudentID = s.StudentID
                        INNER JOIN subjects su ON sg.SubjectID = su.SubjectID
                        INNER JOIN teacherclassaccess tca 
                            ON tca.SubjectID   = sg.SubjectID
                           AND tca.GradeLevel  = s.GradeLevel
                           AND tca.Section     = s.Section
                           AND tca.UserID      = @uid
                        WHERE s.GradeLevel = @grade
                          AND s.Section    = @section
                          AND s.Status     = 'Active'
                        ORDER BY s.FullName, su.SubjectName, sg.Quarter";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", CurrentUser.UserID);
                        cmd.Parameters.AddWithValue("@grade", grade);
                        cmd.Parameters.AddWithValue("@section", section);

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            DataTable raw = new DataTable();
                            adapter.Fill(raw);

                            masterRecordTable = new DataTable();
                            masterRecordTable.Columns.Add("Student Name", typeof(string));
                            masterRecordTable.Columns.Add("Subject", typeof(string));
                            masterRecordTable.Columns.Add("Quarter", typeof(string));
                            masterRecordTable.Columns.Add("Quiz %", typeof(string));
                            masterRecordTable.Columns.Add("Activity %", typeof(string));
                            masterRecordTable.Columns.Add("PT %", typeof(string));
                            masterRecordTable.Columns.Add("Exam %", typeof(string));
                            masterRecordTable.Columns.Add("Final Grade", typeof(string));

                            foreach (DataRow row in raw.Rows)
                            {
                                int studentId = Convert.ToInt32(row["StudentID"]);
                                int quarter = Convert.ToInt32(row["Quarter"]);
                                double finalGrade = Convert.ToDouble(row["Final Grade"]);

                                double multiplier = frmAttendance.GetAttendanceMultiplier(
                                                           studentId, quarter, conn);
                                double adjustedGrade = Math.Round(finalGrade * multiplier, 2);

                                masterRecordTable.Rows.Add(
                                    row["Student Name"].ToString(),
                                    row["Subject"].ToString(),
                                    "Q" + row["Quarter"].ToString(),
                                    row["Quiz %"].ToString(),
                                    row["Activity %"].ToString(),
                                    row["PT %"].ToString(),
                                    row["Exam %"].ToString(),
                                    adjustedGrade.ToString("F2"));
                            }

                            dgvStudentGrades.DataSource = masterRecordTable;
                            dgvStudentGrades.ReadOnly = true;
                            dgvStudentGrades.AllowUserToAddRows = false;
                            dgvStudentGrades.RowHeadersVisible = false;
                            dgvStudentGrades.AutoSizeColumnsMode =
                                DataGridViewAutoSizeColumnsMode.Fill;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading records: " + ex.Message);
            }
        }

        private void Gradebook_Load(object sender, EventArgs e)
        {

        }

        private void cmbSubFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyRecordFilters();
        }
        private void LoadFilterDropdown()
        {
            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();

                    string grade = CurrentUser.ActiveGradeLevel ?? CurrentUser.AdvisoryGrade;
                    string query = @"
                        SELECT DISTINCT s.SubjectName 
                        FROM subjects s
                        INNER JOIN teacherclassaccess tca ON tca.SubjectID = s.SubjectID
                        WHERE tca.UserID = @uid AND tca.GradeLevel = @grade
                        ORDER BY s.SubjectName";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", CurrentUser.UserID);
                        cmd.Parameters.AddWithValue("@grade", grade);

                        cmbSubFilter.Items.Clear();
                        cmbSubFilter.Items.Add("All Subjects");

                        using (MySqlDataReader rdr = cmd.ExecuteReader())
                            while (rdr.Read())
                                cmbSubFilter.Items.Add(rdr["SubjectName"].ToString());

                        cmbSubFilter.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
        }
        private void ApplyRecordFilters()
        {
            if (masterRecordTable == null) return;

            var activeFilters = new List<string>();

            if (!string.IsNullOrEmpty(selectedStudentName))
            {
                string safeName = selectedStudentName.Replace("'", "''");
                activeFilters.Add($"[Student Name] = '{safeName}'");
            }
            if (cmbSubFilter.Text != "All Subjects" && !string.IsNullOrEmpty(cmbSubFilter.Text))
                activeFilters.Add($"[Subject] = '{cmbSubFilter.Text}'");
            if (cmbQuarterFilter.Text != "All Quarters" && !string.IsNullOrEmpty(cmbQuarterFilter.Text))
            {
                string qVal = cmbQuarterFilter.Text.StartsWith("Q")
                              ? cmbQuarterFilter.Text
                              : "Q" + cmbQuarterFilter.Text;
                activeFilters.Add($"[Quarter] = '{qVal}'");
            }
            masterRecordTable.DefaultView.RowFilter = activeFilters.Count > 0
                ? string.Join(" AND ", activeFilters) : "";
        }
        private void cmbQuarterFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyRecordFilters();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            selectedStudentId = 0;
            selectedStudentName = "";
            lblSelectedStudent.Text = $"Showing: {CurrentUser.ActiveGradeLevel} — " +
                                       $"{CurrentUser.ActiveSection}";
            ApplyRecordFilters();
        }


        private void UpdateStudentGradeCache(int studentId, int subjectId, int quarter, MySqlConnection conn)
        {
            string scoreQuery = @"
        SELECT AssessmentType, RawScore, MaxScore 
        FROM assessmentscores 
        WHERE StudentID = @StudentID AND SubjectID = @SubjectID AND Quarter = @Quarter";

            double quizRaw = 0, quizMax = 0, actRaw = 0, actMax = 0;
            double ptRaw = 0, ptMax = 0, examRaw = 0, examMax = 0;

            using (MySqlCommand cmd = new MySqlCommand(scoreQuery, conn))
            {
                cmd.Parameters.AddWithValue("@StudentID", studentId);
                cmd.Parameters.AddWithValue("@SubjectID", subjectId);
                cmd.Parameters.AddWithValue("@Quarter", quarter);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        double raw = Convert.ToDouble(reader["RawScore"]);
                        double max = Convert.ToDouble(reader["MaxScore"]);
                        switch (reader["AssessmentType"].ToString())
                        {
                            case "Quiz": quizRaw += raw; quizMax += max; break;
                            case "Activity": actRaw += raw; actMax += max; break;
                            case "PT": ptRaw += raw; ptMax += max; break;
                            case "Exam": examRaw += raw; examMax += max; break;
                        }
                    }
                }
            }

            double qW = 0.20, aW = 0.20, ptW = 0.20, eW = 0.40;
            string weightQuery = @"
        SELECT QuizWeight, ActivityWeight, PTWeight, ExamWeight 
        FROM SubjectGradingWeights WHERE SubjectID = @SubjectID";

            using (MySqlCommand cmd = new MySqlCommand(weightQuery, conn))
            {
                cmd.Parameters.AddWithValue("@SubjectID", subjectId);
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        qW = Convert.ToDouble(reader["QuizWeight"]);
                        aW = Convert.ToDouble(reader["ActivityWeight"]);
                        ptW = Convert.ToDouble(reader["PTWeight"]);
                        eW = Convert.ToDouble(reader["ExamWeight"]);
                    }
                }
            }

            double quizAvg = quizMax > 0 ? (quizRaw / quizMax) * 100 : 0;
            double actAvg = actMax > 0 ? (actRaw / actMax) * 100 : 0;
            double ptAvg = ptMax > 0 ? (ptRaw / ptMax) * 100 : 0;
            double examAvg = examMax > 0 ? (examRaw / examMax) * 100 : 0;
            double final = (quizAvg * qW) + (actAvg * aW) + (ptAvg * ptW) + (examAvg * eW);

            string upsertQuery = @"
        INSERT INTO studentgrades 
            (StudentID, SubjectID, Quarter, QuizAverage, ActivityAverage, PerformanceTaskAverage, ExamScore, FinalCalculatedGrade)
        VALUES 
            (@StudentID, @SubjectID, @Quarter, @Quiz, @Activity, @PT, @Exam, @Final)
        ON DUPLICATE KEY UPDATE
            QuizAverage             = @Quiz,
            ActivityAverage         = @Activity,
            PerformanceTaskAverage  = @PT,
            ExamScore               = @Exam,
            FinalCalculatedGrade    = @Final";

            using (MySqlCommand cmd = new MySqlCommand(upsertQuery, conn))
            {
                cmd.Parameters.AddWithValue("@StudentID", studentId);
                cmd.Parameters.AddWithValue("@SubjectID", subjectId);
                cmd.Parameters.AddWithValue("@Quarter", quarter);
                cmd.Parameters.AddWithValue("@Quiz", Math.Round(quizAvg, 2));
                cmd.Parameters.AddWithValue("@Activity", Math.Round(actAvg, 2));
                cmd.Parameters.AddWithValue("@PT", Math.Round(ptAvg, 2));
                cmd.Parameters.AddWithValue("@Exam", Math.Round(examAvg, 2));
                cmd.Parameters.AddWithValue("@Final", Math.Round(final, 2));
                cmd.ExecuteNonQuery();
            }
        }

        private void btnExportCSV_Click(object sender, EventArgs e)
        {
            if (masterRecordTable == null || masterRecordTable.DefaultView.Count == 0)
            {
                MessageBox.Show("No records to export.", "Empty", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV File (*.csv)|*.csv";
            sfd.FileName = $"ClassRecord_{DateTime.Now:yyyyMMdd_HHmm}.csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                StringBuilder sb = new StringBuilder();

                sb.AppendLine(string.Join(",", masterRecordTable.Columns
                    .Cast<DataColumn>().Select(c => c.ColumnName)));

                foreach (DataRowView row in masterRecordTable.DefaultView)
                {
                    sb.AppendLine(string.Join(",", row.Row.ItemArray
                        .Select(v => $"\"{v}\"")));
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                MessageBox.Show("Exported successfully!", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }



        private class ClassSwitcherItem
        {
            public int AccessID { get; }
            public int SubjectID { get; }
            public string GradeLevel { get; }
            public string Section { get; }
            public string SubjectName { get; }
            private readonly string _label;

            public ClassSwitcherItem(string label, int accessID, int subjectID,
                                     string grade, string section, string subjectName)
            {
                _label = label;
                AccessID = accessID;
                SubjectID = subjectID;
                GradeLevel = grade;
                Section = section;
                SubjectName = subjectName;
            }
            public override string ToString() => _label;
        }
      

        private void cmbClassSwitcher_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_loadingClasses) return;
            if (cmbClassSwitcher.SelectedItem is not ClassSwitcherItem item) return;

            if (CurrentUser.ActiveAccessID == item.AccessID) return;

            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();
                    using (MySqlTransaction tx = conn.BeginTransaction())
                    {
                        try
                        {
                            var clearCmd = new MySqlCommand(@"
                                UPDATE teacherclassaccess 
                                SET IsActive = 0 WHERE UserID = @uid", conn, tx);
                            clearCmd.Parameters.AddWithValue("@uid", CurrentUser.UserID);
                            clearCmd.ExecuteNonQuery();

                            var activateCmd = new MySqlCommand(@"
                                UPDATE teacherclassaccess 
                                SET IsActive = 1 
                                WHERE AccessID = @aid AND UserID = @uid", conn, tx);
                            activateCmd.Parameters.AddWithValue("@aid", item.AccessID);
                            activateCmd.Parameters.AddWithValue("@uid", CurrentUser.UserID);
                            activateCmd.ExecuteNonQuery();

                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }

                CurrentUser.ActiveAccessID = item.AccessID;
                CurrentUser.ActiveGradeLevel = item.GradeLevel;
                CurrentUser.ActiveSection = item.Section;
                CurrentUser.ActiveSubjectID = item.SubjectID;
                CurrentUser.ActiveSubjectName = item.SubjectName;

                RefreshCurrentClassLabel();
                ResetStudentSelection();
                LoadStudentList();
                LoadAcademicRecord();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error switching class:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshCurrentClassLabel()
        {
            lblCurrentClass.Text = CurrentUser.ActiveSubjectID.HasValue
                ? $"Grading: {CurrentUser.ActiveGradeLevel} — " +
                  $"{CurrentUser.ActiveSection} — {CurrentUser.ActiveSubjectName}"
                : "No active class selected. Pick one above.";
        }

        private void ResetStudentSelection()
        {
            selectedStudentId = 0;
            selectedStudentName = "";
            lblSelectedStudent.Text = $"Showing: {CurrentUser.ActiveGradeLevel} — " +
                                       $"{CurrentUser.ActiveSection}";
            lblLRN.Text = "";
            cmbSubject.DataSource = null;
            cmbSubject.Items.Clear();
            dgvData.DataSource = null;
        }

    }
}
