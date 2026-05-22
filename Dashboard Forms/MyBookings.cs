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
    public partial class MyBookings : Form
    {
        private string connectionString = "Server=AMINS💻;Database=FMS;Integrated Security=true;";
        private UserDashboard parentDashboard;

        public MyBookings()
        {
            InitializeComponent();
        }

        public MyBookings(UserDashboard dashboard)
        {
            InitializeComponent();
            parentDashboard = dashboard;
        }

        private void MyBookings_Load(object sender, EventArgs e)
        {
            LoadBookingData("All");
            LoadPaidBookingData("All");
        }

        private void LoadBookingData(string filter)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = BuildQuery(filter, "Not Paid");
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        AddDateParameters(command, filter, "Not Paid");
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        dataGridView1.Columns.Clear();
                        dataGridView1.DataSource = dataTable;
                        ConfigureDataGridView(dataGridView1);
                        AddPayButtonColumn();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading booking data: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPaidBookingData(string filter)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = BuildQueryWithFlightDetails(filter, "Paid");
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        AddDateParameters(command, filter, "Paid");
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        dataGridView2.Columns.Clear();
                        dataGridView2.DataSource = dataTable;
                        ConfigureDataGridView(dataGridView2);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading paid booking data: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string BuildQuery(string filter, string status)
        {
            string baseQuery = @"
                SELECT 
                    BookingID,
                    FirstName,
                    LastName,
                    CNIC,
                    FlightID,
                    SeatNumber,
                    Contact,
                    BookingDate,
                    Status
                FROM Booking 
                WHERE Status = @Status";

            return ApplyDateFilter(baseQuery, filter);
        }

        private string BuildQueryWithFlightDetails(string filter, string status)
        {
            string baseQuery = @"
                SELECT 
                    b.BookingID,
                    b.FirstName,
                    b.LastName,
                    b.CNIC,
                    b.FlightID,
                    b.SeatNumber,
                    b.Contact,
                    b.BookingDate,
                    b.Status,
                    f.Origin,
                    f.Destination,
                    f.DepartureTime,
                    f.ArrivalTime,
                    p.Amount
                FROM Booking b
                LEFT JOIN Flights f ON b.FlightID = f.FlightID
                LEFT JOIN Payment p ON b.FirstName = p.FirstName 
                    AND b.LastName = p.LastName 
                    AND b.CNIC = p.CNIC 
                    AND b.FlightID = p.FlightID
                WHERE b.Status = @Status";

            return ApplyDateFilter(baseQuery, filter);
        }

        private string ApplyDateFilter(string baseQuery, string filter)
        {
            switch (filter)
            {
                case "Today":
                    return baseQuery + " AND CAST(BookingDate AS DATE) = CAST(GETDATE() AS DATE)";
                case "Tomorrow":
                    return baseQuery + " AND CAST(BookingDate AS DATE) = CAST(DATEADD(day, 1, GETDATE()) AS DATE)";
                case "Next Week":
                    return baseQuery + " AND BookingDate >= @StartDate AND BookingDate <= @EndDate";
                case "Next Month":
                    return baseQuery + " AND MONTH(BookingDate) = MONTH(DATEADD(month, 1, GETDATE())) AND YEAR(BookingDate) = YEAR(DATEADD(month, 1, GETDATE()))";
                case "All":
                default:
                    return baseQuery;
            }
        }

        private void AddDateParameters(SqlCommand command, string filter, string status)
        {
            // Add the status parameter correctly
            command.Parameters.AddWithValue("@Status", status);

            if (filter == "Next Week")
            {
                DateTime startOfWeek = DateTime.Today.AddDays(7 - (int)DateTime.Today.DayOfWeek);
                DateTime endOfWeek = startOfWeek.AddDays(6);
                command.Parameters.AddWithValue("@StartDate", startOfWeek);
                command.Parameters.AddWithValue("@EndDate", endOfWeek);
            }
        }

        private void ConfigureDataGridView(DataGridView dgv)
        {
            if (dgv.Columns.Contains("BookingID"))
                dgv.Columns["BookingID"].Visible = false;
            if (dgv.Columns.Contains("Status"))
                dgv.Columns["Status"].Visible = false;
            if (dgv.Columns.Contains("BookingDate"))
                dgv.Columns["BookingDate"].Visible = false;

            if (dgv.Columns.Contains("FirstName"))
                dgv.Columns["FirstName"].HeaderText = "First Name";
            if (dgv.Columns.Contains("LastName"))
                dgv.Columns["LastName"].HeaderText = "Last Name";
            if (dgv.Columns.Contains("SeatNumber"))
                dgv.Columns["SeatNumber"].HeaderText = "Seat Number";
            if (dgv.Columns.Contains("FlightID"))
                dgv.Columns["FlightID"].HeaderText = "Flight ID";
            if (dgv.Columns.Contains("DepartureTime"))
                dgv.Columns["DepartureTime"].HeaderText = "Departure";
            if (dgv.Columns.Contains("ArrivalTime"))
                dgv.Columns["ArrivalTime"].HeaderText = "Arrival";
            if (dgv.Columns.Contains("Amount"))
                dgv.Columns["Amount"].HeaderText = "Paid Amount";

            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowTemplate.Height = 35;
            dgv.AllowUserToAddRows = false;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;
        }

        private void AddPayButtonColumn()
        {
            DataGridViewButtonColumn payButtonColumn = new DataGridViewButtonColumn();
            payButtonColumn.Name = "Pay";
            payButtonColumn.HeaderText = "Pay";
            payButtonColumn.Text = "Pay";
            payButtonColumn.UseColumnTextForButtonValue = true;
            payButtonColumn.Width = 80;
            payButtonColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridView1.Columns.Add(payButtonColumn);
            dataGridView1.CellClick += DataGridView1_CellClick;
        }

        private void DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dataGridView1.Columns["Pay"].Index && e.RowIndex >= 0)
            {
                try
                {
                    int bookingId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["BookingID"].Value);
                    string firstName = dataGridView1.Rows[e.RowIndex].Cells["FirstName"].Value.ToString();
                    string lastName = dataGridView1.Rows[e.RowIndex].Cells["LastName"].Value.ToString();
                    string cnic = dataGridView1.Rows[e.RowIndex].Cells["CNIC"].Value.ToString();
                    string flightId = dataGridView1.Rows[e.RowIndex].Cells["FlightID"].Value.ToString();
                    string seatNumber = dataGridView1.Rows[e.RowIndex].Cells["SeatNumber"].Value.ToString();
                    OpenPaymentForm(bookingId, firstName, lastName, cnic, flightId, seatNumber);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error opening payment form: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void OpenPaymentForm(int bookingId, string firstName, string lastName, string cnic, string flightId, string seatNumber)
        {
            try
            {
                UserDashboard dashboard = parentDashboard;
                if (dashboard == null)
                {
                    Form parentForm = this.ParentForm;
                    while (parentForm != null && !(parentForm is UserDashboard))
                    {
                        parentForm = parentForm.ParentForm;
                    }
                    dashboard = parentForm as UserDashboard;
                }

                if (dashboard != null)
                {
                    PaymentForm paymentForm = new PaymentForm(firstName, lastName, cnic, flightId, seatNumber);
                    paymentForm.TopLevel = false;
                    paymentForm.FormBorderStyle = FormBorderStyle.None;
                    paymentForm.Dock = DockStyle.Fill;
                    paymentForm.PaymentCompleted += PaymentForm_PaymentCompleted;
                    dashboard.Panel3.Controls.Clear();
                    dashboard.Panel3.Controls.Add(paymentForm);
                    paymentForm.Show();
                    paymentForm.Tag = new { BookingId = bookingId, ParentForm = this };
                }
                else
                {
                    MessageBox.Show("Unable to access parent dashboard form.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening payment form: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PaymentForm_PaymentCompleted(object sender, EventArgs e)
        {
            RefreshBookingData();
        }

        public void RefreshBookingData()
        {
            LoadBookingData("All");
            LoadPaidBookingData("All");
        }

        public void OnPaymentCompleted()
        {
            RefreshBookingData();
            MessageBox.Show("Payment completed successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void MyBookings_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (dataGridView1 != null)
                dataGridView1.CellClick -= DataGridView1_CellClick;
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}