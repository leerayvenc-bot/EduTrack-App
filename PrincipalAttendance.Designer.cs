namespace FinalProject
{
    partial class PrincipalAttendance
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
            label1 = new Label();
            cmbGradeLevelFilter = new ComboBox();
            label4 = new Label();
            cmbQuarterFilter = new ComboBox();
            panelChart = new Panel();
            panel2 = new Panel();
            dgvChronicAbsence = new DataGridView();
            lblChronicCount = new Label();
            dgvAttendanceRate = new DataGridView();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChronicAbsence).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAttendanceRate).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(234, 243, 222);
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(cmbGradeLevelFilter);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(cmbQuarterFilter);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1002, 89);
            panel1.TabIndex = 1;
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
            // cmbGradeLevelFilter
            // 
            cmbGradeLevelFilter.Font = new Font("Segoe UI", 10F);
            cmbGradeLevelFilter.FormattingEnabled = true;
            cmbGradeLevelFilter.Location = new Point(527, 32);
            cmbGradeLevelFilter.Name = "cmbGradeLevelFilter";
            cmbGradeLevelFilter.Size = new Size(151, 31);
            cmbGradeLevelFilter.TabIndex = 8;
            cmbGradeLevelFilter.SelectedIndexChanged += cmbGradeFilter_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.Location = new Point(59, 35);
            label4.Name = "label4";
            label4.Size = new Size(73, 23);
            label4.TabIndex = 7;
            label4.Text = "Quarter:";
            // 
            // cmbQuarterFilter
            // 
            cmbQuarterFilter.Font = new Font("Segoe UI", 10F);
            cmbQuarterFilter.FormattingEnabled = true;
            cmbQuarterFilter.Location = new Point(186, 32);
            cmbQuarterFilter.Name = "cmbQuarterFilter";
            cmbQuarterFilter.Size = new Size(151, 31);
            cmbQuarterFilter.TabIndex = 6;
            cmbQuarterFilter.SelectedIndexChanged += cmbQuarterFilter_SelectedIndexChanged;
            // 
            // panelChart
            // 
            panelChart.BackColor = Color.FromArgb(247, 251, 242);
            panelChart.BorderStyle = BorderStyle.FixedSingle;
            panelChart.Location = new Point(12, 109);
            panelChart.Name = "panelChart";
            panelChart.Size = new Size(491, 297);
            panelChart.TabIndex = 2;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(247, 251, 242);
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(dgvChronicAbsence);
            panel2.Controls.Add(lblChronicCount);
            panel2.Location = new Point(527, 109);
            panel2.Name = "panel2";
            panel2.Size = new Size(463, 282);
            panel2.TabIndex = 3;
            // 
            // dgvChronicAbsence
            // 
            dgvChronicAbsence.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChronicAbsence.BackgroundColor = Color.White;
            dgvChronicAbsence.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvChronicAbsence.Dock = DockStyle.Bottom;
            dgvChronicAbsence.Location = new Point(0, 38);
            dgvChronicAbsence.Name = "dgvChronicAbsence";
            dgvChronicAbsence.RowHeadersWidth = 51;
            dgvChronicAbsence.Size = new Size(461, 242);
            dgvChronicAbsence.TabIndex = 11;
            // 
            // lblChronicCount
            // 
            lblChronicCount.AutoSize = true;
            lblChronicCount.Dock = DockStyle.Top;
            lblChronicCount.Font = new Font("Segoe UI", 10F);
            lblChronicCount.Location = new Point(0, 0);
            lblChronicCount.Name = "lblChronicCount";
            lblChronicCount.Size = new Size(73, 23);
            lblChronicCount.TabIndex = 10;
            lblChronicCount.Text = "Quarter:";
            // 
            // dgvAttendanceRate
            // 
            dgvAttendanceRate.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAttendanceRate.BackgroundColor = Color.White;
            dgvAttendanceRate.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAttendanceRate.Dock = DockStyle.Bottom;
            dgvAttendanceRate.Location = new Point(0, 440);
            dgvAttendanceRate.Name = "dgvAttendanceRate";
            dgvAttendanceRate.RowHeadersWidth = 51;
            dgvAttendanceRate.Size = new Size(1002, 281);
            dgvAttendanceRate.TabIndex = 12;
            // 
            // PrincipalAttendance
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(234, 243, 222);
            ClientSize = new Size(1002, 721);
            Controls.Add(dgvAttendanceRate);
            Controls.Add(panel2);
            Controls.Add(panelChart);
            Controls.Add(panel1);
            Name = "PrincipalAttendance";
            Text = "PrincipalAttendance";
            Load += PrincipalAttendance_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChronicAbsence).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAttendanceRate).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private ComboBox cmbGradeLevelFilter;
        private Label label4;
        private ComboBox cmbQuarterFilter;
        private Panel panelChart;
        private Panel panel2;
        private DataGridView dgvChronicAbsence;
        private Label lblChronicCount;
        private DataGridView dgvAttendanceRate;
    }
}