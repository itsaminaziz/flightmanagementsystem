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
    public partial class Admin : Form
    {
        private string connectionString = @"Data Source=AMINS💻;Initial Catalog=FMS;Integrated Security=True";

        public Admin()
        {
            InitializeComponent();
        }

        private void Admin_Load(object sender, EventArgs e)
        {
            if (comboBox1.Items.Count == 0)
            {
                comboBox1.Items.Add("Available Flights");
                comboBox1.Items.Add("All Flights");
                comboBox1.Items.Add("Cancelled Flights");
                comboBox1.Items.Add("Completed Flights");
            }
            if (comboBox2.Items.Count == 0)
            {
                comboBox2.Items.Add("Today");
                comboBox2.Items.Add("Yesterday");
                comboBox2.Items.Add("Last Week");
                comboBox2.Items.Add("Last Month");
                comboBox2.Items.Add("All");
            }
            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;
            comboBox1.SelectedIndexChanged += ComboBox1_SelectedIndexChanged;
            comboBox2.SelectedIndexChanged += ComboBox2_SelectedIndexChanged;
            LoadFlightData();
            LoadContactUsData();
            button2.Click += button2_Click;
            button3.Click += button3_Click;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
                string flightID = selectedRow.Cells["FlightID"].Value?.ToString();
                string origin = selectedRow.Cells["Origin"].Value?.ToString();
                string destination = selectedRow.Cells["Destination"].Value?.ToString();
                DateTime departureTime = Convert.ToDateTime(selectedRow.Cells["DepartureTime"].Value);
                DateTime arrivalTime = Convert.ToDateTime(selectedRow.Cells["ArrivalTime"].Value);
                string status = selectedRow.Cells["Status"].Value?.ToString();

                ShowUpdateFlightForm(flightID, origin, destination, departureTime, arrivalTime, status);
            }
            else
            {
                MessageBox.Show("Please select a flight to update.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
                string flightID = selectedRow.Cells["FlightID"].Value?.ToString();
                string origin = selectedRow.Cells["Origin"].Value?.ToString();
                string destination = selectedRow.Cells["Destination"].Value?.ToString();
                string status = selectedRow.Cells["Status"].Value?.ToString();

                // Confirmation dialog
                DialogResult result = MessageBox.Show(
                    $"Are you sure you want to delete flight {flightID}?\n\n" +
                    $"Route: {origin} → {destination}\n" +
                    $"Status: {status}\n\n" +
                    "This action cannot be undone.",
                    "Confirm Delete Flight",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2
                );

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        if (DeleteFlightFromDatabase(flightID))
                        {
                            MessageBox.Show($"Flight {flightID} deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadFlightData(); // Refresh the grid
                        }
                        else
                        {
                            MessageBox.Show("Failed to delete flight. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error deleting flight: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a flight to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadFlightData();
        }

        private void ComboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadContactUsData();
        }

        private void ShowManageAdminsForm()
        {
            try
            {
                ManageAdmins manageAdminsForm = new ManageAdmins();
                manageAdminsForm.Show(); // Use Show() instead of ShowDialog() to keep current form visible
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Manage Admins form: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowAdminFeedbackForm()
        {
            try
            {
                AdminFeedback adminFeedbackForm = new AdminFeedback();
                adminFeedbackForm.Show(); // Use Show() instead of ShowDialog() to keep current form visible
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Admin Feedback form: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadFlightData()
        {
            try
            {
                if (comboBox1.SelectedItem?.ToString() == "Available Flights")
                {
                    DataTable flightsData = GetFlightsFromDatabase();
                    dataGridView1.DataSource = flightsData;
                    FormatFlightDataGridView();
                }
                else
                {
                    dataGridView1.DataSource = null;
                    dataGridView1.Rows.Clear();
                    dataGridView1.Columns.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading flight data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadContactUsData()
        {
            try
            {
                string selectedFilter = comboBox2.SelectedItem?.ToString();
                if (!string.IsNullOrEmpty(selectedFilter))
                {
                    DataTable contactData = GetContactUsFromDatabase(selectedFilter);
                    dataGridView2.DataSource = contactData;
                    FormatContactUsDataGridView();
                }
                else
                {
                    dataGridView2.DataSource = null;
                    dataGridView2.Rows.Clear();
                    dataGridView2.Columns.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading contact us data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DataTable GetFlightsFromDatabase()
        {
            DataTable dataTable = new DataTable();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = @"SELECT FlightID, Origin, Destination, DepartureTime, ArrivalTime, Status FROM Flights ORDER BY DepartureTime";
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

        private DataTable GetContactUsFromDatabase(string filter)
        {
            DataTable dataTable = new DataTable();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string whereClause = GetDateFilterClause(filter);
                    string query = $@"SELECT ID, FirstName, LastName, Gmail, Contact, Message, SubmittedDate, Status FROM ContactUs {whereClause} ORDER BY SubmittedDate DESC";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        AddDateFilterParameters(command, filter);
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

        private string GetDateFilterClause(string filter)
        {
            switch (filter)
            {
                case "Today":
                    return "WHERE CAST(SubmittedDate AS DATE) = CAST(GETDATE() AS DATE)";
                case "Yesterday":
                    return "WHERE CAST(SubmittedDate AS DATE) = CAST(DATEADD(day, -1, GETDATE()) AS DATE)";
                case "Last Week":
                    return "WHERE SubmittedDate >= DATEADD(week, -1, GETDATE())";
                case "Last Month":
                    return "WHERE SubmittedDate >= DATEADD(month, -1, GETDATE())";
                case "All":
                default:
                    return "";
            }
        }

        private void AddDateFilterParameters(SqlCommand command, string filter)
        {
            switch (filter)
            {
                case "Today":
                    break;
                case "Yesterday":
                    break;
                case "Last Week":
                    break;
                case "Last Month":
                    break;
                case "All":
                default:
                    break;
            }
        }

        private void FormatFlightDataGridView()
        {
            if (dataGridView1.Columns.Count > 0)
            {
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.ReadOnly = true;
                dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dataGridView1.MultiSelect = false;
                if (dataGridView1.Columns.Contains("FlightID"))
                {
                    dataGridView1.Columns["FlightID"].HeaderText = "Flight ID";
                    dataGridView1.Columns["FlightID"].Width = 80;
                }
                if (dataGridView1.Columns.Contains("Origin"))
                {
                    dataGridView1.Columns["Origin"].HeaderText = "From";
                }
                if (dataGridView1.Columns.Contains("Destination"))
                {
                    dataGridView1.Columns["Destination"].HeaderText = "To";
                }
                if (dataGridView1.Columns.Contains("DepartureTime"))
                {
                    dataGridView1.Columns["DepartureTime"].HeaderText = "Departure";
                    dataGridView1.Columns["DepartureTime"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                }
                if (dataGridView1.Columns.Contains("ArrivalTime"))
                {
                    dataGridView1.Columns["ArrivalTime"].HeaderText = "Arrival";
                    dataGridView1.Columns["ArrivalTime"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                }
                if (dataGridView1.Columns.Contains("Status"))
                {
                    dataGridView1.Columns["Status"].HeaderText = "Status";
                    dataGridView1.Columns["Status"].Width = 80;
                }
            }
        }

        private void FormatContactUsDataGridView()
        {
            if (dataGridView2.Columns.Count > 0)
            {
                dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView2.ReadOnly = true;
                dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dataGridView2.MultiSelect = false;
                if (dataGridView2.Columns.Contains("ID"))
                {
                    dataGridView2.Columns["ID"].HeaderText = "ID";
                    dataGridView2.Columns["ID"].Width = 50;
                }
                if (dataGridView2.Columns.Contains("FirstName"))
                {
                    dataGridView2.Columns["FirstName"].HeaderText = "First Name";
                    dataGridView2.Columns["FirstName"].Width = 100;
                }
                if (dataGridView2.Columns.Contains("LastName"))
                {
                    dataGridView2.Columns["LastName"].HeaderText = "Last Name";
                    dataGridView2.Columns["LastName"].Width = 100;
                }
                if (dataGridView2.Columns.Contains("Gmail"))
                {
                    dataGridView2.Columns["Gmail"].HeaderText = "Email";
                    dataGridView2.Columns["Gmail"].Width = 150;
                }
                if (dataGridView2.Columns.Contains("Contact"))
                {
                    dataGridView2.Columns["Contact"].HeaderText = "Contact";
                    dataGridView2.Columns["Contact"].Width = 120;
                }
                if (dataGridView2.Columns.Contains("Message"))
                {
                    dataGridView2.Columns["Message"].HeaderText = "Message";
                    dataGridView2.Columns["Message"].Width = 200;
                }
                if (dataGridView2.Columns.Contains("SubmittedDate"))
                {
                    dataGridView2.Columns["SubmittedDate"].HeaderText = "Submitted Date";
                    dataGridView2.Columns["SubmittedDate"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                    dataGridView2.Columns["SubmittedDate"].Width = 140;
                }
                if (dataGridView2.Columns.Contains("Status"))
                {
                    dataGridView2.Columns["Status"].HeaderText = "Status";
                    dataGridView2.Columns["Status"].Width = 80;
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                string columnName = dataGridView2.Columns[e.ColumnIndex].Name;
                if (columnName == "Message")
                {
                    DataGridViewRow selectedRow = dataGridView2.Rows[e.RowIndex];
                    int id = Convert.ToInt32(selectedRow.Cells["ID"].Value);
                    string message = selectedRow.Cells["Message"].Value?.ToString() ?? "";
                    string firstName = selectedRow.Cells["FirstName"].Value?.ToString() ?? "";
                    string lastName = selectedRow.Cells["LastName"].Value?.ToString() ?? "";
                    string email = selectedRow.Cells["Gmail"].Value?.ToString() ?? "";
                    string contact = selectedRow.Cells["Contact"].Value?.ToString() ?? "";
                    string submittedDate = selectedRow.Cells["SubmittedDate"].Value?.ToString() ?? "";
                    string status = selectedRow.Cells["Status"].Value?.ToString() ?? "";
                    ShowMessageDetails(id, firstName, lastName, email, contact, message, submittedDate, status, e.RowIndex);
                }
            }
        }

        private void ShowMessageDetails(int id, string firstName, string lastName, string email, string contact, string message, string submittedDate, string status, int rowIndex)
        {
            Form messageForm = new Form();
            messageForm.Text = "Contact Message Details";
            messageForm.Size = new Size(600, 550);
            messageForm.StartPosition = FormStartPosition.CenterParent;
            messageForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            messageForm.MaximizeBox = false;
            messageForm.MinimizeBox = false;
            Label lblName = new Label();
            lblName.Text = "Name:";
            lblName.Location = new Point(20, 20);
            lblName.Size = new Size(80, 20);
            lblName.Font = new Font("Arial", 9, FontStyle.Bold);
            TextBox txtName = new TextBox();
            txtName.Text = $"{firstName} {lastName}";
            txtName.Location = new Point(110, 18);
            txtName.Size = new Size(450, 20);
            txtName.ReadOnly = true;
            txtName.BackColor = SystemColors.Control;
            Label lblEmail = new Label();
            lblEmail.Text = "Email:";
            lblEmail.Location = new Point(20, 50);
            lblEmail.Size = new Size(80, 20);
            lblEmail.Font = new Font("Arial", 9, FontStyle.Bold);
            TextBox txtEmail = new TextBox();
            txtEmail.Text = email;
            txtEmail.Location = new Point(110, 48);
            txtEmail.Size = new Size(450, 20);
            txtEmail.ReadOnly = true;
            txtEmail.BackColor = SystemColors.Control;
            Label lblContact = new Label();
            lblContact.Text = "Contact:";
            lblContact.Location = new Point(20, 80);
            lblContact.Size = new Size(80, 20);
            lblContact.Font = new Font("Arial", 9, FontStyle.Bold);
            TextBox txtContact = new TextBox();
            txtContact.Text = contact;
            txtContact.Location = new Point(110, 78);
            txtContact.Size = new Size(200, 20);
            txtContact.ReadOnly = true;
            txtContact.BackColor = SystemColors.Control;
            Label lblDate = new Label();
            lblDate.Text = "Date:";
            lblDate.Location = new Point(320, 80);
            lblDate.Size = new Size(50, 20);
            lblDate.Font = new Font("Arial", 9, FontStyle.Bold);
            TextBox txtDate = new TextBox();
            txtDate.Text = submittedDate;
            txtDate.Location = new Point(380, 78);
            txtDate.Size = new Size(180, 20);
            txtDate.ReadOnly = true;
            txtDate.BackColor = SystemColors.Control;
            Label lblStatus = new Label();
            lblStatus.Text = "Status:";
            lblStatus.Location = new Point(20, 110);
            lblStatus.Size = new Size(80, 20);
            lblStatus.Font = new Font("Arial", 9, FontStyle.Bold);
            ComboBox cmbStatus = new ComboBox();
            cmbStatus.Location = new Point(110, 108);
            cmbStatus.Size = new Size(150, 20);
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Items.Add("Pending");
            cmbStatus.Items.Add("Under Review");
            cmbStatus.Items.Add("Completed");
            if (cmbStatus.Items.Contains(status))
            {
                cmbStatus.SelectedItem = status;
            }
            else
            {
                cmbStatus.SelectedIndex = 0;
            }
            Label lblMessage = new Label();
            lblMessage.Text = "Message:";
            lblMessage.Location = new Point(20, 145);
            lblMessage.Size = new Size(80, 20);
            lblMessage.Font = new Font("Arial", 9, FontStyle.Bold);
            TextBox txtMessage = new TextBox();
            txtMessage.Text = message;
            txtMessage.Location = new Point(20, 170);
            txtMessage.Size = new Size(540, 220);
            txtMessage.Multiline = true;
            txtMessage.ScrollBars = ScrollBars.Vertical;
            txtMessage.ReadOnly = true;
            txtMessage.BackColor = Color.White;
            txtMessage.Font = new Font("Arial", 9);
            Button btnUpdateStatus = new Button();
            btnUpdateStatus.Text = "Update Status";
            btnUpdateStatus.Location = new Point(200, 450);
            btnUpdateStatus.Size = new Size(100, 30);
            btnUpdateStatus.BackColor = Color.LightGreen;
            btnUpdateStatus.Click += (s, e) =>
            {
                try
                {
                    string newStatus = cmbStatus.SelectedItem?.ToString();
                    if (!string.IsNullOrEmpty(newStatus) && newStatus != status)
                    {
                        if (UpdateContactStatus(id, newStatus))
                        {
                            MessageBox.Show("Status updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            dataGridView2.Rows[rowIndex].Cells["Status"].Value = newStatus;
                            messageForm.Close();
                        }
                        else
                        {
                            MessageBox.Show("Failed to update status. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else if (newStatus == status)
                    {
                        MessageBox.Show("No changes made to status.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error updating status: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            Button btnCopy = new Button();
            btnCopy.Text = "Copy Message";
            btnCopy.Location = new Point(310, 450);
            btnCopy.Size = new Size(90, 30);
            btnCopy.BackColor = SystemColors.Control;
            btnCopy.Click += (s, e) =>
            {
                if (!string.IsNullOrEmpty(message))
                {
                    Clipboard.SetText(message);
                    MessageBox.Show("Message copied to clipboard!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };
            Button btnClose = new Button();
            btnClose.Text = "Close";
            btnClose.Location = new Point(410, 450);
            btnClose.Size = new Size(75, 30);
            btnClose.DialogResult = DialogResult.OK;
            btnClose.BackColor = SystemColors.Control;
            messageForm.Controls.Add(lblName);
            messageForm.Controls.Add(txtName);
            messageForm.Controls.Add(lblEmail);
            messageForm.Controls.Add(txtEmail);
            messageForm.Controls.Add(lblContact);
            messageForm.Controls.Add(txtContact);
            messageForm.Controls.Add(lblDate);
            messageForm.Controls.Add(txtDate);
            messageForm.Controls.Add(lblStatus);
            messageForm.Controls.Add(cmbStatus);
            messageForm.Controls.Add(lblMessage);
            messageForm.Controls.Add(txtMessage);
            messageForm.Controls.Add(btnUpdateStatus);
            messageForm.Controls.Add(btnClose);
            messageForm.Controls.Add(btnCopy);
            messageForm.ShowDialog(this);
        }

        private bool UpdateContactStatus(int contactId, string newStatus)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "UPDATE ContactUs SET Status = @Status WHERE ID = @ID";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Status", newStatus);
                        command.Parameters.AddWithValue("@ID", contactId);
                        int rowsAffected = command.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Database error while updating status: {ex.Message}");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ShowAddFlightForm();
        }

        private void ShowAddFlightForm()
        {
            Form addFlightForm = new Form();
            addFlightForm.Text = "Add New Flight";
            addFlightForm.Size = new Size(500, 400);
            addFlightForm.StartPosition = FormStartPosition.CenterParent;
            addFlightForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            addFlightForm.MaximizeBox = false;
            addFlightForm.MinimizeBox = false;
            Label lblFlightID = new Label();
            lblFlightID.Text = "Flight ID:";
            lblFlightID.Location = new Point(20, 20);
            lblFlightID.Size = new Size(80, 20);
            lblFlightID.Font = new Font("Arial", 9, FontStyle.Bold);
            TextBox txtFlightID = new TextBox();
            txtFlightID.Location = new Point(120, 18);
            txtFlightID.Size = new Size(150, 20);
            Label lblOrigin = new Label();
            lblOrigin.Text = "Origin:";
            lblOrigin.Location = new Point(20, 60);
            lblOrigin.Size = new Size(80, 20);
            lblOrigin.Font = new Font("Arial", 9, FontStyle.Bold);
            TextBox txtOrigin = new TextBox();
            txtOrigin.Location = new Point(120, 58);
            txtOrigin.Size = new Size(200, 20);
            Label lblDestination = new Label();
            lblDestination.Text = "Destination:";
            lblDestination.Location = new Point(20, 100);
            lblDestination.Size = new Size(80, 20);
            lblDestination.Font = new Font("Arial", 9, FontStyle.Bold);
            TextBox txtDestination = new TextBox();
            txtDestination.Location = new Point(120, 98);
            txtDestination.Size = new Size(200, 20);
            Label lblDeparture = new Label();
            lblDeparture.Text = "Departure:";
            lblDeparture.Location = new Point(20, 140);
            lblDeparture.Size = new Size(80, 20);
            lblDeparture.Font = new Font("Arial", 9, FontStyle.Bold);
            DateTimePicker dtpDeparture = new DateTimePicker();
            dtpDeparture.Location = new Point(120, 138);
            dtpDeparture.Size = new Size(200, 20);
            dtpDeparture.Format = DateTimePickerFormat.Custom;
            dtpDeparture.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpDeparture.ShowUpDown = false;
            Label lblArrival = new Label();
            lblArrival.Text = "Arrival:";
            lblArrival.Location = new Point(20, 180);
            lblArrival.Size = new Size(80, 20);
            lblArrival.Font = new Font("Arial", 9, FontStyle.Bold);
            DateTimePicker dtpArrival = new DateTimePicker();
            dtpArrival.Location = new Point(120, 178);
            dtpArrival.Size = new Size(200, 20);
            dtpArrival.Format = DateTimePickerFormat.Custom;
            dtpArrival.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpArrival.ShowUpDown = false;
            Label lblStatus = new Label();
            lblStatus.Text = "Status:";
            lblStatus.Location = new Point(20, 220);
            lblStatus.Size = new Size(80, 20);
            lblStatus.Font = new Font("Arial", 9, FontStyle.Bold);
            ComboBox cmbStatus = new ComboBox();
            cmbStatus.Location = new Point(120, 218);
            cmbStatus.Size = new Size(150, 20);
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Items.Add("Scheduled");
            cmbStatus.Items.Add("On Time");
            cmbStatus.Items.Add("Delayed");
            cmbStatus.Items.Add("Cancelled");
            cmbStatus.Items.Add("Completed");
            cmbStatus.SelectedIndex = 0;
            Button btnSave = new Button();
            btnSave.Text = "Save Flight";
            btnSave.Location = new Point(120, 280);
            btnSave.Size = new Size(100, 35);
            btnSave.BackColor = Color.LightGreen;
            btnSave.Font = new Font("Arial", 9, FontStyle.Bold);
            btnSave.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtFlightID.Text) || string.IsNullOrWhiteSpace(txtOrigin.Text) || string.IsNullOrWhiteSpace(txtDestination.Text))
                {
                    MessageBox.Show("Please fill all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                try
                {
                    if (AddFlightToDatabase(txtFlightID.Text.Trim(), txtOrigin.Text.Trim(), txtDestination.Text.Trim(), dtpDeparture.Value, dtpArrival.Value, cmbStatus.SelectedItem.ToString()))
                    {
                        MessageBox.Show("Flight added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadFlightData();
                        addFlightForm.Close();
                    }
                    else
                    {
                        MessageBox.Show("Failed to add flight. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error adding flight: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            Button btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Location = new Point(240, 280);
            btnCancel.Size = new Size(80, 35);
            btnCancel.BackColor = SystemColors.Control;
            btnCancel.Font = new Font("Arial", 9);
            btnCancel.Click += (s, e) => addFlightForm.Close();
            addFlightForm.Controls.Add(lblFlightID);
            addFlightForm.Controls.Add(txtFlightID);
            addFlightForm.Controls.Add(lblOrigin);
            addFlightForm.Controls.Add(txtOrigin);
            addFlightForm.Controls.Add(lblDestination);
            addFlightForm.Controls.Add(txtDestination);
            addFlightForm.Controls.Add(lblDeparture);
            addFlightForm.Controls.Add(dtpDeparture);
            addFlightForm.Controls.Add(lblArrival);
            addFlightForm.Controls.Add(dtpArrival);
            addFlightForm.Controls.Add(lblStatus);
            addFlightForm.Controls.Add(cmbStatus);
            addFlightForm.Controls.Add(btnSave);
            addFlightForm.Controls.Add(btnCancel);
            addFlightForm.ShowDialog(this);
        }

        private void ShowUpdateFlightForm(string flightID, string origin, string destination, DateTime departureTime, DateTime arrivalTime, string status)
        {
            Form updateFlightForm = new Form();
            updateFlightForm.Text = "Update Flight";
            updateFlightForm.Size = new Size(500, 400);
            updateFlightForm.StartPosition = FormStartPosition.CenterParent;
            updateFlightForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            updateFlightForm.MaximizeBox = false;
            updateFlightForm.MinimizeBox = false;

            // Flight ID (Read-only)
            Label lblFlightID = new Label();
            lblFlightID.Text = "Flight ID:";
            lblFlightID.Location = new Point(20, 20);
            lblFlightID.Size = new Size(80, 20);
            lblFlightID.Font = new Font("Arial", 9, FontStyle.Bold);

            TextBox txtFlightID = new TextBox();
            txtFlightID.Text = flightID;
            txtFlightID.Location = new Point(120, 18);
            txtFlightID.Size = new Size(150, 20);
            txtFlightID.ReadOnly = true;
            txtFlightID.BackColor = SystemColors.Control;

            // Origin
            Label lblOrigin = new Label();
            lblOrigin.Text = "Origin:";
            lblOrigin.Location = new Point(20, 60);
            lblOrigin.Size = new Size(80, 20);
            lblOrigin.Font = new Font("Arial", 9, FontStyle.Bold);

            TextBox txtOrigin = new TextBox();
            txtOrigin.Text = origin;
            txtOrigin.Location = new Point(120, 58);
            txtOrigin.Size = new Size(200, 20);

            // Destination
            Label lblDestination = new Label();
            lblDestination.Text = "Destination:";
            lblDestination.Location = new Point(20, 100);
            lblDestination.Size = new Size(80, 20);
            lblDestination.Font = new Font("Arial", 9, FontStyle.Bold);

            TextBox txtDestination = new TextBox();
            txtDestination.Text = destination;
            txtDestination.Location = new Point(120, 98);
            txtDestination.Size = new Size(200, 20);

            // Departure Time
            Label lblDeparture = new Label();
            lblDeparture.Text = "Departure:";
            lblDeparture.Location = new Point(20, 140);
            lblDeparture.Size = new Size(80, 20);
            lblDeparture.Font = new Font("Arial", 9, FontStyle.Bold);

            DateTimePicker dtpDeparture = new DateTimePicker();
            dtpDeparture.Value = departureTime;
            dtpDeparture.Location = new Point(120, 138);
            dtpDeparture.Size = new Size(200, 20);
            dtpDeparture.Format = DateTimePickerFormat.Custom;
            dtpDeparture.CustomFormat = "dd/MM/yyyy HH:mm";

            // Arrival Time
            Label lblArrival = new Label();
            lblArrival.Text = "Arrival:";
            lblArrival.Location = new Point(20, 180);
            lblArrival.Size = new Size(80, 20);
            lblArrival.Font = new Font("Arial", 9, FontStyle.Bold);

            DateTimePicker dtpArrival = new DateTimePicker();
            dtpArrival.Value = arrivalTime;
            dtpArrival.Location = new Point(120, 178);
            dtpArrival.Size = new Size(200, 20);
            dtpArrival.Format = DateTimePickerFormat.Custom;
            dtpArrival.CustomFormat = "dd/MM/yyyy HH:mm";

            // Status
            Label lblStatus = new Label();
            lblStatus.Text = "Status:";
            lblStatus.Location = new Point(20, 220);
            lblStatus.Size = new Size(80, 20);
            lblStatus.Font = new Font("Arial", 9, FontStyle.Bold);

            ComboBox cmbStatus = new ComboBox();
            cmbStatus.Location = new Point(120, 218);
            cmbStatus.Size = new Size(150, 20);
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Items.Add("Scheduled");
            cmbStatus.Items.Add("On Time");
            cmbStatus.Items.Add("Delayed");
            cmbStatus.Items.Add("Cancelled");
            cmbStatus.Items.Add("Completed");
            cmbStatus.SelectedItem = status;

            // Update Button
            Button btnUpdate = new Button();
            btnUpdate.Text = "Update Flight";
            btnUpdate.Location = new Point(120, 280);
            btnUpdate.Size = new Size(100, 35);
            btnUpdate.BackColor = Color.LightBlue;
            btnUpdate.Font = new Font("Arial", 9, FontStyle.Bold);
            btnUpdate.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtOrigin.Text) || string.IsNullOrWhiteSpace(txtDestination.Text))
                {
                    MessageBox.Show("Please fill all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    if (UpdateFlightInDatabase(flightID, txtOrigin.Text.Trim(), txtDestination.Text.Trim(),
                        dtpDeparture.Value, dtpArrival.Value, cmbStatus.SelectedItem.ToString()))
                    {
                        MessageBox.Show("Flight updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadFlightData(); // Refresh the grid
                        updateFlightForm.Close();
                    }
                    else
                    {
                        MessageBox.Show("Failed to update flight. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error updating flight: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };



            // Cancel Button
            Button btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Location = new Point(240, 280);
            btnCancel.Size = new Size(80, 35);
            btnCancel.BackColor = SystemColors.Control;
            btnCancel.Font = new Font("Arial", 9);
            btnCancel.Click += (s, e) => updateFlightForm.Close();

            // Add all controls to form
            updateFlightForm.Controls.Add(lblFlightID);
            updateFlightForm.Controls.Add(txtFlightID);
            updateFlightForm.Controls.Add(lblOrigin);
            updateFlightForm.Controls.Add(txtOrigin);
            updateFlightForm.Controls.Add(lblDestination);
            updateFlightForm.Controls.Add(txtDestination);
            updateFlightForm.Controls.Add(lblDeparture);
            updateFlightForm.Controls.Add(dtpDeparture);
            updateFlightForm.Controls.Add(lblArrival);
            updateFlightForm.Controls.Add(dtpArrival);
            updateFlightForm.Controls.Add(lblStatus);
            updateFlightForm.Controls.Add(cmbStatus);
            updateFlightForm.Controls.Add(btnUpdate);
            updateFlightForm.Controls.Add(btnCancel);

            updateFlightForm.ShowDialog(this);
        }

        private bool UpdateFlightInDatabase(string flightID, string origin, string destination, DateTime departureTime, DateTime arrivalTime, string status)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"UPDATE Flights 
                           SET Origin = @Origin, 
                               Destination = @Destination, 
                               DepartureTime = @DepartureTime, 
                               ArrivalTime = @ArrivalTime, 
                               Status = @Status 
                           WHERE FlightID = @FlightID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@FlightID", flightID);
                        command.Parameters.AddWithValue("@Origin", origin);
                        command.Parameters.AddWithValue("@Destination", destination);
                        command.Parameters.AddWithValue("@DepartureTime", departureTime);
                        command.Parameters.AddWithValue("@ArrivalTime", arrivalTime);
                        command.Parameters.AddWithValue("@Status", status);

                        int rowsAffected = command.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Database error while updating flight: {ex.Message}");
            }
        }

        private bool DeleteFlightFromDatabase(string flightID)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "DELETE FROM Flights WHERE FlightID = @FlightID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@FlightID", flightID);
                        int rowsAffected = command.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Database error while deleting flight: {ex.Message}");
            }
        }

        private bool AddFlightToDatabase(string flightID, string origin, string destination, DateTime departureTime, DateTime arrivalTime, string status)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "INSERT INTO Flights (FlightID, Origin, Destination, DepartureTime, ArrivalTime, Status) VALUES (@FlightID, @Origin, @Destination, @DepartureTime, @ArrivalTime, @Status)";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@FlightID", flightID);
                        command.Parameters.AddWithValue("@Origin", origin);
                        command.Parameters.AddWithValue("@Destination", destination);
                        command.Parameters.AddWithValue("@DepartureTime", departureTime);
                        command.Parameters.AddWithValue("@ArrivalTime", arrivalTime);
                        command.Parameters.AddWithValue("@Status", status);
                        int rowsAffected = command.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Database error while adding flight: {ex.Message}");
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            ShowAddFlightForm();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            ShowManageAdminsForm();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ShowAdminFeedbackForm();
        }
    }
}