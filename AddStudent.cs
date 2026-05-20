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
    public partial class AddStudent : Form
    {
        private int currentStudentId = 0;
        public AddStudent()
        {
            InitializeComponent();
            cmbGradelevel.Items.Clear();
            string[] grades = { "Grade 1", "Grade 2", "Grade 3", "Grade 4", "Grade 5", "Grade 6" };
            cmbGradelevel.Items.AddRange(grades);

            if (!string.IsNullOrEmpty(CurrentUser.AdvisoryGrade))
            {
                cmbGradelevel.SelectedItem = CurrentUser.AdvisoryGrade;
            }
            if (!string.IsNullOrEmpty(CurrentUser.AdvisorySection))
            {
                txtSection.Text = CurrentUser.AdvisorySection;
            }

            PreviewLRN();
        }
        public AddStudent(int editId, string editName, string editGrade, string editSection, string editLRN) : this()
        {
            currentStudentId = editId;
            txtFullname.Text = editName;
            cmbGradelevel.Text = editGrade;
            txtSection.Text = editSection;
            txtLRN.Text = editLRN;         
            txtLRN.ReadOnly = true;        
            btnGenerateLRN.Enabled = false;

            this.Text = "Edit Student";
            btnSave.Text = "Update Student";
        }
        private void PreviewLRN()
        {
            txtLRN.Text = GenerateLRN();
        }

        private string GenerateLRN()
        {
            string schoolYear = "2526"; 

            string fixedCode = "10";

            int nextSeq = GetNextStudentSequence();
            string sequence = nextSeq.ToString().PadLeft(6, '0');

            return $"{schoolYear}{fixedCode}{sequence}";
        }

        private int GetNextStudentSequence()
        {
            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT IFNULL(MAX(StudentID), 0) + 1 FROM students";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch
            {
                return new Random().Next(10000, 99999);
            }
        }
        private bool LRNExists(string lrn, MySqlConnection conn)
        {
            string query = "SELECT COUNT(*) FROM students WHERE LRN = @LRN";
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@LRN", lrn);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        private void btnGenerateLRN_Click(object sender, EventArgs e)
        {
            PreviewLRN();
        }

        private void cmbGradelevel_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (currentStudentId == 0) 
                PreviewLRN();
        }

        private void txtSection_TextChanged(object sender, EventArgs e)
        {
            if (currentStudentId == 0)
                PreviewLRN();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullname.Text) ||
                string.IsNullOrWhiteSpace(cmbGradelevel.Text))
            {
                MessageBox.Show("Please enter the student's name and select a grade level.",
                    "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtLRN.Text))
            {
                MessageBox.Show("Please generate an LRN for this student.",
                    "Missing LRN", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();

                    if (currentStudentId == 0 && LRNExists(txtLRN.Text.Trim(), conn))
                    {
                        MessageBox.Show(
                            "This LRN already exists. Click 'Generate LRN' to get a new one.",
                            "Duplicate LRN", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        PreviewLRN(); 
                        return;
                    }

                    string query = currentStudentId == 0
                        ? "INSERT INTO students (LRN, FullName, GradeLevel, Section) VALUES (@LRN, @Name, @Grade, @Section)"
                        : "UPDATE students SET FullName = @Name, GradeLevel = @Grade, Section = @Section WHERE StudentID = @ID";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", txtFullname.Text.Trim());
                        cmd.Parameters.AddWithValue("@Grade", cmbGradelevel.Text);
                        cmd.Parameters.AddWithValue("@Section", txtSection.Text.Trim());

                        if (currentStudentId == 0)
                            cmd.Parameters.AddWithValue("@LRN", txtLRN.Text.Trim());
                        else
                            cmd.Parameters.AddWithValue("@ID", currentStudentId);

                        cmd.ExecuteNonQuery();
                    }
                }

                string successMessage = currentStudentId == 0
                    ? $"Student added successfully!\nLRN: {txtLRN.Text}"
                    : "Student updated successfully!";

                MessageBox.Show(successMessage, "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving student: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        private void AddStudent_Load(object sender, EventArgs e)
        {

        }
    }
}
