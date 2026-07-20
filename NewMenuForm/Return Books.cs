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
using System.Data.SqlClient;

namespace Return_Books
{
    public partial class ReturnBookForm : Form
    {
        public ReturnBookForm()
        {
            InitializeComponent();
        }

        SqlDataAdapter adpt;
        SqlConnection conn;
        SqlCommand comm;
        DataSet ds;
        string str = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False";


        private void btnClear_Click(object sender, EventArgs e)
        {
            txtBoxSearch.Text = " ";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                conn = new SqlConnection(str);
                conn.Open();
                string sql = "SELECT * FROM BOOK";
                comm = new SqlCommand(sql, conn);
                ds = new DataSet();
                adpt = new SqlDataAdapter(comm);
                adpt.Fill(ds, "Sourcetable");
                displayBooks.DataMember = "Sourcetable";
                displayBooks.DataSource = ds;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
            




        }
        public void SearchBooks(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                MessageBox.Show("Please enter a search term.");
                return;
            }


            try
            {
                conn = new SqlConnection(str);
                conn.Open();

                string sql = "SELECT * FROM BOOK WHERE title LIKE @searchTerm OR genre LIKE @searchTerm";
                comm = new SqlCommand(sql, conn);
                comm.Parameters.AddWithValue("@searchTerm", "%" + searchTerm + "%");

                ds = new DataSet();
                adpt = new SqlDataAdapter(comm);

                adpt.Fill(ds, "Sourcetable");
                displayBooks.DataSource = ds;
                displayBooks.DataMember = "Sourcetable";
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"SQL Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
            finally
            {
                conn.Close();
            }
           
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SearchBooks(txtBoxSearch.Text);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {

            this.Close();
        }

        private void btnReturnBooks_Click(object sender, EventArgs e)
        {
            DateTime selectedDate = selectDate.Value;
            string date = selectedDate.ToString("yyyy-MM-dd");

            DialogResult result = MessageBox.Show($"You have selected the date: {date}", "Date Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);

           
            if (result == DialogResult.OK)
            {
                
                MessageBox.Show("Book has been returned successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }


        }
    }
}

