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

namespace Fligth_Management_System
{
    public partial class AdminLogin : Form
    {
        string connectionString = @"Data Source=AMINS💻;Initial Catalog=FMS;Integrated Security=True;";

        public AdminLogin()
        {
            InitializeComponent();
            // Event hookup
            button1.Click += Button1_Click;
            checkBox1.CheckedChanged += CheckBox1_CheckedChanged;
        }

        private void AdminLogin_Load(object sender, EventArgs e)
        {
        }

        // Admin Login Button Click
        private void Button1_Click(object sender, EventArgs e)
        {
            string gmail = textBox1.Text.Trim();
            string password = textBox2.Text;

            if (gmail == "" || password == "")
            {
                MessageBox.Show("Please enter both Gmail and Password.", "Input Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    string query = "SELECT COUNT(*) FROM AdminLogin WHERE Gmail = @email AND Password = @password";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@email", gmail);
                        cmd.Parameters.AddWithValue("@password", password);
                        int count = (int)cmd.ExecuteScalar();

                        if (count > 0)
                        {
                            MessageBox.Show("Admin Login successful!", "Admin Access",
                                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // FIRST: Find existing UserDashboard or create new one
                            UserDashboard dashboard = null;

                            // Try to find existing UserDashboard
                            foreach (Form form in Application.OpenForms)
                            {
                                if (form is UserDashboard)
                                {
                                    dashboard = (UserDashboard)form;
                                    break;
                                }
                            }

                            // If not found, create a new UserDashboard
                            if (dashboard == null)
                            {
                                dashboard = new UserDashboard();
                                dashboard.Show();
                            }

                            // Show admin form and bring to front
                            dashboard.ShowAdminForm();
                            dashboard.BringToFront();

                            // THEN: Close this login form
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Invalid admin credentials!", "Admin Login Failed",
                                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Database error: {ex.Message}", "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        // Show/Hide Password
        private void CheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            textBox2.UseSystemPasswordChar = !checkBox1.Checked;
        }
    }
}