using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Fligth_Management_System
{
    public partial class SignUp : Form
    {
        // Step 1: Connection string declaration
        private readonly string connectionString = @"Data Source=AMINS💻;Initial Catalog=FMS;Integrated Security=True;";

        // Step 2: Flag to prevent multiple submissions
        private bool isProcessing = false;
        private static int clickCount = 0; // Debug counter

        public SignUp()
        {
            InitializeComponent();

            // Step 3: Add event handlers and form closing event
            button1.Click += Button1_Click;
            checkBox1.CheckedChanged += CheckBox1_CheckedChanged;
            linkLabel1.LinkClicked += LinkLabel1_LinkClicked;
            this.FormClosing += SignUp_FormClosing;
            linkLabel2.LinkClicked += LinkLabel2_LinkClicked;
        }

        // Step 4: SignUp Button Click Event with DEBUG logging
        private void Button1_Click(object sender, EventArgs e)
        {
            clickCount++;
            System.Diagnostics.Debug.WriteLine($"Button1_Click called - Count: {clickCount}");

            // Prevent multiple submissions
            if (isProcessing)
            {
                System.Diagnostics.Debug.WriteLine("Already processing, returning...");
                return;
            }

            isProcessing = true;
            button1.Enabled = false;

            try
            {
                // Get user input
                string fullName = textBox1.Text.Trim();
                string gmail = textBox2.Text.Trim();
                string password = textBox3.Text;
                string confirmPassword = textBox4.Text;

                System.Diagnostics.Debug.WriteLine($"Processing signup for: {gmail}");

                // Step 5: Input validation
                if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(gmail) ||
                    string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword))
                {
                    System.Diagnostics.Debug.WriteLine("Validation failed - empty fields");
                    MessageBox.Show("Please fill all fields.", "Input Error",
                                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Step 6: Password confirmation check
                if (password != confirmPassword)
                {
                    System.Diagnostics.Debug.WriteLine("Password mismatch");
                    MessageBox.Show("Passwords do not match!", "Password Mismatch",
                                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Step 7: Basic email validation
                if (!gmail.Contains("@") || !gmail.Contains("."))
                {
                    System.Diagnostics.Debug.WriteLine("Invalid email format");
                    MessageBox.Show("Please enter a valid email address.", "Invalid Email",
                                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Step 8: Database operations
                System.Diagnostics.Debug.WriteLine("Starting database operations...");

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    System.Diagnostics.Debug.WriteLine("Database connection opened");

                    // Step 9: Check if account already exists FIRST
                    string checkQuery = "SELECT COUNT(*) FROM Login WHERE Gmail = @gmail";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@gmail", gmail);
                        int count = (int)checkCmd.ExecuteScalar();

                        System.Diagnostics.Debug.WriteLine($"Account check result: {count}");

                        if (count > 0)
                        {
                            System.Diagnostics.Debug.WriteLine("Account exists - showing message and redirecting");

                            // Show message and redirect to login page when OK is clicked
                            MessageBox.Show("Account already exists. You will be redirected to the login page.",
                                           "Account Exists", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Redirect to Login form
                            Login loginForm = new Login();
                            loginForm.Show();
                            this.Hide();
                            return;
                        }
                    }

                    // Step 10: Insert new user
                    System.Diagnostics.Debug.WriteLine("Inserting new user...");
                    string insertQuery = "INSERT INTO Login (Gmail, Password) VALUES (@gmail, @password)";

                    using (SqlCommand insertCmd = new SqlCommand(insertQuery, con))
                    {
                        insertCmd.Parameters.AddWithValue("@gmail", gmail);
                        insertCmd.Parameters.AddWithValue("@password", password);

                        try
                        {
                            int rowsAffected = insertCmd.ExecuteNonQuery();
                            System.Diagnostics.Debug.WriteLine($"Rows affected: {rowsAffected}");

                            if (rowsAffected > 0)
                            {
                                System.Diagnostics.Debug.WriteLine("Insert successful - showing success message");
                                MessageBox.Show($"Welcome, {fullName}! Your account has been created successfully.",
                                               "Account Created", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                // Navigate to Login form
                                Login loginForm = new Login();
                                loginForm.Show();
                                this.Hide();
                            }
                            else
                            {
                                System.Diagnostics.Debug.WriteLine("Insert failed - no rows affected");
                                MessageBox.Show("Failed to create account. Please try again.", "Error",
                                               MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        catch (SqlException sqlEx)
                        {
                            System.Diagnostics.Debug.WriteLine($"SQL Exception: {sqlEx.Number} - {sqlEx.Message}");

                            // Handle unique constraint violation with redirect
                            if (sqlEx.Number == 2627 || sqlEx.Number == 2601)
                            {
                                MessageBox.Show("An account with this email already exists. You will be redirected to the login page.",
                                               "Duplicate Account", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                // Redirect to Login form
                                Login loginForm = new Login();
                                loginForm.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show($"Database error: {sqlEx.Message}", "Database Error",
                                               MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"General Exception: {ex.Message}");
                MessageBox.Show($"An error occurred: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                System.Diagnostics.Debug.WriteLine("Cleaning up...");
                isProcessing = false;
                button1.Enabled = true;
            }
        }

        // Step 11: Show Password Checkbox functionality
        private void CheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            bool showPassword = checkBox1.Checked;
            textBox3.UseSystemPasswordChar = !showPassword;
            textBox4.UseSystemPasswordChar = !showPassword;
        }

        // Step 12: Login Link functionality
        private void LinkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Login loginForm = new Login();
            loginForm.Show();
            this.Hide();
        }

        // Step 13: Form Load event
        private void SignUp_Load(object sender, EventArgs e)
        {
            textBox3.UseSystemPasswordChar = true;
            textBox4.UseSystemPasswordChar = true;

            System.Diagnostics.Debug.WriteLine("SignUp form loaded");
        }

        private void LinkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ContactUs contactForm = new ContactUs();
            contactForm.Show();
            this.Hide();
        }


        // Step 14: Form closing event to clean up
        private void SignUp_FormClosing(object sender, FormClosingEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine("SignUp form closing");
            // Remove event handlers explicitly
            if (button1 != null)
                button1.Click -= Button1_Click;
            if (checkBox1 != null)
                checkBox1.CheckedChanged -= CheckBox1_CheckedChanged;
            if (linkLabel1 != null)
                linkLabel1.LinkClicked -= LinkLabel1_LinkClicked;
        }
    }
}