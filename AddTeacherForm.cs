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
    public partial class SignIn : Form
    {
        
        public SignIn()
        {
            InitializeComponent();
           
        }
     

        private void cbmGrade_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSections();
            LoadSubjectsForGrade();
            UpdateUsernamePreview();

            string grade = cbmGrade.SelectedItem?.ToString() ?? "";
            bool isUpperGrade = grade == "Grade 5" || grade == "Grade 6";
            pnlSubjectAssign.Visible = isUpperGrade;
        }
        private void cmbSchoolYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSections();
        }
        private void tbxFirstName_TextChanged(object sender, EventArgs e) => UpdateUsernamePreview();
        private void tbxLastName_TextChanged(object sender, EventArgs e) => UpdateUsernamePreview();

        private void LoadSections()
        {
            cmbSection.DataSource = null;
            cmbSection.Enabled = false;

            if (cbmGrade.SelectedIndex <= 0) return;

            string grade = cbmGrade.SelectedItem.ToString();
            string sy = cmbSchoolYear.SelectedItem?.ToString() ?? "";

            using var conn = DatabaseConfig.GetConnection();
            conn.Open();
            var cmd = new MySqlCommand(@"
                SELECT SectionID, SectionName FROM sections
                WHERE GradeLevel = @grade AND SchoolYear = @sy
                ORDER BY SectionName", conn);
            cmd.Parameters.AddWithValue("@grade", grade);
            cmd.Parameters.AddWithValue("@sy", sy);

            var dt = new DataTable();
            new MySqlDataAdapter(cmd).Fill(dt);

            // Add placeholder row at top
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
        private void LoadSubjectsForGrade()
        {
            clbSubjects.Items.Clear();
            if (cbmGrade.SelectedIndex <= 0) return;

            string grade = cbmGrade.SelectedItem.ToString();

            using var conn = DatabaseConfig.GetConnection();
            conn.Open();
            var cmd = new MySqlCommand(@"
                SELECT s.SubjectID, s.SubjectName
                FROM gradelevelsubjects gls
                INNER JOIN subjects s ON s.SubjectID = gls.SubjectID
                WHERE gls.GradeLevel = @grade
                ORDER BY s.SubjectName", conn);
            cmd.Parameters.AddWithValue("@grade", grade);

            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                clbSubjects.Items.Add(new SubjectItem
                {
                    SubjectID = rdr.GetInt32("SubjectID"),
                    SubjectName = rdr.GetString("SubjectName")
                });
            }
        }
        private void UpdateUsernamePreview()
        {
            string fn = tbxFirstName.Text.Trim();
            string ln = tbxLastName.Text.Trim();
            lblGeneratedUsername.Text = (fn.Length > 0 && ln.Length > 0)
                ? $"Username: {GenerateUsername(fn, ln)}"
                : "Username: (enter first & last name)";
        }

        private string GenerateUsername(string firstName, string lastName)
        {
            string fn = firstName.Trim().ToLower().Replace(" ", "");
            string ln = lastName.Trim().ToLower().Replace(" ", "");
            return $"{fn}.{ln}";
        }


        private void btnSignin_Click(object sender, EventArgs e)
        {

            // Validation
            if (string.IsNullOrWhiteSpace(tbxFirstName.Text) ||
                string.IsNullOrWhiteSpace(tbxLastName.Text))
            {
                MessageBox.Show("First name and last name are required.",
                    "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cbmGrade.SelectedIndex <= 0)
            {
                MessageBox.Show("Please select a grade level.",
                    "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cmbSection.SelectedIndex <= 0 ||
                cmbSection.SelectedValue == DBNull.Value ||
                cmbSection.SelectedValue == null)
            {
                MessageBox.Show("Please select a section.",
                    "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string firstName = tbxFirstName.Text.Trim();
            string middleName = tbxMiddleName.Text.Trim();
            string lastName = tbxLastName.Text.Trim();

            // Keep your original full name format: "Last, First M."
            string fullName = string.IsNullOrWhiteSpace(middleName)
                ? $"{lastName}, {firstName}"
                : $"{lastName}, {firstName} {char.ToUpper(middleName[0])}.";

            string grade = cbmGrade.SelectedItem.ToString();
            string schoolYear = cmbSchoolYear.SelectedItem?.ToString() ?? "";

            var sectionRow = cmbSection.SelectedItem as DataRowView;
            string section = sectionRow?["SectionName"].ToString() ?? "";

            // Auto-generate username
            string username = GenerateUsername(firstName, lastName);

            // Hash the default password using your existing Security class
            Security.PassHash("123456", out string passwordHash, out string passwordSalt);

            bool isUpperGrade = grade == "Grade 5" || grade == "Grade 6";

            try
            {
                using var conn = DatabaseConfig.GetConnection();
                conn.Open();

                // Ensure username uniqueness
                string baseUsername = username;
                int suffix = 2;
                while (true)
                {
                    var checkCmd = new MySqlCommand(
                        "SELECT COUNT(*) FROM users WHERE Username = @u", conn);
                    checkCmd.Parameters.AddWithValue("@u", username);
                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                    if (count == 0) break;
                    username = $"{baseUsername}{suffix}";
                    suffix++;
                }

                using var tx = conn.BeginTransaction();
                try
                {
                    // 1. Insert teacher into users
                    var insertUser = new MySqlCommand(@"
                        INSERT INTO users
                            (FullName, FirstName, MiddleName, LastName,
                             Role, Username, PasswordHash, PasswordSalt,
                             AdvisoryGrade, AdvisorySection,
                             SchoolYear, ProfilePicture)
                        VALUES
                            (@fullName, @first, @mid, @last,
                             'Teacher', @user, @hash, @salt,
                             @grade, @section,
                             @sy, '')", conn, tx);

                    insertUser.Parameters.AddWithValue("@fullName", fullName);
                    insertUser.Parameters.AddWithValue("@first", firstName);
                    insertUser.Parameters.AddWithValue("@mid", middleName);
                    insertUser.Parameters.AddWithValue("@last", lastName);
                    insertUser.Parameters.AddWithValue("@user", username);
                    insertUser.Parameters.AddWithValue("@hash", passwordHash);
                    insertUser.Parameters.AddWithValue("@salt", passwordSalt);
                    insertUser.Parameters.AddWithValue("@grade", grade);
                    insertUser.Parameters.AddWithValue("@section", section);
                    insertUser.Parameters.AddWithValue("@sy", schoolYear);
                    insertUser.ExecuteNonQuery();

                    long newUserID = insertUser.LastInsertedId;

                    // 2. Get all subjects for this grade
                    var subCmd = new MySqlCommand(@"
                        SELECT SubjectID FROM gradelevelsubjects
                        WHERE GradeLevel = @grade", conn, tx);
                    subCmd.Parameters.AddWithValue("@grade", grade);

                    var subjectIDs = new List<int>();
                    using (var rdr = subCmd.ExecuteReader())
                        while (rdr.Read())
                            subjectIDs.Add(rdr.GetInt32("SubjectID"));

                    // 3. Insert all grade subjects as advisory access
                    foreach (int subID in subjectIDs)
                    {
                        var accessCmd = new MySqlCommand(@"
                            INSERT IGNORE INTO teacherclassaccess
                                (UserID, GradeLevel, Section, SubjectID, IsAdvisory, IsActive)
                            VALUES (@uid, @grade, @section, @sub, 1, 0)", conn, tx);
                        accessCmd.Parameters.AddWithValue("@uid", newUserID);
                        accessCmd.Parameters.AddWithValue("@grade", grade);
                        accessCmd.Parameters.AddWithValue("@section", section);
                        accessCmd.Parameters.AddWithValue("@sub", subID);
                        accessCmd.ExecuteNonQuery();
                    }

                    // 4. Grade 5–6: insert extra checked subject assignments
                    if (isUpperGrade)
                    {
                        foreach (SubjectItem item in clbSubjects.CheckedItems)
                        {
                            if (subjectIDs.Contains(item.SubjectID)) continue;

                            var extraCmd = new MySqlCommand(@"
                                INSERT IGNORE INTO teacherclassaccess
                                    (UserID, GradeLevel, Section, SubjectID, IsAdvisory, IsActive)
                                VALUES (@uid, @grade, @section, @sub, 0, 0)", conn, tx);
                            extraCmd.Parameters.AddWithValue("@uid", newUserID);
                            extraCmd.Parameters.AddWithValue("@grade", grade);
                            extraCmd.Parameters.AddWithValue("@section", section);
                            extraCmd.Parameters.AddWithValue("@sub", item.SubjectID);
                            extraCmd.ExecuteNonQuery();
                        }
                    }

                    tx.Commit();

                    MessageBox.Show(
                        $"Teacher registered successfully!\n\n" +
                        $"Username:         {username}\n" +
                        $"Default Password: 123456\n\n" +
                        "Please inform the teacher to change their password after first login.",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    MessageBox.Show($"Error saving teacher:\n{ex.Message}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Registration failed: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private class SubjectItem
        {
            public int SubjectID { get; set; }
            public string SubjectName { get; set; }
            public override string ToString() => SubjectName;
        }
        private void SignIn_Load(object sender, EventArgs e)
        {
            LoadSchoolYears();
            LoadGradeLevels();
            pnlSubjectAssign.Visible = false;
            lblGeneratedUsername.Text = "Username: (enter first & last name)";
            lblDefaultPassword.Text = "Default password: 123456";
        }

        private void LoadSchoolYears()
        {
            using var conn = DatabaseConfig.GetConnection();
            conn.Open();
            var cmd = new MySqlCommand(
                "SELECT DISTINCT SchoolYear FROM sections ORDER BY SchoolYear DESC", conn);

            cmbSchoolYear.Items.Clear();
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
                cmbSchoolYear.Items.Add(rdr.GetString("SchoolYear"));

            if (cmbSchoolYear.Items.Count > 0)
                cmbSchoolYear.SelectedIndex = 0;
        }

        private void LoadGradeLevels()
        {
            cbmGrade.Items.Clear();
            cbmGrade.Items.Add("-- Select Grade --");
            for (int i = 1; i <= 6; i++)
                cbmGrade.Items.Add($"Grade {i}");
            cbmGrade.SelectedIndex = 0;
        }
    }
    

}
