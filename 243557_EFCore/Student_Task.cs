using Microsoft.EntityFrameworkCore;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace _243557_EFCore
{
    public partial class Form1 : Form
    {
   
        private ContextFile db = new ContextFile();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
       
            db.Database.EnsureCreated();
            LoadStudents();
        }

        private void LoadStudents()
        {
            var students = db.StudentTb.ToList();
            dgvStudents.DataSource = students;
        }

        private void ClearInputs()
        {
            txtStudentId.Text = "";
            txtName.Text = "";
            dgvStudents.ClearSelection();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
      
            if ( string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Student Name cannot be empty when inserting.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

      
          

            
            var student = new Student { Name = txtName.Text };

            try
            {
                db.StudentTb.Add(student);
                db.SaveChanges();
                MessageBox.Show("Student inserted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
               
                MessageBox.Show("An error occurred during insertion: " + ex.InnerException?.Message ?? ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            ClearInputs();
            LoadStudents();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
           
            if (!int.TryParse(txtStudentId.Text, out int id))
            {
                MessageBox.Show("Please select a student or enter a valid Student ID to update.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Student Name cannot be empty for update.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                
                var studentToUpdate = db.StudentTb.Find(id);

                if (studentToUpdate == null)
                {
                    MessageBox.Show($"Student with ID {id} not found in the database.", "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                
                studentToUpdate.Name = txtName.Text;
                db.SaveChanges();
                MessageBox.Show("Student updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred during update: " + ex.InnerException?.Message ?? ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            ClearInputs();
            LoadStudents();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            
            if (!int.TryParse(txtStudentId.Text, out int idToDelete))
            {
                MessageBox.Show("Please select a student or enter a valid Student ID to delete.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var studentToDelete = db.StudentTb.Find(idToDelete);

                if (studentToDelete != null)
                {
                    db.StudentTb.Remove(studentToDelete);
                    db.SaveChanges();
                    MessageBox.Show("Student deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"Student with ID {idToDelete} not found in the database.", "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred during deletion: " + ex.InnerException?.Message ?? ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            ClearInputs();
            LoadStudents();
        }

        private void dgvStudents_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dgvStudents.SelectedRows[0];
      
                txtStudentId.Text = selectedRow.Cells["StudentId"].Value.ToString();
                txtName.Text = selectedRow.Cells["Name"].Value.ToString();
            }
            else
            {
                //clearing is handled by the clearInputs button
            }
        }

        private void txtStudentId_TextChanged(object sender, EventArgs e)
        {

        }
    }
}