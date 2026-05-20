namespace FinalProject
{
    partial class LessonManager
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
            groupBox1 = new GroupBox();
            label6 = new Label();
            cmbUploadGrade = new ComboBox();
            label5 = new Label();
            cmbUploadSubject = new ComboBox();
            btnAdd = new Button();
            panel1 = new Panel();
            label3 = new Label();
            cmbGrade = new ComboBox();
            label2 = new Label();
            cmbStatus = new ComboBox();
            label1 = new Label();
            cmbSubject = new ComboBox();
            label4 = new Label();
            txtSearchLesson = new TextBox();
            btnDelete = new Button();
            panel2 = new Panel();
            panel4 = new Panel();
            lblPreviewDate = new Label();
            label11 = new Label();
            lblPreviewSize = new Label();
            label10 = new Label();
            lblPreviewStatus = new Label();
            label9 = new Label();
            lblPreviewSubject = new Label();
            label8 = new Label();
            lblPreviewGrade = new Label();
            label7 = new Label();
            lblPreviewName = new Label();
            panel3 = new Panel();
            btnMarkComplete = new Button();
            btnDownload = new Button();
            btnView = new Button();
            dgvLessons = new DataGridView();
            groupBox1.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLessons).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(cmbUploadGrade);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(cmbUploadSubject);
            groupBox1.Controls.Add(btnAdd);
            groupBox1.Location = new Point(518, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(421, 165);
            groupBox1.TabIndex = 24;
            groupBox1.TabStop = false;
            groupBox1.Text = "Upload New Lesson Plan";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(20, 89);
            label6.Name = "label6";
            label6.Size = new Size(103, 23);
            label6.TabIndex = 36;
            label6.Text = "Grade Level:";
            // 
            // cmbUploadGrade
            // 
            cmbUploadGrade.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUploadGrade.FormattingEnabled = true;
            cmbUploadGrade.Location = new Point(20, 119);
            cmbUploadGrade.Name = "cmbUploadGrade";
            cmbUploadGrade.Size = new Size(172, 28);
            cmbUploadGrade.TabIndex = 35;
            cmbUploadGrade.SelectedIndexChanged += cmbUploadGrade_SelectedIndexChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(19, 33);
            label5.Name = "label5";
            label5.Size = new Size(70, 23);
            label5.TabIndex = 32;
            label5.Text = "Subject:";
            // 
            // cmbUploadSubject
            // 
            cmbUploadSubject.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUploadSubject.FormattingEnabled = true;
            cmbUploadSubject.Items.AddRange(new object[] { "1", "2", "3", "4" });
            cmbUploadSubject.Location = new Point(20, 59);
            cmbUploadSubject.Name = "cmbUploadSubject";
            cmbUploadSubject.Size = new Size(172, 28);
            cmbUploadSubject.TabIndex = 31;
            cmbUploadSubject.SelectedIndexChanged += cmbUploadSubject_SelectedIndexChanged;
            // 
            // btnAdd
            // 
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Location = new Point(230, 51);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(140, 34);
            btnAdd.TabIndex = 26;
            btnAdd.Text = "Upload Lesson";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(label3);
            panel1.Controls.Add(groupBox1);
            panel1.Controls.Add(cmbGrade);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(cmbStatus);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(cmbSubject);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(txtSearchLesson);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(963, 190);
            panel1.TabIndex = 25;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(84, 136);
            label3.Name = "label3";
            label3.Size = new Size(103, 23);
            label3.TabIndex = 34;
            label3.Text = "Grade Level:";
            // 
            // cmbGrade
            // 
            cmbGrade.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGrade.FormattingEnabled = true;
            cmbGrade.Items.AddRange(new object[] { "1", "2", "3", "4" });
            cmbGrade.Location = new Point(193, 135);
            cmbGrade.Name = "cmbGrade";
            cmbGrade.Size = new Size(172, 28);
            cmbGrade.TabIndex = 33;
            cmbGrade.SelectedIndexChanged += cmbGrade_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(84, 102);
            label2.Name = "label2";
            label2.Size = new Size(60, 23);
            label2.TabIndex = 32;
            label2.Text = "Status:";
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "1", "2", "3", "4" });
            cmbStatus.Location = new Point(193, 101);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(172, 28);
            cmbStatus.TabIndex = 31;
            cmbStatus.SelectedIndexChanged += cmbFilterStatus_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(84, 68);
            label1.Name = "label1";
            label1.Size = new Size(70, 23);
            label1.TabIndex = 30;
            label1.Text = "Subject:";
            // 
            // cmbSubject
            // 
            cmbSubject.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSubject.FormattingEnabled = true;
            cmbSubject.Items.AddRange(new object[] { "1", "2", "3", "4" });
            cmbSubject.Location = new Point(193, 67);
            cmbSubject.Name = "cmbSubject";
            cmbSubject.Size = new Size(172, 28);
            cmbSubject.TabIndex = 29;
            cmbSubject.SelectedIndexChanged += cmbFilterSubject_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(68, 17);
            label4.Name = "label4";
            label4.Size = new Size(137, 28);
            label4.TabIndex = 25;
            label4.Text = "Search Lesson:";
            // 
            // txtSearchLesson
            // 
            txtSearchLesson.BorderStyle = BorderStyle.FixedSingle;
            txtSearchLesson.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearchLesson.Location = new Point(229, 15);
            txtSearchLesson.Name = "txtSearchLesson";
            txtSearchLesson.Size = new Size(254, 34);
            txtSearchLesson.TabIndex = 24;
            txtSearchLesson.TextChanged += txtSearchLesson_TextChanged;
            // 
            // btnDelete
            // 
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Location = new Point(48, 133);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(180, 34);
            btnDelete.TabIndex = 27;
            btnDelete.Text = "Delete Lesson";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click_1;
            // 
            // panel2
            // 
            panel2.Controls.Add(panel4);
            panel2.Controls.Add(panel3);
            panel2.Dock = DockStyle.Right;
            panel2.Location = new Point(656, 190);
            panel2.Name = "panel2";
            panel2.Size = new Size(307, 478);
            panel2.TabIndex = 27;
            // 
            // panel4
            // 
            panel4.Controls.Add(lblPreviewDate);
            panel4.Controls.Add(label11);
            panel4.Controls.Add(lblPreviewSize);
            panel4.Controls.Add(label10);
            panel4.Controls.Add(lblPreviewStatus);
            panel4.Controls.Add(label9);
            panel4.Controls.Add(lblPreviewSubject);
            panel4.Controls.Add(label8);
            panel4.Controls.Add(lblPreviewGrade);
            panel4.Controls.Add(label7);
            panel4.Controls.Add(lblPreviewName);
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(0, 0);
            panel4.Name = "panel4";
            panel4.Size = new Size(307, 299);
            panel4.TabIndex = 40;
            // 
            // lblPreviewDate
            // 
            lblPreviewDate.AutoSize = true;
            lblPreviewDate.Font = new Font("Segoe UI", 10F);
            lblPreviewDate.Location = new Point(174, 199);
            lblPreviewDate.Name = "lblPreviewDate";
            lblPreviewDate.Size = new Size(55, 23);
            lblPreviewDate.TabIndex = 49;
            lblPreviewDate.Text = "label7";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 10F);
            label11.Location = new Point(33, 199);
            label11.Name = "label11";
            label11.Size = new Size(125, 23);
            label11.TabIndex = 48;
            label11.Text = "Date Uploaded";
            // 
            // lblPreviewSize
            // 
            lblPreviewSize.AutoSize = true;
            lblPreviewSize.Font = new Font("Segoe UI", 10F);
            lblPreviewSize.Location = new Point(174, 161);
            lblPreviewSize.Name = "lblPreviewSize";
            lblPreviewSize.Size = new Size(55, 23);
            lblPreviewSize.TabIndex = 47;
            lblPreviewSize.Text = "label7";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10F);
            label10.Location = new Point(33, 161);
            label10.Name = "label10";
            label10.Size = new Size(40, 23);
            label10.TabIndex = 46;
            label10.Text = "Size";
            // 
            // lblPreviewStatus
            // 
            lblPreviewStatus.AutoSize = true;
            lblPreviewStatus.Font = new Font("Segoe UI", 10F);
            lblPreviewStatus.Location = new Point(174, 122);
            lblPreviewStatus.Name = "lblPreviewStatus";
            lblPreviewStatus.Size = new Size(55, 23);
            lblPreviewStatus.TabIndex = 45;
            lblPreviewStatus.Text = "label7";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10F);
            label9.Location = new Point(33, 122);
            label9.Name = "label9";
            label9.Size = new Size(56, 23);
            label9.TabIndex = 44;
            label9.Text = "Status";
            // 
            // lblPreviewSubject
            // 
            lblPreviewSubject.AutoSize = true;
            lblPreviewSubject.Font = new Font("Segoe UI", 10F);
            lblPreviewSubject.Location = new Point(174, 83);
            lblPreviewSubject.Name = "lblPreviewSubject";
            lblPreviewSubject.Size = new Size(55, 23);
            lblPreviewSubject.TabIndex = 43;
            lblPreviewSubject.Text = "label7";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10F);
            label8.Location = new Point(33, 83);
            label8.Name = "label8";
            label8.Size = new Size(66, 23);
            label8.TabIndex = 42;
            label8.Text = "Subject";
            // 
            // lblPreviewGrade
            // 
            lblPreviewGrade.AutoSize = true;
            lblPreviewGrade.Font = new Font("Segoe UI", 10F);
            lblPreviewGrade.Location = new Point(174, 47);
            lblPreviewGrade.Name = "lblPreviewGrade";
            lblPreviewGrade.Size = new Size(55, 23);
            lblPreviewGrade.TabIndex = 41;
            lblPreviewGrade.Text = "label7";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10F);
            label7.Location = new Point(33, 47);
            label7.Name = "label7";
            label7.Size = new Size(99, 23);
            label7.TabIndex = 40;
            label7.Text = "Grade Level";
            // 
            // lblPreviewName
            // 
            lblPreviewName.AutoSize = true;
            lblPreviewName.Font = new Font("Segoe UI", 10F);
            lblPreviewName.Location = new Point(33, 16);
            lblPreviewName.Name = "lblPreviewName";
            lblPreviewName.Size = new Size(55, 23);
            lblPreviewName.TabIndex = 39;
            lblPreviewName.Text = "label7";
            // 
            // panel3
            // 
            panel3.Controls.Add(btnMarkComplete);
            panel3.Controls.Add(btnDownload);
            panel3.Controls.Add(btnView);
            panel3.Controls.Add(btnDelete);
            panel3.Dock = DockStyle.Bottom;
            panel3.Location = new Point(0, 299);
            panel3.Name = "panel3";
            panel3.Size = new Size(307, 179);
            panel3.TabIndex = 39;
            // 
            // btnMarkComplete
            // 
            btnMarkComplete.FlatStyle = FlatStyle.Flat;
            btnMarkComplete.Location = new Point(48, 96);
            btnMarkComplete.Name = "btnMarkComplete";
            btnMarkComplete.Size = new Size(180, 34);
            btnMarkComplete.TabIndex = 30;
            btnMarkComplete.Text = "Mark As Completed";
            btnMarkComplete.UseVisualStyleBackColor = true;
            btnMarkComplete.Click += btnMarkComplete_Click;
            // 
            // btnDownload
            // 
            btnDownload.FlatStyle = FlatStyle.Flat;
            btnDownload.Location = new Point(48, 56);
            btnDownload.Name = "btnDownload";
            btnDownload.Size = new Size(180, 34);
            btnDownload.TabIndex = 29;
            btnDownload.Text = "Download PDF";
            btnDownload.UseVisualStyleBackColor = true;
            btnDownload.Click += btnDownload_Click;
            // 
            // btnView
            // 
            btnView.FlatStyle = FlatStyle.Flat;
            btnView.Location = new Point(48, 16);
            btnView.Name = "btnView";
            btnView.Size = new Size(180, 34);
            btnView.TabIndex = 28;
            btnView.Text = "View PDF";
            btnView.UseVisualStyleBackColor = true;
            btnView.Click += btnView_Click;
            // 
            // dgvLessons
            // 
            dgvLessons.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLessons.BackgroundColor = Color.White;
            dgvLessons.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLessons.Dock = DockStyle.Fill;
            dgvLessons.Location = new Point(0, 190);
            dgvLessons.Name = "dgvLessons";
            dgvLessons.ReadOnly = true;
            dgvLessons.RowHeadersVisible = false;
            dgvLessons.RowHeadersWidth = 51;
            dgvLessons.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLessons.Size = new Size(656, 478);
            dgvLessons.TabIndex = 28;
            dgvLessons.CellClick += dgvLessons_CellContentClick_1;
            // 
            // LessonManager
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(234, 243, 222);
            ClientSize = new Size(963, 668);
            ControlBox = false;
            Controls.Add(dgvLessons);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "LessonManager";
            Text = "LessonManager";
            Load += LessonManager_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLessons).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Button btnDelete;
        private Button btnAdd;
        private Panel panel1;
        private Label label3;
        private ComboBox cmbGrade;
        private Label label2;
        private ComboBox cmbStatus;
        private Label label1;
        private ComboBox cmbSubject;
        private Label label4;
        private TextBox txtSearchLesson;
        private Panel panel2;
        private Label label6;
        private ComboBox cmbUploadGrade;
        private Label label5;
        private ComboBox cmbUploadSubject;
        private DataGridView dgvLessons;
        private Panel panel3;
        private Button btnMarkComplete;
        private Button btnDownload;
        private Button btnView;
        private Panel panel4;
        private Label lblPreviewDate;
        private Label label11;
        private Label lblPreviewSize;
        private Label label10;
        private Label lblPreviewStatus;
        private Label label9;
        private Label lblPreviewSubject;
        private Label label8;
        private Label lblPreviewGrade;
        private Label label7;
        private Label lblPreviewName;
    }
}