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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Fligth_Management_System.Dashboard_Forms
{
    public partial class BookFlight : Form
    {
        // Connection string - Update this with your actual database connection string
        private string connectionString = @"Server=AMINS💻;Database=FMS;Integrated Security=true;";

        public BookFlight()
        {
            InitializeComponent();
        }

        private void BookFlight_Load(object sender, EventArgs e)
        {
            // Load all flights on form load
            LoadFlights("All");

            // Setup date picker to today's date
            dateTimePicker1.Value = DateTime.Today;

            // Setup combo box for filtering if you have one
            SetupFilterComboBox();

            button1.Click += button1_Click;
            button2.Click += button2_Click;
        }

        private void SetupFilterComboBox()
        {
            comboBox1.Items.Clear();
            comboBox1.Items.Add("All");
            comboBox1.Items.Add("Today");
            comboBox1.Items.Add("Tomorrow");
            comboBox1.Items.Add("Next Week");
            comboBox1.Items.Add("Next Month");
            comboBox1.SelectedIndex = 1; // This selects "Today"

            // IMPORTANT: Connect the event handler manually
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;

            // OR trigger the filter manually after setup
            FilterFlights("Today");
        }

        private void LoadFlights(string filterType = "All")
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "SELECT FlightID, Origin, Destination, DepartureTime, ArrivalTime, Status FROM Flights";
                    string whereClause = GetFilterWhereClause(filterType);

                    if (!string.IsNullOrEmpty(whereClause))
                    {
                        query += " WHERE " + whereClause;
                    }

                    query += " ORDER BY DepartureTime";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable flightsTable = new DataTable();
                    adapter.Fill(flightsTable);

                    dataGridView1.DataSource = flightsTable;

                    // Format the DataGridView
                    FormatDataGridView();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading flights: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetFilterWhereClause(string filterType)
        {
            DateTime today = DateTime.Today;

            switch (filterType)
            {
                case "Today":
                    return $"CAST(DepartureTime AS DATE) = '{today:yyyy-MM-dd}'";

                case "Tomorrow":
                    DateTime tomorrow = today.AddDays(1);
                    return $"CAST(DepartureTime AS DATE) = '{tomorrow:yyyy-MM-dd}'";

                case "Next Week":
                    DateTime nextWeekStart = today.AddDays(1);
                    DateTime nextWeekEnd = today.AddDays(7);
                    return $"CAST(DepartureTime AS DATE) BETWEEN '{nextWeekStart:yyyy-MM-dd}' AND '{nextWeekEnd:yyyy-MM-dd}'";

                case "Next Month":
                    DateTime nextMonthStart = today.AddDays(1);
                    DateTime nextMonthEnd = today.AddMonths(1);
                    return $"CAST(DepartureTime AS DATE) BETWEEN '{nextMonthStart:yyyy-MM-dd}' AND '{nextMonthEnd:yyyy-MM-dd}'";

                default: // "All"
                    return "";
            }
        }

        private void FormatDataGridView()
        {
            if (dataGridView1.Columns.Count > 0)
            {
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dataGridView1.MultiSelect = false;
                dataGridView1.ReadOnly = true;

                // Set column headers
                dataGridView1.Columns["FlightID"].HeaderText = "Flight ID";
                dataGridView1.Columns["Origin"].HeaderText = "Origin";
                dataGridView1.Columns["Destination"].HeaderText = "Destination";
                dataGridView1.Columns["DepartureTime"].HeaderText = "Departure Time";
                dataGridView1.Columns["ArrivalTime"].HeaderText = "Arrival Time";
                dataGridView1.Columns["Status"].HeaderText = "Status";
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridView1.Rows[e.RowIndex].Cells[0].Value != null)
            {
                // Fill form fields from selected row
                DataGridViewRow selectedRow = dataGridView1.Rows[e.RowIndex];

                textBox6.Text = selectedRow.Cells["FlightID"].Value?.ToString() ?? "";
                textBox8.Text = selectedRow.Cells["Origin"].Value?.ToString() ?? "";
                textBox9.Text = selectedRow.Cells["Destination"].Value?.ToString() ?? "";
            }
        }

        // Clear button functionality
        private void button1_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            // Clear all text boxes individually
            textBox1.Clear(); // First Name
            textBox2.Clear(); // Last Name  
            textBox3.Clear(); // CNIC
            textBox6.Clear(); // Flight ID
            textBox7.Clear(); // Seat Number
            textBox8.Clear(); // Origin
            textBox9.Clear(); // Destination
            textBox4.Clear(); // Contact
            textBox5.Clear(); // Email

            // Reset date picker to today
            dateTimePicker1.Value = DateTime.Today;

            // Reset numeric up-down controls
            numericUpDown1.Value = 0;
        }

        // Book Seats button functionality
        private void button2_Click(object sender, EventArgs e)
        {
            if (ValidateBookingForm())
            {
                if (ValidateSeatsAvailability())
                {
                    if (ValidateUserBookingLimit())
                    {
                        BookSeats();
                    }
                }
            }
        }

        private bool ValidateBookingForm()
        {
            // Check if required fields are filled
            if (string.IsNullOrWhiteSpace(textBox1.Text)) // First Name
            {
                MessageBox.Show("Please enter First Name.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBox2.Text)) // Last Name
            {
                MessageBox.Show("Please enter Last Name.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBox3.Text)) // CNIC
            {
                MessageBox.Show("Please enter CNIC.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox3.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBox6.Text)) // Flight ID
            {
                MessageBox.Show("Please select a flight from the grid.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (numericUpDown1.Value <= 0) // Seats
            {
                MessageBox.Show("Please select number of seats.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numericUpDown1.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBox7.Text)) // Seat Number
            {
                MessageBox.Show("Please enter seat number.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox7.Focus();
                return false;
            }

            return true;
        }

        // ENHANCED SEAT VALIDATION - This is the key method for your requirement
        private bool ValidateSeatsAvailability()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Check if the specific seat is already booked for this specific flight
                    string query = @"SELECT COUNT(*) FROM Booking 
                                   WHERE FlightID = @FlightID AND SeatNumber = @SeatNumber";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@FlightID", textBox6.Text.Trim());
                        command.Parameters.AddWithValue("@SeatNumber", textBox7.Text.Trim());

                        int seatCount = (int)command.ExecuteScalar();

                        if (seatCount > 0)
                        {
                            MessageBox.Show($"Seat {textBox7.Text} is already booked for Flight {textBox6.Text}.\nPlease select a different seat number.",
                                "Seat Already Booked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            textBox7.Focus();
                            textBox7.SelectAll(); // Select the text for easy replacement
                            return false;
                        }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error checking seat availability: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool ValidateUserBookingLimit()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"SELECT SUM(Seats) FROM Booking WHERE CNIC = @CNIC";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@CNIC", textBox3.Text.Trim());

                        object result = command.ExecuteScalar();
                        int currentBookings = result == DBNull.Value ? 0 : Convert.ToInt32(result);
                        int requestedSeats = (int)numericUpDown1.Value;

                        if (currentBookings + requestedSeats > 3)
                        {
                            MessageBox.Show($"You can book maximum 3 seats. You have already booked {currentBookings} seats.",
                                "Booking Limit Exceeded", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return false;
                        }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error checking booking limit: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void BookSeats()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string insertQuery = @"INSERT INTO Booking 
                                         (FirstName, LastName, CNIC, FlightID, DOB, Seats, SeatNumber, Email, Contact, Status) 
                                         VALUES 
                                         (@FirstName, @LastName, @CNIC, @FlightID, @DOB, @Seats, @SeatNumber, @Email, @Contact, @Status)";

                    using (SqlCommand command = new SqlCommand(insertQuery, connection))
                    {
                        command.Parameters.AddWithValue("@FirstName", textBox1.Text.Trim());
                        command.Parameters.AddWithValue("@LastName", textBox2.Text.Trim());
                        command.Parameters.AddWithValue("@CNIC", textBox3.Text.Trim());
                        command.Parameters.AddWithValue("@FlightID", textBox6.Text.Trim());
                        command.Parameters.AddWithValue("@DOB", dateTimePicker1.Value.Date);
                        command.Parameters.AddWithValue("@Seats", (int)numericUpDown1.Value);
                        command.Parameters.AddWithValue("@SeatNumber", textBox7.Text.Trim());
                        command.Parameters.AddWithValue("@Email", textBox5.Text.Trim());
                        command.Parameters.AddWithValue("@Contact", textBox4.Text.Trim());
                        command.Parameters.AddWithValue("@Status", "Not Paid");

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            // Show popup message
                            MessageBox.Show($"Seat {textBox7.Text} reserved successfully for Flight {textBox6.Text}!",
                                "Booking Confirmation", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Clear the form after successful booking
                            ClearForm();

                            // Refresh the flights grid
                            LoadFlights("All");
                        }
                        else
                        {
                            MessageBox.Show("Failed to book seats. Please try again.", "Booking Failed",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error booking seats: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Filter methods - Call these when filter selection changes
        public void FilterFlights(string filterType)
        {
            LoadFlights(filterType);
        }

        // If you have a ComboBox for filtering, add this event handler
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem != null)
            {
                FilterFlights(comboBox1.SelectedItem.ToString());
            }
        }

        // Optional: Add buttons for quick filtering
        private void btnToday_Click(object sender, EventArgs e)
        {
            FilterFlights("Today");
        }

        private void btnTomorrow_Click(object sender, EventArgs e)
        {
            FilterFlights("Tomorrow");
        }

        private void btnNextWeek_Click(object sender, EventArgs e)
        {
            FilterFlights("Next Week");
        }

        private void btnNextMonth_Click(object sender, EventArgs e)
        {
            FilterFlights("Next Month");
        }

        private void btnAll_Click(object sender, EventArgs e)
        {
            FilterFlights("All");
        }
    }
}