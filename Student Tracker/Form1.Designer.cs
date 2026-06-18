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
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(33, 20);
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
            btnAdd.BackColor = Color.FromArgb(128, 128, 255);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Location = new Point(33, 394);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(137, 29);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Add Student";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.Fuchsia;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Location = new Point(185, 394);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(137, 29);
            btnUpdate.TabIndex = 5;
            btnUpdate.Text = "Update Grade";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(255, 128, 128);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Location = new Point(471, 394);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(137, 29);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "Delete Selected";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = SystemColors.ActiveCaption;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(33, 176);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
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
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(647, 450);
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
            Name = "Form1";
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
    }
}
