namespace _243557_EFCore
{
    partial class Form1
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
            txtName = new TextBox();
            txtStudentId = new TextBox();
            lblStudentId = new Label();
            lblName = new Label();
            btnInsert = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnLoad = new Button();
            dgvStudents = new DataGridView();
            lblTitle = new Label();
            btnClear = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();
            // 
            // txtName
            // 
            txtName.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            txtName.Location = new Point(145, 126);
            txtName.Name = "txtName";
            txtName.Size = new Size(180, 25);
            txtName.TabIndex = 0;
            // 
            // txtStudentId
            // 
            txtStudentId.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            txtStudentId.Location = new Point(145, 87);
            txtStudentId.Name = "txtStudentId";
            txtStudentId.PlaceholderText = "Only For Delete / Update";
            txtStudentId.Size = new Size(180, 25);
            txtStudentId.TabIndex = 1;
            txtStudentId.TextChanged += txtStudentId_TextChanged;
            // 
            // lblStudentId
            // 
            lblStudentId.AutoSize = true;
            lblStudentId.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblStudentId.Location = new Point(52, 90);
            lblStudentId.Name = "lblStudentId";
            lblStudentId.Size = new Size(80, 17);
            lblStudentId.TabIndex = 2;
            lblStudentId.Text = "Student Id :";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblName.Location = new Point(82, 129);
            lblName.Name = "lblName";
            lblName.Size = new Size(52, 17);
            lblName.TabIndex = 3;
            lblName.Text = "Name :";
            // 
            // btnInsert
            // 
            btnInsert.BackColor = Color.Teal;
            btnInsert.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnInsert.ForeColor = SystemColors.ButtonHighlight;
            btnInsert.Location = new Point(18, 185);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(90, 35);
            btnInsert.TabIndex = 4;
            btnInsert.Text = "Insert New";
            btnInsert.UseVisualStyleBackColor = false;
            btnInsert.Click += btnInsert_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.Teal;
            btnUpdate.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnUpdate.ForeColor = SystemColors.ButtonHighlight;
            btnUpdate.Location = new Point(114, 185);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 35);
            btnUpdate.TabIndex = 5;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Teal;
            btnDelete.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnDelete.ForeColor = SystemColors.ButtonHighlight;
            btnDelete.Location = new Point(195, 185);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 35);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnLoad
            // 
            btnLoad.BackColor = Color.Teal;
            btnLoad.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnLoad.ForeColor = SystemColors.ButtonHighlight;
            btnLoad.Location = new Point(357, 185);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(75, 35);
            btnLoad.TabIndex = 7;
            btnLoad.Text = "Load All";
            btnLoad.UseVisualStyleBackColor = false;
            btnLoad.Click += btnLoad_Click;
            // 
            // dgvStudents
            // 
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.AllowUserToDeleteRows = false;
            dgvStudents.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new Point(18, 240);
            dgvStudents.MultiSelect = false;
            dgvStudents.Name = "dgvStudents";
            dgvStudents.ReadOnly = true;
            dgvStudents.RowHeadersVisible = false;
            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.Size = new Size(414, 180);
            dgvStudents.TabIndex = 8;
            dgvStudents.SelectionChanged += dgvStudents_SelectionChanged;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Navy;
            lblTitle.Location = new Point(100, 25);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(262, 30);
            lblTitle.TabIndex = 9;
            lblTitle.Text = "EF Core Student Manager";
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.LightSeaGreen;
            btnClear.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnClear.ForeColor = SystemColors.ButtonHighlight;
            btnClear.Location = new Point(276, 185);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 35);
            btnClear.TabIndex = 10;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightCyan;
            ClientSize = new Size(450, 440);
            Controls.Add(btnClear);
            Controls.Add(lblTitle);
            Controls.Add(dgvStudents);
            Controls.Add(btnLoad);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnInsert);
            Controls.Add(lblName);
            Controls.Add(lblStudentId);
            Controls.Add(txtStudentId);
            Controls.Add(txtName);
            MinimumSize = new Size(466, 479);
            Name = "Form1";
            Text = "Student CRUD using EF Core";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtStudentId;
        private System.Windows.Forms.Label lblStudentId;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Button btnInsert;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.DataGridView dgvStudents;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnClear;
    }
}