namespace FinalProject
{
    partial class Ranking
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
            dgvTop10 = new DataGridView();
            btnExport = new Button();
            label2 = new Label();
            cmbQuarter = new ComboBox();
            btnGenerate = new Button();
            lblAdvisoryInfo = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvTop10).BeginInit();
            SuspendLayout();
            // 
            // dgvTop10
            // 
            dgvTop10.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTop10.BackgroundColor = Color.FromArgb(247, 251, 242);
            dgvTop10.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTop10.Dock = DockStyle.Bottom;
            dgvTop10.Location = new Point(0, 127);
            dgvTop10.Name = "dgvTop10";
            dgvTop10.ReadOnly = true;
            dgvTop10.RowHeadersWidth = 51;
            dgvTop10.Size = new Size(879, 482);
            dgvTop10.TabIndex = 1;
            // 
            // btnExport
            // 
            btnExport.BackColor = Color.FromArgb(192, 221, 151);
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.Location = new Point(682, 67);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(130, 34);
            btnExport.TabIndex = 8;
            btnExport.Text = "Export List";
            btnExport.UseVisualStyleBackColor = false;
            btnExport.Click += btnExport_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(248, 67);
            label2.Name = "label2";
            label2.Size = new Size(73, 23);
            label2.TabIndex = 10;
            label2.Text = "Quarter:";
            // 
            // cmbQuarter
            // 
            cmbQuarter.FormattingEnabled = true;
            cmbQuarter.Items.AddRange(new object[] { "1", "2", "3", "4" });
            cmbQuarter.Location = new Point(341, 66);
            cmbQuarter.Name = "cmbQuarter";
            cmbQuarter.Size = new Size(172, 28);
            cmbQuarter.TabIndex = 9;
            // 
            // btnGenerate
            // 
            btnGenerate.BackColor = Color.FromArgb(192, 221, 151);
            btnGenerate.FlatStyle = FlatStyle.Flat;
            btnGenerate.Location = new Point(537, 66);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(130, 34);
            btnGenerate.TabIndex = 11;
            btnGenerate.Text = "Generate List";
            btnGenerate.UseVisualStyleBackColor = false;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // lblAdvisoryInfo
            // 
            lblAdvisoryInfo.AutoSize = true;
            lblAdvisoryInfo.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAdvisoryInfo.Location = new Point(60, 30);
            lblAdvisoryInfo.Name = "lblAdvisoryInfo";
            lblAdvisoryInfo.Size = new Size(72, 23);
            lblAdvisoryInfo.TabIndex = 12;
            lblAdvisoryInfo.Text = "label1";
            // 
            // Ranking
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(234, 243, 222);
            ClientSize = new Size(879, 609);
            ControlBox = false;
            Controls.Add(lblAdvisoryInfo);
            Controls.Add(btnGenerate);
            Controls.Add(label2);
            Controls.Add(cmbQuarter);
            Controls.Add(btnExport);
            Controls.Add(dgvTop10);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Ranking";
            Text = "Ranking";
            Load += Ranking_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTop10).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DataGridView dgvTop10;
        private Button btnExport;
        private Label label2;
        private ComboBox cmbQuarter;
        private Button btnGenerate;
        private Label lblAdvisoryInfo;
    }
}