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
    public partial class AddLessonForm : Form
    {
        private int currentLessonId = 0;
        public AddLessonForm()
        {
            InitializeComponent();

            LoadSubjects();

            // Set default status for new lessons
            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new string[] { "Pending", "Completed" });
            cmbStatus.SelectedIndex = 0;
        }

        public AddLessonForm(int editId, string editSubject, string editTopic, string editObjective, string editStatus) : this()
        {
            // Save the ID so the Save button knows exactly which row to update in MySQL
            currentLessonId = editId;

            // Pre-fill the textboxes and dropdowns with the data from the grid
            cmbSubject.Text = editSubject;
            txtTopic.Text = editTopic;
            tbxObjective.Text = editObjective;
            cmbStatus.Text = editStatus;

            // Change the UI text to make it obvious we are editing
            this.Text = "Edit Lesson Plan";
            btnSaveLesson.Text = "Update Lesson";
        }
        private void LoadSubjects()
        {
            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT SubjectID, SubjectName FROM Subjects";

                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        cmbSubject.DataSource = dt;
                        cmbSubject.DisplayMember = "SubjectName"; // What the teacher sees
                        cmbSubject.ValueMember = "SubjectID";     // The hidden ID saved to the database
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading subjects: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ViewLesson_Load(object sender, EventArgs e)
        {

        }

        private void btnSaveLesson_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTopic.Text) || cmbSubject.SelectedValue == null)
            {
                MessageBox.Show("Please provide a Subject and a Topic.", "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();
                    string query = "";

                    // 2. Decide which SQL query to run based on the ID memory!
                    if (currentLessonId == 0)
                    {
                        // New Lesson
                        query = "INSERT INTO Lessons (SubjectID, Topic, Objective, Status) VALUES (@Subject, @Topic, @Objective, @Status)";
                    }
                    else
                    {
                        // Existing Lesson
                        query = "UPDATE Lessons SET SubjectID = @Subject, Topic = @Topic, Objective = @Objective, Status = @Status WHERE LessonID = @ID";
                    }

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Subject", Convert.ToInt32(cmbSubject.SelectedValue));
                        cmd.Parameters.AddWithValue("@Topic", txtTopic.Text);
                        cmd.Parameters.AddWithValue("@Objective", tbxObjective.Text);
                        cmd.Parameters.AddWithValue("@Status", cmbStatus.Text);

                        // If we are updating, we must pass the specific Lesson ID to the WHERE clause
                        if (currentLessonId != 0)
                        {
                            cmd.Parameters.AddWithValue("@ID", currentLessonId);
                        }

                        cmd.ExecuteNonQuery();
                    }
                }

                // 3. Show the correct success message
                string successMessage = currentLessonId == 0 ? "Lesson added successfully!" : "Lesson updated successfully!";
                MessageBox.Show(successMessage, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 4. Send the "All Good!" signal back to the LessonManagerForm and close the pop-up
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving lesson: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

