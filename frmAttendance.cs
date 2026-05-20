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
    public partial class frmAttendance : Form
    {
        public frmAttendance()
        {
            InitializeComponent();
            dtpDate.Value = DateTime.Today;
            cmbQuarter.Items.AddRange(new string[] { "1", "2", "3", "4" });
            cmbQuarter.SelectedIndex = 0;
            cmbSummaryQuarter.Items.Add("All Quarters");
            cmbSummaryQuarter.Items.AddRange(new string[] { "1", "2", "3", "4" });
            cmbSummaryQuarter.SelectedIndex = 0;
            SetupAttendanceGrid();  
            LoadAttendanceGrid();
            LoadAttendanceSummary();
        }

        private void splitContainer1_SplitterMoved(object sender, SplitterEventArgs e)
        {

        }

        private void SetupAttendanceGrid()
        {
            dgvAttendance.Columns.Clear();
            dgvAttendance.AutoGenerateColumns = false;

            dgvAttendance.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "StudentID",
                HeaderText = "ID",
                Visible = false
            });
            dgvAttendance.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "FullName",
                HeaderText = "Student Name",
                Width = 200,
                ReadOnly = true
            });

            var statusCol = new DataGridViewComboBoxColumn();
            statusCol.Name = "Status";
            statusCol.HeaderText = "Status";
            statusCol.Width = 100;
            statusCol.Items.AddRange("Present", "Absent", "Late");
            dgvAttendance.Columns.Add(statusCol);

            dgvAttendance.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Remarks",
                HeaderText = "Remarks",
                Width = 150
            });
        }

        private void LoadAttendanceGrid()
        {

            if (dgvAttendance.Columns.Count == 0) return;

            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();

                    string query = @"
                    SELECT 
                        s.StudentID,
                        s.FullName,
                        IFNULL(a.Status, 'Present') AS Status,
                        IFNULL(a.Remarks, '') AS Remarks
                    FROM students s
                    LEFT JOIN attendance a 
                        ON s.StudentID = a.StudentID 
                        AND a.Date = @Date
                    WHERE s.GradeLevel = @Grade AND s.Section = @Section
                    ORDER BY s.FullName";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Date", dtpDate.Value.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@Grade", CurrentUser.AdvisoryGrade);
                        cmd.Parameters.AddWithValue("@Section", CurrentUser.AdvisorySection);

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            dgvAttendance.Rows.Clear();
                            foreach (DataRow row in dt.Rows)
                            {
                                dgvAttendance.Rows.Add(
                                    row["StudentID"].ToString(),
                                    row["FullName"].ToString(),
                                    row["Status"].ToString(),
                                    row["Remarks"].ToString()
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading attendance: " + ex.Message);
            }
        }

        private void btnSaveAttendance_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();

                    foreach (DataGridViewRow row in dgvAttendance.Rows)
                    {
                        if (row.IsNewRow) continue;

                        int studentId = Convert.ToInt32(row.Cells["StudentID"].Value);
                        string status = row.Cells["Status"].Value?.ToString() ?? "Present";
                        string remarks = row.Cells["Remarks"].Value?.ToString() ?? "";
                        int quarter = Convert.ToInt32(cmbQuarter.Text);

                        string query = @"
                        INSERT INTO attendance (StudentID, Date, Status, Quarter, Remarks)
                        VALUES (@StudentID, @Date, @Status, @Quarter, @Remarks)
                        ON DUPLICATE KEY UPDATE 
                            Status = @Status, 
                            Quarter = @Quarter,
                            Remarks = @Remarks";

                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@StudentID", studentId);
                            cmd.Parameters.AddWithValue("@Date", dtpDate.Value.ToString("yyyy-MM-dd"));
                            cmd.Parameters.AddWithValue("@Status", status);
                            cmd.Parameters.AddWithValue("@Quarter", quarter);
                            cmd.Parameters.AddWithValue("@Remarks", remarks);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                MessageBox.Show("Attendance saved!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAttendanceSummary();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving attendance: " + ex.Message);
            }
        }

        private void LoadAttendanceSummary()
        {
            if (dgvSummary == null || !dgvSummary.IsHandleCreated) return;

            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();

                    string quarterFilter = cmbSummaryQuarter.Text == "All Quarters"
                        ? "" : "AND a.Quarter = @Quarter";

                    string query = $@"
                    SELECT 
                        s.FullName AS 'Student Name',
                        COUNT(a.AttendanceID) AS 'Total Days',
                        SUM(CASE WHEN a.Status = 'Present' THEN 1 ELSE 0 END) AS 'Present',
                        SUM(CASE WHEN a.Status = 'Absent'  THEN 1 ELSE 0 END) AS 'Absent',
                        SUM(CASE WHEN a.Status = 'Late'    THEN 1 ELSE 0 END) AS 'Late',
                        CONCAT(
                            ROUND(
                                (SUM(CASE WHEN a.Status = 'Present' THEN 1 ELSE 0 END) * 100.0)
                                / NULLIF(COUNT(a.AttendanceID), 0), 1
                            ), '%'
                        ) AS 'Attendance Rate'
                    FROM students s
                    LEFT JOIN attendance a ON s.StudentID = a.StudentID {quarterFilter}
                    WHERE s.GradeLevel = @Grade AND s.Section = @Section
                    GROUP BY s.StudentID, s.FullName
                    ORDER BY s.FullName";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        if (cmbSummaryQuarter.Text != "All Quarters")
                            cmd.Parameters.AddWithValue("@Quarter", cmbSummaryQuarter.Text);
                        cmd.Parameters.AddWithValue("@Grade", CurrentUser.AdvisoryGrade);
                        cmd.Parameters.AddWithValue("@Section", CurrentUser.AdvisorySection);

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dgvSummary.DataSource = null;      
                            dgvSummary.Columns.Clear();        
                            dgvSummary.AutoGenerateColumns = true;
                            dgvSummary.DataSource = dt;
                            dgvSummary.ReadOnly = true;
                            dgvSummary.AllowUserToAddRows = false;
                            dgvSummary.RowHeadersVisible = false;
                            dgvSummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading summary: " + ex.Message);
            }
        }

        public static double GetAttendanceMultiplier(int studentId, int quarter, MySqlConnection conn)
        {
            string weightQuery = "SELECT ConfigValue FROM systemconfig WHERE ConfigKey = 'AttendanceWeight'";
            double weight = 0.05;
            using (MySqlCommand wCmd = new MySqlCommand(weightQuery, conn))
            {
                var result = wCmd.ExecuteScalar();
                if (result != null) weight = Convert.ToDouble(result);
            }

            string query = @"
            SELECT 
                COUNT(*) AS Total,
                SUM(CASE WHEN Status = 'Present' THEN 1 ELSE 0 END) AS Present
            FROM attendance
            WHERE StudentID = @ID AND Quarter = @Quarter";

            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ID", studentId);
                cmd.Parameters.AddWithValue("@Quarter", quarter);
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        double total = Convert.ToDouble(reader["Total"]);
                        double present = Convert.ToDouble(reader["Present"]);
                        if (total == 0) return 1.0; // No records yet, no penalty
                        double rate = present / total;
                        return 1.0 + ((rate - 1.0) * weight);
                    }
                }
            }
            return 1.0;
        }

        private void dtpDate_ValueChanged(object sender, EventArgs e) => LoadAttendanceGrid();
        private void cmbSummaryQuarter_SelectedIndexChanged(object sender, EventArgs e) => LoadAttendanceSummary();

        private void chkMarkPresent_CheckedChanged(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dgvAttendance.Rows)
            {
                if (!row.IsNewRow)
                    row.Cells["Status"].Value = "Present";
            }
        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnExportAttendance_Click(object sender, EventArgs e)
        {
            if (dgvSummary.Rows.Count == 0 || dgvSummary.DataSource == null)
            {
                MessageBox.Show("No attendance data to export.",
                    "Empty", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV File (*.csv)|*.csv";
            sfd.FileName = $"Attendance_{CurrentUser.AdvisoryGrade}_" +
                           $"{CurrentUser.AdvisorySection}_" +
                           $"{cmbSummaryQuarter.Text.Replace(" ", "")}_{DateTime.Now:yyyyMMdd}.csv";

            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                StringBuilder sb = new StringBuilder();

                // Header
                var headers = dgvSummary.Columns
                    .Cast<DataGridViewColumn>()
                    .Select(c => $"\"{c.HeaderText}\"");
                sb.AppendLine(string.Join(",", headers));

                // Rows
                foreach (DataGridViewRow row in dgvSummary.Rows)
                {
                    if (row.IsNewRow) continue;
                    var cells = row.Cells
                        .Cast<DataGridViewCell>()
                        .Select(c => $"\"{c.Value}\"");
                    sb.AppendLine(string.Join(",", cells));
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                MessageBox.Show("Attendance exported successfully!",
                    "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Export failed: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLoadAttendance_Click(object sender, EventArgs e)
        {
            LoadAttendanceGrid();
        }

        private void cmbQuarter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadAttendanceGrid();
        }
    }
}
