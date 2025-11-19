namespace _243557_EFCore
{
    partial class Employee_Task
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
            lblTitle = new Label();
            lblEmpId = new Label();
            lblName = new Label();
            lblFatherName = new Label();
            lblCNIC = new Label();
            lblDesignation = new Label();
            lblSalary = new Label();
            lblDepartment = new Label();
            lblHireDate = new Label();
            txtEmpId = new TextBox();
            txtName = new TextBox();
            txtFatherName = new TextBox();
            txtCNIC = new TextBox();
            txtDesignation = new TextBox();
            txtSalary = new TextBox();
            dtpHireDate = new DateTimePicker();
            cmbDepartment = new ComboBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnLoadAll = new Button();
            dgvEmployees = new DataGridView();
            btnClear = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvEmployees).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.MidnightBlue;
            lblTitle.Location = new Point(270, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(328, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Employee Registration (CRUD)";
            // 
            // lblEmpId
            // 
            lblEmpId.AutoSize = true;
            lblEmpId.BackColor = Color.FromArgb(255, 255, 192);
            lblEmpId.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblEmpId.ForeColor = SystemColors.ActiveCaptionText;
            lblEmpId.Location = new Point(30, 60);
            lblEmpId.Name = "lblEmpId";
            lblEmpId.Size = new Size(90, 17);
            lblEmpId.TabIndex = 1;
            lblEmpId.Text = "Employee ID:";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.BackColor = Color.FromArgb(255, 255, 192);
            lblName.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblName.ForeColor = SystemColors.ActiveCaptionText;
            lblName.Location = new Point(73, 95);
            lblName.Name = "lblName";
            lblName.Size = new Size(48, 17);
            lblName.TabIndex = 2;
            lblName.Text = "Name:";
            // 
            // lblFatherName
            // 
            lblFatherName.AutoSize = true;
            lblFatherName.BackColor = Color.FromArgb(255, 255, 192);
            lblFatherName.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblFatherName.ForeColor = SystemColors.ActiveCaptionText;
            lblFatherName.Location = new Point(30, 130);
            lblFatherName.Name = "lblFatherName";
            lblFatherName.Size = new Size(91, 17);
            lblFatherName.TabIndex = 3;
            lblFatherName.Text = "Father Name:";
            // 
            // lblCNIC
            // 
            lblCNIC.AutoSize = true;
            lblCNIC.BackColor = Color.FromArgb(255, 255, 192);
            lblCNIC.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblCNIC.ForeColor = SystemColors.ActiveCaptionText;
            lblCNIC.Location = new Point(77, 165);
            lblCNIC.Name = "lblCNIC";
            lblCNIC.Size = new Size(42, 17);
            lblCNIC.TabIndex = 4;
            lblCNIC.Text = "CNIC:";
            // 
            // lblDesignation
            // 
            lblDesignation.AutoSize = true;
            lblDesignation.BackColor = Color.FromArgb(255, 255, 192);
            lblDesignation.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblDesignation.ForeColor = SystemColors.ActiveCaptionText;
            lblDesignation.Location = new Point(336, 60);
            lblDesignation.Name = "lblDesignation";
            lblDesignation.Size = new Size(87, 17);
            lblDesignation.TabIndex = 5;
            lblDesignation.Text = "Designation:";
            // 
            // lblSalary
            // 
            lblSalary.AutoSize = true;
            lblSalary.BackColor = Color.FromArgb(255, 255, 192);
            lblSalary.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblSalary.ForeColor = SystemColors.ActiveCaptionText;
            lblSalary.Location = new Point(371, 95);
            lblSalary.Name = "lblSalary";
            lblSalary.Size = new Size(50, 17);
            lblSalary.TabIndex = 6;
            lblSalary.Text = "Salary:";
            // 
            // lblDepartment
            // 
            lblDepartment.AutoSize = true;
            lblDepartment.BackColor = Color.FromArgb(255, 255, 192);
            lblDepartment.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblDepartment.ForeColor = SystemColors.ActiveCaptionText;
            lblDepartment.Location = new Point(338, 130);
            lblDepartment.Name = "lblDepartment";
            lblDepartment.Size = new Size(86, 17);
            lblDepartment.TabIndex = 7;
            lblDepartment.Text = "Department:";
            // 
            // lblHireDate
            // 
            lblHireDate.AutoSize = true;
            lblHireDate.BackColor = Color.FromArgb(255, 255, 192);
            lblHireDate.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblHireDate.ForeColor = SystemColors.ActiveCaptionText;
            lblHireDate.Location = new Point(347, 165);
            lblHireDate.Name = "lblHireDate";
            lblHireDate.Size = new Size(71, 17);
            lblHireDate.TabIndex = 8;
            lblHireDate.Text = "Hire Date:";
            // 
            // txtEmpId
            // 
            txtEmpId.BackColor = Color.Gainsboro;
            txtEmpId.Location = new Point(125, 57);
            txtEmpId.Name = "txtEmpId";
            txtEmpId.ReadOnly = true;
            txtEmpId.Size = new Size(175, 23);
            txtEmpId.TabIndex = 9;
            // 
            // txtName
            // 
            txtName.Location = new Point(125, 92);
            txtName.Name = "txtName";
            txtName.Size = new Size(175, 23);
            txtName.TabIndex = 10;
            // 
            // txtFatherName
            // 
            txtFatherName.Location = new Point(125, 127);
            txtFatherName.Name = "txtFatherName";
            txtFatherName.Size = new Size(175, 23);
            txtFatherName.TabIndex = 11;
            // 
            // txtCNIC
            // 
            txtCNIC.Location = new Point(125, 162);
            txtCNIC.MaxLength = 13;
            txtCNIC.Name = "txtCNIC";
            txtCNIC.Size = new Size(175, 23);
            txtCNIC.TabIndex = 12;
            // 
            // txtDesignation
            // 
            txtDesignation.Location = new Point(425, 57);
            txtDesignation.Name = "txtDesignation";
            txtDesignation.Size = new Size(175, 23);
            txtDesignation.TabIndex = 13;
            // 
            // txtSalary
            // 
            txtSalary.Location = new Point(425, 92);
            txtSalary.Name = "txtSalary";
            txtSalary.Size = new Size(175, 23);
            txtSalary.TabIndex = 14;
            // 
            // dtpHireDate
            // 
            dtpHireDate.Format = DateTimePickerFormat.Short;
            dtpHireDate.Location = new Point(425, 162);
            dtpHireDate.Name = "dtpHireDate";
            dtpHireDate.Size = new Size(175, 23);
            dtpHireDate.TabIndex = 15;
            // 
            // cmbDepartment
            // 
            cmbDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDepartment.FormattingEnabled = true;
            cmbDepartment.Items.AddRange(new object[] { "IT", "Finance", "HR", "Marketing", "Operations" });
            cmbDepartment.Location = new Point(425, 127);
            cmbDepartment.Name = "cmbDepartment";
            cmbDepartment.Size = new Size(175, 23);
            cmbDepartment.TabIndex = 16;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(0, 0, 64);
            btnAdd.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnAdd.ForeColor = SystemColors.ButtonHighlight;
            btnAdd.Location = new Point(620, 50);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(90, 35);
            btnAdd.TabIndex = 17;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(0, 0, 64);
            btnUpdate.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnUpdate.ForeColor = SystemColors.ButtonHighlight;
            btnUpdate.Location = new Point(716, 50);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(90, 35);
            btnUpdate.TabIndex = 18;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Red;
            btnDelete.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnDelete.ForeColor = SystemColors.ButtonHighlight;
            btnDelete.Location = new Point(620, 95);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(90, 35);
            btnDelete.TabIndex = 19;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnLoadAll
            // 
            btnLoadAll.BackColor = Color.Tan;
            btnLoadAll.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnLoadAll.ForeColor = SystemColors.ActiveCaptionText;
            btnLoadAll.Location = new Point(716, 95);
            btnLoadAll.Name = "btnLoadAll";
            btnLoadAll.Size = new Size(90, 35);
            btnLoadAll.TabIndex = 20;
            btnLoadAll.Text = "Load All";
            btnLoadAll.UseVisualStyleBackColor = false;
            btnLoadAll.Click += btnLoadAll_Click;
            // 
            // dgvEmployees
            // 
            dgvEmployees.AllowUserToAddRows = false;
            dgvEmployees.AllowUserToDeleteRows = false;
            dgvEmployees.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEmployees.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEmployees.Location = new Point(12, 210);
            dgvEmployees.MultiSelect = false;
            dgvEmployees.Name = "dgvEmployees";
            dgvEmployees.ReadOnly = true;
            dgvEmployees.RowHeadersVisible = false;
            dgvEmployees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmployees.Size = new Size(987, 278);
            dgvEmployees.TabIndex = 21;
            dgvEmployees.SelectionChanged += dgvEmployees_SelectionChanged;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Tan;
            btnClear.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnClear.ForeColor = SystemColors.ActiveCaptionText;
            btnClear.Location = new Point(666, 136);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(90, 35);
            btnClear.TabIndex = 22;
            btnClear.Text = "Clear Fields";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // Employee_Task
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 255, 192);
            ClientSize = new Size(1011, 500);
            Controls.Add(btnClear);
            Controls.Add(dgvEmployees);
            Controls.Add(btnLoadAll);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(cmbDepartment);
            Controls.Add(dtpHireDate);
            Controls.Add(txtSalary);
            Controls.Add(txtDesignation);
            Controls.Add(txtCNIC);
            Controls.Add(txtFatherName);
            Controls.Add(txtName);
            Controls.Add(txtEmpId);
            Controls.Add(lblHireDate);
            Controls.Add(lblDepartment);
            Controls.Add(lblSalary);
            Controls.Add(lblDesignation);
            Controls.Add(lblCNIC);
            Controls.Add(lblFatherName);
            Controls.Add(lblName);
            Controls.Add(lblEmpId);
            Controls.Add(lblTitle);
            ForeColor = SystemColors.ActiveCaptionText;
            Name = "Employee_Task";
            Text = "Employee Registration System";
            Load += Employee_Task_Load;
            ((System.ComponentModel.ISupportInitialize)dgvEmployees).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblEmpId;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblFatherName;
        private System.Windows.Forms.Label lblCNIC;
        private System.Windows.Forms.Label lblDesignation;
        private System.Windows.Forms.Label lblSalary;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.Label lblHireDate;
        private System.Windows.Forms.TextBox txtEmpId;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtFatherName;
        private System.Windows.Forms.TextBox txtCNIC;
        private System.Windows.Forms.TextBox txtDesignation;
        private System.Windows.Forms.TextBox txtSalary;
        private System.Windows.Forms.DateTimePicker dtpHireDate;
        private System.Windows.Forms.ComboBox cmbDepartment;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnLoadAll;
        private System.Windows.Forms.DataGridView dgvEmployees;
        private System.Windows.Forms.Button btnClear;
    }
}