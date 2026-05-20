using Microsoft.VisualBasic.ApplicationServices;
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
    public partial class TeacherAssignment : Form
    {
        private readonly int _userID;
        private readonly string _teacherName;
        public TeacherAssignment(int userID, string teacherName)
        {
            InitializeComponent();
            _userID = userID;
            _teacherName = teacherName;
            lblTeacherName.Text = $"Assigning for: {_teacherName}";
            LoadGrades();
            LoadAssignmentsGrid();
            btnRemove.Enabled = false;
        }


        private void LoadGrades()
        {
            cmbGrade.Items.Clear();
            cmbGrade.Items.Add("-- Select Grade --");
            for (int i = 1; i <= 6; i++)
                cmbGrade.Items.Add($"Grade {i}");
            cmbGrade.SelectedIndex = 0;
        }

        private void cmbGrade_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSections();
            LoadSubjects();
        }
        private void LoadSections()
        {
            cmbSection.DataSource = null;
            cmbSection.Items.Clear();
            cmbSection.Enabled = false;

            if (cmbGrade.SelectedIndex <= 0) return;

            string grade = cmbGrade.SelectedItem.ToString();

            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();
                    string sql = @"
                        SELECT SectionID, SectionName FROM sections
                        WHERE GradeLevel = @grade ORDER BY SectionName";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@grade", grade);
                        DataTable dt = new DataTable();
                        new MySqlDataAdapter(cmd).Fill(dt);

                        var placeholder = dt.NewRow();
                        placeholder["SectionID"] = DBNull.Value;
                        placeholder["SectionName"] = "-- Select Section --";
                        dt.Rows.InsertAt(placeholder, 0);

                        cmbSection.DataSource = dt;
                        cmbSection.DisplayMember = "SectionName";
                        cmbSection.ValueMember = "SectionID";
                        cmbSection.SelectedIndex = 0;
                        cmbSection.Enabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Section load error: " + ex.Message);
            }
        }

        private void LoadSubjects()
        {
            cmbSubject.DataSource = null;
            cmbSubject.Items.Clear();
            cmbSubject.Enabled = false;

            if (cmbGrade.SelectedIndex <= 0) return;

            string grade = cmbGrade.SelectedItem.ToString();

            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();
                    string sql = @"
                        SELECT s.SubjectID, s.SubjectName
                        FROM gradelevelsubjects gls
                        INNER JOIN subjects s ON s.SubjectID = gls.SubjectID
                        WHERE gls.GradeLevel = @grade
                        ORDER BY s.SubjectName";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@grade", grade);
                        DataTable dt = new DataTable();
                        new MySqlDataAdapter(cmd).Fill(dt);

                        var placeholder = dt.NewRow();
                        placeholder["SubjectID"] = DBNull.Value;
                        placeholder["SubjectName"] = "-- Select Subject --";
                        dt.Rows.InsertAt(placeholder, 0);

                        cmbSubject.DataSource = dt;
                        cmbSubject.DisplayMember = "SubjectName";
                        cmbSubject.ValueMember = "SubjectID";
                        cmbSubject.SelectedIndex = 0;
                        cmbSubject.Enabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Subject load error: " + ex.Message);
            }
        }

        private void LoadAssignmentsGrid()
        {
            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();
                    string sql = @"
                        SELECT
                            tca.AccessID,
                            tca.GradeLevel                      AS 'Grade',
                            tca.Section,
                            s.SubjectName                       AS 'Subject',
                            IF(tca.IsAdvisory=1,'Yes','No')     AS 'Advisory'
                        FROM teacherclassaccess tca
                        INNER JOIN subjects s ON s.SubjectID = tca.SubjectID
                        WHERE tca.UserID = @uid
                        ORDER BY tca.GradeLevel, tca.Section, s.SubjectName";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", _userID);
                        DataTable dt = new DataTable();
                        new MySqlDataAdapter(cmd).Fill(dt);

                        dgvAssignments.DataSource = dt;

                        if (dgvAssignments.Columns["AccessID"] != null)
                            dgvAssignments.Columns["AccessID"].Visible = false;

                        dgvAssignments.ReadOnly = true;
                        dgvAssignments.AllowUserToAddRows = false;
                        dgvAssignments.RowHeadersVisible = false;
                        dgvAssignments.SelectionMode =
                            DataGridViewSelectionMode.FullRowSelect;
                        dgvAssignments.AutoSizeColumnsMode =
                            DataGridViewAutoSizeColumnsMode.Fill;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Assignments load error: " + ex.Message);
            }

            btnRemove.Enabled = false;
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbGrade.SelectedIndex <= 0)
            {
                MessageBox.Show("Please select a grade level.",
                    "Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cmbSection.SelectedValue == null ||
                cmbSection.SelectedValue == DBNull.Value)
            {
                MessageBox.Show("Please select a section.",
                    "Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cmbSubject.SelectedValue == null ||
                cmbSubject.SelectedValue == DBNull.Value)
            {
                MessageBox.Show("Please select a subject.",
                    "Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string grade = cmbGrade.SelectedItem.ToString();
            string section = ((DataRowView)cmbSection.SelectedItem)["SectionName"].ToString();
            int subjectID = Convert.ToInt32(cmbSubject.SelectedValue);

            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();
                    string sql = @"
                        INSERT IGNORE INTO teacherclassaccess
                            (UserID, GradeLevel, Section, SubjectID, IsAdvisory, IsActive)
                        VALUES (@uid, @grade, @section, @sub, 0, 0)";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", _userID);
                        cmd.Parameters.AddWithValue("@grade", grade);
                        cmd.Parameters.AddWithValue("@section", section);
                        cmd.Parameters.AddWithValue("@sub", subjectID);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Assignment added successfully!",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                cmbGrade.SelectedIndex = 0;
                LoadAssignmentsGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding assignment: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvAssignments.CurrentRow == null) return;

            var drv = dgvAssignments.CurrentRow.DataBoundItem as DataRowView;
            if (drv == null) return;

            if (drv.Row["Advisory"].ToString() == "Yes")
            {
                MessageBox.Show(
                    "Cannot remove an advisory assignment.\n" +
                    "Advisory assignments are set during teacher registration.",
                    "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int accessID = Convert.ToInt32(drv.Row["AccessID"]);

            if (MessageBox.Show("Remove this assignment?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();
                    string sql = @"
                        DELETE FROM teacherclassaccess
                        WHERE AccessID = @aid AND IsAdvisory = 0";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@aid", accessID);
                        cmd.ExecuteNonQuery();
                    }
                }

                LoadAssignmentsGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error removing assignment: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvAssignments_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            btnRemove.Enabled = dgvAssignments.CurrentRow != null
                             && dgvAssignments.CurrentRow.Index >= 0;
        }
    }
}

