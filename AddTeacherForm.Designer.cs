namespace FinalProject
{
    partial class SignIn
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
            tbxFirstName = new TextBox();
            label2 = new Label();
            label4 = new Label();
            btnSignin = new Button();
            cbmGrade = new ComboBox();
            label6 = new Label();
            label7 = new Label();
            cmbSection = new ComboBox();
            label8 = new Label();
            tbxMiddleName = new TextBox();
            label9 = new Label();
            tbxLastName = new TextBox();
            lblGeneratedUsername = new Label();
            label3 = new Label();
            lblDefaultPassword = new Label();
            pnlSubjectAssign = new Panel();
            clbSubjects = new CheckedListBox();
            label5 = new Label();
            label10 = new Label();
            cmbSchoolYear = new ComboBox();
            button1 = new Button();
            panel1.SuspendLayout();
            pnlSubjectAssign.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(234, 243, 222);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(553, 76);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Showcard Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(198, 25);
            label1.Name = "label1";
            label1.Size = new Size(167, 26);
            label1.TabIndex = 0;
            label1.Text = "REGISTRATION";
            // 
            // tbxFirstName
            // 
            tbxFirstName.BorderStyle = BorderStyle.None;
            tbxFirstName.Font = new Font("Segoe UI", 12F);
            tbxFirstName.Location = new Point(267, 115);
            tbxFirstName.Name = "tbxFirstName";
            tbxFirstName.Size = new Size(251, 27);
            tbxFirstName.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(73, 114);
            label2.Name = "label2";
            label2.Size = new Size(103, 24);
            label2.TabIndex = 5;
            label2.Text = "First Name: ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(73, 287);
            label4.Name = "label4";
            label4.Size = new Size(92, 24);
            label4.TabIndex = 7;
            label4.Text = "Password:";
            // 
            // btnSignin
            // 
            btnSignin.Location = new Point(311, 566);
            btnSignin.Name = "btnSignin";
            btnSignin.Size = new Size(207, 29);
            btnSignin.TabIndex = 9;
            btnSignin.Text = "Register Teacher";
            btnSignin.UseVisualStyleBackColor = true;
            btnSignin.Click += btnSignin_Click;
            // 
            // cbmGrade
            // 
            cbmGrade.DropDownStyle = ComboBoxStyle.DropDownList;
            cbmGrade.FormattingEnabled = true;
            cbmGrade.Location = new Point(267, 348);
            cbmGrade.Name = "cbmGrade";
            cbmGrade.Size = new Size(251, 28);
            cbmGrade.TabIndex = 10;
            cbmGrade.SelectedIndexChanged += cbmGrade_SelectedIndexChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(73, 386);
            label6.Name = "label6";
            label6.Size = new Size(73, 24);
            label6.TabIndex = 13;
            label6.Text = "Section:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(73, 348);
            label7.Name = "label7";
            label7.Size = new Size(108, 24);
            label7.TabIndex = 12;
            label7.Text = "Grade Level:";
            // 
            // cmbSection
            // 
            cmbSection.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSection.FormattingEnabled = true;
            cmbSection.Location = new Point(267, 382);
            cmbSection.Name = "cmbSection";
            cmbSection.Size = new Size(251, 28);
            cmbSection.TabIndex = 16;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(73, 159);
            label8.Name = "label8";
            label8.Size = new Size(120, 24);
            label8.TabIndex = 18;
            label8.Text = "Middle Name: ";
            // 
            // tbxMiddleName
            // 
            tbxMiddleName.BorderStyle = BorderStyle.None;
            tbxMiddleName.Font = new Font("Segoe UI", 12F);
            tbxMiddleName.Location = new Point(267, 160);
            tbxMiddleName.Name = "tbxMiddleName";
            tbxMiddleName.Size = new Size(251, 27);
            tbxMiddleName.TabIndex = 17;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(73, 204);
            label9.Name = "label9";
            label9.Size = new Size(102, 24);
            label9.TabIndex = 20;
            label9.Text = "Last Name: ";
            // 
            // tbxLastName
            // 
            tbxLastName.BorderStyle = BorderStyle.None;
            tbxLastName.Font = new Font("Segoe UI", 12F);
            tbxLastName.Location = new Point(267, 205);
            tbxLastName.Name = "tbxLastName";
            tbxLastName.Size = new Size(251, 27);
            tbxLastName.TabIndex = 19;
            // 
            // lblGeneratedUsername
            // 
            lblGeneratedUsername.AutoSize = true;
            lblGeneratedUsername.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGeneratedUsername.Location = new Point(267, 247);
            lblGeneratedUsername.Name = "lblGeneratedUsername";
            lblGeneratedUsername.Size = new Size(98, 24);
            lblGeneratedUsername.TabIndex = 21;
            lblGeneratedUsername.Text = "Username: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(73, 247);
            label3.Name = "label3";
            label3.Size = new Size(98, 24);
            label3.TabIndex = 22;
            label3.Text = "Username: ";
            // 
            // lblDefaultPassword
            // 
            lblDefaultPassword.AutoSize = true;
            lblDefaultPassword.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDefaultPassword.Location = new Point(267, 287);
            lblDefaultPassword.Name = "lblDefaultPassword";
            lblDefaultPassword.Size = new Size(98, 24);
            lblDefaultPassword.TabIndex = 23;
            lblDefaultPassword.Text = "Username: ";
            // 
            // pnlSubjectAssign
            // 
            pnlSubjectAssign.Controls.Add(clbSubjects);
            pnlSubjectAssign.Controls.Add(label5);
            pnlSubjectAssign.Location = new Point(73, 428);
            pnlSubjectAssign.Name = "pnlSubjectAssign";
            pnlSubjectAssign.Size = new Size(445, 132);
            pnlSubjectAssign.TabIndex = 24;
            // 
            // clbSubjects
            // 
            clbSubjects.FormattingEnabled = true;
            clbSubjects.Location = new Point(15, 27);
            clbSubjects.Name = "clbSubjects";
            clbSubjects.Size = new Size(427, 92);
            clbSubjects.TabIndex = 26;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(3, 0);
            label5.Name = "label5";
            label5.Size = new Size(125, 24);
            label5.TabIndex = 25;
            label5.Text = "Select Subject:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(73, 314);
            label10.Name = "label10";
            label10.Size = new Size(108, 24);
            label10.TabIndex = 26;
            label10.Text = "School Year:";
            // 
            // cmbSchoolYear
            // 
            cmbSchoolYear.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSchoolYear.FormattingEnabled = true;
            cmbSchoolYear.Location = new Point(267, 314);
            cmbSchoolYear.Name = "cmbSchoolYear";
            cmbSchoolYear.Size = new Size(251, 28);
            cmbSchoolYear.TabIndex = 25;
            cmbSchoolYear.SelectedIndexChanged += cmbSchoolYear_SelectedIndexChanged;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(192, 221, 151);
            button1.DialogResult = DialogResult.Cancel;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Location = new Point(198, 566);
            button1.Name = "button1";
            button1.Size = new Size(104, 29);
            button1.TabIndex = 27;
            button1.Text = "Cancel ";
            button1.UseVisualStyleBackColor = false;
            // 
            // SignIn
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 251, 242);
            ClientSize = new Size(553, 618);
            Controls.Add(button1);
            Controls.Add(label10);
            Controls.Add(cmbSchoolYear);
            Controls.Add(pnlSubjectAssign);
            Controls.Add(lblDefaultPassword);
            Controls.Add(label3);
            Controls.Add(lblGeneratedUsername);
            Controls.Add(label9);
            Controls.Add(tbxLastName);
            Controls.Add(label8);
            Controls.Add(tbxMiddleName);
            Controls.Add(cmbSection);
            Controls.Add(label6);
            Controls.Add(label7);
            Controls.Add(cbmGrade);
            Controls.Add(btnSignin);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(tbxFirstName);
            Controls.Add(panel1);
            Name = "SignIn";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "x";
            Load += SignIn_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnlSubjectAssign.ResumeLayout(false);
            pnlSubjectAssign.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private TextBox tbxFirstName;
        private Label label2;
        private Label label4;
        private Button btnSignin;
        private ComboBox cbmGrade;
        private Label label6;
        private Label label7;
        private ComboBox cmbSection;
        private Label label8;
        private TextBox tbxMiddleName;
        private Label label9;
        private TextBox tbxLastName;
        private Label lblGeneratedUsername;
        private Label label3;
        private Label lblDefaultPassword;
        private Panel pnlSubjectAssign;
        private CheckedListBox clbSubjects;
        private Label label5;
        private Label label10;
        private ComboBox cmbSchoolYear;
        private Button button1;
    }
}