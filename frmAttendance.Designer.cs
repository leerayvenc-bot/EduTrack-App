namespace FinalProject
{
    partial class frmAttendance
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
            splitContainer1 = new SplitContainer();
            panel1 = new Panel();
            chkMarkPresent = new CheckBox();
            btnLoadAttendance = new Button();
            btnSaveAttendance = new Button();
            label8 = new Label();
            cmbQuarter = new ComboBox();
            dtpDate = new DateTimePicker();
            dgvAttendance = new DataGridView();
            panel2 = new Panel();
            btnExportAttendance = new Button();
            label1 = new Label();
            cmbSummaryQuarter = new ComboBox();
            dgvSummary = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAttendance).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSummary).BeginInit();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(panel1);
            splitContainer1.Panel1.Controls.Add(dgvAttendance);
            splitContainer1.Panel1.Paint += splitContainer1_Panel1_Paint;
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(panel2);
            splitContainer1.Panel2.Controls.Add(dgvSummary);
            splitContainer1.Size = new Size(1205, 622);
            splitContainer1.SplitterDistance = 546;
            splitContainer1.TabIndex = 0;
            splitContainer1.SplitterMoved += splitContainer1_SplitterMoved;
            // 
            // panel1
            // 
            panel1.Controls.Add(chkMarkPresent);
            panel1.Controls.Add(btnLoadAttendance);
            panel1.Controls.Add(btnSaveAttendance);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(cmbQuarter);
            panel1.Controls.Add(dtpDate);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(546, 182);
            panel1.TabIndex = 18;
            panel1.Paint += panel1_Paint;
            // 
            // chkMarkPresent
            // 
            chkMarkPresent.AutoSize = true;
            chkMarkPresent.Location = new Point(371, 136);
            chkMarkPresent.Name = "chkMarkPresent";
            chkMarkPresent.Size = new Size(138, 24);
            chkMarkPresent.TabIndex = 23;
            chkMarkPresent.Text = "Mark All Present";
            chkMarkPresent.UseVisualStyleBackColor = true;
            chkMarkPresent.CheckedChanged += chkMarkPresent_CheckedChanged;
            // 
            // btnLoadAttendance
            // 
            btnLoadAttendance.BackColor = Color.FromArgb(192, 221, 151);
            btnLoadAttendance.FlatStyle = FlatStyle.Flat;
            btnLoadAttendance.Location = new Point(338, 100);
            btnLoadAttendance.Name = "btnLoadAttendance";
            btnLoadAttendance.Size = new Size(187, 34);
            btnLoadAttendance.TabIndex = 22;
            btnLoadAttendance.Text = "Load Attendance";
            btnLoadAttendance.UseVisualStyleBackColor = false;
            btnLoadAttendance.Click += btnLoadAttendance_Click;
            // 
            // btnSaveAttendance
            // 
            btnSaveAttendance.BackColor = Color.FromArgb(192, 221, 151);
            btnSaveAttendance.FlatStyle = FlatStyle.Flat;
            btnSaveAttendance.Location = new Point(338, 56);
            btnSaveAttendance.Name = "btnSaveAttendance";
            btnSaveAttendance.Size = new Size(187, 34);
            btnSaveAttendance.TabIndex = 21;
            btnSaveAttendance.Text = "Save Attendance";
            btnSaveAttendance.UseVisualStyleBackColor = false;
            btnSaveAttendance.Click += btnSaveAttendance_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(22, 56);
            label8.Name = "label8";
            label8.Size = new Size(73, 23);
            label8.TabIndex = 20;
            label8.Text = "Quarter:";
            // 
            // cmbQuarter
            // 
            cmbQuarter.FormattingEnabled = true;
            cmbQuarter.Location = new Point(124, 55);
            cmbQuarter.Name = "cmbQuarter";
            cmbQuarter.Size = new Size(172, 28);
            cmbQuarter.TabIndex = 19;
            cmbQuarter.SelectedIndexChanged += cmbQuarter_SelectedIndexChanged;
            // 
            // dtpDate
            // 
            dtpDate.Location = new Point(22, 102);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(274, 27);
            dtpDate.TabIndex = 18;
            dtpDate.ValueChanged += dtpDate_ValueChanged;
            // 
            // dgvAttendance
            // 
            dgvAttendance.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAttendance.BackgroundColor = SystemColors.ControlLightLight;
            dgvAttendance.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAttendance.Dock = DockStyle.Bottom;
            dgvAttendance.Location = new Point(0, 204);
            dgvAttendance.Name = "dgvAttendance";
            dgvAttendance.RowHeadersWidth = 51;
            dgvAttendance.Size = new Size(546, 418);
            dgvAttendance.TabIndex = 16;
            // 
            // panel2
            // 
            panel2.Controls.Add(btnExportAttendance);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(cmbSummaryQuarter);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(655, 121);
            panel2.TabIndex = 20;
            // 
            // btnExportAttendance
            // 
            btnExportAttendance.BackColor = Color.FromArgb(192, 221, 151);
            btnExportAttendance.FlatStyle = FlatStyle.Flat;
            btnExportAttendance.Location = new Point(429, 48);
            btnExportAttendance.Name = "btnExportAttendance";
            btnExportAttendance.Size = new Size(155, 34);
            btnExportAttendance.TabIndex = 21;
            btnExportAttendance.Text = "Export Attendance";
            btnExportAttendance.UseVisualStyleBackColor = false;
            btnExportAttendance.Click += btnExportAttendance_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(70, 48);
            label1.Name = "label1";
            label1.Size = new Size(73, 23);
            label1.TabIndex = 20;
            label1.Text = "Quarter:";
            // 
            // cmbSummaryQuarter
            // 
            cmbSummaryQuarter.FormattingEnabled = true;
            cmbSummaryQuarter.Location = new Point(167, 47);
            cmbSummaryQuarter.Name = "cmbSummaryQuarter";
            cmbSummaryQuarter.Size = new Size(172, 28);
            cmbSummaryQuarter.TabIndex = 19;
            cmbSummaryQuarter.SelectedIndexChanged += cmbSummaryQuarter_SelectedIndexChanged;
            // 
            // dgvSummary
            // 
            dgvSummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSummary.BackgroundColor = SystemColors.ControlLightLight;
            dgvSummary.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSummary.Dock = DockStyle.Bottom;
            dgvSummary.Location = new Point(0, 136);
            dgvSummary.Name = "dgvSummary";
            dgvSummary.RowHeadersWidth = 51;
            dgvSummary.Size = new Size(655, 486);
            dgvSummary.TabIndex = 19;
            // 
            // frmAttendance
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(234, 243, 222);
            ClientSize = new Size(1205, 622);
            Controls.Add(splitContainer1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmAttendance";
            Text = "frmAttendance";
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAttendance).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSummary).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private DataGridView dgvAttendance;
        private DataGridView dgvSummary;
        private Panel panel1;
        private CheckBox chkMarkPresent;
        private Button btnLoadAttendance;
        private Button btnSaveAttendance;
        private Label label8;
        private ComboBox cmbQuarter;
        private DateTimePicker dtpDate;
        private Panel panel2;
        private Button btnExportAttendance;
        private Label label1;
        private ComboBox cmbSummaryQuarter;
    }
}