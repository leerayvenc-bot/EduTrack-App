namespace FinalProject
{
    partial class StudentList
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
            txtSearchStudent = new TextBox();
            label4 = new Label();
            btnAddStudent = new Button();
            lblSelectedStudent = new Label();
            button2 = new Button();
            button3 = new Button();
            panel2 = new Panel();
            dgvStudents = new DataGridView();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();
            // 
            // txtSearchStudent
            // 
            txtSearchStudent.BorderStyle = BorderStyle.FixedSingle;
            txtSearchStudent.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearchStudent.Location = new Point(183, 40);
            txtSearchStudent.Name = "txtSearchStudent";
            txtSearchStudent.Size = new Size(254, 34);
            txtSearchStudent.TabIndex = 7;
            txtSearchStudent.Click += txtSearchStudent_TextChanged;
            txtSearchStudent.TextChanged += txtSearchStudent_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(22, 42);
            label4.Name = "label4";
            label4.Size = new Size(147, 28);
            label4.TabIndex = 9;
            label4.Text = "Search Student:";
            // 
            // btnAddStudent
            // 
            btnAddStudent.FlatStyle = FlatStyle.Flat;
            btnAddStudent.Location = new Point(474, 81);
            btnAddStudent.Name = "btnAddStudent";
            btnAddStudent.Size = new Size(140, 34);
            btnAddStudent.TabIndex = 11;
            btnAddStudent.Text = "Add Student";
            btnAddStudent.UseVisualStyleBackColor = true;
            btnAddStudent.Click += btnAddStudent_Click;
            // 
            // lblSelectedStudent
            // 
            lblSelectedStudent.AutoSize = true;
            lblSelectedStudent.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSelectedStudent.Location = new Point(495, 40);
            lblSelectedStudent.Name = "lblSelectedStudent";
            lblSelectedStudent.Size = new Size(239, 28);
            lblSelectedStudent.TabIndex = 12;
            lblSelectedStudent.Text = "Selected Student: None:";
            // 
            // button2
            // 
            button2.FlatStyle = FlatStyle.Flat;
            button2.Location = new Point(802, 81);
            button2.Name = "button2";
            button2.Size = new Size(140, 34);
            button2.TabIndex = 13;
            button2.Text = "Delete Student";
            button2.UseVisualStyleBackColor = true;
            button2.Click += btnDeleteStudent_Click;
            // 
            // button3
            // 
            button3.FlatStyle = FlatStyle.Flat;
            button3.Location = new Point(637, 81);
            button3.Name = "button3";
            button3.Size = new Size(140, 34);
            button3.TabIndex = 14;
            button3.Text = "Edit Student";
            button3.UseVisualStyleBackColor = true;
            button3.Click += btnEditStudent_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(234, 243, 222);
            panel2.Controls.Add(button3);
            panel2.Controls.Add(button2);
            panel2.Controls.Add(lblSelectedStudent);
            panel2.Controls.Add(btnAddStudent);
            panel2.Controls.Add(dgvStudents);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(txtSearchStudent);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(992, 609);
            panel2.TabIndex = 1;
            // 
            // dgvStudents
            // 
            dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudents.BackgroundColor = Color.FromArgb(247, 251, 242);
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Dock = DockStyle.Bottom;
            dgvStudents.Location = new Point(0, 151);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.ReadOnly = true;
            dgvStudents.RowHeadersWidth = 51;
            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.Size = new Size(992, 458);
            dgvStudents.TabIndex = 10;
            dgvStudents.CellContentClick += dgvStudents_CellContentClick;
            dgvStudents.CellDoubleClick += dgvStudents_CellContentClick;
            // 
            // StudentList
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(992, 609);
            Controls.Add(panel2);
            Name = "StudentList";
            Text = "StudentList";
            Load += AddStudent_Load;
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtSearchStudent;
        private Label label4;
        private Button btnAddStudent;
        private Label lblSelectedStudent;
        private Button button2;
        private Button button3;
        private Panel panel2;
        private DataGridView dgvStudents;
    }
}