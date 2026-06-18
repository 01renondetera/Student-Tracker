namespace Student_Tracker
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label1 = new Label();
            txtName = new TextBox();
            txtGrade = new TextBox();
            txtSubject = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            dataGridView1 = new DataGridView();
            lblName = new Label();
            lblSubject = new Label();
            lblGrade = new Label();
            btnReports = new Button();
            btnExportExce = new Button();
            btnPDF = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(35, 20);
            label1.Name = "label1";
            label1.Size = new Size(148, 27);
            label1.TabIndex = 0;
            label1.Text = "STUDENT LIST";
            label1.Click += label1_Click;
            // 
            // txtName
            // 
            txtName.Location = new Point(135, 59);
            txtName.Name = "txtName";
            txtName.Size = new Size(291, 27);
            txtName.TabIndex = 1;
            // 
            // txtGrade
            // 
            txtGrade.Location = new Point(135, 92);
            txtGrade.Name = "txtGrade";
            txtGrade.Size = new Size(291, 27);
            txtGrade.TabIndex = 2;
            // 
            // txtSubject
            // 
            txtSubject.Location = new Point(135, 125);
            txtSubject.Name = "txtSubject";
            txtSubject.Size = new Size(291, 27);
            txtSubject.TabIndex = 3;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(192, 255, 192);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Century Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.Location = new Point(463, 55);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(145, 29);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Add Student";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(192, 192, 255);
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Century Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdate.Location = new Point(463, 90);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(145, 29);
            btnUpdate.TabIndex = 5;
            btnUpdate.Text = "Update Grade";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(255, 192, 192);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Century Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(463, 125);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(145, 29);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "Delete Selected";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = SystemColors.ActiveCaption;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(33, 176);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(575, 198);
            dataGridView1.TabIndex = 7;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblName.Location = new Point(33, 59);
            lblName.Name = "lblName";
            lblName.Size = new Size(65, 19);
            lblName.TabIndex = 8;
            lblName.Text = "Name:";
            lblName.Click += label2_Click;
            // 
            // lblSubject
            // 
            lblSubject.AutoSize = true;
            lblSubject.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSubject.Location = new Point(33, 125);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new Size(74, 19);
            lblSubject.TabIndex = 9;
            lblSubject.Text = "Subject:";
            // 
            // lblGrade
            // 
            lblGrade.AutoSize = true;
            lblGrade.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGrade.Location = new Point(33, 92);
            lblGrade.Name = "lblGrade";
            lblGrade.Size = new Size(66, 19);
            lblGrade.TabIndex = 10;
            lblGrade.Text = "Grade:";
            // 
            // btnReports
            // 
            btnReports.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnReports.BackColor = Color.Transparent;
            btnReports.BackgroundImage = (Image)resources.GetObject("btnReports.BackgroundImage");
            btnReports.BackgroundImageLayout = ImageLayout.Stretch;
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.Location = new Point(35, 388);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(53, 50);
            btnReports.TabIndex = 11;
            btnReports.UseVisualStyleBackColor = false;
            btnReports.Click += btnReports_Click;
            // 
            // btnExportExce
            // 
            btnExportExce.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExportExce.BackColor = Color.Transparent;
            btnExportExce.BackgroundImage = (Image)resources.GetObject("btnExportExce.BackgroundImage");
            btnExportExce.BackgroundImageLayout = ImageLayout.Stretch;
            btnExportExce.FlatStyle = FlatStyle.Flat;
            btnExportExce.Location = new Point(94, 388);
            btnExportExce.Name = "btnExportExce";
            btnExportExce.Size = new Size(53, 50);
            btnExportExce.TabIndex = 12;
            btnExportExce.UseVisualStyleBackColor = false;
            btnExportExce.Click += btnExportExce_Click;
            // 
            // btnPDF
            // 
            btnPDF.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPDF.BackColor = Color.Transparent;
            btnPDF.BackgroundImage = (Image)resources.GetObject("btnPDF.BackgroundImage");
            btnPDF.BackgroundImageLayout = ImageLayout.Stretch;
            btnPDF.FlatStyle = FlatStyle.Flat;
            btnPDF.Location = new Point(153, 388);
            btnPDF.Name = "btnPDF";
            btnPDF.Size = new Size(53, 50);
            btnPDF.TabIndex = 13;
            btnPDF.UseVisualStyleBackColor = false;
            btnPDF.Click += btnPDF_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(647, 450);
            Controls.Add(btnPDF);
            Controls.Add(btnExportExce);
            Controls.Add(btnReports);
            Controls.Add(lblGrade);
            Controls.Add(lblSubject);
            Controls.Add(lblName);
            Controls.Add(dataGridView1);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(txtSubject);
            Controls.Add(txtGrade);
            Controls.Add(txtName);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "INFORMATION";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtName;
        private TextBox txtGrade;
        private TextBox txtSubject;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private DataGridView dataGridView1;
        private Label lblName;
        private Label lblSubject;
        private Label lblGrade;
        private Button btnReports;
        private Button btnExportExce;
        private Button btnPDF;
    }
}
