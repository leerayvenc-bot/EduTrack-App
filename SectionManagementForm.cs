using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace FinalProject
{
    public partial class SectionManagementForm : Form
    {
        public SectionManagementForm()
        {
            InitializeComponent();
            cmbSectionGrade.Items.Add("-- Select Grade --");
            for (int i = 1; i <= 6; i++)
                cmbSectionGrade.Items.Add($"Grade {i}");
            cmbSectionGrade.SelectedIndex = 0;
        }
        private void LoadSectionsGrid()
        {
            if (cmbSectionGrade.SelectedIndex <= 0)
            {
                dgvSections.DataSource = null;
                return;
            }

            string grade = cmbSectionGrade.SelectedItem.ToString();

            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();
                    string sql = @"
                        SELECT SectionID,
                               SectionName AS 'Section Name',
                               GradeLevel  AS 'Grade Level',
                               SchoolYear  AS 'School Year',
                               Capacity
                        FROM sections
                        WHERE GradeLevel = @grade
                        ORDER BY SectionName";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@grade", grade);
                        DataTable dt = new DataTable();
                        new MySqlDataAdapter(cmd).Fill(dt);

                        dgvSections.DataSource = dt;

                        if (dgvSections.Columns["SectionID"] != null)
                            dgvSections.Columns["SectionID"].Visible = false;

                        dgvSections.ReadOnly = true;
                        dgvSections.AllowUserToAddRows = false;
                        dgvSections.RowHeadersVisible = false;
                        dgvSections.SelectionMode =
                            DataGridViewSelectionMode.FullRowSelect;
                        dgvSections.AutoSizeColumnsMode =
                            DataGridViewAutoSizeColumnsMode.Fill;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Section load error: " + ex.Message);
            }
        }

        private void cmbSectionGrade_SelectedIndexChanged(object sender, EventArgs e)
            => LoadSectionsGrid();

        private void btnAddSection_Click(object sender, EventArgs e)
        {
            if (cmbSectionGrade.SelectedIndex <= 0)
            {
                MessageBox.Show("Please select a grade level first.",
                    "Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string sectionName = txtSectionName.Text.Trim();
            string schoolYear = txtSectionSchoolYear.Text.Trim();

            if (string.IsNullOrEmpty(sectionName))
            {
                MessageBox.Show("Please enter a section name.",
                    "Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(schoolYear))
            {
                MessageBox.Show("Please enter a school year (e.g. 2025-2026).",
                    "Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string grade = cmbSectionGrade.SelectedItem.ToString();

            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();
                    string sql = @"
                        INSERT INTO sections
                            (SectionName, GradeLevel, SchoolYear, Capacity)
                        VALUES (@name, @grade, @sy, 55)";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", sectionName);
                        cmd.Parameters.AddWithValue("@grade", grade);
                        cmd.Parameters.AddWithValue("@sy", schoolYear);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show($"Section '{sectionName}' added successfully!",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtSectionName.Clear();
                LoadSectionsGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding section: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteSection_Click(object sender, EventArgs e)
        {
            if (dgvSections.CurrentRow == null) return;

            var drv = dgvSections.CurrentRow.DataBoundItem as DataRowView;
            int sectionID = Convert.ToInt32(drv.Row["SectionID"]);
            string name = drv.Row["Section Name"].ToString();

            if (MessageBox.Show(
                    $"Delete section '{name}'?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) != DialogResult.Yes) return;

            try
            {
                using (MySqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();
                    string sql = "DELETE FROM sections WHERE SectionID = @id";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", sectionID);
                        cmd.ExecuteNonQuery();
                    }
                }

                LoadSectionsGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting section: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
   

        private void txtSectionName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}