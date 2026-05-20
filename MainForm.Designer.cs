namespace FinalProject
{
    partial class MainForm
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
            btnTeacherProf = new Button();
            panelAnalytics = new Panel();
            btnQuaSummary = new Button();
            btnFailing = new Button();
            btnTop10 = new Button();
            btnAnalytics = new Button();
            panelLessonPlan = new Panel();
            btnViewLesson = new Button();
            btnLessonPlan = new Button();
            panelClassRecord = new Panel();
            btnAttendance = new Button();
            btnStudentList = new Button();
            btnGradeEntry = new Button();
            btnClassRecord = new Button();
            dashboard = new Button();
            panel1 = new Panel();
            label2 = new Label();
            label1 = new Label();
            panelMain = new Panel();
            pnlChart = new Panel();
            label5 = new Label();
            cmbQuarterFilter = new ComboBox();
            label4 = new Label();
            cmbSubjectFilter = new ComboBox();
            lblActiveContext = new Label();
            panel6 = new Panel();
            lblLowest = new Label();
            label9 = new Label();
            panel2 = new Panel();
            lblHighest = new Label();
            lbl = new Label();
            panel3 = new Panel();
            lblPassing = new Label();
            label7 = new Label();
            panel7 = new Panel();
            classAve = new Label();
            ttlClassAverage = new Label();
            panel5 = new Panel();
            ttlStudent = new Label();
            label3 = new Label();
            panel4 = new Panel();
            lblQuarterBadge = new Label();
            TitleLabel = new Label();
            panelSlide.SuspendLayout();
            panelAnalytics.SuspendLayout();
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
            panelSlide.Controls.Add(btnTeacherProf);
            panelSlide.Controls.Add(panelAnalytics);
            panelSlide.Controls.Add(btnAnalytics);
            panelSlide.Controls.Add(panelLessonPlan);
            panelSlide.Controls.Add(btnLessonPlan);
            panelSlide.Controls.Add(panelClassRecord);
            panelSlide.Controls.Add(btnClassRecord);
            panelSlide.Controls.Add(dashboard);
            panelSlide.Controls.Add(panel1);
            panelSlide.Dock = DockStyle.Left;
            panelSlide.Location = new Point(0, 0);
            panelSlide.Name = "panelSlide";
            panelSlide.Size = new Size(250, 649);
            panelSlide.TabIndex = 0;
            // 
            // btnLogOut
            // 
            btnLogOut.Dock = DockStyle.Top;
            btnLogOut.FlatAppearance.BorderSize = 0;
            btnLogOut.FlatStyle = FlatStyle.Flat;
            btnLogOut.Font = new Font("Century Gothic", 10.2F);
            btnLogOut.ForeColor = Color.White;
            btnLogOut.ImageAlign = ContentAlignment.BottomLeft;
            btnLogOut.Location = new Point(0, 777);
            btnLogOut.Name = "btnLogOut";
            btnLogOut.Padding = new Padding(10, 0, 0, 0);
            btnLogOut.Size = new Size(229, 55);
            btnLogOut.TabIndex = 13;
            btnLogOut.Text = "Log Out";
            btnLogOut.TextAlign = ContentAlignment.MiddleLeft;
            btnLogOut.UseVisualStyleBackColor = true;
            btnLogOut.Click += btnLogOut_Click;
            // 
            // btnTeacherProf
            // 
            btnTeacherProf.Dock = DockStyle.Top;
            btnTeacherProf.FlatAppearance.BorderSize = 0;
            btnTeacherProf.FlatStyle = FlatStyle.Flat;
            btnTeacherProf.Font = new Font("Century Gothic", 10.2F);
            btnTeacherProf.ForeColor = Color.White;
            btnTeacherProf.ImageAlign = ContentAlignment.BottomLeft;
            btnTeacherProf.Location = new Point(0, 722);
            btnTeacherProf.Name = "btnTeacherProf";
            btnTeacherProf.Padding = new Padding(10, 0, 0, 0);
            btnTeacherProf.Size = new Size(229, 55);
            btnTeacherProf.TabIndex = 12;
            btnTeacherProf.Text = "Teacher Profile";
            btnTeacherProf.TextAlign = ContentAlignment.MiddleLeft;
            btnTeacherProf.UseVisualStyleBackColor = true;
            btnTeacherProf.Click += btnTeacherProf_Click;
            // 
            // panelAnalytics
            // 
            panelAnalytics.Controls.Add(btnQuaSummary);
            panelAnalytics.Controls.Add(btnFailing);
            panelAnalytics.Controls.Add(btnTop10);
            panelAnalytics.Dock = DockStyle.Top;
            panelAnalytics.Location = new Point(0, 557);
            panelAnalytics.Name = "panelAnalytics";
            panelAnalytics.Size = new Size(229, 165);
            panelAnalytics.TabIndex = 10;
            // 
            // btnQuaSummary
            // 
            btnQuaSummary.Dock = DockStyle.Top;
            btnQuaSummary.FlatAppearance.BorderSize = 0;
            btnQuaSummary.FlatStyle = FlatStyle.Flat;
            btnQuaSummary.Font = new Font("Century Gothic", 10.2F);
            btnQuaSummary.ForeColor = Color.White;
            btnQuaSummary.ImageAlign = ContentAlignment.MiddleRight;
            btnQuaSummary.Location = new Point(0, 110);
            btnQuaSummary.Name = "btnQuaSummary";
            btnQuaSummary.Padding = new Padding(35, 0, 0, 0);
            btnQuaSummary.Size = new Size(229, 55);
            btnQuaSummary.TabIndex = 11;
            btnQuaSummary.Text = "Quarterly Summary";
            btnQuaSummary.TextAlign = ContentAlignment.MiddleLeft;
            btnQuaSummary.UseVisualStyleBackColor = true;
            btnQuaSummary.Click += btnQuaSummary_Click;
            // 
            // btnFailing
            // 
            btnFailing.Dock = DockStyle.Top;
            btnFailing.FlatAppearance.BorderSize = 0;
            btnFailing.FlatStyle = FlatStyle.Flat;
            btnFailing.Font = new Font("Century Gothic", 10.2F);
            btnFailing.ForeColor = Color.White;
            btnFailing.ImageAlign = ContentAlignment.MiddleRight;
            btnFailing.Location = new Point(0, 55);
            btnFailing.Name = "btnFailing";
            btnFailing.Padding = new Padding(35, 0, 0, 0);
            btnFailing.Size = new Size(229, 55);
            btnFailing.TabIndex = 10;
            btnFailing.Text = "Failing Students";
            btnFailing.TextAlign = ContentAlignment.MiddleLeft;
            btnFailing.UseVisualStyleBackColor = true;
            btnFailing.Click += btnFailing_Click;
            // 
            // btnTop10
            // 
            btnTop10.Dock = DockStyle.Top;
            btnTop10.FlatAppearance.BorderSize = 0;
            btnTop10.FlatStyle = FlatStyle.Flat;
            btnTop10.Font = new Font("Century Gothic", 10.2F);
            btnTop10.ForeColor = Color.White;
            btnTop10.ImageAlign = ContentAlignment.MiddleRight;
            btnTop10.Location = new Point(0, 0);
            btnTop10.Name = "btnTop10";
            btnTop10.Padding = new Padding(35, 0, 0, 0);
            btnTop10.Size = new Size(229, 55);
            btnTop10.TabIndex = 9;
            btnTop10.Text = "Top 10 Students";
            btnTop10.TextAlign = ContentAlignment.MiddleLeft;
            btnTop10.UseVisualStyleBackColor = true;
            btnTop10.Click += btnTop10_Click;
            // 
            // btnAnalytics
            // 
            btnAnalytics.Dock = DockStyle.Top;
            btnAnalytics.FlatAppearance.BorderSize = 0;
            btnAnalytics.FlatStyle = FlatStyle.Flat;
            btnAnalytics.Font = new Font("Century Gothic", 10.2F);
            btnAnalytics.ForeColor = Color.White;
            btnAnalytics.ImageAlign = ContentAlignment.MiddleRight;
            btnAnalytics.Location = new Point(0, 502);
            btnAnalytics.Name = "btnAnalytics";
            btnAnalytics.Padding = new Padding(10, 0, 0, 0);
            btnAnalytics.Size = new Size(229, 55);
            btnAnalytics.TabIndex = 9;
            btnAnalytics.Text = "Analytics";
            btnAnalytics.TextAlign = ContentAlignment.MiddleLeft;
            btnAnalytics.UseVisualStyleBackColor = true;
            btnAnalytics.Click += btnAnalytics_Click;
            // 
            // panelLessonPlan
            // 
            panelLessonPlan.Controls.Add(btnViewLesson);
            panelLessonPlan.Dock = DockStyle.Top;
            panelLessonPlan.Location = new Point(0, 451);
            panelLessonPlan.Name = "panelLessonPlan";
            panelLessonPlan.Size = new Size(229, 51);
            panelLessonPlan.TabIndex = 7;
            // 
            // btnViewLesson
            // 
            btnViewLesson.Dock = DockStyle.Top;
            btnViewLesson.FlatAppearance.BorderSize = 0;
            btnViewLesson.FlatStyle = FlatStyle.Flat;
            btnViewLesson.Font = new Font("Century Gothic", 10.2F);
            btnViewLesson.ForeColor = Color.White;
            btnViewLesson.ImageAlign = ContentAlignment.MiddleRight;
            btnViewLesson.Location = new Point(0, 0);
            btnViewLesson.Name = "btnViewLesson";
            btnViewLesson.Padding = new Padding(35, 0, 0, 0);
            btnViewLesson.Size = new Size(229, 55);
            btnViewLesson.TabIndex = 7;
            btnViewLesson.Text = "View Lesson Plan";
            btnViewLesson.TextAlign = ContentAlignment.MiddleLeft;
            btnViewLesson.UseVisualStyleBackColor = true;
            btnViewLesson.Click += btnViewLesson_Click;
            // 
            // btnLessonPlan
            // 
            btnLessonPlan.Dock = DockStyle.Top;
            btnLessonPlan.FlatAppearance.BorderSize = 0;
            btnLessonPlan.FlatStyle = FlatStyle.Flat;
            btnLessonPlan.Font = new Font("Century Gothic", 10.2F);
            btnLessonPlan.ForeColor = Color.White;
            btnLessonPlan.ImageAlign = ContentAlignment.MiddleRight;
            btnLessonPlan.Location = new Point(0, 396);
            btnLessonPlan.Name = "btnLessonPlan";
            btnLessonPlan.Padding = new Padding(10, 0, 0, 0);
            btnLessonPlan.Size = new Size(229, 55);
            btnLessonPlan.TabIndex = 6;
            btnLessonPlan.Text = "Lesson Plan";
            btnLessonPlan.TextAlign = ContentAlignment.MiddleLeft;
            btnLessonPlan.UseVisualStyleBackColor = true;
            btnLessonPlan.Click += btnLessonPlan_Click;
            // 
            // panelClassRecord
            // 
            panelClassRecord.Controls.Add(btnAttendance);
            panelClassRecord.Controls.Add(btnStudentList);
            panelClassRecord.Controls.Add(btnGradeEntry);
            panelClassRecord.Dock = DockStyle.Top;
            panelClassRecord.Location = new Point(0, 235);
            panelClassRecord.Name = "panelClassRecord";
            panelClassRecord.Size = new Size(229, 161);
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
            btnAttendance.Location = new Point(0, 110);
            btnAttendance.Name = "btnAttendance";
            btnAttendance.Padding = new Padding(35, 0, 0, 0);
            btnAttendance.Size = new Size(229, 55);
            btnAttendance.TabIndex = 6;
            btnAttendance.Text = "Attendance";
            btnAttendance.TextAlign = ContentAlignment.MiddleLeft;
            btnAttendance.UseVisualStyleBackColor = true;
            btnAttendance.Click += btnAttendance_Click;
            // 
            // btnStudentList
            // 
            btnStudentList.Dock = DockStyle.Top;
            btnStudentList.FlatAppearance.BorderSize = 0;
            btnStudentList.FlatStyle = FlatStyle.Flat;
            btnStudentList.Font = new Font("Century Gothic", 10.2F);
            btnStudentList.ForeColor = Color.White;
            btnStudentList.ImageAlign = ContentAlignment.MiddleRight;
            btnStudentList.Location = new Point(0, 55);
            btnStudentList.Name = "btnStudentList";
            btnStudentList.Padding = new Padding(35, 0, 0, 0);
            btnStudentList.Size = new Size(229, 55);
            btnStudentList.TabIndex = 5;
            btnStudentList.Text = "Student List";
            btnStudentList.TextAlign = ContentAlignment.MiddleLeft;
            btnStudentList.UseVisualStyleBackColor = true;
            btnStudentList.Click += btnStudentList_Click;
            // 
            // btnGradeEntry
            // 
            btnGradeEntry.Dock = DockStyle.Top;
            btnGradeEntry.FlatAppearance.BorderSize = 0;
            btnGradeEntry.FlatStyle = FlatStyle.Flat;
            btnGradeEntry.Font = new Font("Century Gothic", 10.2F);
            btnGradeEntry.ForeColor = Color.White;
            btnGradeEntry.ImageAlign = ContentAlignment.MiddleRight;
            btnGradeEntry.Location = new Point(0, 0);
            btnGradeEntry.Name = "btnGradeEntry";
            btnGradeEntry.Padding = new Padding(35, 0, 0, 0);
            btnGradeEntry.Size = new Size(229, 55);
            btnGradeEntry.TabIndex = 3;
            btnGradeEntry.Text = "Grade Entry";
            btnGradeEntry.TextAlign = ContentAlignment.MiddleLeft;
            btnGradeEntry.UseVisualStyleBackColor = true;
            btnGradeEntry.Click += btnGradeEntry_Click;
            // 
            // btnClassRecord
            // 
            btnClassRecord.Dock = DockStyle.Top;
            btnClassRecord.FlatAppearance.BorderSize = 0;
            btnClassRecord.FlatStyle = FlatStyle.Flat;
            btnClassRecord.Font = new Font("Century Gothic", 10.2F);
            btnClassRecord.ForeColor = Color.White;
            btnClassRecord.ImageAlign = ContentAlignment.MiddleRight;
            btnClassRecord.Location = new Point(0, 180);
            btnClassRecord.Name = "btnClassRecord";
            btnClassRecord.Padding = new Padding(10, 0, 0, 0);
            btnClassRecord.Size = new Size(229, 55);
            btnClassRecord.TabIndex = 4;
            btnClassRecord.Text = "Class Record";
            btnClassRecord.TextAlign = ContentAlignment.MiddleLeft;
            btnClassRecord.UseVisualStyleBackColor = true;
            btnClassRecord.Click += btnClassRecord_Click;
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
            dashboard.Size = new Size(229, 55);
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
            panel1.Size = new Size(229, 125);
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
            panelMain.Controls.Add(pnlChart);
            panelMain.Controls.Add(label5);
            panelMain.Controls.Add(cmbQuarterFilter);
            panelMain.Controls.Add(label4);
            panelMain.Controls.Add(cmbSubjectFilter);
            panelMain.Controls.Add(lblActiveContext);
            panelMain.Controls.Add(panel6);
            panelMain.Controls.Add(panel2);
            panelMain.Controls.Add(panel3);
            panelMain.Controls.Add(panel7);
            panelMain.Controls.Add(panel5);
            panelMain.Controls.Add(panel4);
            panelMain.Dock = DockStyle.Top;
            panelMain.Font = new Font("Segoe UI", 10.8F);
            panelMain.Location = new Point(250, 0);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(1178, 649);
            panelMain.TabIndex = 2;
            // 
            // pnlChart
            // 
            pnlChart.BackColor = Color.MediumSeaGreen;
            pnlChart.Location = new Point(58, 290);
            pnlChart.Name = "pnlChart";
            pnlChart.Size = new Size(1058, 322);
            pnlChart.TabIndex = 14;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(407, 235);
            label5.Name = "label5";
            label5.Size = new Size(89, 23);
            label5.TabIndex = 13;
            label5.Text = "Quarter:";
            // 
            // cmbQuarterFilter
            // 
            cmbQuarterFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbQuarterFilter.FlatStyle = FlatStyle.Flat;
            cmbQuarterFilter.Font = new Font("Segoe UI", 10.8F);
            cmbQuarterFilter.FormattingEnabled = true;
            cmbQuarterFilter.Location = new Point(515, 235);
            cmbQuarterFilter.Name = "cmbQuarterFilter";
            cmbQuarterFilter.Size = new Size(151, 33);
            cmbQuarterFilter.TabIndex = 12;
            cmbQuarterFilter.SelectedIndexChanged += cmbQuarterFilter_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(60, 235);
            label4.Name = "label4";
            label4.Size = new Size(88, 23);
            label4.TabIndex = 11;
            label4.Text = "Subject:";
            // 
            // cmbSubjectFilter
            // 
            cmbSubjectFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSubjectFilter.FlatStyle = FlatStyle.Flat;
            cmbSubjectFilter.Font = new Font("Segoe UI", 10.8F);
            cmbSubjectFilter.FormattingEnabled = true;
            cmbSubjectFilter.Location = new Point(168, 235);
            cmbSubjectFilter.Name = "cmbSubjectFilter";
            cmbSubjectFilter.Size = new Size(151, 33);
            cmbSubjectFilter.TabIndex = 10;
            cmbSubjectFilter.SelectedIndexChanged += cmbSubjectFilter_SelectedIndexChanged;
            // 
            // lblActiveContext
            // 
            lblActiveContext.AutoSize = true;
            lblActiveContext.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblActiveContext.ForeColor = Color.White;
            lblActiveContext.Location = new Point(17, 67);
            lblActiveContext.Name = "lblActiveContext";
            lblActiveContext.Size = new Size(152, 23);
            lblActiveContext.TabIndex = 3;
            lblActiveContext.Text = "Class Average";
            // 
            // panel6
            // 
            panel6.BackColor = Color.MediumSeaGreen;
            panel6.Controls.Add(lblLowest);
            panel6.Controls.Add(label9);
            panel6.Location = new Point(923, 107);
            panel6.Name = "panel6";
            panel6.Size = new Size(170, 98);
            panel6.TabIndex = 9;
            // 
            // lblLowest
            // 
            lblLowest.Font = new Font("Century Gothic", 10F, FontStyle.Bold);
            lblLowest.ForeColor = Color.White;
            lblLowest.Location = new Point(3, 36);
            lblLowest.Name = "lblLowest";
            lblLowest.Size = new Size(128, 40);
            lblLowest.TabIndex = 1;
            lblLowest.Text = "0";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.White;
            label9.Location = new Point(0, 13);
            label9.Name = "label9";
            label9.Size = new Size(167, 23);
            label9.TabIndex = 0;
            label9.Text = "Needs Attention";
            // 
            // panel2
            // 
            panel2.BackColor = Color.MediumSeaGreen;
            panel2.Controls.Add(lblHighest);
            panel2.Controls.Add(lbl);
            panel2.Location = new Point(700, 107);
            panel2.Name = "panel2";
            panel2.Size = new Size(170, 98);
            panel2.TabIndex = 9;
            // 
            // lblHighest
            // 
            lblHighest.Font = new Font("Century Gothic", 10F, FontStyle.Bold);
            lblHighest.ForeColor = Color.White;
            lblHighest.Location = new Point(3, 36);
            lblHighest.Name = "lblHighest";
            lblHighest.Size = new Size(128, 40);
            lblHighest.TabIndex = 1;
            lblHighest.Text = "0";
            // 
            // lbl
            // 
            lbl.AutoSize = true;
            lbl.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl.ForeColor = Color.White;
            lbl.Location = new Point(0, 13);
            lbl.Name = "lbl";
            lbl.Size = new Size(122, 23);
            lbl.TabIndex = 0;
            lbl.Text = "Top Student";
            // 
            // panel3
            // 
            panel3.BackColor = Color.MediumSeaGreen;
            panel3.Controls.Add(lblPassing);
            panel3.Controls.Add(label7);
            panel3.Location = new Point(496, 107);
            panel3.Name = "panel3";
            panel3.Size = new Size(170, 98);
            panel3.TabIndex = 8;
            // 
            // lblPassing
            // 
            lblPassing.Font = new Font("Century Gothic", 15F, FontStyle.Bold);
            lblPassing.ForeColor = Color.White;
            lblPassing.Location = new Point(3, 36);
            lblPassing.Name = "lblPassing";
            lblPassing.Size = new Size(115, 49);
            lblPassing.TabIndex = 1;
            lblPassing.Text = "0";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(3, 13);
            label7.Name = "label7";
            label7.Size = new Size(82, 23);
            label7.TabIndex = 0;
            label7.Text = "Passing";
            // 
            // panel7
            // 
            panel7.BackColor = Color.MediumSeaGreen;
            panel7.Controls.Add(classAve);
            panel7.Controls.Add(ttlClassAverage);
            panel7.Location = new Point(293, 107);
            panel7.Name = "panel7";
            panel7.Size = new Size(170, 98);
            panel7.TabIndex = 7;
            // 
            // classAve
            // 
            classAve.AutoSize = true;
            classAve.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            classAve.ForeColor = Color.White;
            classAve.Location = new Point(3, 10);
            classAve.Name = "classAve";
            classAve.Size = new Size(152, 23);
            classAve.TabIndex = 1;
            classAve.Text = "Class Average";
            // 
            // ttlClassAverage
            // 
            ttlClassAverage.AutoSize = true;
            ttlClassAverage.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ttlClassAverage.ForeColor = Color.White;
            ttlClassAverage.Location = new Point(3, 36);
            ttlClassAverage.Name = "ttlClassAverage";
            ttlClassAverage.Size = new Size(152, 23);
            ttlClassAverage.TabIndex = 0;
            ttlClassAverage.Text = "Class Average";
            // 
            // panel5
            // 
            panel5.BackColor = Color.MediumSeaGreen;
            panel5.Controls.Add(ttlStudent);
            panel5.Controls.Add(label3);
            panel5.Location = new Point(89, 107);
            panel5.Name = "panel5";
            panel5.Size = new Size(170, 98);
            panel5.TabIndex = 5;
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
            panel4.Controls.Add(lblQuarterBadge);
            panel4.Controls.Add(TitleLabel);
            panel4.Dock = DockStyle.Top;
            panel4.Location = new Point(0, 0);
            panel4.Name = "panel4";
            panel4.Size = new Size(1178, 49);
            panel4.TabIndex = 4;
            // 
            // lblQuarterBadge
            // 
            lblQuarterBadge.AutoSize = true;
            lblQuarterBadge.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQuarterBadge.ForeColor = Color.White;
            lblQuarterBadge.Location = new Point(892, 12);
            lblQuarterBadge.Name = "lblQuarterBadge";
            lblQuarterBadge.Size = new Size(152, 23);
            lblQuarterBadge.TabIndex = 2;
            lblQuarterBadge.Text = "Class Average";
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
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1428, 649);
            Controls.Add(panelMain);
            Controls.Add(panelSlide);
            IsMdiContainer = true;
            Name = "MainForm";
            Load += MainForm_Load;
            panelSlide.ResumeLayout(false);
            panelAnalytics.ResumeLayout(false);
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
        private Panel panel1;
        private Button btnClassRecord;
        private Button dashboard;
        private Panel panelClassRecord;
        private Button btnStudentList;
        private Button btnGradeEntry;
        private Panel panelLessonPlan;
        private Button btnViewLesson;
        private Button btnLessonPlan;
        private Button btnLogOut;
        private Button btnTeacherProf;
        private Panel panelAnalytics;
        private Button btnQuaSummary;
        private Button btnFailing;
        private Button btnTop10;
        private Button btnAnalytics;
        private Label label2;
        private Label label1;
        private Panel panelMain;
        private Panel panel4;
        private Label TitleLabel;
        private Panel panel5;
        private Label ttlStudent;
        private Label label3;
        private Panel panel7;
        private Label classAve;
        private Label ttlClassAverage;
        private Button btnAttendance;
        private Panel panel6;
        private Label lblLowest;
        private Label label9;
        private Panel panel2;
        private Label lblHighest;
        private Label lbl;
        private Panel panel3;
        private Label lblPassing;
        private Label label7;
        private Label lblQuarterBadge;
        private Label lblActiveContext;
        private Label label4;
        private ComboBox cmbSubjectFilter;
        private Label label5;
        private ComboBox cmbQuarterFilter;
        private Panel pnlChart;
    }
}