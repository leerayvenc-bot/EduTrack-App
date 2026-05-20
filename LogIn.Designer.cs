namespace FinalProject
{
    partial class LogIn
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tbxUsername = new TextBox();
            panel1 = new Panel();
            btnMin = new Button();
            btnMax = new Button();
            btnExit = new Button();
            label1 = new Label();
            tbxPassword = new TextBox();
            label2 = new Label();
            label3 = new Label();
            btnLogIn = new Button();
            btnShowPass = new CheckBox();
            Clear = new LinkLabel();
            panel2 = new Panel();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // tbxUsername
            // 
            tbxUsername.Location = new Point(158, 176);
            tbxUsername.Name = "tbxUsername";
            tbxUsername.Size = new Size(180, 27);
            tbxUsername.TabIndex = 1;
            // 
            // panel1
            // 
            panel1.BackColor = Color.ForestGreen;
            panel1.Controls.Add(btnMin);
            panel1.Controls.Add(btnMax);
            panel1.Controls.Add(btnExit);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.ForeColor = SystemColors.ControlText;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(513, 125);
            panel1.TabIndex = 2;
            panel1.Paint += panel1_Paint;
            // 
            // btnMin
            // 
            btnMin.FlatAppearance.BorderSize = 0;
            btnMin.FlatStyle = FlatStyle.Flat;
            btnMin.Font = new Font("Symbol", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 2);
            btnMin.ForeColor = Color.White;
            btnMin.Location = new Point(402, -2);
            btnMin.Name = "btnMin";
            btnMin.Size = new Size(34, 29);
            btnMin.TabIndex = 3;
            btnMin.Text = "-";
            btnMin.UseVisualStyleBackColor = true;
            btnMin.Click += btnMin_Click;
            // 
            // btnMax
            // 
            btnMax.FlatAppearance.BorderSize = 0;
            btnMax.FlatStyle = FlatStyle.Flat;
            btnMax.Font = new Font("Symbol", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 2);
            btnMax.ForeColor = Color.White;
            btnMax.Location = new Point(442, 0);
            btnMax.Name = "btnMax";
            btnMax.Size = new Size(34, 29);
            btnMax.TabIndex = 2;
            btnMax.Text = "[]";
            btnMax.UseVisualStyleBackColor = true;
            btnMax.Click += btnMax_Click;
            // 
            // btnExit
            // 
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.ForeColor = Color.White;
            btnExit.Location = new Point(476, 3);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(34, 29);
            btnExit.TabIndex = 1;
            btnExit.Text = "X";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Stencil", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(145, 36);
            label1.Name = "label1";
            label1.Size = new Size(244, 47);
            label1.TabIndex = 0;
            label1.Text = "EDU TRACK";
            label1.Click += label1_Click;
            // 
            // tbxPassword
            // 
            tbxPassword.Location = new Point(158, 249);
            tbxPassword.Name = "tbxPassword";
            tbxPassword.Size = new Size(180, 27);
            tbxPassword.TabIndex = 3;
            tbxPassword.UseSystemPasswordChar = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label2.Location = new Point(106, 145);
            label2.Name = "label2";
            label2.Size = new Size(118, 28);
            label2.TabIndex = 4;
            label2.Text = "User Name:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label3.Location = new Point(106, 218);
            label3.Name = "label3";
            label3.Size = new Size(102, 28);
            label3.TabIndex = 5;
            label3.Text = "Password:";
            // 
            // btnLogIn
            // 
            btnLogIn.BackColor = Color.ForestGreen;
            btnLogIn.FlatStyle = FlatStyle.Flat;
            btnLogIn.Location = new Point(158, 293);
            btnLogIn.Name = "btnLogIn";
            btnLogIn.Size = new Size(180, 29);
            btnLogIn.TabIndex = 8;
            btnLogIn.Text = "Log In";
            btnLogIn.UseVisualStyleBackColor = false;
            btnLogIn.Click += btnLogIn_Click;
            // 
            // btnShowPass
            // 
            btnShowPass.AutoSize = true;
            btnShowPass.Location = new Point(344, 249);
            btnShowPass.Name = "btnShowPass";
            btnShowPass.Size = new Size(132, 24);
            btnShowPass.TabIndex = 10;
            btnShowPass.Text = "Show Password";
            btnShowPass.UseVisualStyleBackColor = true;
            btnShowPass.CheckedChanged += btnShowPass_CheckedChanged;
            // 
            // Clear
            // 
            Clear.AutoSize = true;
            Clear.LinkColor = Color.Red;
            Clear.Location = new Point(225, 325);
            Clear.Name = "Clear";
            Clear.Size = new Size(43, 20);
            Clear.TabIndex = 11;
            Clear.TabStop = true;
            Clear.Text = "Clear";
            Clear.LinkClicked += linkLabel1_LinkClicked;
            // 
            // panel2
            // 
            panel2.AutoSize = true;
            panel2.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panel2.BackColor = Color.WhiteSmoke;
            panel2.Controls.Add(Clear);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(513, 438);
            panel2.TabIndex = 12;
            // 
            // LogIn
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(513, 438);
            ControlBox = false;
            Controls.Add(btnShowPass);
            Controls.Add(btnLogIn);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(tbxPassword);
            Controls.Add(panel1);
            Controls.Add(tbxUsername);
            Controls.Add(panel2);
            Name = "LogIn";
            StartPosition = FormStartPosition.CenterScreen;
            Load += LogIn_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox tbxUsername;
        private Panel panel1;
        private Label label1;
        private TextBox tbxPassword;
        private Label label2;
        private Label label3;
        private Button btnLogIn;
        private CheckBox btnShowPass;
        private LinkLabel Clear;
        private Button btnMax;
        private Button btnExit;
        private Button btnMin;
        private Panel panel2;
    }
}
