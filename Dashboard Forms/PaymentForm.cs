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
    public partial class PaymentForm : Form
    {
        private string connectionString = "Server=AMINS💻;Database=FMS;Trusted_Connection=true;";

        public event EventHandler PaymentCompleted;

        public PaymentForm()
        {
            InitializeComponent();
        }

        public PaymentForm(string firstName, string lastName, string cnic, string flightId, string seatNumber)
        {
            InitializeComponent();
            PreFillForm(firstName, lastName, cnic, flightId, seatNumber);
        }

        private void PreFillForm(string firstName, string lastName, string cnic, string flightId, string seatNumber)
        {
            try
            {
                textBox1.Text = firstName;
                textBox2.Text = lastName;
                textBox4.Text = cnic;
                textBox6.Text = flightId;
                textBox7.Text = seatNumber;

                textBox1.ReadOnly = true;
                textBox2.ReadOnly = true;
                textBox4.ReadOnly = true;
                textBox6.ReadOnly = true;
                textBox7.ReadOnly = true;

                Color readOnlyColor = Color.LightGray;
                textBox1.BackColor = readOnlyColor;
                textBox2.BackColor = readOnlyColor;
                textBox4.BackColor = readOnlyColor;
                textBox6.BackColor = readOnlyColor;
                textBox7.BackColor = readOnlyColor;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error pre-filling form: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PaymentForm_Load(object sender, EventArgs e)
        {
            numericUpDown1.Maximum = 3;
            numericUpDown1.Minimum = 1;
            numericUpDown1.Value = 1;
            InitializeComboBoxes();
        }

        private void InitializeComboBoxes()
        {
            if (comboBox1.Items.Count == 0)
            {
                comboBox1.Items.AddRange(new string[] { "Credit Card", "Debit Card", "PayPal", "Bank Transfer" });
            }

            if (comboBox2.Items.Count == 0)
            {
                comboBox2.Items.AddRange(new string[] { "Visa", "MasterCard", "American Express", "Discover" });
            }
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateInputs())
                    return;

                var flightDetails = await GetFlightDetails(textBox6.Text);
                if (flightDetails == null)
                {
                    MessageBox.Show("Flight not found. Please check the Flight ID.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                decimal amount = (decimal)numericUpDown1.Value * 50;
                ShowConfirmationPopup(flightDetails.Origin, flightDetails.Destination, amount);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInputs()
        {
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
                MessageBox.Show("Please enter CNIC.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox4.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBox6.Text))
            {
                MessageBox.Show("Please enter Flight ID.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox6.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBox7.Text))
            {
                MessageBox.Show("Please enter Seat Number.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox7.Focus();
                return false;
            }

            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Please select Payment Method.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBox1.Focus();
                return false;
            }

            if (comboBox2.SelectedItem == null)
            {
                MessageBox.Show("Please select Card Type.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBox2.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Please enter Card Number.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox3.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBox5.Text))
            {
                MessageBox.Show("Please enter Security Code.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox5.Focus();
                return false;
            }

            if (numericUpDown1.Value > 3)
            {
                MessageBox.Show("Maximum 3 seats can be selected at a time.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numericUpDown1.Focus();
                return false;
            }

            return true;
        }

        private async Task<FlightInfo> GetFlightDetails(string flightId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string query = "SELECT Origin, Destination FROM Flights WHERE FlightID = @FlightID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@FlightID", flightId);

                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new FlightInfo
                                {
                                    Origin = reader["Origin"].ToString(),
                                    Destination = reader["Destination"].ToString()
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error retrieving flight details: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return null;
        }

        private void ShowConfirmationPopup(string origin, string destination, decimal amount)
        {
            Form confirmationForm = new Form
            {
                Text = "Payment Confirmation",
                Size = new Size(400, 250),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            Label lblOrigin = new Label
            {
                Text = $"Origin: {origin}",
                Location = new Point(20, 20),
                Size = new Size(350, 20),
                Font = new Font("Arial", 10)
            };

            Label lblDestination = new Label
            {
                Text = $"Destination: {destination}",
                Location = new Point(20, 50),
                Size = new Size(350, 20),
                Font = new Font("Arial", 10)
            };

            Label lblAmount = new Label
            {
                Text = $"Amount: ${amount:F2}",
                Location = new Point(20, 80),
                Size = new Size(350, 20),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };

            Button btnConfirmPay = new Button
            {
                Text = "Confirm and Pay",
                Location = new Point(140, 120),
                Size = new Size(120, 50),
                BackColor = Color.Green,
                ForeColor = Color.White,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };

            btnConfirmPay.Click += async (s, e) =>
            {
                confirmationForm.Close();
                await ProcessPayment(amount);
            };

            confirmationForm.Controls.AddRange(new Control[] { lblOrigin, lblDestination, lblAmount, btnConfirmPay });
            confirmationForm.ShowDialog(this);
        }

        private async Task ProcessPayment(decimal amount)
        {
            Form processingForm = new Form
            {
                Text = "Processing Payment",
                Size = new Size(300, 120),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.None,
                BackColor = Color.LightBlue
            };

            Label lblProcessing = new Label
            {
                Text = "We are verifying your payment...",
                Location = new Point(20, 40),
                Size = new Size(260, 20),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };

            processingForm.Controls.Add(lblProcessing);
            processingForm.Show();

            await Task.Delay(2000);
            processingForm.Close();

            bool paymentSaved = await SavePaymentToDatabase(amount);

            if (paymentSaved)
            {
                MessageBox.Show("Payment processed successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                await UpdateBookingStatus();
                OnPaymentCompleted();
                ClearForm();
            }
            else
            {
                MessageBox.Show("Failed to process payment. Please try again.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OnPaymentCompleted()
        {
            PaymentCompleted?.Invoke(this, EventArgs.Empty);
        }

        private async Task UpdateBookingStatus()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string query = @"UPDATE Booking 
                                   SET Status = 'Paid' 
                                   WHERE FirstName = @FirstName 
                                   AND LastName = @LastName 
                                   AND CNIC = @CNIC 
                                   AND FlightID = @FlightID 
                                   AND SeatNumber = @SeatNumber";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@FirstName", textBox1.Text.Trim());
                        command.Parameters.AddWithValue("@LastName", textBox2.Text.Trim());
                        command.Parameters.AddWithValue("@CNIC", textBox4.Text.Trim());
                        command.Parameters.AddWithValue("@FlightID", textBox6.Text.Trim());
                        command.Parameters.AddWithValue("@SeatNumber", textBox7.Text.Trim());

                        await command.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating booking status: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async Task<bool> SavePaymentToDatabase(decimal amount)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string query = @"INSERT INTO Payment 
                                   (FirstName, LastName, CNIC, FlightID, Seats, SeatNumber, 
                                    PaymentMethod, CardType, CardNumber, SecurityCode, Amount) 
                                   VALUES 
                                   (@FirstName, @LastName, @CNIC, @FlightID, @Seats, @SeatNumber, 
                                    @PaymentMethod, @CardType, @CardNumber, @SecurityCode, @Amount)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@FirstName", textBox1.Text.Trim());
                        command.Parameters.AddWithValue("@LastName", textBox2.Text.Trim());
                        command.Parameters.AddWithValue("@CNIC", textBox4.Text.Trim());
                        command.Parameters.AddWithValue("@FlightID", textBox6.Text.Trim());
                        command.Parameters.AddWithValue("@Seats", (int)numericUpDown1.Value);
                        command.Parameters.AddWithValue("@SeatNumber", textBox7.Text.Trim());
                        command.Parameters.AddWithValue("@PaymentMethod", comboBox1.SelectedItem.ToString());
                        command.Parameters.AddWithValue("@CardType", comboBox2.SelectedItem.ToString());
                        command.Parameters.AddWithValue("@CardNumber", textBox3.Text.Trim());
                        command.Parameters.AddWithValue("@SecurityCode", textBox5.Text.Trim());
                        command.Parameters.AddWithValue("@Amount", amount);

                        int rowsAffected = await command.ExecuteNonQueryAsync();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void ClearForm()
        {
            textBox3.Clear();
            textBox5.Clear();
            numericUpDown1.Value = 1;
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
        }

        public class FlightInfo
        {
            public string Origin { get; set; }
            public string Destination { get; set; }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}