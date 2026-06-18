namespace Student_Tracker
{
    partial class ReportsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblChart1 = new Label();
            lblChart2 = new Label();
            chartAvg = new ScottPlot.WinForms.FormsPlot();
            chartAll = new ScottPlot.WinForms.FormsPlot();
            lblTop5 = new Label();
            dgvTop5 = new DataGridView();
            btnClose = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel2 = new TableLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)dgvTop5).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = new Font("Century Gothic", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(3, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(681, 40);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Reports Analytics";
            // 
            // lblChart1
            // 
            lblChart1.AutoSize = true;
            lblChart1.Dock = DockStyle.Fill;
            lblChart1.Font = new Font("Century Gothic", 10F, FontStyle.Bold);
            lblChart1.Location = new Point(3, 0);
            lblChart1.Name = "lblChart1";
            lblChart1.Size = new Size(566, 34);
            lblChart1.TabIndex = 1;
            lblChart1.Text = "Average Grade per Subject";
            lblChart1.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lblChart2
            // 
            lblChart2.AutoSize = true;
            lblChart2.Dock = DockStyle.Fill;
            lblChart2.Font = new Font("Century Gothic", 10F, FontStyle.Bold);
            lblChart2.Location = new Point(3, 306);
            lblChart2.Name = "lblChart2";
            lblChart2.Size = new Size(681, 40);
            lblChart2.TabIndex = 3;
            lblChart2.Text = "All Student Grades";
            lblChart2.TextAlign = ContentAlignment.BottomLeft;
            // 
            // chartAvg
            // 
            chartAvg.Dock = DockStyle.Fill;
            chartAvg.Location = new Point(3, 83);
            chartAvg.Name = "chartAvg";
            chartAvg.Size = new Size(681, 220);
            chartAvg.TabIndex = 2;
            // 
            // chartAll
            // 
            chartAll.Dock = DockStyle.Fill;
            chartAll.Location = new Point(3, 349);
            chartAll.Name = "chartAll";
            chartAll.Size = new Size(681, 220);
            chartAll.TabIndex = 4;
            // 
            // lblTop5
            // 
            lblTop5.AutoSize = true;
            lblTop5.Dock = DockStyle.Fill;
            lblTop5.Font = new Font("Century Gothic", 10F, FontStyle.Bold);
            lblTop5.Location = new Point(3, 572);
            lblTop5.Name = "lblTop5";
            lblTop5.Size = new Size(681, 40);
            lblTop5.TabIndex = 5;
            lblTop5.Text = "Top 5 Students by Grade";
            lblTop5.TextAlign = ContentAlignment.BottomLeft;
            // 
            // dgvTop5
            // 
            dgvTop5.AllowUserToAddRows = false;
            dgvTop5.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTop5.BackgroundColor = SystemColors.ActiveCaption;
            dgvTop5.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTop5.Dock = DockStyle.Fill;
            dgvTop5.Location = new Point(3, 615);
            dgvTop5.Name = "dgvTop5";
            dgvTop5.ReadOnly = true;
            dgvTop5.RowHeadersVisible = false;
            dgvTop5.RowHeadersWidth = 51;
            dgvTop5.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTop5.Size = new Size(681, 222);
            dgvTop5.TabIndex = 6;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClose.BackColor = Color.LightCoral;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Century Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClose.Location = new Point(584, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(94, 28);
            btnClose.TabIndex = 7;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 0, 1);
            tableLayoutPanel1.Controls.Add(dgvTop5, 0, 6);
            tableLayoutPanel1.Controls.Add(lblTop5, 0, 5);
            tableLayoutPanel1.Controls.Add(lblChart2, 0, 3);
            tableLayoutPanel1.Controls.Add(chartAvg, 0, 2);
            tableLayoutPanel1.Controls.Add(chartAll, 0, 4);
            tableLayoutPanel1.Controls.Add(lblTitle, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 7;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333359F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333359F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.Size = new Size(687, 840);
            tableLayoutPanel1.TabIndex = 8;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 84.12214F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15.8778629F));
            tableLayoutPanel2.Controls.Add(lblChart1, 0, 0);
            tableLayoutPanel2.Controls.Add(btnClose, 1, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(3, 43);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Size = new Size(681, 34);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // ReportsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(687, 840);
            Controls.Add(tableLayoutPanel1);
            Name = "ReportsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Reports Analytics";
            Load += ReportsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTop5).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            ResumeLayout(false);
        }

        private Label lblTitle;
        private Label lblChart1;
        private Label lblChart2;
        private ScottPlot.WinForms.FormsPlot chartAvg;
        private ScottPlot.WinForms.FormsPlot chartAll;
        private Label lblTop5;
        private DataGridView dgvTop5;
        private Button btnClose;
        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel tableLayoutPanel2;
    }
}