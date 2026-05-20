using MySql.Data.MySqlClient;

namespace FinalProject
{
    public partial class LogIn : Form
    {
        public LogIn()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnShowPass_CheckedChanged(object sender, EventArgs e)
        {
            if (btnShowPass.Checked == false)
            {
                tbxPassword.UseSystemPasswordChar = true;
            }
            else
            {
                tbxPassword.UseSystemPasswordChar = false;
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            tbxUsername.Clear();
            tbxPassword.Clear();
        }

       

        private void btnLogIn_Click(object sender, EventArgs e)
        {
            string inputUsername = tbxUsername.Text;
            string inputPassword = tbxPassword.Text;

            using (MySqlConnection conn = DatabaseConfig.GetConnection())
            {
                conn.Open();
                
                
                //ROLE SELECT
                string query = @"SELECT UserID, FullName, Role, PasswordHash, PasswordSalt, 
                                AdvisoryGrade, AdvisorySection 
                         FROM users WHERE Username = @Username";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", inputUsername);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string storedHash = reader["PasswordHash"].ToString();
                            string storedSalt = reader["PasswordSalt"].ToString();

                            bool isPasswordCorrect = Security.VerifyPassword(
                                inputPassword, storedHash, storedSalt);

                            if (isPasswordCorrect)
                            {
                                CurrentUser.UserID = Convert.ToInt32(reader["UserID"]);
                                CurrentUser.FullName = reader["FullName"].ToString();
                                CurrentUser.Role = reader["Role"].ToString();   
                                CurrentUser.AdvisoryGrade = reader["AdvisoryGrade"].ToString();
                                CurrentUser.AdvisorySection = reader["AdvisorySection"].ToString();

                                RecordSuccessfulLogin(CurrentUser.UserID);
                                reader.Close();
                                LoadActiveGradingContext(CurrentUser.UserID, conn);

                                MessageBox.Show($"Welcome back, {CurrentUser.FullName}!",
                                    "Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                if (CurrentUser.IsPrincipal)
                                {
                                    PrincipalForm form = new PrincipalForm();
                                    this.Hide();
                                    form.Show();
                                }
                                else
                                {
                                    MainForm form = new MainForm();
                                    this.Hide();
                                    form.Show();
                                }
                            }
                            else
                            {
                                MessageBox.Show("Incorrect password.", "Login Failed",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Username not found.", "Login Failed",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }

            }
        }

        private void LoadActiveGradingContext(int userID, MySqlConnection conn)
        {
            if (!CurrentUser.IsTeacher) return;

            string sql = @"
        SELECT tca.AccessID, tca.GradeLevel, tca.Section,
               tca.SubjectID, s.SubjectName
        FROM teacherclassaccess tca
        INNER JOIN subjects s ON s.SubjectID = tca.SubjectID
        WHERE tca.UserID = @uid AND tca.IsActive = 1
        LIMIT 1";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@uid", userID);
            using var rdr = cmd.ExecuteReader();

            if (rdr.Read())
            {
                CurrentUser.ActiveAccessID = rdr.GetInt32("AccessID");
                CurrentUser.ActiveGradeLevel = rdr.GetString("GradeLevel");
                CurrentUser.ActiveSection = rdr.GetString("Section");
                CurrentUser.ActiveSubjectID = rdr.GetInt32("SubjectID");
                CurrentUser.ActiveSubjectName = rdr.GetString("SubjectName");
            }
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnMax_Click(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Maximized)
            {
                WindowState = FormWindowState.Normal;
            }
            else
            {
                WindowState = FormWindowState.Maximized;
            }
        }

        private void btnMin_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

      
        private void RecordSuccessfulLogin(int loggedInUserId)
        {
            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();
                    string query = "INSERT INTO LoginHistory (UserID, Device, Status) VALUES (@ID, @Device, @Status)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", loggedInUserId);
                        cmd.Parameters.AddWithValue("@Device", Environment.MachineName);
                        cmd.Parameters.AddWithValue("@Status", "OK");

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to record login: " + ex.Message);
            }
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void LogIn_Load(object sender, EventArgs e)
        {

        }

       
    }
}
