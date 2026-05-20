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
    public partial class StudentList : Form
    {
        private int selectedStudentId = 0;
        private string selectedStudentName = "";
        public StudentList()
        {
            InitializeComponent();
            LoadStudentList();
        }
        private void LoadStudentList(bool showAll = false)
        {
            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();

                    string query = showAll
                        ? "SELECT StudentID, LRN, FullName, GradeLevel, Section, Status FROM students ORDER BY FullName"
                        : @"SELECT StudentID, LRN, FullName, GradeLevel, Section, Status 
                    FROM students 
                    WHERE GradeLevel = @Grade AND Section = @Section 
                    ORDER BY FullName";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        if (!showAll)
                        {
                            cmd.Parameters.AddWithValue("@Grade", CurrentUser.AdvisoryGrade);
                            cmd.Parameters.AddWithValue("@Section", CurrentUser.AdvisorySection);
                        }

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dgvStudents.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading students: " + ex.Message);
            }
        }
        private void txtSearchStudent_TextChanged(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT StudentID, LRN, FullName, GradeLevel, Section, Status FROM Students WHERE FullName LIKE @Search OR LRN LIKE @Search";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Search", "%" + txtSearchStudent.Text + "%");
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dgvStudents.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Search error: " + ex.Message);
            }
        }
        private void AddStudent_Load(object sender, EventArgs e)
        {
            
        }

        private void dgvStudents_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvStudents.Rows[e.RowIndex];
                selectedStudentId = Convert.ToInt32(row.Cells["StudentID"].Value);
                selectedStudentName = row.Cells["FullName"].Value.ToString();

                lblSelectedStudent.Text = "Selected: " + selectedStudentName;
            }
        }
        private void btnEditStudent_Click(object sender, EventArgs e)
        {
            if (selectedStudentId == 0)
            {
                MessageBox.Show("Please select a student first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (DataGridViewRow row in dgvStudents.Rows)
            {
                if (Convert.ToInt32(row.Cells["StudentID"].Value) == selectedStudentId)
                {
                    string grade = row.Cells["GradeLevel"].Value.ToString();
                    string section = row.Cells["Section"].Value.ToString();
                    string lrn = row.Cells["LRN"].Value?.ToString() ?? "";

                    AddStudent editPopup = new AddStudent(
                        selectedStudentId, selectedStudentName, grade, section, lrn);

                    if (editPopup.ShowDialog() == DialogResult.OK)
                    {
                        LoadStudentList();
                        lblSelectedStudent.Text = "Selected: None";
                        selectedStudentId = 0;
                    }
                    break;
                }
            }
        }
        private void btnDeleteStudent_Click(object sender, EventArgs e)
        {
            if (selectedStudentId == 0)
            {
                MessageBox.Show("Please select a student from the list first to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Are you absolutely sure you want to delete {selectedStudentName}? \n\nWARNING: This will permanently erase all of their grades and assessments!",
                "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Error);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection conn = DatabaseConfig.GetConnection())
                    {
                        conn.Open();
                        string query = "DELETE FROM Students WHERE StudentID = @Student";
                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@Student", selectedStudentId);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("Student deleted successfully.");
                    selectedStudentId = 0;
                    lblSelectedStudent.Text = "Selected: None";
                    LoadStudentList();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting student: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            AddStudent add = new AddStudent();
            if (add.ShowDialog() == DialogResult.OK)
            {
                LoadStudentList();
            }
        }
    }

}
