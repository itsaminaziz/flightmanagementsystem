using System;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Fligth_Management_System
{
    public partial class ContactUs : Form
    {
        string connectionString = @"Data Source=AMINS💻;Initial Catalog=FMS;Integrated Security=True;";

        public ContactUs()
        {
            InitializeComponent();

            // Event hookups
            button1.Click += Button1_Click;   // Cancel
            button2.Click += Button2_Click;   // Clear
            button3.Click += Button3_Click;   // Submit
            linkLabel1.LinkClicked += LinkLabel1_LinkClicked; // Back to login
        }

        // Cancel Button - Close form without saving
        private void Button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Clear Button - Clear all form fields
        private void Button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();      // FirstName
            textBox2.Clear();      // LastName
            textBox3.Clear();      // Gmail
            textBox4.Clear();      // Contact
            richTextBox1.Clear();  // Question/Message

            // Reset focus to first field
            textBox1.Focus();
        }

        // Submit Button - Validate and save to database
        private void Button3_Click(object sender, EventArgs e)
        {
            // Validate form fields
            if (!ValidateForm())
            {
                return;
            }

            // Save to database
            SaveToDatabase();
        }

        // Form validation method
        private bool ValidateForm()
        {
            // Check required fields
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("First Name is required!", "Validation Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Last Name is required!", "Validation Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Gmail is required!", "Validation Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox3.Focus();
                return false;
            }

            // Validate Gmail format
            if (!IsValidEmail(textBox3.Text.Trim()))
            {
                MessageBox.Show("Please enter a valid Gmail address!", "Validation Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox3.Focus();
                return false;
            }

            // Validate Contact (if provided)
            if (!string.IsNullOrWhiteSpace(textBox4.Text))
            {
                if (!IsValidContact(textBox4.Text.Trim()))
                {
                    MessageBox.Show("Please enter a valid contact number (10-15 digits)!", "Validation Error",
                                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBox4.Focus();
                    return false;
                }
            }

            return true;
        }

        // Email validation method
        private bool IsValidEmail(string email)
        {
            try
            {
                // Basic email regex pattern
                string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
                return Regex.IsMatch(email, pattern);
            }
            catch
            {
                return false;
            }
        }

        // Contact number validation method
        private bool IsValidContact(string contact)
        {
            try
            {
                // Remove any spaces, dashes, or parentheses
                string cleanContact = Regex.Replace(contact, @"[\s\-\(\)]", "");

                // Check if it contains only digits and is between 10-15 characters
                string pattern = @"^\d{10,15}$";
                return Regex.IsMatch(cleanContact, pattern);
            }
            catch
            {
                return false;
            }
        }

        // Save data to database
        private void SaveToDatabase()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    string query = @"INSERT INTO ContactUs (FirstName, LastName, Gmail, Contact, Message, SubmittedDate) 
                                    VALUES (@firstName, @lastName, @gmail, @contact, @message, @submittedDate)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@firstName", textBox1.Text.Trim());
                        cmd.Parameters.AddWithValue("@lastName", textBox2.Text.Trim());
                        cmd.Parameters.AddWithValue("@gmail", textBox3.Text.Trim());
                        cmd.Parameters.AddWithValue("@contact",
                            string.IsNullOrWhiteSpace(textBox4.Text) ? (object)DBNull.Value : textBox4.Text.Trim());
                        cmd.Parameters.AddWithValue("@message",
                            string.IsNullOrWhiteSpace(richTextBox1.Text) ? (object)DBNull.Value : richTextBox1.Text.Trim());
                        cmd.Parameters.AddWithValue("@submittedDate", DateTime.Now);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Your message has been submitted successfully! We'll get back to you soon.",
                                          "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Clear form after successful submission
                            Button2_Click(null, null);
                        }
                        else
                        {
                            MessageBox.Show("Failed to submit your message. Please try again.",
                                          "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        // Back to Login link
        private void LinkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            Login loginForm = new Login();
            loginForm.Show();
        }

        // Form Load event (if needed)
        private void ContactUs_Load(object sender, EventArgs e)
        {
            // Set focus to first field when form loads
            textBox1.Focus();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            // Leave empty or add functionality if needed
        }

        private void label5_Click(object sender, EventArgs e)
        {
            // Leave empty or add functionality if needed
        }

        // Optional: Handle form closing event
        private void ContactUs_FormClosing(object sender, FormClosingEventArgs e)
        {
            // You can add confirmation dialog here if needed
            // DialogResult result = MessageBox.Show("Are you sure you want to close without submitting?", 
            //                                      "Confirm Close", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            // if (result == DialogResult.No)
            // {
            //     e.Cancel = true;
            // }
        }
    }
}