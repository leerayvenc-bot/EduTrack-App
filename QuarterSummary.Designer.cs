namespace FinalProject
{
    partial class QuarterSummary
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
            dgvSummary = new DataGridView();
            panel1 = new Panel();
            label1 = new Label();
            txtSearchStudent = new TextBox();
            lblAdvisoryInfo = new Label();
            btnGenerate = new Button();
            label2 = new Label();
            cmbQuarter = new ComboBox();
            btnExport = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvSummary).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvSummary
            // 
            dgvSummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSummary.BackgroundColor = Color.FromArgb(247, 251, 242);
            dgvSummary.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSummary.Dock = DockStyle.Bottom;
            dgvSummary.Location = new Point(0, 226);
            dgvSummary.Name = "dgvSummary";
            dgvSummary.ReadOnly = true;
            dgvSummary.RowHeadersWidth = 51;
            dgvSummary.Size = new Size(1020, 406);
            dgvSummary.TabIndex = 25;
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Controls.Add(txtSearchStudent);
            panel1.Controls.Add(lblAdvisoryInfo);
            panel1.Controls.Add(btnGenerate);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(cmbQuarter);
            panel1.Controls.Add(btnExport);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1020, 193);
            panel1.TabIndex = 26;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(66, 92);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(147, 28);
            label1.TabIndex = 31;
            label1.Text = "Search Student:";
            // 
            // txtSearchStudent
            // 
            txtSearchStudent.BorderStyle = BorderStyle.FixedSingle;
            txtSearchStudent.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearchStudent.Location = new Point(280, 92);
            txtSearchStudent.Margin = new Padding(4);
            txtSearchStudent.Name = "txtSearchStudent";
            txtSearchStudent.Size = new Size(303, 34);
            txtSearchStudent.TabIndex = 30;
            txtSearchStudent.TextChanged += txtSearchStudent_TextChanged;
            // 
            // lblAdvisoryInfo
            // 
            lblAdvisoryInfo.AutoSize = true;
            lblAdvisoryInfo.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAdvisoryInfo.Location = new Point(68, 46);
            lblAdvisoryInfo.Margin = new Padding(4, 0, 4, 0);
            lblAdvisoryInfo.Name = "lblAdvisoryInfo";
            lblAdvisoryInfo.Size = new Size(72, 23);
            lblAdvisoryInfo.TabIndex = 29;
            lblAdvisoryInfo.Text = "label1";
            // 
            // btnGenerate
            // 
            btnGenerate.BackColor = Color.FromArgb(192, 221, 151);
            btnGenerate.FlatStyle = FlatStyle.Flat;
            btnGenerate.Location = new Point(629, 133);
            btnGenerate.Margin = new Padding(4);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(177, 41);
            btnGenerate.TabIndex = 28;
            btnGenerate.Text = "Generate List";
            btnGenerate.UseVisualStyleBackColor = false;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(84, 134);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(83, 28);
            label2.TabIndex = 27;
            label2.Text = "Quarter:";
            // 
            // cmbQuarter
            // 
            cmbQuarter.Font = new Font("Segoe UI", 12F);
            cmbQuarter.FormattingEnabled = true;
            cmbQuarter.Items.AddRange(new object[] { "1", "2", "3", "4" });
            cmbQuarter.Location = new Point(280, 134);
            cmbQuarter.Margin = new Padding(4);
            cmbQuarter.Name = "cmbQuarter";
            cmbQuarter.Size = new Size(302, 36);
            cmbQuarter.TabIndex = 26;
            cmbQuarter.SelectedIndexChanged += QuarterSummary_Load;
            // 
            // btnExport
            // 
            btnExport.BackColor = Color.FromArgb(192, 221, 151);
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.Location = new Point(814, 134);
            btnExport.Margin = new Padding(4);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(179, 41);
            btnExport.TabIndex = 25;
            btnExport.Text = "Export List";
            btnExport.UseVisualStyleBackColor = false;
            btnExport.Click += btnExport_Click;
            // 
            // QuarterSummary
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(234, 243, 222);
            ClientSize = new Size(1020, 632);
            Controls.Add(panel1);
            Controls.Add(dgvSummary);
            Font = new Font("Segoe UI", 12F);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4);
            Name = "QuarterSummary";
            Text = "QuarterSummary";
            Load += QuarterSummary_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSummary).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private DataGridView dgvSummary;
        private Panel panel1;
        private Label label1;
        private TextBox txtSearchStudent;
        private Label lblAdvisoryInfo;
        private Button btnGenerate;
        private Label label2;
        private ComboBox cmbQuarter;
        private Button btnExport;
    }
}