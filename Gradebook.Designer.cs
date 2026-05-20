namespace FinalProject
{
    partial class Gradebook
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
            splitContainer1 = new SplitContainer();
            lblCurrentClass = new Label();
            label9 = new Label();
            label1 = new Label();
            dgvStudents = new DataGridView();
            cmbClassSwitcher = new ComboBox();
            txtSearchStudent = new TextBox();
            label10 = new Label();
            lblLRN = new Label();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            btnSaveAssessment = new Button();
            dgvData = new DataGridView();
            label6 = new Label();
            txtScore = new TextBox();
            label5 = new Label();
            cmbAssesment = new ComboBox();
            txtMaxScore = new TextBox();
            label4 = new Label();
            cmbSubject = new ComboBox();
            label3 = new Label();
            label2 = new Label();
            cmbQuarter = new ComboBox();
            tabPage2 = new TabPage();
            btnExportCSV = new Button();
            label8 = new Label();
            cmbQuarterFilter = new ComboBox();
            btnClear = new Button();
            label7 = new Label();
            cmbSubFilter = new ComboBox();
            dgvStudentGrades = new DataGridView();
            lblSelectedStudent = new Label();
            mySqlCommand1 = new MySql.Data.MySqlClient.MySqlCommand();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStudentGrades).BeginInit();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.BackColor = Color.FromArgb(234, 243, 222);
            splitContainer1.Panel1.Controls.Add(lblCurrentClass);
            splitContainer1.Panel1.Controls.Add(label9);
            splitContainer1.Panel1.Controls.Add(label1);
            splitContainer1.Panel1.Controls.Add(dgvStudents);
            splitContainer1.Panel1.Controls.Add(cmbClassSwitcher);
            splitContainer1.Panel1.Controls.Add(txtSearchStudent);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.BackColor = Color.FromArgb(234, 243, 222);
            splitContainer1.Panel2.Controls.Add(label10);
            splitContainer1.Panel2.Controls.Add(lblLRN);
            splitContainer1.Panel2.Controls.Add(tabControl1);
            splitContainer1.Panel2.Controls.Add(lblSelectedStudent);
            splitContainer1.Size = new Size(1273, 621);
            splitContainer1.SplitterDistance = 502;
            splitContainer1.TabIndex = 0;
            // 
            // lblCurrentClass
            // 
            lblCurrentClass.AutoSize = true;
            lblCurrentClass.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCurrentClass.Location = new Point(15, 9);
            lblCurrentClass.Name = "lblCurrentClass";
            lblCurrentClass.Size = new Size(147, 28);
            lblCurrentClass.TabIndex = 7;
            lblCurrentClass.Text = "Current Class: ";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(15, 85);
            label9.Name = "label9";
            label9.Size = new Size(106, 23);
            label9.TabIndex = 14;
            label9.Text = "Switch Class:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(15, 46);
            label1.Name = "label1";
            label1.Size = new Size(147, 28);
            label1.TabIndex = 2;
            label1.Text = "Search Student:";
            // 
            // dgvStudents
            // 
            dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudents.BackgroundColor = Color.FromArgb(247, 251, 242);
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Dock = DockStyle.Bottom;
            dgvStudents.Location = new Point(0, 141);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.ReadOnly = true;
            dgvStudents.RowHeadersWidth = 51;
            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.Size = new Size(502, 480);
            dgvStudents.TabIndex = 1;
            dgvStudents.CellClick += dgvStudents_CellContentClick;
            dgvStudents.CellDoubleClick += dgvStudents_CellContentClick;
            // 
            // cmbClassSwitcher
            // 
            cmbClassSwitcher.FormattingEnabled = true;
            cmbClassSwitcher.Items.AddRange(new object[] { "1", "2", "3", "4" });
            cmbClassSwitcher.Location = new Point(171, 86);
            cmbClassSwitcher.Name = "cmbClassSwitcher";
            cmbClassSwitcher.Size = new Size(172, 28);
            cmbClassSwitcher.TabIndex = 13;
            cmbClassSwitcher.SelectedIndexChanged += cmbClassSwitcher_SelectedIndexChanged;
            // 
            // txtSearchStudent
            // 
            txtSearchStudent.BorderStyle = BorderStyle.FixedSingle;
            txtSearchStudent.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearchStudent.Location = new Point(171, 46);
            txtSearchStudent.Name = "txtSearchStudent";
            txtSearchStudent.Size = new Size(221, 34);
            txtSearchStudent.TabIndex = 0;
            txtSearchStudent.Click += txtSearchStudent_TextChanged;
            txtSearchStudent.TextChanged += txtSearchStudent_TextChanged;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(363, 23);
            label10.Name = "label10";
            label10.Size = new Size(62, 28);
            label10.TabIndex = 7;
            label10.Text = "LRN: ";
            // 
            // lblLRN
            // 
            lblLRN.AutoSize = true;
            lblLRN.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLRN.Location = new Point(418, 23);
            lblLRN.Name = "lblLRN";
            lblLRN.Size = new Size(113, 28);
            lblLRN.TabIndex = 6;
            lblLRN.Text = "LRN: None";
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Dock = DockStyle.Bottom;
            tabControl1.Location = new Point(0, 85);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(767, 536);
            tabControl1.TabIndex = 4;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.FromArgb(234, 243, 222);
            tabPage1.Controls.Add(btnSaveAssessment);
            tabPage1.Controls.Add(dgvData);
            tabPage1.Controls.Add(label6);
            tabPage1.Controls.Add(txtScore);
            tabPage1.Controls.Add(label5);
            tabPage1.Controls.Add(cmbAssesment);
            tabPage1.Controls.Add(txtMaxScore);
            tabPage1.Controls.Add(label4);
            tabPage1.Controls.Add(cmbSubject);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(cmbQuarter);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(759, 503);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Grade Entry";
            // 
            // btnSaveAssessment
            // 
            btnSaveAssessment.BackColor = Color.FromArgb(192, 221, 151);
            btnSaveAssessment.FlatStyle = FlatStyle.Flat;
            btnSaveAssessment.Location = new Point(618, 93);
            btnSaveAssessment.Name = "btnSaveAssessment";
            btnSaveAssessment.Size = new Size(104, 34);
            btnSaveAssessment.TabIndex = 7;
            btnSaveAssessment.Text = "Save Grade";
            btnSaveAssessment.UseVisualStyleBackColor = false;
            btnSaveAssessment.Click += btnSaveAssessment_Click;
            // 
            // dgvData
            // 
            dgvData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvData.BackgroundColor = Color.White;
            dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvData.Dock = DockStyle.Bottom;
            dgvData.Location = new Point(3, 154);
            dgvData.Name = "dgvData";
            dgvData.RowHeadersWidth = 51;
            dgvData.Size = new Size(753, 346);
            dgvData.TabIndex = 12;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(227, 62);
            label6.Name = "label6";
            label6.Size = new Size(92, 23);
            label6.TabIndex = 11;
            label6.Text = "Raw Score:";
            // 
            // txtScore
            // 
            txtScore.BorderStyle = BorderStyle.FixedSingle;
            txtScore.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtScore.Location = new Point(227, 93);
            txtScore.Name = "txtScore";
            txtScore.Size = new Size(162, 30);
            txtScore.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F);
            label5.Location = new Point(414, 62);
            label5.Name = "label5";
            label5.Size = new Size(93, 23);
            label5.TabIndex = 9;
            label5.Text = "Max Score:";
            // 
            // cmbAssesment
            // 
            cmbAssesment.FormattingEnabled = true;
            cmbAssesment.Items.AddRange(new object[] { "1", "2", "3", "4" });
            cmbAssesment.Location = new Point(26, 95);
            cmbAssesment.Name = "cmbAssesment";
            cmbAssesment.Size = new Size(172, 28);
            cmbAssesment.TabIndex = 8;
            // 
            // txtMaxScore
            // 
            txtMaxScore.BorderStyle = BorderStyle.FixedSingle;
            txtMaxScore.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMaxScore.Location = new Point(414, 93);
            txtMaxScore.Name = "txtMaxScore";
            txtMaxScore.Size = new Size(189, 30);
            txtMaxScore.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(399, 15);
            label4.Name = "label4";
            label4.Size = new Size(70, 23);
            label4.TabIndex = 6;
            label4.Text = "Subject:";
            // 
            // cmbSubject
            // 
            cmbSubject.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSubject.FormattingEnabled = true;
            cmbSubject.Items.AddRange(new object[] { "1", "2", "3", "4" });
            cmbSubject.Location = new Point(487, 10);
            cmbSubject.Name = "cmbSubject";
            cmbSubject.Size = new Size(172, 28);
            cmbSubject.TabIndex = 5;
            cmbSubject.SelectedIndexChanged += cmbSubject_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(26, 61);
            label3.Name = "label3";
            label3.Size = new Size(135, 23);
            label3.TabIndex = 4;
            label3.Text = "Assesment Type:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(26, 14);
            label2.Name = "label2";
            label2.Size = new Size(73, 23);
            label2.TabIndex = 3;
            label2.Text = "Quarter:";
            // 
            // cmbQuarter
            // 
            cmbQuarter.FormattingEnabled = true;
            cmbQuarter.Items.AddRange(new object[] { "1", "2", "3", "4" });
            cmbQuarter.Location = new Point(119, 13);
            cmbQuarter.Name = "cmbQuarter";
            cmbQuarter.Size = new Size(172, 28);
            cmbQuarter.TabIndex = 0;
            cmbQuarter.SelectedIndexChanged += cmbQuarter_SelectedIndexChanged;
            // 
            // tabPage2
            // 
            tabPage2.BackColor = Color.White;
            tabPage2.Controls.Add(btnExportCSV);
            tabPage2.Controls.Add(label8);
            tabPage2.Controls.Add(cmbQuarterFilter);
            tabPage2.Controls.Add(btnClear);
            tabPage2.Controls.Add(label7);
            tabPage2.Controls.Add(cmbSubFilter);
            tabPage2.Controls.Add(dgvStudentGrades);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(759, 503);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "View Records";
            // 
            // btnExportCSV
            // 
            btnExportCSV.BackColor = Color.FromArgb(192, 221, 151);
            btnExportCSV.FlatStyle = FlatStyle.Flat;
            btnExportCSV.Location = new Point(598, 0);
            btnExportCSV.Name = "btnExportCSV";
            btnExportCSV.Size = new Size(104, 29);
            btnExportCSV.TabIndex = 12;
            btnExportCSV.Text = "Export";
            btnExportCSV.UseVisualStyleBackColor = false;
            btnExportCSV.Click += btnExportCSV_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(323, 20);
            label8.Name = "label8";
            label8.Size = new Size(73, 23);
            label8.TabIndex = 11;
            label8.Text = "Quarter:";
            // 
            // cmbQuarterFilter
            // 
            cmbQuarterFilter.FormattingEnabled = true;
            cmbQuarterFilter.Items.AddRange(new object[] { "1", "2", "3", "4" });
            cmbQuarterFilter.Location = new Point(420, 15);
            cmbQuarterFilter.Name = "cmbQuarterFilter";
            cmbQuarterFilter.Size = new Size(172, 28);
            cmbQuarterFilter.TabIndex = 10;
            cmbQuarterFilter.SelectedIndexChanged += cmbQuarterFilter_SelectedIndexChanged;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(192, 221, 151);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Location = new Point(598, 35);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(104, 29);
            btnClear.TabIndex = 9;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(35, 20);
            label7.Name = "label7";
            label7.Size = new Size(70, 23);
            label7.TabIndex = 8;
            label7.Text = "Subject:";
            // 
            // cmbSubFilter
            // 
            cmbSubFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSubFilter.FormattingEnabled = true;
            cmbSubFilter.Items.AddRange(new object[] { "1", "2", "3", "4" });
            cmbSubFilter.Location = new Point(111, 19);
            cmbSubFilter.Name = "cmbSubFilter";
            cmbSubFilter.Size = new Size(172, 28);
            cmbSubFilter.TabIndex = 7;
            cmbSubFilter.SelectedIndexChanged += cmbSubFilter_SelectedIndexChanged;
            // 
            // dgvStudentGrades
            // 
            dgvStudentGrades.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudentGrades.BackgroundColor = SystemColors.ControlLightLight;
            dgvStudentGrades.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudentGrades.Dock = DockStyle.Bottom;
            dgvStudentGrades.Location = new Point(3, 63);
            dgvStudentGrades.Name = "dgvStudentGrades";
            dgvStudentGrades.RowHeadersWidth = 51;
            dgvStudentGrades.Size = new Size(753, 437);
            dgvStudentGrades.TabIndex = 0;
            dgvStudentGrades.CellClick += dgvStudents_CellContentClick;
            // 
            // lblSelectedStudent
            // 
            lblSelectedStudent.AutoSize = true;
            lblSelectedStudent.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSelectedStudent.Location = new Point(7, 23);
            lblSelectedStudent.Name = "lblSelectedStudent";
            lblSelectedStudent.Size = new Size(234, 28);
            lblSelectedStudent.TabIndex = 3;
            lblSelectedStudent.Text = "Selected Student: None";
            // 
            // mySqlCommand1
            // 
            mySqlCommand1.CacheAge = 0;
            mySqlCommand1.Connection = null;
            mySqlCommand1.EnableCaching = false;
            mySqlCommand1.Transaction = null;
            // 
            // Gradebook
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1273, 621);
            ControlBox = false;
            Controls.Add(splitContainer1);
            Name = "Gradebook";
            Text = "Gradebook";
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStudentGrades).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private DataGridView dgvStudents;
        private TextBox txtSearchStudent;
        private Label label1;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private Label lblSelectedStudent;
        private Label label3;
        private Label label2;
        private ComboBox cmbQuarter;
        private Label label4;
        private ComboBox cmbSubject;
        private DataGridView dgvStudentGrades;
        private Button btnSaveAssessment;
        private Label label6;
        private TextBox txtScore;
        private Label label5;
        private ComboBox cmbAssesment;
        private TextBox txtMaxScore;
        private DataGridView dgvData;
        private Label label7;
        private ComboBox cmbSubFilter;
        private Button btnClear;
        private MySql.Data.MySqlClient.MySqlCommand mySqlCommand1;
        private Label label8;
        private ComboBox cmbQuarterFilter;
        private Button btnExportCSV;
        private Label lblLRN;
        private Label label9;
        private ComboBox cmbClassSwitcher;
        private Label lblCurrentClass;
        private Label label10;
    }
}