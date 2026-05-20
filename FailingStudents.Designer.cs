namespace FinalProject
{
    partial class FailingStudents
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
            dgvFailing = new DataGridView();
            lblAdvisoryInfo = new Label();
            btnGenerate = new Button();
            label2 = new Label();
            cmbQuarter = new ComboBox();
            btnExport = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvFailing).BeginInit();
            SuspendLayout();
            // 
            // dgvFailing
            // 
            dgvFailing.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFailing.BackgroundColor = Color.FromArgb(247, 251, 242);
            dgvFailing.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFailing.Dock = DockStyle.Bottom;
            dgvFailing.Location = new Point(0, 156);
            dgvFailing.Name = "dgvFailing";
            dgvFailing.ReadOnly = true;
            dgvFailing.RowHeadersWidth = 51;
            dgvFailing.Size = new Size(922, 450);
            dgvFailing.TabIndex = 2;
            // 
            // lblAdvisoryInfo
            // 
            lblAdvisoryInfo.AutoSize = true;
            lblAdvisoryInfo.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAdvisoryInfo.Location = new Point(96, 31);
            lblAdvisoryInfo.Name = "lblAdvisoryInfo";
            lblAdvisoryInfo.Size = new Size(72, 23);
            lblAdvisoryInfo.TabIndex = 17;
            lblAdvisoryInfo.Text = "label1";
            // 
            // btnGenerate
            // 
            btnGenerate.BackColor = Color.FromArgb(192, 221, 151);
            btnGenerate.FlatStyle = FlatStyle.Flat;
            btnGenerate.Location = new Point(584, 70);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(130, 34);
            btnGenerate.TabIndex = 16;
            btnGenerate.Text = "Generate List";
            btnGenerate.UseVisualStyleBackColor = false;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(262, 75);
            label2.Name = "label2";
            label2.Size = new Size(73, 23);
            label2.TabIndex = 15;
            label2.Text = "Quarter:";
            // 
            // cmbQuarter
            // 
            cmbQuarter.FormattingEnabled = true;
            cmbQuarter.Items.AddRange(new object[] { "1", "2", "3", "4" });
            cmbQuarter.Location = new Point(355, 74);
            cmbQuarter.Name = "cmbQuarter";
            cmbQuarter.Size = new Size(172, 28);
            cmbQuarter.TabIndex = 14;
            // 
            // btnExport
            // 
            btnExport.BackColor = Color.FromArgb(192, 221, 151);
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.Location = new Point(737, 70);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(130, 34);
            btnExport.TabIndex = 13;
            btnExport.Text = "Export List";
            btnExport.UseVisualStyleBackColor = false;
            btnExport.Click += btnExport_Click;
            // 
            // FailingStudents
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(234, 243, 222);
            ClientSize = new Size(922, 606);
            ControlBox = false;
            Controls.Add(lblAdvisoryInfo);
            Controls.Add(btnGenerate);
            Controls.Add(label2);
            Controls.Add(cmbQuarter);
            Controls.Add(btnExport);
            Controls.Add(dgvFailing);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FailingStudents";
            Text = "FailingStudents";
            Load += FailingStudents_Load;
            ((System.ComponentModel.ISupportInitialize)dgvFailing).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvFailing;
        private Label lblAdvisoryInfo;
        private Button btnGenerate;
        private Label label2;
        private ComboBox cmbQuarter;
        private Button btnExport;
    }
}