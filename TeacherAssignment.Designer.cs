namespace FinalProject
{
    partial class TeacherAssignment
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
            btnClose = new Button();
            btnRemove = new Button();
            btnAdd = new Button();
            label3 = new Label();
            cmbSubject = new ComboBox();
            label2 = new Label();
            cmbSection = new ComboBox();
            label1 = new Label();
            lblTeacherName = new Label();
            cmbGrade = new ComboBox();
            dgvAssignments = new DataGridView();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAssignments).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(btnClose);
            panel1.Controls.Add(btnRemove);
            panel1.Controls.Add(btnAdd);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(cmbSubject);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(cmbSection);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(lblTeacherName);
            panel1.Controls.Add(cmbGrade);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1028, 186);
            panel1.TabIndex = 0;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(192, 221, 151);
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Location = new Point(796, 127);
            btnClose.Margin = new Padding(4);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(110, 36);
            btnClose.TabIndex = 25;
            btnClose.Text = "Discard";
            btnClose.UseVisualStyleBackColor = false;
            // 
            // btnRemove
            // 
            btnRemove.BackColor = Color.FromArgb(192, 221, 151);
            btnRemove.FlatStyle = FlatStyle.Flat;
            btnRemove.Location = new Point(617, 127);
            btnRemove.Margin = new Padding(4);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(157, 36);
            btnRemove.TabIndex = 24;
            btnRemove.Text = "Remove Selection";
            btnRemove.UseVisualStyleBackColor = false;
            btnRemove.Click += btnRemove_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(192, 221, 151);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Location = new Point(428, 127);
            btnAdd.Margin = new Padding(4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(157, 36);
            btnAdd.TabIndex = 23;
            btnAdd.Text = "Save Assignment";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.Location = new Point(428, 70);
            label3.Name = "label3";
            label3.Size = new Size(70, 23);
            label3.TabIndex = 6;
            label3.Text = "Subject:";
            // 
            // cmbSubject
            // 
            cmbSubject.Font = new Font("Segoe UI", 10F);
            cmbSubject.FormattingEnabled = true;
            cmbSubject.Location = new Point(531, 65);
            cmbSubject.Name = "cmbSubject";
            cmbSubject.Size = new Size(151, 31);
            cmbSubject.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(97, 138);
            label2.Name = "label2";
            label2.Size = new Size(70, 23);
            label2.TabIndex = 4;
            label2.Text = "Section:";
            // 
            // cmbSection
            // 
            cmbSection.Font = new Font("Segoe UI", 10F);
            cmbSection.FormattingEnabled = true;
            cmbSection.Location = new Point(225, 127);
            cmbSection.Name = "cmbSection";
            cmbSection.Size = new Size(151, 31);
            cmbSection.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(97, 85);
            label1.Name = "label1";
            label1.Size = new Size(99, 23);
            label1.TabIndex = 2;
            label1.Text = "Grade level:";
            // 
            // lblTeacherName
            // 
            lblTeacherName.AutoSize = true;
            lblTeacherName.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblTeacherName.Location = new Point(70, 16);
            lblTeacherName.Name = "lblTeacherName";
            lblTeacherName.Size = new Size(63, 28);
            lblTeacherName.TabIndex = 1;
            lblTeacherName.Text = "label1";
            // 
            // cmbGrade
            // 
            cmbGrade.Font = new Font("Segoe UI", 10F);
            cmbGrade.FormattingEnabled = true;
            cmbGrade.Location = new Point(225, 74);
            cmbGrade.Name = "cmbGrade";
            cmbGrade.Size = new Size(151, 31);
            cmbGrade.TabIndex = 0;
            cmbGrade.SelectedIndexChanged += cmbGrade_SelectedIndexChanged;
            // 
            // dgvAssignments
            // 
            dgvAssignments.BackgroundColor = Color.White;
            dgvAssignments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAssignments.Dock = DockStyle.Fill;
            dgvAssignments.Location = new Point(0, 186);
            dgvAssignments.Name = "dgvAssignments";
            dgvAssignments.RowHeadersWidth = 51;
            dgvAssignments.Size = new Size(1028, 482);
            dgvAssignments.TabIndex = 1;
            dgvAssignments.CellClick += dgvAssignments_CellContentClick;
            // 
            // TeacherAssignment
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(234, 243, 222);
            ClientSize = new Size(1028, 668);
            Controls.Add(dgvAssignments);
            Controls.Add(panel1);
            Name = "TeacherAssignment";
            Text = "TeacherAssignment";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAssignments).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lblTeacherName;
        private ComboBox cmbGrade;
        private Label label3;
        private ComboBox cmbSubject;
        private Label label2;
        private ComboBox cmbSection;
        private Label label1;
        private Button btnClose;
        private Button btnRemove;
        private Button btnAdd;
        private DataGridView dgvAssignments;
    }
}