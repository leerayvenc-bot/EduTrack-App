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
    public partial class TeacherProfileForm : Form
    {
        public TeacherProfileForm()
        {
            InitializeComponent();
        }

        private void TeacherProfileForm_Load(object sender, EventArgs e)
        {
            LoadTeacherProfile();
            LoadLoginActivity();
            LoadAdvisoryData();
        }

        private void LoadTeacherProfile()
        {
            lblFullNameHeader.Text = CurrentUser.FullName;
            lblRoleHeader.Text = CurrentUser.Role;
            Console.WriteLine("Loading profile for UserID: " + CurrentUser.UserID);
            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();
                    string query = @"
                SELECT FirstName, MiddleName, LastName, PhoneContact
                FROM users WHERE UserID = @ID";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", CurrentUser.UserID);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtFirstName.Text = reader["FirstName"].ToString();
                                txtMiddleName.Text = reader["MiddleName"].ToString();
                                txtLastName.Text = reader["LastName"].ToString();
                                txtPhone.Text = reader["PhoneContact"] != DBNull.Value
                                                     ? reader["PhoneContact"].ToString() : "";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading profile: " + ex.Message);
            }
        }


        private void LoadAdvisoryData()
        {
            lblAdvisoryGrade.Text = string.IsNullOrEmpty(CurrentUser.AdvisoryGrade)
                                       ? "Not assigned" : CurrentUser.AdvisoryGrade;
            lblAdvisorySection.Text = string.IsNullOrEmpty(CurrentUser.AdvisorySection)
                                      ? "Not assigned" : CurrentUser.AdvisorySection;

            RefreshActiveContextLabel();

            LoadAssignmentsGrid();
        }
        private void LoadAssignmentsGrid()
        {
            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();
                    string sql = @"
                        SELECT tca.AccessID,
                               tca.GradeLevel                        AS 'Grade Level',
                               tca.Section,
                               s.SubjectName                         AS 'Subject',
                               IF(tca.IsAdvisory = 1, 'Yes', 'No')  AS 'Advisory',
                               tca.IsActive
                        FROM teacherclassaccess tca
                        INNER JOIN subjects s ON s.SubjectID = tca.SubjectID
                        WHERE tca.UserID = @uid
                        ORDER BY tca.GradeLevel, tca.Section, s.SubjectName";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", CurrentUser.UserID);

                        DataTable dt = new DataTable();
                        new MySqlDataAdapter(cmd).Fill(dt);

                        dgvAssignments.DataSource = dt;

                        if (dgvAssignments.Columns["AccessID"] != null)
                            dgvAssignments.Columns["AccessID"].Visible = false;
                        if (dgvAssignments.Columns["IsActive"] != null)
                            dgvAssignments.Columns["IsActive"].Visible = false;

                        dgvAssignments.RowHeadersVisible = false;
                        dgvAssignments.AllowUserToAddRows = false;
                        dgvAssignments.ReadOnly = true;
                        dgvAssignments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                        dgvAssignments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                        foreach (DataGridViewRow row in dgvAssignments.Rows)
                        {
                            var drv = row.DataBoundItem as DataRowView;
                            bool isActive = Convert.ToInt32(drv?.Row["IsActive"]) == 1;
                            row.DefaultCellStyle.BackColor = isActive
                                ? Color.LightGreen
                                : Color.White;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading assignments: " + ex.Message);
            }

            btnSetActive.Enabled = false; 
        }
        private void RefreshActiveContextLabel()
        {
            lblActiveContext.Text = CurrentUser.ActiveSubjectID.HasValue
                ? $"Currently grading: {CurrentUser.ActiveGradeLevel} — " +
                  $"{CurrentUser.ActiveSection} — {CurrentUser.ActiveSubjectName}"
                : "No active grading context selected. Pick one below.";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string currentPass = txtCurrentPassword.Text;
            string newPass = txtNewPassword.Text;
            string confirmPass = txtConfirmNewPassword.Text;

            if (string.IsNullOrWhiteSpace(currentPass) ||
                string.IsNullOrWhiteSpace(newPass) ||
                string.IsNullOrWhiteSpace(confirmPass))
            {
                MessageBox.Show("Please fill out all password fields.",
                    "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (newPass.Length < 8)
            {
                MessageBox.Show("New password must be at least 8 characters.",
                    "Weak Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (newPass != confirmPass)
            {
                MessageBox.Show("New passwords do not match.",
                    "Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();

                    string fetchQuery = @"SELECT PasswordHash, PasswordSalt 
                                          FROM users WHERE UserID = @ID";
                    string storedHash, storedSalt;

                    using (MySqlCommand fetchCmd = new MySqlCommand(fetchQuery, conn))
                    {
                        fetchCmd.Parameters.AddWithValue("@ID", CurrentUser.UserID);
                        using (MySqlDataReader rdr = fetchCmd.ExecuteReader())
                        {
                            if (!rdr.Read())
                            {
                                MessageBox.Show("User not found.",
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                            storedHash = rdr["PasswordHash"].ToString();
                            storedSalt = rdr["PasswordSalt"].ToString();
                        }
                    }

                    bool isCorrect = Security.VerifyPassword(currentPass, storedHash, storedSalt);
                    if (!isCorrect)
                    {
                        MessageBox.Show("The current password you entered is incorrect.",
                            "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    Security.PassHash(newPass, out string newHash, out string newSalt);

                    string updateQuery = @"UPDATE users 
                                           SET PasswordHash = @Hash, PasswordSalt = @Salt 
                                           WHERE UserID = @ID";
                    using (MySqlCommand updateCmd = new MySqlCommand(updateQuery, conn))
                    {
                        updateCmd.Parameters.AddWithValue("@Hash", newHash);
                        updateCmd.Parameters.AddWithValue("@Salt", newSalt);
                        updateCmd.Parameters.AddWithValue("@ID", CurrentUser.UserID);
                        updateCmd.ExecuteNonQuery();
                    }

                    txtCurrentPassword.Clear();
                    txtNewPassword.Clear();
                    txtConfirmNewPassword.Clear();

                    MessageBox.Show(
                        "Password updated successfully!\n" +
                        "Please use your new password next time you log in.",
                        "Security Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating password: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       
        private void btnSavePersonalInfo_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
        string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("First name and last name are required.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string firstName = txtFirstName.Text.Trim();
                string middleName = txtMiddleName.Text.Trim();
                string lastName = txtLastName.Text.Trim();
                string phone = txtPhone.Text.Trim();

                string fullName = string.IsNullOrWhiteSpace(middleName)
                    ? $"{lastName}, {firstName}"
                    : $"{lastName}, {firstName} {char.ToUpper(middleName[0])}.";

                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();
                    string query = @"
                UPDATE users
                SET FirstName    = @first,
                    MiddleName   = @mid,
                    LastName     = @last,
                    FullName     = @full,
                    PhoneContact = @phone
                WHERE UserID = @ID";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@first", firstName);
                        cmd.Parameters.AddWithValue("@mid", middleName);
                        cmd.Parameters.AddWithValue("@last", lastName);
                        cmd.Parameters.AddWithValue("@full", fullName);
                        cmd.Parameters.AddWithValue("@phone", phone);
                        cmd.Parameters.AddWithValue("@ID", CurrentUser.UserID);
                        cmd.ExecuteNonQuery();
                    }
                }

                CurrentUser.FullName = fullName;
                lblFullNameHeader.Text = fullName;

                MessageBox.Show("Profile updated successfully!",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving profile: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
       
        private void LoadLoginActivity()
        {
            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();

                    string query = @"
                SELECT 
                    DATE_FORMAT(LoginTimestamp, '%b %d') AS 'Date', 
                    DATE_FORMAT(LoginTimestamp, '%h:%i %p') AS 'Time', 
                    Device, 
                    Status 
                FROM LoginHistory 
                WHERE UserID = @ID 
                ORDER BY LoginTimestamp DESC 
                LIMIT 10";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", CurrentUser.UserID);

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dgvLoginActivity.DataSource = dt;

                            dgvLoginActivity.RowHeadersVisible = false;
                            dgvLoginActivity.AllowUserToAddRows = false;
                            dgvLoginActivity.ReadOnly = true;
                            dgvLoginActivity.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                            dgvLoginActivity.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading login activity: " + ex.Message);
            }
        }

        private void btnSetActive_Click(object sender, EventArgs e)
        {
            if (dgvAssignments.CurrentRow == null) return;

            var drv = dgvAssignments.CurrentRow.DataBoundItem as DataRowView;
            int accessID = Convert.ToInt32(drv.Row["AccessID"]);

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
                                SET IsActive = 0 
                                WHERE UserID = @uid", conn, tx);
                            clearCmd.Parameters.AddWithValue("@uid", CurrentUser.UserID);
                            clearCmd.ExecuteNonQuery();

                            var activateCmd = new MySqlCommand(@"
                                UPDATE teacherclassaccess 
                                SET IsActive = 1 
                                WHERE AccessID = @aid AND UserID = @uid", conn, tx);
                            activateCmd.Parameters.AddWithValue("@aid", accessID);
                            activateCmd.Parameters.AddWithValue("@uid", CurrentUser.UserID);
                            activateCmd.ExecuteNonQuery();

                            var fetchCmd = new MySqlCommand(@"
                                SELECT tca.GradeLevel, tca.Section, 
                                       tca.SubjectID, s.SubjectName
                                FROM teacherclassaccess tca
                                INNER JOIN subjects s ON s.SubjectID = tca.SubjectID
                                WHERE tca.AccessID = @aid", conn, tx);
                            fetchCmd.Parameters.AddWithValue("@aid", accessID);

                            using (MySqlDataReader rdr = fetchCmd.ExecuteReader())
                            {
                                if (rdr.Read())
                                {
                                    CurrentUser.ActiveAccessID = accessID;
                                    CurrentUser.ActiveGradeLevel = rdr.GetString("GradeLevel");
                                    CurrentUser.ActiveSection = rdr.GetString("Section");
                                    CurrentUser.ActiveSubjectID = rdr.GetInt32("SubjectID");
                                    CurrentUser.ActiveSubjectName = rdr.GetString("SubjectName");
                                }
                            }

                            tx.Commit();

                            RefreshActiveContextLabel();
                            LoadAssignmentsGrid();

                            MessageBox.Show(
                                $"Active grading context set to:\n" +
                                $"{CurrentUser.ActiveGradeLevel} — " +
                                $"{CurrentUser.ActiveSection} — " +
                                $"{CurrentUser.ActiveSubjectName}",
                                "Context Updated",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error setting active context:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvAssignments_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            btnSetActive.Enabled = dgvAssignments.CurrentRow != null;
        }

        private void btnShowPass_CheckedChanged(object sender, EventArgs e)
        {
            txtCurrentPassword.UseSystemPasswordChar = !btnShowPass.Checked;
        }

        private void btnNewPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtNewPassword.UseSystemPasswordChar = !btnNewPassword.Checked;
        }



        private void btnConfirmNewPass_CheckedChanged(object sender, EventArgs e)
        {
            txtConfirmNewPassword.UseSystemPasswordChar = !btnConfirmNewPass.Checked;
        }

        private void btnDiscard_Click(object sender, EventArgs e)
        {
            LoadTeacherProfile();
        }
    }
}
