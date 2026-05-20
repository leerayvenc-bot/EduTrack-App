namespace FinalProject
{
    partial class AddStudent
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
            label2 = new Label();
            txtFullname = new TextBox();
            label3 = new Label();
            cmbGradelevel = new ComboBox();
            label4 = new Label();
            txtSection = new TextBox();
            btnSave = new Button();
            button1 = new Button();
            txtLRN = new TextBox();
            label5 = new Label();
            btnGenerateLRN = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(39, 80, 10);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(380, 78);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(135, 27);
            label1.Name = "label1";
            label1.Size = new Size(130, 28);
            label1.TabIndex = 0;
            label1.Text = "Add Student";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F);
            label2.Location = new Point(27, 111);
            label2.Name = "label2";
            label2.Size = new Size(91, 23);
            label2.TabIndex = 1;
            label2.Text = "Full Name:";
            // 
            // txtFullname
            // 
            txtFullname.BorderStyle = BorderStyle.FixedSingle;
            txtFullname.Cursor = Cursors.IBeam;
            txtFullname.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFullname.Location = new Point(135, 100);
            txtFullname.Name = "txtFullname";
            txtFullname.Size = new Size(218, 38);
            txtFullname.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F);
            label3.Location = new Point(27, 233);
            label3.Name = "label3";
            label3.Size = new Size(70, 23);
            label3.TabIndex = 3;
            label3.Text = "Section:";
            // 
            // cmbGradelevel
            // 
            cmbGradelevel.Cursor = Cursors.Hand;
            cmbGradelevel.FormattingEnabled = true;
            cmbGradelevel.Items.AddRange(new object[] { "1", "2", "3", "4" });
            cmbGradelevel.Location = new Point(135, 286);
            cmbGradelevel.Name = "cmbGradelevel";
            cmbGradelevel.Size = new Size(218, 28);
            cmbGradelevel.TabIndex = 6;
            cmbGradelevel.SelectedIndexChanged += cmbGradelevel_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F);
            label4.Location = new Point(27, 286);
            label4.Name = "label4";
            label4.Size = new Size(103, 23);
            label4.TabIndex = 8;
            label4.Text = "Grade Level:";
            // 
            // txtSection
            // 
            txtSection.BorderStyle = BorderStyle.FixedSingle;
            txtSection.Cursor = Cursors.IBeam;
            txtSection.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSection.Location = new Point(135, 233);
            txtSection.Name = "txtSection";
            txtSection.Size = new Size(218, 34);
            txtSection.TabIndex = 9;
            txtSection.TextChanged += txtSection_TextChanged;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(192, 221, 151);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Location = new Point(264, 335);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(104, 29);
            btnSave.TabIndex = 11;
            btnSave.Text = "Save ";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(192, 221, 151);
            button1.DialogResult = DialogResult.Cancel;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Location = new Point(142, 335);
            button1.Name = "button1";
            button1.Size = new Size(104, 29);
            button1.TabIndex = 12;
            button1.Text = "Cancel ";
            button1.UseVisualStyleBackColor = false;
            // 
            // txtLRN
            // 
            txtLRN.BorderStyle = BorderStyle.FixedSingle;
            txtLRN.Cursor = Cursors.IBeam;
            txtLRN.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLRN.Location = new Point(135, 153);
            txtLRN.Name = "txtLRN";
            txtLRN.Size = new Size(218, 34);
            txtLRN.TabIndex = 14;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F);
            label5.Location = new Point(27, 153);
            label5.Name = "label5";
            label5.Size = new Size(45, 23);
            label5.TabIndex = 13;
            label5.Text = "LRN:";
            // 
            // btnGenerateLRN
            // 
            btnGenerateLRN.BackColor = Color.FromArgb(192, 221, 151);
            btnGenerateLRN.FlatStyle = FlatStyle.Flat;
            btnGenerateLRN.Font = new Font("Segoe UI", 8F);
            btnGenerateLRN.Location = new Point(185, 193);
            btnGenerateLRN.Name = "btnGenerateLRN";
            btnGenerateLRN.Size = new Size(119, 31);
            btnGenerateLRN.TabIndex = 15;
            btnGenerateLRN.Text = "Generate LRN";
            btnGenerateLRN.UseVisualStyleBackColor = false;
            btnGenerateLRN.Click += btnGenerateLRN_Click;
            // 
            // AddStudent
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 251, 242);
            ClientSize = new Size(380, 376);
            ControlBox = false;
            Controls.Add(btnGenerateLRN);
            Controls.Add(txtLRN);
            Controls.Add(label5);
            Controls.Add(button1);
            Controls.Add(btnSave);
            Controls.Add(txtSection);
            Controls.Add(label4);
            Controls.Add(cmbGradelevel);
            Controls.Add(label3);
            Controls.Add(txtFullname);
            Controls.Add(label2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddStudent";
            StartPosition = FormStartPosition.CenterParent;
            Text = "AddStudent";
            Load += AddStudent_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label label2;
        private TextBox txtFullname;
        private Label label3;
        private ComboBox cmbGradelevel;
        private Label label4;
        private TextBox txtSection;
        private Button btnSave;
        private Button button1;
        private TextBox txtLRN;
        private Label label5;
        private Button btnGenerateLRN;
    }
}