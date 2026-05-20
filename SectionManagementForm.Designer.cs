namespace FinalProject
{
    partial class SectionManagementForm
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
            dgvSections = new DataGridView();
            panel1 = new Panel();
            lblTeacherName = new Label();
            label2 = new Label();
            txtSectionSchoolYear = new TextBox();
            wrq = new Label();
            txtSectionName = new TextBox();
            btnClose = new Button();
            btnRemove = new Button();
            btnAdd = new Button();
            label1 = new Label();
            cmbSectionGrade = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvSections).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvSections
            // 
            dgvSections.BackgroundColor = Color.White;
            dgvSections.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSections.Dock = DockStyle.Fill;
            dgvSections.Location = new Point(0, 201);
            dgvSections.Name = "dgvSections";
            dgvSections.RowHeadersWidth = 51;
            dgvSections.Size = new Size(751, 328);
            dgvSections.TabIndex = 3;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(234, 243, 222);
            panel1.Controls.Add(lblTeacherName);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtSectionSchoolYear);
            panel1.Controls.Add(wrq);
            panel1.Controls.Add(txtSectionName);
            panel1.Controls.Add(btnClose);
            panel1.Controls.Add(btnRemove);
            panel1.Controls.Add(btnAdd);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(cmbSectionGrade);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(751, 201);
            panel1.TabIndex = 2;
            // 
            // lblTeacherName
            // 
            lblTeacherName.AutoSize = true;
            lblTeacherName.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblTeacherName.Location = new Point(26, 9);
            lblTeacherName.Name = "lblTeacherName";
            lblTeacherName.Size = new Size(122, 28);
            lblTeacherName.TabIndex = 30;
            lblTeacherName.Text = "Add Section";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(65, 151);
            label2.Name = "label2";
            label2.Size = new Size(102, 23);
            label2.TabIndex = 29;
            label2.Text = "School Year:";
            // 
            // txtSectionSchoolYear
            // 
            txtSectionSchoolYear.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSectionSchoolYear.Location = new Point(233, 151);
            txtSectionSchoolYear.Name = "txtSectionSchoolYear";
            txtSectionSchoolYear.Size = new Size(198, 32);
            txtSectionSchoolYear.TabIndex = 28;
            // 
            // wrq
            // 
            wrq.AutoSize = true;
            wrq.Font = new Font("Segoe UI", 10F);
            wrq.Location = new Point(65, 102);
            wrq.Name = "wrq";
            wrq.Size = new Size(121, 23);
            wrq.TabIndex = 27;
            wrq.Text = "Section Name:";
            // 
            // txtSectionName
            // 
            txtSectionName.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSectionName.Location = new Point(233, 102);
            txtSectionName.Name = "txtSectionName";
            txtSectionName.Size = new Size(198, 32);
            txtSectionName.TabIndex = 26;
            txtSectionName.TextChanged += txtSectionName_TextChanged;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(192, 221, 151);
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Location = new Point(535, 147);
            btnClose.Margin = new Padding(4);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(157, 36);
            btnClose.TabIndex = 25;
            btnClose.Text = "Discard";
            btnClose.UseVisualStyleBackColor = false;
            // 
            // btnRemove
            // 
            btnRemove.BackColor = Color.FromArgb(192, 221, 151);
            btnRemove.FlatStyle = FlatStyle.Flat;
            btnRemove.Location = new Point(535, 98);
            btnRemove.Margin = new Padding(4);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(157, 36);
            btnRemove.TabIndex = 24;
            btnRemove.Text = "Delete Section";
            btnRemove.UseVisualStyleBackColor = false;
            btnRemove.Click += btnDeleteSection_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(192, 221, 151);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Location = new Point(535, 45);
            btnAdd.Margin = new Padding(4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(157, 36);
            btnAdd.TabIndex = 23;
            btnAdd.Text = "Add Section";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAddSection_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(68, 51);
            label1.Name = "label1";
            label1.Size = new Size(99, 23);
            label1.TabIndex = 2;
            label1.Text = "Grade level:";
            // 
            // cmbSectionGrade
            // 
            cmbSectionGrade.Font = new Font("Segoe UI", 10F);
            cmbSectionGrade.FormattingEnabled = true;
            cmbSectionGrade.Location = new Point(233, 51);
            cmbSectionGrade.Name = "cmbSectionGrade";
            cmbSectionGrade.Size = new Size(198, 31);
            cmbSectionGrade.TabIndex = 0;
            cmbSectionGrade.SelectedIndexChanged += cmbSectionGrade_SelectedIndexChanged;
            // 
            // SectionManagementForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(751, 529);
            Controls.Add(dgvSections);
            Controls.Add(panel1);
            Name = "SectionManagementForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SectionManagementForm";
            ((System.ComponentModel.ISupportInitialize)dgvSections).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvSections;
        private Panel panel1;
        private Button btnClose;
        private Button btnRemove;
        private Button btnAdd;
        private Label label1;
        private ComboBox cmbSectionGrade;
        private Label wrq;
        private TextBox txtSectionName;
        private Label label2;
        private TextBox txtSectionSchoolYear;
        private Label lblTeacherName;
    }
}