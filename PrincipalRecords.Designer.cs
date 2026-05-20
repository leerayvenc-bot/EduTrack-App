namespace FinalProject
{
    partial class PrincipalRecords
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
            lblRecordCount = new Label();
            btnExportCSV = new Button();
            label5 = new Label();
            txtSearchStudent = new TextBox();
            label4 = new Label();
            cmbQuarterFilter = new ComboBox();
            label3 = new Label();
            cmbSectionFilter = new ComboBox();
            label2 = new Label();
            cmbSubjectFilter = new ComboBox();
            label1 = new Label();
            cmbGradeFilter = new ComboBox();
            dgvAllRecords = new DataGridView();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAllRecords).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(234, 243, 222);
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(lblRecordCount);
            panel1.Controls.Add(btnExportCSV);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(txtSearchStudent);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(cmbQuarterFilter);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(cmbSectionFilter);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(cmbSubjectFilter);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(cmbGradeFilter);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(755, 230);
            panel1.TabIndex = 0;
            // 
            // lblRecordCount
            // 
            lblRecordCount.AutoSize = true;
            lblRecordCount.ForeColor = Color.FromArgb(90, 122, 58);
            lblRecordCount.Location = new Point(44, 200);
            lblRecordCount.Name = "lblRecordCount";
            lblRecordCount.Size = new Size(50, 20);
            lblRecordCount.TabIndex = 14;
            lblRecordCount.Text = "label6";
            lblRecordCount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnExportCSV
            // 
            btnExportCSV.BackColor = Color.FromArgb(192, 221, 151);
            btnExportCSV.FlatStyle = FlatStyle.Flat;
            btnExportCSV.Location = new Point(573, 174);
            btnExportCSV.Name = "btnExportCSV";
            btnExportCSV.Size = new Size(104, 29);
            btnExportCSV.TabIndex = 13;
            btnExportCSV.Text = "Export";
            btnExportCSV.UseVisualStyleBackColor = false;
            btnExportCSV.Click += btnExportCSV_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(44, 156);
            label5.Name = "label5";
            label5.Size = new Size(147, 28);
            label5.TabIndex = 9;
            label5.Text = "Search Student:";
            // 
            // txtSearchStudent
            // 
            txtSearchStudent.BorderStyle = BorderStyle.FixedSingle;
            txtSearchStudent.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearchStudent.ForeColor = Color.Gray;
            txtSearchStudent.Location = new Point(200, 156);
            txtSearchStudent.Name = "txtSearchStudent";
            txtSearchStudent.Size = new Size(221, 34);
            txtSearchStudent.TabIndex = 8;
            txtSearchStudent.TextChanged += txtSearchRecord_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.Location = new Point(399, 99);
            label4.Name = "label4";
            label4.Size = new Size(73, 23);
            label4.TabIndex = 7;
            label4.Text = "Quarter:";
            // 
            // cmbQuarterFilter
            // 
            cmbQuarterFilter.Font = new Font("Segoe UI", 10F);
            cmbQuarterFilter.FormattingEnabled = true;
            cmbQuarterFilter.Location = new Point(526, 96);
            cmbQuarterFilter.Name = "cmbQuarterFilter";
            cmbQuarterFilter.Size = new Size(151, 31);
            cmbQuarterFilter.TabIndex = 6;
            cmbQuarterFilter.SelectedIndexChanged += cmbQuarterFilter_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.Location = new Point(399, 47);
            label3.Name = "label3";
            label3.Size = new Size(70, 23);
            label3.TabIndex = 5;
            label3.Text = "Section:";
            // 
            // cmbSectionFilter
            // 
            cmbSectionFilter.Font = new Font("Segoe UI", 10F);
            cmbSectionFilter.FormattingEnabled = true;
            cmbSectionFilter.Location = new Point(526, 44);
            cmbSectionFilter.Name = "cmbSectionFilter";
            cmbSectionFilter.Size = new Size(151, 31);
            cmbSectionFilter.TabIndex = 4;
            cmbSectionFilter.SelectedIndexChanged += cmbSectionFilter_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(44, 99);
            label2.Name = "label2";
            label2.Size = new Size(70, 23);
            label2.TabIndex = 3;
            label2.Text = "Subject:";
            // 
            // cmbSubjectFilter
            // 
            cmbSubjectFilter.Font = new Font("Segoe UI", 10F);
            cmbSubjectFilter.FormattingEnabled = true;
            cmbSubjectFilter.Location = new Point(171, 96);
            cmbSubjectFilter.Name = "cmbSubjectFilter";
            cmbSubjectFilter.Size = new Size(151, 31);
            cmbSubjectFilter.TabIndex = 2;
            cmbSubjectFilter.SelectedIndexChanged += cmbSubjectFilter_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(44, 44);
            label1.Name = "label1";
            label1.Size = new Size(103, 23);
            label1.TabIndex = 1;
            label1.Text = "Grade Level:";
            // 
            // cmbGradeFilter
            // 
            cmbGradeFilter.Font = new Font("Segoe UI", 10F);
            cmbGradeFilter.FormattingEnabled = true;
            cmbGradeFilter.Location = new Point(171, 41);
            cmbGradeFilter.Name = "cmbGradeFilter";
            cmbGradeFilter.Size = new Size(151, 31);
            cmbGradeFilter.TabIndex = 0;
            cmbGradeFilter.SelectedIndexChanged += cmbGradeFilter_SelectedIndexChanged;
            // 
            // dgvAllRecords
            // 
            dgvAllRecords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAllRecords.BackgroundColor = SystemColors.ControlLightLight;
            dgvAllRecords.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAllRecords.Dock = DockStyle.Fill;
            dgvAllRecords.Location = new Point(0, 230);
            dgvAllRecords.Name = "dgvAllRecords";
            dgvAllRecords.RowHeadersWidth = 51;
            dgvAllRecords.Size = new Size(755, 381);
            dgvAllRecords.TabIndex = 1;
            dgvAllRecords.CellContentClick += dgvAllRecords_CellContentClick;
            dgvAllRecords.DataBindingComplete += dgvAllRecords_DataBindingComplete;
            // 
            // PrincipalRecords
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(755, 611);
            Controls.Add(dgvAllRecords);
            Controls.Add(panel1);
            Name = "PrincipalRecords";
            Text = "PrincipalRecords";
            Load += PrincipalRecords_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAllRecords).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private ComboBox cmbGradeFilter;
        private Label label4;
        private ComboBox cmbQuarterFilter;
        private Label label3;
        private ComboBox cmbSectionFilter;
        private Label label2;
        private ComboBox cmbSubjectFilter;
        private Label label1;
        private Label label5;
        private TextBox txtSearchStudent;
        private Button btnExportCSV;
        private Label lblRecordCount;
        private DataGridView dgvAllRecords;
    }
}