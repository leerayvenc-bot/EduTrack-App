namespace FinalProject
{
    partial class TeacherProfileForm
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
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            btnSaveProfile = new Button();
            btnDiscard = new Button();
            label5 = new Label();
            txtPhone = new TextBox();
            label3 = new Label();
            txtMiddleName = new TextBox();
            label2 = new Label();
            txtLastName = new TextBox();
            label1 = new Label();
            txtFirstName = new TextBox();
            lblRoleHeader = new Label();
            lblFullNameHeader = new Label();
            tabPage2 = new TabPage();
            dgvAssignments = new DataGridView();
            groupBox1 = new GroupBox();
            btnSetActive = new Button();
            lblActiveContext = new Label();
            lblAdvisorySection = new Label();
            lblAdvisoryGrade = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            tabPage3 = new TabPage();
            groupBox3 = new GroupBox();
            dgvLoginActivity = new DataGridView();
            groupBox2 = new GroupBox();
            btnConfirmNewPass = new CheckBox();
            btnNewPassword = new CheckBox();
            btnShowPass = new CheckBox();
            btnUpdatePassword = new Button();
            label9 = new Label();
            txtConfirmNewPassword = new TextBox();
            label10 = new Label();
            txtNewPassword = new TextBox();
            label11 = new Label();
            txtCurrentPassword = new TextBox();
            panel1.SuspendLayout();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAssignments).BeginInit();
            groupBox1.SuspendLayout();
            tabPage3.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLoginActivity).BeginInit();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(234, 243, 222);
            panel1.Controls.Add(tabControl1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(603, 582);
            panel1.TabIndex = 0;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(603, 582);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.FromArgb(247, 251, 242);
            tabPage1.Controls.Add(btnSaveProfile);
            tabPage1.Controls.Add(btnDiscard);
            tabPage1.Controls.Add(label5);
            tabPage1.Controls.Add(txtPhone);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(txtMiddleName);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(txtLastName);
            tabPage1.Controls.Add(label1);
            tabPage1.Controls.Add(txtFirstName);
            tabPage1.Controls.Add(lblRoleHeader);
            tabPage1.Controls.Add(lblFullNameHeader);
            tabPage1.ForeColor = Color.Black;
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(595, 549);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Personal Info";
            // 
            // btnSaveProfile
            // 
            btnSaveProfile.BackColor = Color.YellowGreen;
            btnSaveProfile.FlatStyle = FlatStyle.Flat;
            btnSaveProfile.Location = new Point(435, 499);
            btnSaveProfile.Name = "btnSaveProfile";
            btnSaveProfile.Size = new Size(134, 29);
            btnSaveProfile.TabIndex = 15;
            btnSaveProfile.Text = "Save Profile";
            btnSaveProfile.UseVisualStyleBackColor = false;
            btnSaveProfile.Click += btnSavePersonalInfo_Click;
            // 
            // btnDiscard
            // 
            btnDiscard.BackColor = Color.YellowGreen;
            btnDiscard.FlatStyle = FlatStyle.Flat;
            btnDiscard.Location = new Point(285, 499);
            btnDiscard.Name = "btnDiscard";
            btnDiscard.Size = new Size(134, 29);
            btnDiscard.TabIndex = 14;
            btnDiscard.Text = "Discard";
            btnDiscard.UseVisualStyleBackColor = false;
            btnDiscard.Click += btnDiscard_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Century Gothic", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.Location = new Point(36, 264);
            label5.Name = "label5";
            label5.Size = new Size(141, 21);
            label5.TabIndex = 13;
            label5.Text = "Phone Contact";
            // 
            // txtPhone
            // 
            txtPhone.BorderStyle = BorderStyle.None;
            txtPhone.Font = new Font("Segoe UI", 11F);
            txtPhone.Location = new Point(36, 288);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(486, 25);
            txtPhone.TabIndex = 12;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(36, 197);
            label3.Name = "label3";
            label3.Size = new Size(126, 21);
            label3.TabIndex = 9;
            label3.Text = "Middle Name";
            // 
            // txtMiddleName
            // 
            txtMiddleName.BorderStyle = BorderStyle.None;
            txtMiddleName.Font = new Font("Segoe UI", 11F);
            txtMiddleName.Location = new Point(36, 221);
            txtMiddleName.Name = "txtMiddleName";
            txtMiddleName.Size = new Size(486, 25);
            txtMiddleName.TabIndex = 8;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(304, 124);
            label2.Name = "label2";
            label2.Size = new Size(102, 21);
            label2.TabIndex = 7;
            label2.Text = "Last Name";
            // 
            // txtLastName
            // 
            txtLastName.BorderStyle = BorderStyle.None;
            txtLastName.Font = new Font("Segoe UI", 11F);
            txtLastName.Location = new Point(304, 148);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(218, 25);
            txtLastName.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(36, 124);
            label1.Name = "label1";
            label1.Size = new Size(99, 21);
            label1.TabIndex = 5;
            label1.Text = "First Name";
            // 
            // txtFirstName
            // 
            txtFirstName.BorderStyle = BorderStyle.None;
            txtFirstName.Font = new Font("Segoe UI", 11F);
            txtFirstName.Location = new Point(36, 148);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(218, 25);
            txtFirstName.TabIndex = 4;
            // 
            // lblRoleHeader
            // 
            lblRoleHeader.AutoSize = true;
            lblRoleHeader.Font = new Font("Century Gothic", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblRoleHeader.Location = new Point(36, 58);
            lblRoleHeader.Name = "lblRoleHeader";
            lblRoleHeader.Size = new Size(62, 21);
            lblRoleHeader.TabIndex = 3;
            lblRoleHeader.Text = "label1";
            // 
            // lblFullNameHeader
            // 
            lblFullNameHeader.AutoSize = true;
            lblFullNameHeader.Font = new Font("Century Gothic", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFullNameHeader.Location = new Point(36, 24);
            lblFullNameHeader.Name = "lblFullNameHeader";
            lblFullNameHeader.Size = new Size(99, 34);
            lblFullNameHeader.TabIndex = 2;
            lblFullNameHeader.Text = "label1";
            // 
            // tabPage2
            // 
            tabPage2.BackColor = Color.FromArgb(247, 251, 242);
            tabPage2.Controls.Add(dgvAssignments);
            tabPage2.Controls.Add(groupBox1);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(595, 549);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Advisory Class";
            // 
            // dgvAssignments
            // 
            dgvAssignments.AllowUserToAddRows = false;
            dgvAssignments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAssignments.BackgroundColor = Color.White;
            dgvAssignments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAssignments.Dock = DockStyle.Bottom;
            dgvAssignments.Location = new Point(3, 293);
            dgvAssignments.Name = "dgvAssignments";
            dgvAssignments.ReadOnly = true;
            dgvAssignments.RowHeadersWidth = 51;
            dgvAssignments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAssignments.Size = new Size(589, 253);
            dgvAssignments.TabIndex = 1;
            dgvAssignments.CellClick += dgvAssignments_CellContentClick;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnSetActive);
            groupBox1.Controls.Add(lblActiveContext);
            groupBox1.Controls.Add(lblAdvisorySection);
            groupBox1.Controls.Add(lblAdvisoryGrade);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(8, 36);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(579, 251);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Current Advisory";
            // 
            // btnSetActive
            // 
            btnSetActive.BackColor = Color.YellowGreen;
            btnSetActive.FlatStyle = FlatStyle.Flat;
            btnSetActive.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSetActive.Location = new Point(419, 205);
            btnSetActive.Name = "btnSetActive";
            btnSetActive.Size = new Size(113, 34);
            btnSetActive.TabIndex = 6;
            btnSetActive.Text = "Set Acitve";
            btnSetActive.UseVisualStyleBackColor = false;
            btnSetActive.Click += btnSetActive_Click;
            // 
            // lblActiveContext
            // 
            lblActiveContext.AutoSize = true;
            lblActiveContext.Location = new Point(31, 168);
            lblActiveContext.Name = "lblActiveContext";
            lblActiveContext.Size = new Size(123, 28);
            lblActiveContext.TabIndex = 5;
            lblActiveContext.Text = "Grade Level";
            // 
            // lblAdvisorySection
            // 
            lblAdvisorySection.AutoSize = true;
            lblAdvisorySection.Location = new Point(359, 88);
            lblAdvisorySection.Name = "lblAdvisorySection";
            lblAdvisorySection.Size = new Size(123, 28);
            lblAdvisorySection.TabIndex = 4;
            lblAdvisorySection.Text = "Grade Level";
            // 
            // lblAdvisoryGrade
            // 
            lblAdvisoryGrade.AutoSize = true;
            lblAdvisoryGrade.Location = new Point(31, 88);
            lblAdvisoryGrade.Name = "lblAdvisoryGrade";
            lblAdvisoryGrade.Size = new Size(123, 28);
            lblAdvisoryGrade.TabIndex = 3;
            lblAdvisoryGrade.Text = "Grade Level";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Century Gothic", 12F, FontStyle.Italic);
            label8.Location = new Point(31, 132);
            label8.Name = "label8";
            label8.Size = new Size(144, 23);
            label8.TabIndex = 2;
            label8.Text = "Active Grade";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Century Gothic", 12F, FontStyle.Italic);
            label7.Location = new Point(359, 44);
            label7.Name = "label7";
            label7.Size = new Size(85, 23);
            label7.TabIndex = 1;
            label7.Text = "Subject";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Century Gothic", 12F, FontStyle.Italic);
            label6.Location = new Point(31, 44);
            label6.Name = "label6";
            label6.Size = new Size(130, 23);
            label6.TabIndex = 0;
            label6.Text = "Grade Level";
            // 
            // tabPage3
            // 
            tabPage3.BackColor = Color.FromArgb(247, 251, 242);
            tabPage3.Controls.Add(groupBox3);
            tabPage3.Controls.Add(groupBox2);
            tabPage3.Location = new Point(4, 29);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(595, 549);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Security";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dgvLoginActivity);
            groupBox3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox3.Location = new Point(8, 359);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(579, 182);
            groupBox3.TabIndex = 1;
            groupBox3.TabStop = false;
            groupBox3.Text = "Login Activity";
            // 
            // dgvLoginActivity
            // 
            dgvLoginActivity.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLoginActivity.BackgroundColor = Color.FromArgb(247, 251, 242);
            dgvLoginActivity.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLoginActivity.Location = new Point(17, 33);
            dgvLoginActivity.Name = "dgvLoginActivity";
            dgvLoginActivity.ReadOnly = true;
            dgvLoginActivity.RowHeadersWidth = 51;
            dgvLoginActivity.Size = new Size(556, 143);
            dgvLoginActivity.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnConfirmNewPass);
            groupBox2.Controls.Add(btnNewPassword);
            groupBox2.Controls.Add(btnShowPass);
            groupBox2.Controls.Add(btnUpdatePassword);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(txtConfirmNewPassword);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(txtNewPassword);
            groupBox2.Controls.Add(label11);
            groupBox2.Controls.Add(txtCurrentPassword);
            groupBox2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            groupBox2.Location = new Point(8, 36);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(579, 306);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            groupBox2.Text = "Change Password";
            // 
            // btnConfirmNewPass
            // 
            btnConfirmNewPass.AutoSize = true;
            btnConfirmNewPass.Font = new Font("Segoe UI", 8F);
            btnConfirmNewPass.Location = new Point(51, 246);
            btnConfirmNewPass.Name = "btnConfirmNewPass";
            btnConfirmNewPass.Size = new Size(126, 23);
            btnConfirmNewPass.TabIndex = 29;
            btnConfirmNewPass.Text = "Show Password";
            btnConfirmNewPass.UseVisualStyleBackColor = true;
            btnConfirmNewPass.CheckedChanged += btnConfirmNewPass_CheckedChanged;
            // 
            // btnNewPassword
            // 
            btnNewPassword.AutoSize = true;
            btnNewPassword.Font = new Font("Segoe UI", 8F);
            btnNewPassword.Location = new Point(51, 170);
            btnNewPassword.Name = "btnNewPassword";
            btnNewPassword.Size = new Size(126, 23);
            btnNewPassword.TabIndex = 28;
            btnNewPassword.Text = "Show Password";
            btnNewPassword.UseVisualStyleBackColor = true;
            btnNewPassword.CheckedChanged += btnNewPassword_CheckedChanged;
            // 
            // btnShowPass
            // 
            btnShowPass.AutoSize = true;
            btnShowPass.Font = new Font("Segoe UI", 8F);
            btnShowPass.Location = new Point(51, 88);
            btnShowPass.Name = "btnShowPass";
            btnShowPass.Size = new Size(126, 23);
            btnShowPass.TabIndex = 27;
            btnShowPass.Text = "Show Password";
            btnShowPass.UseVisualStyleBackColor = true;
            btnShowPass.CheckedChanged += btnShowPass_CheckedChanged;
            // 
            // btnUpdatePassword
            // 
            btnUpdatePassword.BackColor = Color.YellowGreen;
            btnUpdatePassword.FlatStyle = FlatStyle.Flat;
            btnUpdatePassword.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUpdatePassword.Location = new Point(350, 270);
            btnUpdatePassword.Name = "btnUpdatePassword";
            btnUpdatePassword.Size = new Size(171, 29);
            btnUpdatePassword.TabIndex = 26;
            btnUpdatePassword.Text = "Update Password";
            btnUpdatePassword.UseVisualStyleBackColor = false;
            btnUpdatePassword.Click += button2_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Century Gothic", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label9.Location = new Point(46, 191);
            label9.Name = "label9";
            label9.Size = new Size(202, 21);
            label9.TabIndex = 25;
            label9.Text = "Confirm New Password";
            // 
            // txtConfirmNewPassword
            // 
            txtConfirmNewPassword.BorderStyle = BorderStyle.None;
            txtConfirmNewPassword.Font = new Font("Segoe UI", 11F);
            txtConfirmNewPassword.Location = new Point(46, 215);
            txtConfirmNewPassword.Name = "txtConfirmNewPassword";
            txtConfirmNewPassword.Size = new Size(486, 25);
            txtConfirmNewPassword.TabIndex = 24;
            txtConfirmNewPassword.UseSystemPasswordChar = true;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Century Gothic", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label10.Location = new Point(46, 115);
            label10.Name = "label10";
            label10.Size = new Size(131, 21);
            label10.TabIndex = 23;
            label10.Text = "New Password";
            // 
            // txtNewPassword
            // 
            txtNewPassword.BorderStyle = BorderStyle.None;
            txtNewPassword.Font = new Font("Segoe UI", 11F);
            txtNewPassword.Location = new Point(46, 139);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.Size = new Size(486, 25);
            txtNewPassword.TabIndex = 22;
            txtNewPassword.UseSystemPasswordChar = true;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Century Gothic", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label11.Location = new Point(46, 42);
            label11.Name = "label11";
            label11.Size = new Size(155, 21);
            label11.TabIndex = 21;
            label11.Text = "Current Password";
            // 
            // txtCurrentPassword
            // 
            txtCurrentPassword.BorderStyle = BorderStyle.None;
            txtCurrentPassword.Font = new Font("Segoe UI", 11F);
            txtCurrentPassword.Location = new Point(46, 66);
            txtCurrentPassword.Name = "txtCurrentPassword";
            txtCurrentPassword.Size = new Size(486, 25);
            txtCurrentPassword.TabIndex = 20;
            txtCurrentPassword.UseSystemPasswordChar = true;
            // 
            // TeacherProfileForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(603, 582);
            Controls.Add(panel1);
            Name = "TeacherProfileForm";
            Text = "TeacherProfileForm";
            Load += TeacherProfileForm_Load;
            panel1.ResumeLayout(false);
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAssignments).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            tabPage3.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLoginActivity).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private Label lblFullNameHeader;
        private Label lblRoleHeader;
        private Label label3;
        private TextBox txtMiddleName;
        private Label label2;
        private TextBox txtLastName;
        private Label label1;
        private TextBox txtFirstName;
        private Button btnSaveProfile;
        private Button btnDiscard;
        private Label label5;
        private TextBox txtPhone;
        private GroupBox groupBox1;
        private GroupBox groupBox3;
        private GroupBox groupBox2;
        private Button btnUpdatePassword;
        private Label label9;
        private TextBox txtConfirmNewPassword;
        private Label label10;
        private TextBox txtNewPassword;
        private Label label11;
        private TextBox txtCurrentPassword;
        private DataGridView dgvLoginActivity;
        private CheckBox btnShowPass;
        private CheckBox btnConfirmNewPass;
        private CheckBox btnNewPassword;
        private DataGridView dgvAssignments;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label lblActiveContext;
        private Label lblAdvisorySection;
        private Label lblAdvisoryGrade;
        private Button btnSetActive;
    }
}