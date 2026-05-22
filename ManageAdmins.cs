using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Fligth_Management_System.Dashboard_Forms
{
    public partial class ManageAdmins : Form
    {
        private readonly string connectionString = @"Data Source=AMINS💻;Initial Catalog=FMS;Integrated Security=True";

        public ManageAdmins()
        {
            InitializeComponent(); // Use designer-generated initialization
        }

        private void ManageAdmins_Load(object sender, EventArgs e)
        {
            LoadAdminData();
            FormatAdminDataGridView();
            InitializeButtons(); // Add this to ensure buttons are properly set up
        }

        private void InitializeButtons()
        {
            // Make sure buttons exist and have click events wired up
            if (this.Controls.Find("button1", true).Length > 0)
            {
                Button addButton = (Button)this.Controls.Find("button1", true)[0];
                addButton.Click -= button1_Click; // Remove existing handler if any
                addButton.Click += button1_Click; // Add handler
                addButton.Text = "Add Admin";
            }

            if (this.Controls.Find("button2", true).Length > 0)
            {
                Button updateButton = (Button)this.Controls.Find("button2", true)[0];
                updateButton.Click -= button2_Click; // Remove existing handler if any
                updateButton.Click += button2_Click; // Add handler
                updateButton.Text = "Update Admin";
            }

            if (this.Controls.Find("button3", true).Length > 0)
            {
                Button deleteButton = (Button)this.Controls.Find("button3", true)[0];
                deleteButton.Click -= button3_Click; // Remove existing handler if any
                deleteButton.Click += button3_Click; // Add handler
                deleteButton.Text = "Delete Admin";
            }
        }

        private void LoadAdminData()
        {
            try
            {
                DataTable adminData = GetAdminsFromDatabase();
                dataGridView1.DataSource = adminData;
                FormatAdminDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading admin data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DataTable GetAdminsFromDatabase()
        {
            DataTable dataTable = new DataTable();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    // Updated query to match your actual table columns
                    string query = @"SELECT ID, Name, Gmail, Password FROM AdminLogin ORDER BY ID DESC";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            adapter.Fill(dataTable);
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Database error: {ex.Message}");
                }
            }
            return dataTable;
        }

        private void FormatAdminDataGridView()
        {
            if (dataGridView1.Columns.Count > 0)
            {
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.ReadOnly = true;
                dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dataGridView1.MultiSelect = false;

                if (dataGridView1.Columns.Contains("ID"))
                {
                    dataGridView1.Columns["ID"].HeaderText = "ID";
                    dataGridView1.Columns["ID"].Width = 50;
                }
                if (dataGridView1.Columns.Contains("Name"))
                {
                    dataGridView1.Columns["Name"].HeaderText = "Full Name";
                    dataGridView1.Columns["Name"].Width = 150;
                }
                if (dataGridView1.Columns.Contains("Password"))
                {
                    dataGridView1.Columns["Password"].HeaderText = "Password";
                    dataGridView1.Columns["Password"].Width = 100;
                    // Hide password for security
                    dataGridView1.Columns["Password"].Visible = false;
                }
                if (dataGridView1.Columns.Contains("Gmail"))
                {
                    dataGridView1.Columns["Gmail"].HeaderText = "Email";
                    dataGridView1.Columns["Gmail"].Width = 200;
                }
            }
        }

        // Check if email already exists in database
        private bool IsEmailExists(string email, int excludeID = 0)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT COUNT(*) FROM AdminLogin WHERE Gmail = @Gmail AND ID != @ExcludeID";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Gmail", email);
                        command.Parameters.AddWithValue("@ExcludeID", excludeID);
                        int count = (int)command.ExecuteScalar();
                        return count > 0;
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error checking email existence: {ex.Message}");
                }
            }
        }

        // Add Admin Button Click
        private void button1_Click(object sender, EventArgs e)
        {
            ShowAddAdminForm();
        }

        // Update Admin Button Click
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

                    // Add null checks for cell values
                    if (selectedRow.Cells["ID"].Value == null)
                    {
                        MessageBox.Show("Invalid admin selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    int adminID = Convert.ToInt32(selectedRow.Cells["ID"].Value);
                    string name = selectedRow.Cells["Name"].Value?.ToString() ?? "";
                    string gmail = selectedRow.Cells["Gmail"].Value?.ToString() ?? "";

                    ShowUpdateAdminForm(adminID, name, gmail);
                }
                else
                {
                    MessageBox.Show("Please select an admin to update.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error in update operation: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Delete Admin Button Click
        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

                    // Add null checks for cell values
                    if (selectedRow.Cells["ID"].Value == null)
                    {
                        MessageBox.Show("Invalid admin selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    int adminID = Convert.ToInt32(selectedRow.Cells["ID"].Value);
                    string gmail = selectedRow.Cells["Gmail"].Value?.ToString() ?? "";
                    string name = selectedRow.Cells["Name"].Value?.ToString() ?? "";

                    // Validation: Cannot delete parent admin
                    if (!string.IsNullOrEmpty(gmail) && gmail.ToLower() == "amin@gmail.com")
                    {
                        MessageBox.Show("Parent admin cannot be deleted!", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Confirmation dialog
                    DialogResult result = MessageBox.Show(
                        $"Are you sure you want to delete admin '{name}'?\n\n" +
                        $"Email: {gmail}\n\n" +
                        "This action cannot be undone.",
                        "Confirm Delete Admin",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning,
                        MessageBoxDefaultButton.Button2
                    );

                    if (result == DialogResult.Yes)
                    {
                        if (DeleteAdminFromDatabase(adminID))
                        {
                            MessageBox.Show($"Admin '{name}' deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadAdminData(); // Refresh the grid
                        }
                        else
                        {
                            MessageBox.Show("Failed to delete admin. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Please select an admin to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error in delete operation: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowAddAdminForm()
        {
            Form addAdminForm = new Form();
            addAdminForm.Text = "Add New Admin";
            addAdminForm.Size = new Size(450, 350);
            addAdminForm.StartPosition = FormStartPosition.CenterParent;
            addAdminForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            addAdminForm.MaximizeBox = false;
            addAdminForm.MinimizeBox = false;

            // Full Name
            Label lblFullName = new Label();
            lblFullName.Text = "Full Name:";
            lblFullName.Location = new Point(20, 20);
            lblFullName.Size = new Size(80, 20);
            lblFullName.Font = new Font("Arial", 9, FontStyle.Bold);

            TextBox txtFullName = new TextBox();
            txtFullName.Location = new Point(120, 18);
            txtFullName.Size = new Size(250, 20);

            // Email
            Label lblEmail = new Label();
            lblEmail.Text = "Email:";
            lblEmail.Location = new Point(20, 60);
            lblEmail.Size = new Size(80, 20);
            lblEmail.Font = new Font("Arial", 9, FontStyle.Bold);

            TextBox txtEmail = new TextBox();
            txtEmail.Location = new Point(120, 58);
            txtEmail.Size = new Size(200, 20);

            // Password
            Label lblPassword = new Label();
            lblPassword.Text = "Password:";
            lblPassword.Location = new Point(20, 100);
            lblPassword.Size = new Size(80, 20);
            lblPassword.Font = new Font("Arial", 9, FontStyle.Bold);

            TextBox txtPassword = new TextBox();
            txtPassword.Location = new Point(120, 98);
            txtPassword.Size = new Size(250, 20);

            

           

        

            // Save Button
            Button btnSave = new Button();
            btnSave.Text = "Save Admin";
            btnSave.Location = new Point(120, 150);
            btnSave.Size = new Size(100, 35);
            btnSave.BackColor = Color.LightGreen;
            btnSave.Font = new Font("Arial", 9, FontStyle.Bold);
            btnSave.Click += (s, ex) =>
            {
                if (string.IsNullOrWhiteSpace(txtPassword.Text) ||
                    string.IsNullOrWhiteSpace(txtEmail.Text) ||
                    string.IsNullOrWhiteSpace(txtFullName.Text))
                {
                    MessageBox.Show("Please fill all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Validation: Check if email already exists
                try
                {
                    if (IsEmailExists(txtEmail.Text.Trim()))
                    {
                        MessageBox.Show("An admin with this email already exists. Please use a different email.", "Duplicate Email", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (AddAdminToDatabase(txtPassword.Text.Trim(), txtEmail.Text.Trim(), txtFullName.Text.Trim()))
                    {
                        MessageBox.Show("Admin added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadAdminData();
                        addAdminForm.Close();
                    }
                    else
                    {
                        MessageBox.Show("Failed to add admin. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception exc)
                {
                    MessageBox.Show($"Error adding admin: {exc.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            // Cancel Button
            Button btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Location = new Point(240, 150);
            btnCancel.Size = new Size(80, 35);
            btnCancel.BackColor = SystemColors.Control;
            btnCancel.Click += (s, ex) => addAdminForm.Close();

            // Add controls to form
            addAdminForm.Controls.AddRange(new Control[] {
                lblPassword, txtPassword, lblEmail, txtEmail, lblFullName, txtFullName,
                btnSave, btnCancel
            });

            addAdminForm.ShowDialog(this);
        }

        private void ShowUpdateAdminForm(int adminID, string name, string gmail)
        {
            Form updateAdminForm = new Form();
            updateAdminForm.Text = "Update Admin";
            updateAdminForm.Size = new Size(450, 350);
            updateAdminForm.StartPosition = FormStartPosition.CenterParent;
            updateAdminForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            updateAdminForm.MaximizeBox = false;
            updateAdminForm.MinimizeBox = false;
            
            // New Password
            Label lblPassword = new Label();
            lblPassword.Text = "New Password:";
            lblPassword.Location = new Point(20, 20);
            lblPassword.Size = new Size(100, 20);
            lblPassword.Font = new Font("Arial", 9, FontStyle.Bold);

            TextBox txtPassword = new TextBox();
            txtPassword.Location = new Point(120, 18);
            txtPassword.Size = new Size(200, 20);

            // Email
            Label lblEmail = new Label();
            lblEmail.Text = "Email:";
            lblEmail.Location = new Point(20, 60);
            lblEmail.Size = new Size(80, 20);
            lblEmail.Font = new Font("Arial", 9, FontStyle.Bold);

            TextBox txtEmail = new TextBox();
            txtEmail.Text = gmail;
            txtEmail.Location = new Point(120, 58);
            txtEmail.Size = new Size(250, 20);

            // Full Name
            Label lblFullName = new Label();
            lblFullName.Text = "Full Name:";
            lblFullName.Location = new Point(20, 100);
            lblFullName.Size = new Size(80, 20);
            lblFullName.Font = new Font("Arial", 9, FontStyle.Bold);

            TextBox txtFullName = new TextBox();
            txtFullName.Text = name;
            txtFullName.Location = new Point(120, 98);
            txtFullName.Size = new Size(250, 20);

            // Update Button
            Button btnUpdate = new Button();
            btnUpdate.Text = "Update Admin";
            btnUpdate.Location = new Point(120, 150);
            btnUpdate.Size = new Size(100, 35);
            btnUpdate.BackColor = Color.LightBlue;
            btnUpdate.Font = new Font("Arial", 9, FontStyle.Bold);
            btnUpdate.Click += (s, ex) =>
            {
                if (string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtFullName.Text))
                {
                    MessageBox.Show("Please fill all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Validation: Check if email already exists (excluding current admin)
                try
                {
                    if (IsEmailExists(txtEmail.Text.Trim(), adminID))
                    {
                        MessageBox.Show("An admin with this email already exists. Please use a different email.", "Duplicate Email", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string newPassword = string.IsNullOrWhiteSpace(txtPassword.Text) ? null : txtPassword.Text.Trim();

                    if (UpdateAdminInDatabase(adminID, txtEmail.Text.Trim(), txtFullName.Text.Trim(), newPassword))
                    {
                        MessageBox.Show("Admin updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadAdminData();
                        updateAdminForm.Close();
                    }
                    else
                    {
                        MessageBox.Show("Failed to update admin. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception exc)
                {
                    MessageBox.Show($"Error updating admin: {exc.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            // Cancel Button
            Button btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Location = new Point(240, 150);
            btnCancel.Size = new Size(80, 35);
            btnCancel.BackColor = SystemColors.Control;
            btnCancel.Click += (s, ex) => updateAdminForm.Close();

            // Add controls to form
            updateAdminForm.Controls.AddRange(new Control[] {
                lblPassword, txtPassword, lblEmail, txtEmail, lblFullName, txtFullName,
                btnUpdate, btnCancel
            });

            updateAdminForm.ShowDialog(this);
        }

        private bool AddAdminToDatabase(string password, string gmail, string name)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"INSERT INTO AdminLogin (Password, Gmail, Name) 
                                   VALUES (@Password, @Gmail, @Name)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Password", password);
                        command.Parameters.AddWithValue("@Gmail", gmail);
                        command.Parameters.AddWithValue("@Name", name);

                        int rowsAffected = command.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Database error while adding admin: {ex.Message}");
            }
        }

        private bool UpdateAdminInDatabase(int adminID, string gmail, string name, string newPassword = null)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query;

                    if (!string.IsNullOrEmpty(newPassword))
                    {
                        query = @"UPDATE AdminLogin 
                                SET Gmail = @Gmail, Name = @Name, Password = @Password
                                WHERE ID = @ID";
                    }
                    else
                    {
                        query = @"UPDATE AdminLogin 
                                SET Gmail = @Gmail, Name = @Name
                                WHERE ID = @ID";
                    }

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ID", adminID);
                        command.Parameters.AddWithValue("@Gmail", gmail);
                        command.Parameters.AddWithValue("@Name", name);

                        if (!string.IsNullOrEmpty(newPassword))
                        {
                            command.Parameters.AddWithValue("@Password", newPassword);
                        }

                        int rowsAffected = command.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Database error while updating admin: {ex.Message}");
            }
        }

        private bool DeleteAdminFromDatabase(int adminID)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "DELETE FROM AdminLogin WHERE ID = @ID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ID", adminID);
                        int rowsAffected = command.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Database error while deleting admin: {ex.Message}");
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Handle any grid cell click events if needed
        }

        // Add these debugging methods to help troubleshoot
        private void DebugButtonStates()
        {
            try
            {
                MessageBox.Show($"DataGridView rows: {dataGridView1.Rows.Count}\n" +
                              $"Selected rows: {dataGridView1.SelectedRows.Count}\n" +
                              $"Current row index: {dataGridView1.CurrentRow?.Index ?? -1}",
                              "Debug Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Debug error: {ex.Message}", "Debug Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Alternative method if standard button clicks don't work
        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            // Enable/disable buttons based on selection
            try
            {
                bool hasSelection = dataGridView1.SelectedRows.Count > 0;

                // Find and enable/disable buttons
                Button updateButton = this.Controls.Find("button2", true).FirstOrDefault() as Button;
                Button deleteButton = this.Controls.Find("button3", true).FirstOrDefault() as Button;

                if (updateButton != null) updateButton.Enabled = hasSelection;
                if (deleteButton != null) deleteButton.Enabled = hasSelection;
            }
            catch (Exception ex)
            {
                // Silent catch - don't show error for selection changes
            }
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}