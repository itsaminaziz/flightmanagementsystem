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
    public partial class AdminFeedback : Form
    {
        // Replace with your actual connection string
        private string connectionString = "Data Source=AMINS💻;Initial Catalog=FMS;Integrated Security=True";

        public AdminFeedback()
        {
            InitializeComponent();
            SetupDataGridView();
            LoadFeedbackData();
        }

        private void SetupDataGridView()
        {
            // Clear existing columns
            dataGridView1.Columns.Clear();

            // Set DataGridView properties
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = false;
            dataGridView1.RowHeadersVisible = false;

            // Add columns manually
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                HeaderText = "ID",
                DataPropertyName = "Id",
                Width = 50,
                ReadOnly = true
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "FirstName",
                HeaderText = "First Name",
                DataPropertyName = "FirstName",
                Width = 100,
                ReadOnly = true
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "LastName",
                HeaderText = "Last Name",
                DataPropertyName = "LastName",
                Width = 100,
                ReadOnly = true
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Contact",
                HeaderText = "Contact",
                DataPropertyName = "Contact",
                Width = 120,
                ReadOnly = true
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Age",
                HeaderText = "Age",
                DataPropertyName = "Age",
                Width = 60,
                ReadOnly = true
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Gmail",
                HeaderText = "Email",
                DataPropertyName = "Gmail",
                Width = 150,
                ReadOnly = true
            });

            // FeedbackText column with truncated display
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "FeedbackText",
                HeaderText = "Feedback Text (Click to Expand)",
                DataPropertyName = "FeedbackTextTruncated",
                Width = 200,
                ReadOnly = true
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CreatedDate",
                HeaderText = "Created Date",
                DataPropertyName = "CreatedDate",
                Width = 120,
                ReadOnly = true
            });

            // Add Delete button column
            DataGridViewButtonColumn deleteButtonColumn = new DataGridViewButtonColumn
            {
                Name = "Delete",
                HeaderText = "Action",
                Text = "Delete",
                UseColumnTextForButtonValue = true,
                Width = 80
            };
            dataGridView1.Columns.Add(deleteButtonColumn);

            // Add hidden column for full feedback text
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "FeedbackTextFull",
                DataPropertyName = "FeedbackText",
                Visible = false
            });
        }

        private void LoadFeedbackData()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT Id, FirstName, LastName, Contact, Age, Gmail, FeedbackText, CreatedDate FROM Feedback ORDER BY CreatedDate DESC";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            DataTable dataTable = new DataTable();
                            adapter.Fill(dataTable);

                            // Add truncated feedback text column
                            dataTable.Columns.Add("FeedbackTextTruncated", typeof(string));

                            foreach (DataRow row in dataTable.Rows)
                            {
                                string fullText = row["FeedbackText"].ToString();
                                string truncatedText = fullText.Length > 50 ? fullText.Substring(0, 50) + "..." : fullText;
                                row["FeedbackTextTruncated"] = truncatedText;
                            }

                            dataGridView1.DataSource = dataTable;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading feedback data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Check if the click is on a valid row and not on header
            if (e.RowIndex >= 0)
            {
                // Handle Delete button click
                if (e.ColumnIndex == dataGridView1.Columns["Delete"].Index)
                {
                    DeleteFeedback(e.RowIndex);
                }
                // Handle FeedbackText column click to expand
                else if (e.ColumnIndex == dataGridView1.Columns["FeedbackText"].Index)
                {
                    ShowFullFeedbackText(e.RowIndex);
                }
            }
        }

        private void DeleteFeedback(int rowIndex)
        {
            try
            {
                // Get the ID of the selected row
                int feedbackId = Convert.ToInt32(dataGridView1.Rows[rowIndex].Cells["Id"].Value);

                // Confirm deletion
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this feedback?",
                    "Confirm Deletion",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        string deleteQuery = "DELETE FROM Feedback WHERE Id = @Id";

                        using (SqlCommand command = new SqlCommand(deleteQuery, connection))
                        {
                            command.Parameters.AddWithValue("@Id", feedbackId);
                            int rowsAffected = command.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Feedback deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadFeedbackData(); // Refresh the data
                            }
                            else
                            {
                                MessageBox.Show("Failed to delete feedback.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting feedback: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowFullFeedbackText(int rowIndex)
        {
            try
            {
                // Get the full feedback text from the hidden column
                string fullFeedbackText = dataGridView1.Rows[rowIndex].Cells["FeedbackTextFull"].Value?.ToString() ?? "";
                string firstName = dataGridView1.Rows[rowIndex].Cells["FirstName"].Value?.ToString() ?? "";
                string lastName = dataGridView1.Rows[rowIndex].Cells["LastName"].Value?.ToString() ?? "";

                // Create and show a form to display the full feedback text
                Form feedbackForm = new Form
                {
                    Text = $"Feedback from {firstName} {lastName}",
                    Size = new Size(500, 400),
                    StartPosition = FormStartPosition.CenterParent,
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    MaximizeBox = false,
                    MinimizeBox = false
                };

                RichTextBox textBox = new RichTextBox
                {
                    Text = fullFeedbackText,
                    ReadOnly = true,
                    Dock = DockStyle.Fill,
                    Font = new Font("Arial", 10),
                    BackColor = Color.White,
                    ScrollBars = RichTextBoxScrollBars.Vertical
                };

                Button closeButton = new Button
                {
                    Text = "Close",
                    Size = new Size(75, 30),
                    Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                    Location = new Point(feedbackForm.Width - 95, feedbackForm.Height - 70)
                };

                closeButton.Click += (s, e) => feedbackForm.Close();

                feedbackForm.Controls.Add(textBox);
                feedbackForm.Controls.Add(closeButton);
                feedbackForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error displaying feedback: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Method to refresh data (you can call this from other methods if needed)
        public void RefreshData()
        {
            LoadFeedbackData();
        }

        // Override the form load event to ensure data is loaded
        private void AdminFeedback_Load(object sender, EventArgs e)
        {
            LoadFeedbackData();
        }
    }
}