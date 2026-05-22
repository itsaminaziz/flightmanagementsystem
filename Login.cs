using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Fligth_Management_System
{
    public partial class Login : Form
    {
        string connectionString = @"Data Source=AMINS💻;Initial Catalog=FMS;Integrated Security=True;";

        public Login()
        {
            InitializeComponent();

            // Event hookup
            button1.Click += Button1_Click;   // Admin Login
            button2.Click += Button2_Click;   // User Login
            checkBox1.CheckedChanged += CheckBox1_CheckedChanged;
            linkLabel1.LinkClicked += LinkLabel1_LinkClicked;
            linkLabel2.LinkClicked += LinkLabel2_LinkClicked;
        }

        // User Login
        private void Button2_Click(object sender, EventArgs e)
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
                    string query = "SELECT COUNT(*) FROM Login WHERE Gmail = @email AND Password = @password";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@email", gmail);
                        cmd.Parameters.AddWithValue("@password", password);

                        int count = (int)cmd.ExecuteScalar();

                        if (count > 0)
                        {
                            MessageBox.Show("Login successful!", "Access Granted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            UserDashboard dash = new UserDashboard();
                            dash.FormClosed += (s2, e2) => Application.Exit();
                            dash.Show();
                            this.Hide();

                        }
                        else
                        {
                            MessageBox.Show("Invalid credentials!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Database error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Navigate to SignUp Form.

        private void LinkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();                 // Hide current login form
            SignUp signupForm = new SignUp(); // Create new instance of SignUp form
            signupForm.Show();          // Show the SignUp form
        }


        // Admin Login
        private void Button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            AdminLogin adminForm = new AdminLogin();
            adminForm.Show();
        }

        // Show/Hide Password
        private void CheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            textBox2.UseSystemPasswordChar = !checkBox1.Checked;
        }

        private void LinkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            ContactUs contactForm = new ContactUs();
            contactForm.Show();
        }


        // Unused or Auto-generated Events
        private void Login_Load(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void button1_Click_1(object sender, EventArgs e) { }
        private void button2_Click_1(object sender, EventArgs e) { }
    }
}
