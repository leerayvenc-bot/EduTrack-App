namespace FinalProject
{
    partial class AddLessonForm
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
            label3 = new Label();
            cmbSubject = new ComboBox();
            txtTopic = new TextBox();
            label2 = new Label();
            label4 = new Label();
            tbxObjective = new RichTextBox();
            label5 = new Label();
            cmbStatus = new ComboBox();
            btnSaveLesson = new Button();
            button1 = new Button();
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
            panel1.Size = new Size(382, 78);
            panel1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(135, 27);
            label1.Name = "label1";
            label1.Size = new Size(119, 28);
            label1.TabIndex = 0;
            label1.Text = "Add Lesson";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(30, 108);
            label3.Name = "label3";
            label3.Size = new Size(70, 23);
            label3.TabIndex = 21;
            label3.Text = "Subject:";
            // 
            // cmbSubject
            // 
            cmbSubject.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSubject.Font = new Font("Segoe UI", 10.2F);
            cmbSubject.FormattingEnabled = true;
            cmbSubject.Items.AddRange(new object[] { "1", "2", "3", "4" });
            cmbSubject.Location = new Point(135, 103);
            cmbSubject.Name = "cmbSubject";
            cmbSubject.Size = new Size(218, 31);
            cmbSubject.TabIndex = 20;
            // 
            // txtTopic
            // 
            txtTopic.BorderStyle = BorderStyle.FixedSingle;
            txtTopic.Cursor = Cursors.IBeam;
            txtTopic.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTopic.Location = new Point(135, 156);
            txtTopic.Name = "txtTopic";
            txtTopic.Size = new Size(218, 38);
            txtTopic.TabIndex = 23;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F);
            label2.Location = new Point(30, 165);
            label2.Name = "label2";
            label2.Size = new Size(53, 23);
            label2.TabIndex = 22;
            label2.Text = "Topic:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F);
            label4.Location = new Point(30, 212);
            label4.Name = "label4";
            label4.Size = new Size(85, 23);
            label4.TabIndex = 24;
            label4.Text = "Objective:";
            // 
            // tbxObjective
            // 
            tbxObjective.BorderStyle = BorderStyle.None;
            tbxObjective.Location = new Point(135, 225);
            tbxObjective.Name = "tbxObjective";
            tbxObjective.Size = new Size(218, 133);
            tbxObjective.TabIndex = 25;
            tbxObjective.Text = "";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(34, 378);
            label5.Name = "label5";
            label5.Size = new Size(60, 23);
            label5.TabIndex = 27;
            label5.Text = "Status:";
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Font = new Font("Segoe UI", 10.2F);
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "Pending", "Completed" });
            cmbStatus.Location = new Point(135, 378);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(218, 31);
            cmbStatus.TabIndex = 26;
            // 
            // btnSaveLesson
            // 
            btnSaveLesson.BackColor = Color.FromArgb(192, 221, 151);
            btnSaveLesson.FlatStyle = FlatStyle.Flat;
            btnSaveLesson.Location = new Point(225, 442);
            btnSaveLesson.Name = "btnSaveLesson";
            btnSaveLesson.Size = new Size(128, 29);
            btnSaveLesson.TabIndex = 30;
            btnSaveLesson.Text = "Save Lesson";
            btnSaveLesson.UseVisualStyleBackColor = false;
            btnSaveLesson.Click += btnSaveLesson_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(192, 221, 151);
            button1.DialogResult = DialogResult.Cancel;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Location = new Point(135, 442);
            button1.Name = "button1";
            button1.Size = new Size(84, 29);
            button1.TabIndex = 29;
            button1.Text = "Cancel";
            button1.UseVisualStyleBackColor = false;
            // 
            // AddLessonForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 251, 242);
            ClientSize = new Size(382, 491);
            ControlBox = false;
            Controls.Add(button1);
            Controls.Add(btnSaveLesson);
            Controls.Add(label5);
            Controls.Add(cmbStatus);
            Controls.Add(tbxObjective);
            Controls.Add(label4);
            Controls.Add(txtTopic);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(cmbSubject);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "AddLessonForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "ViewLesson";
            Load += ViewLesson_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label label3;
        private ComboBox cmbSubject;
        private TextBox txtTopic;
        private Label label2;
        private Label label4;
        private RichTextBox tbxObjective;
        private Label label5;
        private ComboBox cmbStatus;
        private Button btnSaveLesson;
        private Button button1;
    }
}