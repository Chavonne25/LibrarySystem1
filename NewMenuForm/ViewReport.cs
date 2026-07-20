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

namespace NewViewReports
{
    public partial class ReportsForm : Form
    {
        private string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False";
        public ReportsForm()
        {
            InitializeComponent();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string selectedReport = comboBox1.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selectedReport))
            {
                MessageBox.Show("Please select a report.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "";

                    switch (selectedReport)
                    {
                        case "Most Popular Book":
                            query = @"
                                SELECT TOP 10 b.BookTitle, COUNT(l.LoanID) AS TimesLoaned
                                FROM Loans l
                                INNER JOIN Books b ON l.BookID = b.BookID
                                GROUP BY b.BookTitle
                                ORDER BY TimesLoaned DESC";
                            break;

                        case "Total Donation":
                            query = @"
                                SELECT d.DonorID, SUM(d.Amount) AS TotalDonation
                                FROM Donations d
                                GROUP BY d.DonorID";
                            break;

                        case "Books Taken Out per Time Period":
                            query = @"
                                SELECT b.BookTitle, COUNT(l.LoanID) AS TimesLoaned
                                FROM Loans l
                                INNER JOIN Books b ON l.BookID = b.BookID
                                WHERE l.LoanDate BETWEEN @StartDate AND @EndDate
                                GROUP BY b.BookTitle";
                            break;

                        case "List of Books Overdue per Time Period":
                            query = @"
                                SELECT b.BookTitle, l.DueDate, l.MemberID
                                FROM Loans l
                                INNER JOIN Books b ON l.BookID = b.BookID
                                WHERE l.DueDate < GETDATE()";
                            break;

                        default:
                            MessageBox.Show("Report not found.");
                            return;
                    }

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);

                    if (selectedReport == "Books Taken Out per Time Period")
                    {
                        da.SelectCommand.Parameters.AddWithValue("@StartDate", DateTime.Now.AddMonths(-1));
                        da.SelectCommand.Parameters.AddWithValue("@EndDate", DateTime.Now);
                    }

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading report: " + ex.Message);
                }
            }
        }

        private void frmViewReports_Load(object sender, EventArgs e)
        {
            InitializeComponent();
            btnSearch.Click += btnSearch_Click;
            btnRefresh.Click += btnRefresh_Click;
            btnBack.Click += btnBack_Click;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            comboBox1.SelectedIndex = -1;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {

            this.Close();
        }
    }
}
