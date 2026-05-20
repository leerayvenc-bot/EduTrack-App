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
    public partial class LessonManager : Form
    {
        private int selectedLessonId = 0;
        private string selectedFileName = "";
        private DataTable masterLessonTable;
        public LessonManager()
        {

            InitializeComponent();
            LoadFilterDropdowns();
            LoadLessons();
        }
        private void LoadFilterDropdowns()
        {
            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new string[] { "All Statuses", "Ongoing", "Completed" });
            cmbStatus.SelectedIndex = 0;

            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();

                    string subjectQuery = @"
                        SELECT DISTINCT s.SubjectName 
                        FROM TeacherClassAccess tca
                        INNER JOIN subjects s ON tca.SubjectID = s.SubjectID
                        WHERE tca.UserID = @UserID
                        ORDER BY s.SubjectName";

                    using (MySqlCommand cmd = new MySqlCommand(subjectQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", CurrentUser.UserID);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            cmbSubject.Items.Clear();
                            cmbSubject.Items.Add("All Subjects");
                            while (reader.Read())
                                cmbSubject.Items.Add(reader["SubjectName"].ToString());
                            cmbSubject.SelectedIndex = 0;
                        }
                    }

                    cmbGrade.Items.Clear();
                    cmbGrade.Items.Add("All Grades");
                    string[] grades = { "Grade 1", "Grade 2", "Grade 3",
                                        "Grade 4", "Grade 5", "Grade 6" };
                    cmbGrade.Items.AddRange(grades);
                    cmbGrade.SelectedIndex = 0;

                    cmbUploadGrade.Items.Clear();
                    cmbUploadGrade.Items.Add("-- Select Grade --");

                    string gradeQuery = @"
                        SELECT DISTINCT GradeLevel 
                        FROM teacherclassaccess 
                        WHERE UserID = @uid 
                        ORDER BY GradeLevel";

                    using (MySqlCommand gradeCmd = new MySqlCommand(gradeQuery, conn))
                    {
                        gradeCmd.Parameters.AddWithValue("@uid", CurrentUser.UserID);
                        using (MySqlDataReader gradeReader = gradeCmd.ExecuteReader())
                            while (gradeReader.Read())
                                cmbUploadGrade.Items.Add(gradeReader.GetString("GradeLevel"));
                    }
                    cmbUploadGrade.SelectedIndex = 0;

                    cmbUploadSubject.Items.Clear();
                    cmbUploadSubject.Items.Add("-- Select Subject --");
                    cmbUploadSubject.SelectedIndex = 0;
                    cmbUploadSubject.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Dropdown error: " + ex.Message);
            }
        }
        private void LoadLessons()
        {
            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            l.LessonID,
                            l.GradeLevel      AS 'Grade',
                            s.SubjectName     AS 'Subject',
                            l.FileName        AS 'File Name',
                            l.FileSize        AS 'Size',
                            l.Status,
                            DATE_FORMAT(l.UploadedAt, '%b %d, %Y') AS 'Uploaded'
                        FROM lessons l
                        INNER JOIN subjects s ON l.SubjectID = s.SubjectID
                        WHERE l.UserID = @UserID
                        ORDER BY l.UploadedAt DESC";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", CurrentUser.UserID);

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            masterLessonTable = new DataTable();
                            adapter.Fill(masterLessonTable);
                            dgvLessons.DataSource = masterLessonTable;

                            if (dgvLessons.Columns["LessonID"] != null)
                                dgvLessons.Columns["LessonID"].Visible = false;

                            dgvLessons.ReadOnly = true;
                            dgvLessons.AllowUserToAddRows = false;
                            dgvLessons.RowHeadersVisible = false;
                            dgvLessons.SelectionMode =
                                DataGridViewSelectionMode.FullRowSelect;
                            dgvLessons.AutoSizeColumnsMode =
                                DataGridViewAutoSizeColumnsMode.Fill;
                        }
                    }
                }

                ApplyLessonFilters();
                ClearPreview();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading lessons: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyLessonFilters()
        {
            if (masterLessonTable == null) return;

            List<string> filters = new List<string>();

            if (!string.IsNullOrWhiteSpace(txtSearchLesson.Text))
            {
                string safe = txtSearchLesson.Text.Replace("'", "''");
                filters.Add($"[File Name] LIKE '%{safe}%'");
            }

            if (cmbSubject.Text != "All Subjects" && !string.IsNullOrEmpty(cmbSubject.Text))
                filters.Add($"[Subject] = '{cmbSubject.Text}'");

            if (cmbGrade.Text != "All Grades" && !string.IsNullOrEmpty(cmbGrade.Text))
                filters.Add($"[Grade] = '{cmbGrade.Text}'");

            if (cmbStatus.Text != "All Statuses" && !string.IsNullOrEmpty(cmbStatus.Text))
                filters.Add($"[Status] = '{cmbStatus.Text}'");

            masterLessonTable.DefaultView.RowFilter = filters.Count > 0
                ? string.Join(" AND ", filters)
                : "";
        }
        private void txtSearchLesson_TextChanged(object sender, EventArgs e)
        {
            ApplyLessonFilters();
        }

        private void cmbFilterSubject_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyLessonFilters();
        }

        private void cmbFilterStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyLessonFilters();
        }
        private void LessonManager_Load(object sender, EventArgs e)
        {

        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbUploadGrade.SelectedIndex <= 0 ||
                cmbUploadSubject.SelectedIndex <= 0)
            {
                MessageBox.Show("Please select a grade level and subject first.",
                    "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Select a Lesson Plan PDF";
            ofd.Filter = "PDF Files (*.pdf)|*.pdf";

            if (ofd.ShowDialog() != DialogResult.OK) return;

            string filePath = ofd.FileName;
            string fileName = Path.GetFileName(filePath);
            long fileSize = new FileInfo(filePath).Length;

            if (fileSize > 10 * 1024 * 1024)
            {
                MessageBox.Show("File is too large. Please keep PDFs under 10MB.",
                    "File Too Large", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string fileSizeLabel = fileSize >= 1024 * 1024
                ? $"{fileSize / (1024.0 * 1024.0):F1} MB"
                : $"{fileSize / 1024.0:F0} KB";

            try
            {
                byte[] fileBytes = File.ReadAllBytes(filePath);

                int subjectId = GetSubjectId(cmbUploadSubject.Text);
                if (subjectId == 0)
                {
                    MessageBox.Show("Could not find subject in database.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        INSERT INTO lessons 
                            (UserID, GradeLevel, SubjectID, FileName, 
                             FileData, FileSize, Status)
                        VALUES 
                            (@UserID, @Grade, @SubjectID, @FileName, 
                             @FileData, @FileSize, 'Ongoing')";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", CurrentUser.UserID);
                        cmd.Parameters.AddWithValue("@Grade", cmbUploadGrade.Text);
                        cmd.Parameters.AddWithValue("@SubjectID", subjectId);
                        cmd.Parameters.AddWithValue("@FileName", fileName);
                        cmd.Parameters.AddWithValue("@FileData", fileBytes);
                        cmd.Parameters.AddWithValue("@FileSize", fileSizeLabel);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show($"'{fileName}' uploaded successfully!",
                    "Upload Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadLessons();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Upload failed: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbGrade_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyLessonFilters();
        }

        private void cmbUploadGrade_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbUploadSubject.Items.Clear();
            cmbUploadSubject.Items.Add("-- Select Subject --");
            cmbUploadSubject.SelectedIndex = 0;
            cmbUploadSubject.Enabled = false;

            if (cmbUploadGrade.SelectedIndex <= 0) return;

            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        SELECT DISTINCT s.SubjectName
                        FROM TeacherClassAccess tca
                        INNER JOIN subjects s ON tca.SubjectID = s.SubjectID
                        WHERE tca.UserID = @UserID AND tca.GradeLevel = @Grade
                        ORDER BY s.SubjectName";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", CurrentUser.UserID);
                        cmd.Parameters.AddWithValue("@Grade", cmbUploadGrade.Text);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                                cmbUploadSubject.Items.Add(
                                    reader["SubjectName"].ToString());
                        }
                    }
                }
                cmbUploadSubject.Enabled = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Subject load error: " + ex.Message);
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            if (selectedLessonId == 0)
            {
                MessageBox.Show("Please select a lesson from the list first.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                byte[] pdfData = GetPdfBytes(selectedLessonId);
                if (pdfData == null || pdfData.Length == 0)
                {
                    MessageBox.Show("No PDF found for this lesson.",
                        "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string tempPath = Path.Combine(
                    Path.GetTempPath(), selectedFileName);

                File.WriteAllBytes(tempPath, pdfData);

                System.Diagnostics.Process.Start(
                    new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = tempPath,
                        UseShellExecute = true
                    });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening PDF: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDownload_Click(object sender, EventArgs e)
        {
            if (selectedLessonId == 0)
            {
                MessageBox.Show("Please select a lesson first.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Title = "Save Lesson Plan PDF";
            sfd.Filter = "PDF Files (*.pdf)|*.pdf";
            sfd.FileName = selectedFileName;

            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                byte[] pdfData = GetPdfBytes(selectedLessonId);
                File.WriteAllBytes(sfd.FileName, pdfData);

                MessageBox.Show("PDF saved successfully!",
                    "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving PDF: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMarkComplete_Click(object sender, EventArgs e)
        {
            if (selectedLessonId == 0)
            {
                MessageBox.Show("Please select a lesson first.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        UPDATE lessons SET Status = 
                            CASE WHEN Status = 'Ongoing' 
                                 THEN 'Completed' 
                                 ELSE 'Ongoing' END
                        WHERE LessonID = @ID";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", selectedLessonId);
                        cmd.ExecuteNonQuery();
                    }
                }

                LoadLessons();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating status: " + ex.Message);
            }
        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            if (selectedLessonId == 0)
            {
                MessageBox.Show("Please select a lesson to delete.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show(
                    $"Permanently delete '{selectedFileName}'?\n\n" +
                    "The PDF will be removed from the database.",
                    "Confirm Deletion",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) != DialogResult.Yes) return;

            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();
                    string query = "DELETE FROM lessons WHERE LessonID = @ID";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", selectedLessonId);
                        cmd.ExecuteNonQuery();
                    }
                }

                selectedLessonId = 0;
                selectedFileName = "";
                LoadLessons();
                ClearPreview();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting lesson: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvLessons_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvLessons.Rows[e.RowIndex];
            selectedLessonId = Convert.ToInt32(row.Cells["LessonID"].Value);
            selectedFileName = row.Cells["File Name"].Value?.ToString() ?? "";

            lblPreviewName.Text = selectedFileName;
            lblPreviewGrade.Text = row.Cells["Grade"].Value?.ToString() ?? "";
            lblPreviewSubject.Text = row.Cells["Subject"].Value?.ToString() ?? "";
            lblPreviewStatus.Text = row.Cells["Status"].Value?.ToString() ?? "";
            lblPreviewSize.Text = row.Cells["Size"].Value?.ToString() ?? "";
            lblPreviewDate.Text = row.Cells["Uploaded"].Value?.ToString() ?? "";

            btnView.Enabled = true;
            btnDownload.Enabled = true;
            btnMarkComplete.Enabled = true;
            btnDelete.Enabled = true;

            btnMarkComplete.Text = row.Cells["Status"].Value?.ToString() == "Ongoing"
                ? "Mark as Complete"
                : "Mark as Ongoing";
        }
        private byte[] GetPdfBytes(int lessonId)
        {
            using (MySqlConnection conn = DatabaseConfig.GetConnection())
            {
                conn.Open();
                string query = "SELECT FileData FROM lessons WHERE LessonID = @ID";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ID", lessonId);
                    object result = cmd.ExecuteScalar();
                    return result != DBNull.Value ? (byte[])result : null;
                }
            }
        }

        private int GetSubjectId(string subjectName)
        {
            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT SubjectID FROM subjects WHERE SubjectName = @Name";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", subjectName);
                        object result = cmd.ExecuteScalar();
                        return result != null ? Convert.ToInt32(result) : 0;
                    }
                }
            }
            catch { return 0; }
        }

        private void ClearPreview()
        {
            selectedLessonId = 0;
            selectedFileName = "";
            lblPreviewName.Text = "No file selected";
            lblPreviewGrade.Text = "-";
            lblPreviewSubject.Text = "-";
            lblPreviewStatus.Text = "-";
            lblPreviewSize.Text = "-";
            lblPreviewDate.Text = "-";

            btnView.Enabled = false;
            btnDownload.Enabled = false;
            btnMarkComplete.Enabled = false;
            btnDelete.Enabled = false;
        }

        private void cmbUploadSubject_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
