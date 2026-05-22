using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Fligth_Management_System.Dashboard_Forms
{
    public partial class Feedback : Form
    {
        // Update this connection string with your actual database details
        private string connectionString = @"Data Source=AMINS💻;Initial Catalog=FMS;Integrated Security=True";

        // Alternative connection string if using SQL Server authentication:
        // private string connectionString = @"Data Source=YOUR_SERVER_NAME;Initial Catalog=YOUR_DATABASE_NAME;User ID=YOUR_USERNAME;Password=YOUR_PASSWORD";

        public Feedback()
        {
            InitializeComponent();

            // Wire up button events manually (in case they're not connected in designer)
            if (button3 != null)
                button3.Click += button3_Click;
            if (button2 != null)
                button2.Click += button2_Click;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void Feedback_Load(object sender, EventArgs e)
        {
            // Set focus to first textbox when form loads
            if (textBox1 != null)
                textBox1.Focus();
        }

        // Submit button (button3) click event
        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate input fields
                if (ValidateInput())
                {
                    // Insert data into database
                    InsertFeedback();

                    // Show success message
                    MessageBox.Show("Feedback submitted successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Clear the form after successful submission
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error submitting feedback: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Clear button (button2) click event  
        private void button2_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        // Method to validate input fields
        private bool ValidateInput()
        {
            // Check if required fields are filled
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Please enter First Name.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Please enter Last Name.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBox4.Text))
            {
                MessageBox.Show("Please enter Contact number.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox4.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBox5.Text))
            {
                MessageBox.Show("Please enter Age.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox5.Focus();
                return false;
            }

            // Validate age is a number
            if (!int.TryParse(textBox5.Text, out int age) || age <= 0 || age > 150)
            {
                MessageBox.Show("Please enter a valid age (1-150).", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox5.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Please enter Gmail address.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox3.Focus();
                return false;
            }

            // Basic email validation
            if (!IsValidEmail(textBox3.Text))
            {
                MessageBox.Show("Please enter a valid Gmail address.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox3.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(richTextBox1.Text))
            {
                MessageBox.Show("Please enter your feedback.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                richTextBox1.Focus();
                return false;
            }

            return true;
        }

        // Method to validate email format
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email && email.ToLower().Contains("gmail.com");
            }
            catch
            {
                return false;
            }
        }

        // Method to insert feedback into database
        private void InsertFeedback()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // Note: Id and CreatedDate will be auto-generated by the database
                string query = @"INSERT INTO Feedback (FirstName, LastName, Contact, Age, Gmail, FeedbackText) 
                                VALUES (@FirstName, @LastName, @Contact, @Age, @Gmail, @FeedbackText)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Add parameters to prevent SQL injection
                    command.Parameters.AddWithValue("@FirstName", textBox1.Text.Trim());
                    command.Parameters.AddWithValue("@LastName", textBox2.Text.Trim());
                    command.Parameters.AddWithValue("@Contact", textBox4.Text.Trim());
                    command.Parameters.AddWithValue("@Age", int.Parse(textBox5.Text.Trim()));
                    command.Parameters.AddWithValue("@Gmail", textBox3.Text.Trim());
                    command.Parameters.AddWithValue("@FeedbackText", richTextBox1.Text.Trim());

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        // Method to clear all form fields
        private void ClearForm()
        {
            textBox1.Clear();      // FirstName
            textBox2.Clear();      // LastName
            textBox4.Clear();      // Contact
            textBox5.Clear();      // Age
            textBox3.Clear();      // Gmail
            richTextBox1.Clear();  // Feedback

            // Set focus back to first field
            textBox1.Focus();
        }
    }
}