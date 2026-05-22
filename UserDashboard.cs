using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Fligth_Management_System.Dashboard_Forms; // Add this namespace for your forms

namespace Fligth_Management_System
{
    public partial class UserDashboard : Form
    {
        // References to all forms
        private SearchFlight searchFlightForm;
        private BookFlight bookFlightForm;
        private MyBookings myBookingsForm;
        private PaymentForm paymentFormForm;
        private Feedback feedbackForm;
        private Admin adminForm;
        private ContactUs contactUsForm;

        // Dictionary to map buttons to their corresponding forms
        private Dictionary<Button, string> buttonFormMap;

        public UserDashboard()
        {
            InitializeComponent();
            InitializeButtonFormMapping();
            SetupPanel();
        }

        private void UserDashboard_Load(object sender, EventArgs e)
        {
            // Show Search Flight form by default
            ShowSearchFlightForm();
        }

        private void ShowContactUsForm()
        {
            ClearPanel();
            contactUsForm = new ContactUs();
            ShowFormInPanel(contactUsForm);
        }

        private void InitializeButtonFormMapping()
        {
            buttonFormMap = new Dictionary<Button, string>
            {  // Search Flight
                { button2, "BookFlight" },     // Book Flight
                { button3, "MyBookings" },     // My Bookings
                { button4, "PaymentForm" },    // Payment Form
                { button7, "Feedback" },       // Feedback
                { button8, "Admin" }           // Admin
            };

            // Attach click events to buttons
            button2.Click += Button2_Click; // Book Flight
            button3.Click += Button3_Click; // My Bookings
            button4.Click += Button4_Click; // Payment Form
            button7.Click += Button5_Click; // Feedback
            button8.Click += Button6_Click; // Admin
            button9.Click += Button7_Click; // Sign Out
        }

        // Add this property to your UserDashboard class (after the private fields section)
        public Panel Panel3
        {
            get { return panel3; }
        }

        private void HighlightActiveButton(Button activeButton)
        {
            // Reset all button colors to default (excluding sign out button)
            foreach (Button btn in buttonFormMap.Keys)
            {
                btn.BackColor = Color.FromArgb(255, 102, 0); // Default orange color
                btn.ForeColor = Color.White;
            }

            // Highlight the active button
            activeButton.BackColor = Color.FromArgb(255, 140, 0); // Darker orange for active
            activeButton.ForeColor = Color.White;
        }

        private void ClearPanel()
        {
            // Clear all controls from panel3
            panel3.Controls.Clear();

            // Dispose of existing forms to free memory
            DisposeExistingForms();
        }

        private void DisposeExistingForms()
        {
            if (searchFlightForm != null && !searchFlightForm.IsDisposed)
                searchFlightForm.Dispose();
            if (bookFlightForm != null && !bookFlightForm.IsDisposed)
                bookFlightForm.Dispose();
            if (myBookingsForm != null && !myBookingsForm.IsDisposed)
                myBookingsForm.Dispose();
            if (paymentFormForm != null && !paymentFormForm.IsDisposed)
                paymentFormForm.Dispose();
            if (feedbackForm != null && !feedbackForm.IsDisposed)
                feedbackForm.Dispose();
            if (adminForm != null && !adminForm.IsDisposed)
                adminForm.Dispose();
            if (contactUsForm != null && !contactUsForm.IsDisposed)
                contactUsForm.Dispose();
        }

        private void ShowFormInPanel(Form formToShow)
        {
            // Configure the form to be embedded in the panel
            formToShow.TopLevel = false;
            formToShow.FormBorderStyle = FormBorderStyle.None;
            formToShow.Dock = DockStyle.Fill;

            // Add the form to panel3
            panel3.Controls.Add(formToShow);

            // Show the form
            formToShow.Show();
            formToShow.BringToFront();
        }

        // Individual form display methods
        private void ShowSearchFlightForm()
        {
            ClearPanel();
            searchFlightForm = new SearchFlight();
            ShowFormInPanel(searchFlightForm);
        }

        private void ShowBookFlightForm()
        {
            ClearPanel();
            bookFlightForm = new BookFlight();
            ShowFormInPanel(bookFlightForm);
            HighlightActiveButton(button2);
        }

        private void ShowMyBookingsForm()
        {
            ClearPanel();
            myBookingsForm = new MyBookings();
            ShowFormInPanel(myBookingsForm);
            HighlightActiveButton(button3);
        }

        private void ShowPaymentFormForm()
        {
            ClearPanel();
            paymentFormForm = new PaymentForm();
            ShowFormInPanel(paymentFormForm);
            HighlightActiveButton(button4);
        }

        private void ShowFeedbackForm()
        {
            ClearPanel();
            feedbackForm = new Feedback();
            ShowFormInPanel(feedbackForm);
            HighlightActiveButton(button7);
        }

        public void ShowAdminForm()
        {
            ClearPanel();
            adminForm = new Admin();
            ShowFormInPanel(adminForm);
            HighlightActiveButton(button8);
        }

        // Event handlers for each button
        private void Button1_Click(object sender, EventArgs e)
        {
            ShowSearchFlightForm();
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            ShowBookFlightForm();
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            ShowMyBookingsForm();
        }

        private void Button4_Click(object sender, EventArgs e)
        {
            ShowPaymentFormForm();
        }

        private void Button5_Click(object sender, EventArgs e)
        {
            ShowFeedbackForm();
        }

        private void Button6_Click(object sender, EventArgs e)
        {
            // Show AdminLogin form as a popup dialog
            AdminLogin adminLoginForm = new AdminLogin();
            adminLoginForm.ShowDialog();
        }

        private void Button7_Click(object sender, EventArgs e)
        {
            // Sign Out functionality with confirmation
            DialogResult result = MessageBox.Show(
                "Are you sure you want to sign out?",
                "Confirm Sign Out",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Clean up resources
                DisposeExistingForms();

                // Hide current form
                this.Hide();

                // Create and show login form
                // Replace "Login" with your actual login form name
                Login loginForm = new Login(); // Adjust this to your login form name
                loginForm.Show();

                // Close current form
                this.Close();
            }
        }

        // Method to setup panel properties
        private void SetupPanel()
        {
            // Configure panel3 properties
            panel3.BackColor = Color.White;
            panel3.BorderStyle = BorderStyle.FixedSingle;

            // Make sure panel3 is visible
            panel3.Visible = true;
        }

        // Clean up resources when form is closing
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            DisposeExistingForms();
            base.OnFormClosed(e);
        }

        // Keep existing empty methods to avoid designer errors
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void button9_Click(object sender, EventArgs e) { }
        private void panel3_Paint(object sender, PaintEventArgs e) { }
        private void progressBar1_Click(object sender, EventArgs e) { }
        private void UserDashboard_Load_1(object sender, EventArgs e) { }
        private void panel11_Paint(object sender, PaintEventArgs e) { }
        private void button3_Click_1(object sender, EventArgs e) { }
        private void panel3_Paint_1(object sender, EventArgs e) { }

        private void button8_Click(object sender, EventArgs e)
        {

        }
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ContactUs contactUsForm = new ContactUs();
            contactUsForm.FormClosed += (s, args) => {
                this.Show();
            };
            contactUsForm.Show();
            this.Hide();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {

        }
    }
}