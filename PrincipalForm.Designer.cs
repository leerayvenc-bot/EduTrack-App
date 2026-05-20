namespace FinalProject
{
    partial class PrincipalForm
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
            panelSlide = new Panel();
            btnLogOut = new Button();
            panelLessonPlan = new Panel();
            btnTeachers = new Button();
            btnManagement = new Button();
            panelClassRecord = new Panel();
            btnAttendance = new Button();
            btnClassRecord = new Button();
            btnAcademics = new Button();
            dashboard = new Button();
            panel1 = new Panel();
            label2 = new Label();
            label1 = new Label();
            panelMain = new Panel();
            label10 = new Label();
            label8 = new Label();
            label6 = new Label();
            label4 = new Label();
            label5 = new Label();
            cmbQuarterFilter = new ComboBox();
            pnlLowClasses = new Panel();
            pnlTopClasses = new Panel();
            pnlAlerts = new Panel();
            pnlGradeChart = new Panel();
            panel6 = new Panel();
            lblTeacherCount = new Label();
            label9 = new Label();
            panel2 = new Panel();
            lblLowAttendance = new Label();
            lbl = new Label();
            panel3 = new Panel();
            lblFailingCount = new Label();
            label7 = new Label();
            panel7 = new Panel();
            lblSchoolAverage = new Label();
            ttlClassAverage = new Label();
            panel5 = new Panel();
            ttlStudent = new Label();
            label3 = new Label();
            panel4 = new Panel();
            TitleLabel = new Label();
            lblQuarterBadge = new Label();
            panelSlide.SuspendLayout();
            panelLessonPlan.SuspendLayout();
            panelClassRecord.SuspendLayout();
            panel1.SuspendLayout();
            panelMain.SuspendLayout();
            panel6.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel7.SuspendLayout();
            panel5.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // panelSlide
            // 
            panelSlide.AutoScroll = true;
            panelSlide.BackColor = Color.MediumSeaGreen;
            panelSlide.Controls.Add(btnLogOut);
            panelSlide.Controls.Add(panelLessonPlan);
            panelSlide.Controls.Add(btnManagement);
            panelSlide.Controls.Add(panelClassRecord);
            panelSlide.Controls.Add(btnAcademics);
            panelSlide.Controls.Add(dashboard);
            panelSlide.Controls.Add(panel1);
            panelSlide.Dock = DockStyle.Left;
            panelSlide.Location = new Point(0, 0);
            panelSlide.Name = "panelSlide";
            panelSlide.Size = new Size(250, 796);
            panelSlide.TabIndex = 1;
            // 
            // btnLogOut
            // 
            btnLogOut.Dock = DockStyle.Top;
            btnLogOut.FlatAppearance.BorderSize = 0;
            btnLogOut.FlatStyle = FlatStyle.Flat;
            btnLogOut.Font = new Font("Century Gothic", 10.2F);
            btnLogOut.ForeColor = Color.White;
            btnLogOut.ImageAlign = ContentAlignment.BottomLeft;
            btnLogOut.Location = new Point(0, 450);
            btnLogOut.Name = "btnLogOut";
            btnLogOut.Padding = new Padding(10, 0, 0, 0);
            btnLogOut.Size = new Size(250, 55);
            btnLogOut.TabIndex = 13;
            btnLogOut.Text = "Log Out";
            btnLogOut.TextAlign = ContentAlignment.MiddleLeft;
            btnLogOut.UseVisualStyleBackColor = true;
            btnLogOut.Click += btnLogOut_Click;
            // 
            // panelLessonPlan
            // 
            panelLessonPlan.Controls.Add(btnTeachers);
            panelLessonPlan.Dock = DockStyle.Top;
            panelLessonPlan.Location = new Point(0, 399);
            panelLessonPlan.Name = "panelLessonPlan";
            panelLessonPlan.Size = new Size(250, 51);
            panelLessonPlan.TabIndex = 7;
            // 
            // btnTeachers
            // 
            btnTeachers.Dock = DockStyle.Top;
            btnTeachers.FlatAppearance.BorderSize = 0;
            btnTeachers.FlatStyle = FlatStyle.Flat;
            btnTeachers.Font = new Font("Century Gothic", 10.2F);
            btnTeachers.ForeColor = Color.White;
            btnTeachers.ImageAlign = ContentAlignment.MiddleRight;
            btnTeachers.Location = new Point(0, 0);
            btnTeachers.Name = "btnTeachers";
            btnTeachers.Padding = new Padding(35, 0, 0, 0);
            btnTeachers.Size = new Size(250, 55);
            btnTeachers.TabIndex = 7;
            btnTeachers.Text = "Teachers";
            btnTeachers.TextAlign = ContentAlignment.MiddleLeft;
            btnTeachers.UseVisualStyleBackColor = true;
            btnTeachers.Click += btnTeachers_Click;
            // 
            // btnManagement
            // 
            btnManagement.Dock = DockStyle.Top;
            btnManagement.FlatAppearance.BorderSize = 0;
            btnManagement.FlatStyle = FlatStyle.Flat;
            btnManagement.Font = new Font("Century Gothic", 10.2F);
            btnManagement.ForeColor = Color.White;
            btnManagement.ImageAlign = ContentAlignment.MiddleRight;
            btnManagement.Location = new Point(0, 344);
            btnManagement.Name = "btnManagement";
            btnManagement.Padding = new Padding(10, 0, 0, 0);
            btnManagement.Size = new Size(250, 55);
            btnManagement.TabIndex = 6;
            btnManagement.Text = "Management";
            btnManagement.TextAlign = ContentAlignment.MiddleLeft;
            btnManagement.UseVisualStyleBackColor = true;
            btnManagement.Click += btnManagement_Click;
            // 
            // panelClassRecord
            // 
            panelClassRecord.Controls.Add(btnAttendance);
            panelClassRecord.Controls.Add(btnClassRecord);
            panelClassRecord.Dock = DockStyle.Top;
            panelClassRecord.Location = new Point(0, 235);
            panelClassRecord.Name = "panelClassRecord";
            panelClassRecord.Size = new Size(250, 109);
            panelClassRecord.TabIndex = 5;
            // 
            // btnAttendance
            // 
            btnAttendance.Dock = DockStyle.Top;
            btnAttendance.FlatAppearance.BorderSize = 0;
            btnAttendance.FlatStyle = FlatStyle.Flat;
            btnAttendance.Font = new Font("Century Gothic", 10.2F);
            btnAttendance.ForeColor = Color.White;
            btnAttendance.ImageAlign = ContentAlignment.MiddleRight;
            btnAttendance.Location = new Point(0, 55);
            btnAttendance.Name = "btnAttendance";
            btnAttendance.Padding = new Padding(35, 0, 0, 0);
            btnAttendance.Size = new Size(250, 55);
            btnAttendance.TabIndex = 6;
            btnAttendance.Text = "Attendance";
            btnAttendance.TextAlign = ContentAlignment.MiddleLeft;
            btnAttendance.UseVisualStyleBackColor = true;
            btnAttendance.Click += btnAttendance_Click;
            // 
            // btnClassRecord
            // 
            btnClassRecord.Dock = DockStyle.Top;
            btnClassRecord.FlatAppearance.BorderSize = 0;
            btnClassRecord.FlatStyle = FlatStyle.Flat;
            btnClassRecord.Font = new Font("Century Gothic", 10.2F);
            btnClassRecord.ForeColor = Color.White;
            btnClassRecord.ImageAlign = ContentAlignment.MiddleRight;
            btnClassRecord.Location = new Point(0, 0);
            btnClassRecord.Name = "btnClassRecord";
            btnClassRecord.Padding = new Padding(35, 0, 0, 0);
            btnClassRecord.Size = new Size(250, 55);
            btnClassRecord.TabIndex = 3;
            btnClassRecord.Text = "Class Records";
            btnClassRecord.TextAlign = ContentAlignment.MiddleLeft;
            btnClassRecord.UseVisualStyleBackColor = true;
            btnClassRecord.Click += btnClassRecord_Click;
            // 
            // btnAcademics
            // 
            btnAcademics.Dock = DockStyle.Top;
            btnAcademics.FlatAppearance.BorderSize = 0;
            btnAcademics.FlatStyle = FlatStyle.Flat;
            btnAcademics.Font = new Font("Century Gothic", 10.2F);
            btnAcademics.ForeColor = Color.White;
            btnAcademics.ImageAlign = ContentAlignment.MiddleRight;
            btnAcademics.Location = new Point(0, 180);
            btnAcademics.Name = "btnAcademics";
            btnAcademics.Padding = new Padding(10, 0, 0, 0);
            btnAcademics.Size = new Size(250, 55);
            btnAcademics.TabIndex = 4;
            btnAcademics.Text = "Academics";
            btnAcademics.TextAlign = ContentAlignment.MiddleLeft;
            btnAcademics.UseVisualStyleBackColor = true;
            btnAcademics.Click += btnAcademics_Click;
            // 
            // dashboard
            // 
            dashboard.Dock = DockStyle.Top;
            dashboard.FlatAppearance.BorderSize = 0;
            dashboard.FlatStyle = FlatStyle.Flat;
            dashboard.Font = new Font("Century Gothic", 10.2F);
            dashboard.ForeColor = Color.White;
            dashboard.ImageAlign = ContentAlignment.MiddleRight;
            dashboard.Location = new Point(0, 125);
            dashboard.Name = "dashboard";
            dashboard.Size = new Size(250, 55);
            dashboard.TabIndex = 3;
            dashboard.Text = "Dashboard";
            dashboard.TextAlign = ContentAlignment.MiddleLeft;
            dashboard.UseVisualStyleBackColor = true;
            dashboard.Click += dashboard_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.SeaGreen;
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(250, 125);
            panel1.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(3, 55);
            label2.Name = "label2";
            label2.Size = new Size(229, 48);
            label2.TabIndex = 1;
            label2.Text = "A Lesson Plan and\r\nClass Record System";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Stencil", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(0, 20);
            label1.Name = "label1";
            label1.Size = new Size(187, 35);
            label1.TabIndex = 0;
            label1.Text = "EDU TRACK";
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.SeaGreen;
            panelMain.Controls.Add(label10);
            panelMain.Controls.Add(label8);
            panelMain.Controls.Add(label6);
            panelMain.Controls.Add(label4);
            panelMain.Controls.Add(label5);
            panelMain.Controls.Add(cmbQuarterFilter);
            panelMain.Controls.Add(pnlLowClasses);
            panelMain.Controls.Add(pnlTopClasses);
            panelMain.Controls.Add(pnlAlerts);
            panelMain.Controls.Add(pnlGradeChart);
            panelMain.Controls.Add(panel6);
            panelMain.Controls.Add(panel2);
            panelMain.Controls.Add(panel3);
            panelMain.Controls.Add(panel7);
            panelMain.Controls.Add(panel5);
            panelMain.Controls.Add(panel4);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(250, 0);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(1093, 796);
            panelMain.TabIndex = 3;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.White;
            label10.Location = new Point(557, 538);
            label10.Name = "label10";
            label10.Size = new Size(238, 23);
            label10.TabIndex = 24;
            label10.Text = "Low Performing Classes";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.White;
            label8.Location = new Point(48, 538);
            label8.Name = "label8";
            label8.Size = new Size(234, 23);
            label8.TabIndex = 23;
            label8.Text = "Top Performing Classes";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.White;
            label6.Location = new Point(557, 232);
            label6.Name = "label6";
            label6.Size = new Size(166, 23);
            label6.TabIndex = 22;
            label6.Text = "Critical Students";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(48, 232);
            label4.Name = "label4";
            label4.Size = new Size(219, 23);
            label4.TabIndex = 11;
            label4.Text = "Grade Level Average";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(52, 191);
            label5.Name = "label5";
            label5.Size = new Size(89, 23);
            label5.TabIndex = 21;
            label5.Text = "Quarter:";
            // 
            // cmbQuarterFilter
            // 
            cmbQuarterFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbQuarterFilter.FlatStyle = FlatStyle.Flat;
            cmbQuarterFilter.Font = new Font("Segoe UI", 10.8F);
            cmbQuarterFilter.FormattingEnabled = true;
            cmbQuarterFilter.Location = new Point(160, 191);
            cmbQuarterFilter.Name = "cmbQuarterFilter";
            cmbQuarterFilter.Size = new Size(151, 33);
            cmbQuarterFilter.TabIndex = 20;
            cmbQuarterFilter.SelectedIndexChanged += cmbQuarterFilter_SelectedIndexChanged;
            // 
            // pnlLowClasses
            // 
            pnlLowClasses.BackColor = Color.Honeydew;
            pnlLowClasses.Location = new Point(557, 564);
            pnlLowClasses.Name = "pnlLowClasses";
            pnlLowClasses.Size = new Size(512, 220);
            pnlLowClasses.TabIndex = 17;
            // 
            // pnlTopClasses
            // 
            pnlTopClasses.BackColor = Color.Honeydew;
            pnlTopClasses.Location = new Point(48, 564);
            pnlTopClasses.Name = "pnlTopClasses";
            pnlTopClasses.Size = new Size(503, 220);
            pnlTopClasses.TabIndex = 17;
            // 
            // pnlAlerts
            // 
            pnlAlerts.BackColor = Color.Honeydew;
            pnlAlerts.Location = new Point(557, 258);
            pnlAlerts.Name = "pnlAlerts";
            pnlAlerts.Size = new Size(512, 261);
            pnlAlerts.TabIndex = 17;
            // 
            // pnlGradeChart
            // 
            pnlGradeChart.BackColor = Color.Honeydew;
            pnlGradeChart.Location = new Point(48, 258);
            pnlGradeChart.Name = "pnlGradeChart";
            pnlGradeChart.Size = new Size(503, 261);
            pnlGradeChart.TabIndex = 16;
            // 
            // panel6
            // 
            panel6.BackColor = Color.MediumSeaGreen;
            panel6.Controls.Add(lblTeacherCount);
            panel6.Controls.Add(label9);
            panel6.Location = new Point(872, 73);
            panel6.Name = "panel6";
            panel6.Size = new Size(170, 98);
            panel6.TabIndex = 14;
            // 
            // lblTeacherCount
            // 
            lblTeacherCount.Font = new Font("Century Gothic", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTeacherCount.ForeColor = Color.White;
            lblTeacherCount.Location = new Point(3, 36);
            lblTeacherCount.Name = "lblTeacherCount";
            lblTeacherCount.Size = new Size(36, 40);
            lblTeacherCount.TabIndex = 1;
            lblTeacherCount.Text = "0";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.White;
            label9.Location = new Point(0, 13);
            label9.Name = "label9";
            label9.Size = new Size(97, 23);
            label9.TabIndex = 0;
            label9.Text = "Teachers";
            // 
            // panel2
            // 
            panel2.BackColor = Color.MediumSeaGreen;
            panel2.Controls.Add(lblLowAttendance);
            panel2.Controls.Add(lbl);
            panel2.Location = new Point(679, 73);
            panel2.Name = "panel2";
            panel2.Size = new Size(169, 98);
            panel2.TabIndex = 15;
            // 
            // lblLowAttendance
            // 
            lblLowAttendance.Font = new Font("Century Gothic", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLowAttendance.ForeColor = Color.White;
            lblLowAttendance.Location = new Point(0, 52);
            lblLowAttendance.Name = "lblLowAttendance";
            lblLowAttendance.Size = new Size(36, 40);
            lblLowAttendance.TabIndex = 1;
            lblLowAttendance.Text = "0";
            // 
            // lbl
            // 
            lbl.AutoSize = true;
            lbl.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl.ForeColor = Color.White;
            lbl.Location = new Point(3, 0);
            lbl.Name = "lbl";
            lbl.Size = new Size(126, 46);
            lbl.TabIndex = 0;
            lbl.Text = "Student \r\nAttendance";
            // 
            // panel3
            // 
            panel3.BackColor = Color.MediumSeaGreen;
            panel3.Controls.Add(lblFailingCount);
            panel3.Controls.Add(label7);
            panel3.Location = new Point(475, 73);
            panel3.Name = "panel3";
            panel3.Size = new Size(170, 98);
            panel3.TabIndex = 13;
            // 
            // lblFailingCount
            // 
            lblFailingCount.AutoSize = true;
            lblFailingCount.Font = new Font("Century Gothic", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFailingCount.ForeColor = Color.White;
            lblFailingCount.Location = new Point(3, 36);
            lblFailingCount.Name = "lblFailingCount";
            lblFailingCount.Size = new Size(36, 40);
            lblFailingCount.TabIndex = 1;
            lblFailingCount.Text = "0";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(3, 13);
            label7.Name = "label7";
            label7.Size = new Size(83, 23);
            label7.TabIndex = 0;
            label7.Text = "Failures";
            // 
            // panel7
            // 
            panel7.BackColor = Color.MediumSeaGreen;
            panel7.Controls.Add(lblSchoolAverage);
            panel7.Controls.Add(ttlClassAverage);
            panel7.Location = new Point(272, 73);
            panel7.Name = "panel7";
            panel7.Size = new Size(170, 98);
            panel7.TabIndex = 12;
            // 
            // lblSchoolAverage
            // 
            lblSchoolAverage.AutoSize = true;
            lblSchoolAverage.Font = new Font("Century Gothic", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSchoolAverage.ForeColor = Color.White;
            lblSchoolAverage.Location = new Point(3, 36);
            lblSchoolAverage.Name = "lblSchoolAverage";
            lblSchoolAverage.Size = new Size(36, 40);
            lblSchoolAverage.TabIndex = 1;
            lblSchoolAverage.Text = "0";
            // 
            // ttlClassAverage
            // 
            ttlClassAverage.AutoSize = true;
            ttlClassAverage.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ttlClassAverage.ForeColor = Color.White;
            ttlClassAverage.Location = new Point(3, 10);
            ttlClassAverage.Name = "ttlClassAverage";
            ttlClassAverage.Size = new Size(166, 23);
            ttlClassAverage.TabIndex = 0;
            ttlClassAverage.Text = "School Average";
            // 
            // panel5
            // 
            panel5.BackColor = Color.MediumSeaGreen;
            panel5.Controls.Add(ttlStudent);
            panel5.Controls.Add(label3);
            panel5.Location = new Point(68, 73);
            panel5.Name = "panel5";
            panel5.Size = new Size(170, 98);
            panel5.TabIndex = 11;
            // 
            // ttlStudent
            // 
            ttlStudent.AutoSize = true;
            ttlStudent.Font = new Font("Century Gothic", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ttlStudent.ForeColor = Color.White;
            ttlStudent.Location = new Point(3, 36);
            ttlStudent.Name = "ttlStudent";
            ttlStudent.Size = new Size(36, 40);
            ttlStudent.TabIndex = 1;
            ttlStudent.Text = "0";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(3, 10);
            label3.Name = "label3";
            label3.Size = new Size(142, 23);
            label3.TabIndex = 0;
            label3.Text = "Total Students";
            // 
            // panel4
            // 
            panel4.BackColor = Color.SeaGreen;
            panel4.Controls.Add(TitleLabel);
            panel4.Controls.Add(lblQuarterBadge);
            panel4.Dock = DockStyle.Top;
            panel4.Location = new Point(0, 0);
            panel4.Name = "panel4";
            panel4.Size = new Size(1093, 49);
            panel4.TabIndex = 4;
            // 
            // TitleLabel
            // 
            TitleLabel.AutoSize = true;
            TitleLabel.Font = new Font("Stencil", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TitleLabel.ForeColor = Color.White;
            TitleLabel.Location = new Point(17, 13);
            TitleLabel.Name = "TitleLabel";
            TitleLabel.Size = new Size(135, 24);
            TitleLabel.TabIndex = 0;
            TitleLabel.Text = "Dashboard";
            // 
            // lblQuarterBadge
            // 
            lblQuarterBadge.AutoSize = true;
            lblQuarterBadge.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQuarterBadge.ForeColor = Color.White;
            lblQuarterBadge.Location = new Point(802, 13);
            lblQuarterBadge.Name = "lblQuarterBadge";
            lblQuarterBadge.Size = new Size(152, 23);
            lblQuarterBadge.TabIndex = 10;
            lblQuarterBadge.Text = "Class Average";
            // 
            // PrincipalForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1343, 796);
            Controls.Add(panelMain);
            Controls.Add(panelSlide);
            IsMdiContainer = true;
            Name = "PrincipalForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PrincipalForm";
            Load += PrincipalForm_Load;
            panelSlide.ResumeLayout(false);
            panelLessonPlan.ResumeLayout(false);
            panelClassRecord.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panelMain.ResumeLayout(false);
            panelMain.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelSlide;
        private Button btnLogOut;
        private Panel panelLessonPlan;
        private Button btnTeachers;
        private Button btnManagement;
        private Panel panelClassRecord;
        private Button btnAttendance;
        private Button btnClassRecord;
        private Button btnAcademics;
        private Button dashboard;
        private Panel panel1;
        private Label label2;
        private Label label1;
        private Panel panelMain;
        private Panel panel4;
        private Label TitleLabel;
        private Label lblQuarterBadge;
        private Panel panel6;
        private Label lblTeacherCount;
        private Label label9;
        private Panel panel2;
        private Label lblLowAttendance;
        private Label lbl;
        private Panel panel3;
        private Label lblFailingCount;
        private Label label7;
        private Panel panel7;
        private Label lblSchoolAverage;
        private Label ttlClassAverage;
        private Panel panel5;
        private Label ttlStudent;
        private Label label3;
        private Panel pnlAlerts;
        private Panel pnlGradeChart;
        private Panel pnlLowClasses;
        private Panel pnlTopClasses;
        private Label label5;
        private ComboBox cmbQuarterFilter;
        private Label label10;
        private Label label8;
        private Label label6;
        private Label label4;
    }
}