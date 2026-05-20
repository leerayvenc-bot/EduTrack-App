namespace FinalProject
{
    partial class PrincipalTeachers
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            btnManageAssignments = new Button();
            btnManageSections = new Button();
            btnAddTeacher = new Button();
            label5 = new Label();
            txtSearchTeacher = new TextBox();
            lblTeacherCount = new Label();
            label1 = new Label();
            cmbGradeLevel = new ComboBox();
            label4 = new Label();
            cmbSchoolYear = new ComboBox();
            dgvTeachers = new DataGridView();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTeachers).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(234, 243, 222);
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(btnManageAssignments);
            panel1.Controls.Add(btnManageSections);
            panel1.Controls.Add(btnAddTeacher);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(txtSearchTeacher);
            panel1.Controls.Add(lblTeacherCount);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(cmbGradeLevel);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(cmbSchoolYear);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(878, 172);
            panel1.TabIndex = 2;
            // 
            // btnManageAssignments
            // 
            btnManageAssignments.BackColor = Color.FromArgb(192, 221, 151);
            btnManageAssignments.FlatStyle = FlatStyle.Flat;
            btnManageAssignments.Location = new Point(699, 122);
            btnManageAssignments.Margin = new Padding(4);
            btnManageAssignments.Name = "btnManageAssignments";
            btnManageAssignments.Size = new Size(149, 36);
            btnManageAssignments.TabIndex = 25;
            btnManageAssignments.Text = "Assign Teacher";
            btnManageAssignments.UseVisualStyleBackColor = false;
            btnManageAssignments.Click += btnManageAssignments_Click;
            // 
            // btnManageSections
            // 
            btnManageSections.BackColor = Color.FromArgb(192, 221, 151);
            btnManageSections.FlatStyle = FlatStyle.Flat;
            btnManageSections.Location = new Point(699, 78);
            btnManageSections.Margin = new Padding(4);
            btnManageSections.Name = "btnManageSections";
            btnManageSections.Size = new Size(149, 36);
            btnManageSections.TabIndex = 24;
            btnManageSections.Text = "Manage Sections";
            btnManageSections.UseVisualStyleBackColor = false;
            btnManageSections.Click += btnManageSections_Click;
            // 
            // btnAddTeacher
            // 
            btnAddTeacher.BackColor = Color.FromArgb(192, 221, 151);
            btnAddTeacher.FlatStyle = FlatStyle.Flat;
            btnAddTeacher.Location = new Point(699, 29);
            btnAddTeacher.Margin = new Padding(4);
            btnAddTeacher.Name = "btnAddTeacher";
            btnAddTeacher.Size = new Size(149, 36);
            btnAddTeacher.TabIndex = 22;
            btnAddTeacher.Text = "Add Teacher";
            btnAddTeacher.UseVisualStyleBackColor = false;
            btnAddTeacher.Click += btnAddTeacher_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(56, 86);
            label5.Name = "label5";
            label5.Size = new Size(144, 28);
            label5.TabIndex = 17;
            label5.Text = "Search Teacher:";
            // 
            // txtSearchTeacher
            // 
            txtSearchTeacher.BorderStyle = BorderStyle.FixedSingle;
            txtSearchTeacher.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearchTeacher.ForeColor = Color.Gray;
            txtSearchTeacher.Location = new Point(212, 86);
            txtSearchTeacher.Name = "txtSearchTeacher";
            txtSearchTeacher.Size = new Size(221, 34);
            txtSearchTeacher.TabIndex = 16;
            txtSearchTeacher.TextChanged += txtSearchTeacher_TextChanged;
            // 
            // lblTeacherCount
            // 
            lblTeacherCount.AutoSize = true;
            lblTeacherCount.ForeColor = Color.FromArgb(90, 122, 58);
            lblTeacherCount.Location = new Point(481, 93);
            lblTeacherCount.Name = "lblTeacherCount";
            lblTeacherCount.Size = new Size(50, 20);
            lblTeacherCount.TabIndex = 15;
            lblTeacherCount.Text = "label6";
            lblTeacherCount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(400, 35);
            label1.Name = "label1";
            label1.Size = new Size(103, 23);
            label1.TabIndex = 9;
            label1.Text = "Grade Level:";
            // 
            // cmbGradeLevel
            // 
            cmbGradeLevel.Font = new Font("Segoe UI", 10F);
            cmbGradeLevel.FormattingEnabled = true;
            cmbGradeLevel.Location = new Point(527, 32);
            cmbGradeLevel.Name = "cmbGradeLevel";
            cmbGradeLevel.Size = new Size(151, 31);
            cmbGradeLevel.TabIndex = 8;
            cmbGradeLevel.SelectedIndexChanged += cmbGradeLevel_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.Location = new Point(59, 35);
            label4.Name = "label4";
            label4.Size = new Size(102, 23);
            label4.TabIndex = 7;
            label4.Text = "School Year:";
            // 
            // cmbSchoolYear
            // 
            cmbSchoolYear.Font = new Font("Segoe UI", 10F);
            cmbSchoolYear.FormattingEnabled = true;
            cmbSchoolYear.Location = new Point(186, 32);
            cmbSchoolYear.Name = "cmbSchoolYear";
            cmbSchoolYear.Size = new Size(151, 31);
            cmbSchoolYear.TabIndex = 6;
            cmbSchoolYear.SelectedIndexChanged += cmbSchoolYear_SelectedIndexChanged;
            // 
            // dgvTeachers
            // 
            dgvTeachers.AllowUserToAddRows = false;
            dgvTeachers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTeachers.BackgroundColor = Color.White;
            dgvTeachers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTeachers.Dock = DockStyle.Fill;
            dgvTeachers.Location = new Point(0, 172);
            dgvTeachers.Name = "dgvTeachers";
            dgvTeachers.ReadOnly = true;
            dgvTeachers.RowHeadersVisible = false;
            dgvTeachers.RowHeadersWidth = 51;
            dgvTeachers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTeachers.Size = new Size(878, 421);
            dgvTeachers.TabIndex = 13;
            dgvTeachers.CellClick += dgvTeachers_CellContentClick;
            dgvTeachers.CellContentClick += dgvTeachers_CellContentClick;
            // 
            // PrincipalTeachers
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(878, 593);
            Controls.Add(dgvTeachers);
            Controls.Add(panel1);
            Name = "PrincipalTeachers";
            Text = "PrincipalTeachers";
            Load += PrincipalTeachers_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTeachers).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private ComboBox cmbGradeLevel;
        private Label label4;
        private ComboBox cmbSchoolYear;
        private Label lblTeacherCount;
        private Label label5;
        private TextBox txtSearchTeacher;
        private DataGridView dgvTeachers;
        private Button btnAddTeacher;
        private Button btnManageSections;
        private Button btnManageAssignments;
    }
}