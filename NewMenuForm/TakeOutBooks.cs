using NewMenuForm;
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

namespace Take_out_books
{
    public partial class TakeOutBookForm : Form
    {
        private string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False";
        private int selectedBookID = -1;
        public TakeOutBookForm()
        {
            InitializeComponent();

            btnSearch.Click += btnSearch_Click;
            btnClear.Click += btnClear_Click;
            btnSelectBook.Click += btnSelectBook_Click;
            btnConfirm.Click += btnConfirm_Click;
            btnCancel.Click += btnCancel_Click;
            btnMenu.Click += btnMenu_Click;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string bookName = txtSearch.Text.Trim();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT BookID, BookTitle, AuthorName, CopiesAvailable FROM Books WHERE BookTitle LIKE @BookTitle";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    da.SelectCommand.Parameters.AddWithValue("@BookTitle", "%" + bookName + "%");

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    viewData.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error fetching books: " + ex.Message);
                }

            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            viewData.DataSource = null;
            selectedBookID = -1;
        }

        private void btnSelectBook_Click(object sender, EventArgs e)
        {
            if (viewData.CurrentRow != null)
            {
                selectedBookID = Convert.ToInt32(viewData.CurrentRow.Cells["BookID"].Value);
                MessageBox.Show("Selected Book ID: " + selectedBookID);
            }
            else
            {
                MessageBox.Show("Please select a book from the list.");
            }
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (selectedBookID == -1)
            {
                MessageBox.Show("No book selected.");
                return;
            }

            DateTime selectedDate = dateSelect.Value;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "INSERT INTO Loans (BookID, LoanDate) VALUES (@BookID, @LoanDate)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@BookID", selectedBookID);
                    cmd.Parameters.AddWithValue("@LoanDate", selectedDate);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Book successfully taken out!");
                    btnClear_Click(sender, e);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error taking out book: " + ex.Message);
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            selectedBookID = -1;
            dateSelect.Value = DateTime.Now;
            MessageBox.Show("Selection cancelled.");
        }
    }
}
