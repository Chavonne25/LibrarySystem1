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

namespace NewAddDonations
{
    public partial class AddDonationsForm : Form
    {
        public AddDonationsForm()
        {
            InitializeComponent();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtDonorID.Text = "";
            txtAmount.Text = "";
            txtBookID.Text = "";
            dateTimePicker1.Value = DateTime.Now;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
           
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string donorID = txtDonorID.Text.Trim();
            string amountText = txtAmount.Text.Trim();
            string bookID = txtBookID.Text.Trim();
            DateTime dateReceived = dateTimePicker1.Value;

            // Simple validation
            if (string.IsNullOrEmpty(donorID) || string.IsNullOrEmpty(amountText) || string.IsNullOrEmpty(bookID))
            {
                MessageBox.Show("Please fill in all fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(amountText, out decimal amount))
            {
                MessageBox.Show("Amount must be a valid number.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            InsertDonation(donorID, amount, bookID, dateReceived);

            MessageBox.Show("Donation added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Clear fields manually
            txtDonorID.Text = "";
            txtAmount.Text = "";
            txtBookID.Text = "";
            dateTimePicker1.Value = DateTime.Now;
        }

        private void InsertDonation(string donorID, decimal amount, string bookID, DateTime dateReceived)
        {
            // Replace with your actual connection string
            string connectionString = @"Server=YOUR_SERVER_NAME;Database=YOUR_DATABASE_NAME;Trusted_Connection=True;";

            string query = "INSERT INTO Donations (DonorID, Amount, BookID, DateReceived) VALUES (@DonorID, @Amount, @BookID, @DateReceived)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@DonorID", donorID);
                        cmd.Parameters.AddWithValue("@Amount", amount);
                        cmd.Parameters.AddWithValue("@BookID", bookID);
                        cmd.Parameters.AddWithValue("@DateReceived", dateReceived);

                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error inserting donation: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        }
}
