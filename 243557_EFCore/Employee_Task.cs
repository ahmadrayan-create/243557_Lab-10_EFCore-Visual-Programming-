using System;
using System.Linq;
using System.Windows.Forms;

namespace _243557_EFCore
{
    public partial class Employee_Task : Form
    {
        private ContextFile db = new ContextFile();
        private int selectedEmployeeId = 0;

        public Employee_Task()
        {
            InitializeComponent();
        }

        private void Employee_Task_Load(object sender, EventArgs e)
        {
            LoadEmployees();
            ClearInputs();
        }

        private void LoadEmployees()
        {
            try
            {
                var employees = db.EmployeeTb.ToList();
                dgvEmployees.DataSource = employees;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInputs()
        {
            txtEmpId.Text = string.Empty;
            txtName.Text = string.Empty;
            txtFatherName.Text = string.Empty;
            txtCNIC.Text = string.Empty;
            txtDesignation.Text = string.Empty;
            txtSalary.Text = string.Empty;
            cmbDepartment.SelectedIndex = -1;
            dtpHireDate.Value = DateTime.Now;
            selectedEmployeeId = 0;
            dgvEmployees.ClearSelection();
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Name cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }

            if (txtCNIC.Text.Length != 13 || !long.TryParse(txtCNIC.Text, out _))
            {
                MessageBox.Show("CNIC must be exactly 13 digits and contain numbers only.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCNIC.Focus();
                return false;
            }

            if (!decimal.TryParse(txtSalary.Text, out decimal salary) || salary <= 0)
            {
                MessageBox.Show("Salary must be a valid positive number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSalary.Focus();
                return false;
            }

            if (cmbDepartment.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a Department.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbDepartment.Focus();
                return false;
            }

            return true;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void btnLoadAll_Click(object sender, EventArgs e)
        {
            LoadEmployees();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            var employee = new Employee
            {
                Name = txtName.Text,
                FatherName = txtFatherName.Text,
                CNIC = txtCNIC.Text,
                Designation = txtDesignation.Text,
                Salary = decimal.Parse(txtSalary.Text),
                Department = cmbDepartment.SelectedItem.ToString(),
                HireDate = dtpHireDate.Value
            };

            try
            {
                db.EmployeeTb.Add(employee);
                db.SaveChanges();
                MessageBox.Show("Employee added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding employee: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            ClearInputs();
            LoadEmployees();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedEmployeeId == 0)
            {
                MessageBox.Show("Please select an employee to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateInputs()) return;

            try
            {
                var employeeToUpdate = db.EmployeeTb.Find(selectedEmployeeId);

                if (employeeToUpdate != null)
                {
                    employeeToUpdate.Name = txtName.Text;
                    employeeToUpdate.FatherName = txtFatherName.Text;
                    employeeToUpdate.CNIC = txtCNIC.Text;
                    employeeToUpdate.Designation = txtDesignation.Text;
                    employeeToUpdate.Salary = decimal.Parse(txtSalary.Text);
                    employeeToUpdate.Department = cmbDepartment.SelectedItem.ToString();
                    employeeToUpdate.HireDate = dtpHireDate.Value;

                    db.SaveChanges();
                    MessageBox.Show("Employee updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Employee not found.", "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating employee: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            ClearInputs();
            LoadEmployees();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedEmployeeId == 0)
            {
                MessageBox.Show("Please select an employee to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this employee?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            try
            {
                var employeeToDelete = db.EmployeeTb.Find(selectedEmployeeId);

                if (employeeToDelete != null)
                {
                    db.EmployeeTb.Remove(employeeToDelete);
                    db.SaveChanges();
                    MessageBox.Show("Employee deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting employee: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            ClearInputs();
            LoadEmployees();
        }

        private void dgvEmployees_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvEmployees.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dgvEmployees.SelectedRows[0];

                // Set the local tracking ID
                selectedEmployeeId = (int)selectedRow.Cells["EmpId"].Value;

                // Populate fields
                txtEmpId.Text = selectedRow.Cells["EmpId"].Value.ToString();
                txtName.Text = selectedRow.Cells["Name"].Value.ToString();
                txtFatherName.Text = selectedRow.Cells["FatherName"].Value.ToString();
                txtCNIC.Text = selectedRow.Cells["CNIC"].Value.ToString();
                txtDesignation.Text = selectedRow.Cells["Designation"].Value.ToString();
                txtSalary.Text = selectedRow.Cells["Salary"].Value.ToString();
                cmbDepartment.SelectedItem = selectedRow.Cells["Department"].Value.ToString();
                dtpHireDate.Value = (DateTime)selectedRow.Cells["HireDate"].Value;
            }
            else
            {
                selectedEmployeeId = 0;
                txtEmpId.Text = string.Empty;
            }
        }
    }
}