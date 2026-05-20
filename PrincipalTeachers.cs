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

namespace FinalProject
{
    public partial class PrincipalTeachers : Form
    {
        public PrincipalTeachers()
        {
            InitializeComponent();
            cmbGradeLevel.Items.AddRange(
             new string[] { "All Grades", "Grade 1", "Grade 2", "Grade 3",
                   "Grade 4", "Grade 5", "Grade 6" });
            cmbGradeLevel.SelectedIndex = 0;

            cmbSchoolYear.Items.AddRange(
                new string[] { "All Years", "2024-2025", "2025-2026" });
            cmbSchoolYear.SelectedIndex = 0;
            LoadTeachers();
        }

        private void LoadTeachers()
        {
            string search = txtSearchTeacher.Text.Trim();
            string year = cmbSchoolYear.Text;
            string grade = cmbGradeLevel.Text;
            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();

                    string where = "WHERE u.Role = 'Teacher'";
                    if (year != "All Years")
                        where += " AND u.SchoolYear = @Year";
                    if (!string.IsNullOrEmpty(search))
                        where += " AND u.FullName LIKE @Search";
                    if (grade != "All Grades")
                        where += " AND u.AdvisoryGrade = @Grade";

                    string query = $@"
                        SELECT 
                            u.UserID,   
                            u.FullName          AS 'Full Name',
                            u.Username,
                            u.AdvisoryGrade     AS 'Grade',
                            u.AdvisorySection   AS 'Section',
                            u.SchoolYear        AS 'School Year',
                            COUNT(DISTINCT s.StudentID) AS 'Students',
                            ROUND(AVG(sg.FinalCalculatedGrade), 2) AS 'Class Average'
                        FROM users u
                        LEFT JOIN students s 
                            ON u.AdvisoryGrade   = s.GradeLevel 
                            AND u.AdvisorySection = s.Section
                        LEFT JOIN studentgrades sg ON s.StudentID = sg.StudentID
                        {where}
                        GROUP BY u.UserID, u.FullName, u.Username,
                                 u.AdvisoryGrade, u.AdvisorySection, u.SchoolYear
                        ORDER BY u.AdvisoryGrade, u.AdvisorySection";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        if (year != "All Years")
                            cmd.Parameters.AddWithValue("@Year", year);
                        if (!string.IsNullOrEmpty(search))
                            cmd.Parameters.AddWithValue("@Search", $"%{search}%");
                        if (grade != "All Grades")
                            cmd.Parameters.AddWithValue("@Grade", grade);

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dgvTeachers.DataSource = dt;
                            dgvTeachers.ReadOnly = true;
                            dgvTeachers.AllowUserToAddRows = false;
                            dgvTeachers.RowHeadersVisible = false;
                            dgvTeachers.AutoSizeColumnsMode =
                                DataGridViewAutoSizeColumnsMode.Fill;

                            lblTeacherCount.Text =
                                $"{dt.Rows.Count} teacher(s) found";
                            if (dgvTeachers.Columns["UserID"] != null)
                                dgvTeachers.Columns["UserID"].Visible = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading teachers: " + ex.Message);
            }
        }
        private void txtSearchTeacher_TextChanged(object sender, EventArgs e)
            => LoadTeachers();
        private void cmbSchoolYear_SelectedIndexChanged(object sender, EventArgs e)
            => LoadTeachers();
        private void cmbGradeLevel_SelectedIndexChanged(object sender, EventArgs e)
    => LoadTeachers();
        private void PrincipalTeachers_Load(object sender, EventArgs e)
        {

        }

        private void btnAddTeacher_Click(object sender, EventArgs e)
        {
            SignIn addTeacher = new SignIn();

            if (addTeacher.ShowDialog() == DialogResult.OK)
            {
                LoadTeachers();
            }

        }

        private void dgvTeachers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string search = txtSearchTeacher.Text.Trim();
            string year = cmbSchoolYear.Text;
            string grade = cmbGradeLevel.Text;

            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();

                    string where = "WHERE u.Role = 'Teacher'";

                    if (year != "All Years")
                        where += " AND u.SchoolYear = @Year";
                    if (grade != "All Grades")
                        where += " AND u.AdvisoryGrade = @Grade";
                    if (!string.IsNullOrEmpty(search))
                        where += " AND u.FullName LIKE @Search";

                    string query = $@"
                        SELECT 
                            u.UserID,
                            u.FullName        AS 'Full Name',
                            u.Username,
                            u.AdvisoryGrade   AS 'Grade',
                            u.AdvisorySection AS 'Section',
                            u.SchoolYear      AS 'School Year',
                            COUNT(DISTINCT s.StudentID) AS 'Students',
                            ROUND(AVG(sg.FinalCalculatedGrade), 2) AS 'Class Average',
                            IFNULL(
                                GROUP_CONCAT(
                                    DISTINCT sub.SubjectName
                                    ORDER BY sub.SubjectName
                                    SEPARATOR ', '
                                ), 'None assigned'
                            ) AS 'Subjects'
                        FROM users u
                        LEFT JOIN students s
                            ON u.AdvisoryGrade   = s.GradeLevel
                           AND u.AdvisorySection = s.Section
                           AND s.Status = 'Active'
                        LEFT JOIN studentgrades sg 
                            ON s.StudentID = sg.StudentID
                        LEFT JOIN teacherclassaccess tca 
                            ON tca.UserID = u.UserID
                        LEFT JOIN subjects sub 
                            ON sub.SubjectID = tca.SubjectID
                        {where}
                        GROUP BY u.UserID, u.FullName, u.Username,
                                 u.AdvisoryGrade, u.AdvisorySection, u.SchoolYear
                        ORDER BY u.AdvisoryGrade, u.AdvisorySection, u.FullName";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        if (year != "All Years")
                            cmd.Parameters.AddWithValue("@Year", year);
                        if (grade != "All Grades")
                            cmd.Parameters.AddWithValue("@Grade", grade);
                        if (!string.IsNullOrEmpty(search))
                            cmd.Parameters.AddWithValue("@Search", $"%{search}%");

                        DataTable dt = new DataTable();
                        new MySqlDataAdapter(cmd).Fill(dt);

                        dgvTeachers.DataSource = dt;

                        if (dgvTeachers.Columns["UserID"] != null)
                            dgvTeachers.Columns["UserID"].Visible = false;

                        dgvTeachers.ReadOnly = true;
                        dgvTeachers.AllowUserToAddRows = false;
                        dgvTeachers.RowHeadersVisible = false;
                        dgvTeachers.AutoSizeColumnsMode =
                            DataGridViewAutoSizeColumnsMode.Fill;

                        lblTeacherCount.Text = $"{dt.Rows.Count} teacher(s) found";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading teachers: " + ex.Message);
            }
        }

        private void btnManageSections_Click(object sender, EventArgs e)
        {
            var popup = new SectionManagementForm();
            popup.ShowDialog();
        }

      

        private void btnManageAssignments_Click(object sender, EventArgs e)
        {
            if (dgvTeachers.CurrentRow == null || dgvTeachers.CurrentRow.DataBoundItem == null)
            {
                MessageBox.Show("Please select a teacher first.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataRowView drv = dgvTeachers.CurrentRow.DataBoundItem as DataRowView;
            int userID = Convert.ToInt32(drv.Row["UserID"]);
            string name = drv.Row["Full Name"].ToString();

            var popup = new TeacherAssignment(userID, name);
            if (popup.ShowDialog() == DialogResult.OK)
                LoadTeachers();
        }
    }
}
