using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace AddBooks
{
    public partial class AddBookForm : Form
    {
        public AddBookForm()
        {
            InitializeComponent();
        }
        
        SqlDataAdapter adpt;
        SqlConnection conn;
        SqlCommand comm;
        DataSet ds;
        string str = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog = master; Integrated Security = True; Connect Timeout = 30; Encrypt=False;Trust Server Certificate=False;Application Intent = ReadWrite; Multi Subnet Failover=False";

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            conn = new SqlConnection(str);
            conn.Open();
            string sql = "INSERT INTO BOOK VALUES(@title,@genre,@publicationYear,@isbn)";
            comm = new SqlCommand(sql, conn);
            comm.Parameters.AddWithValue("@title", txtBoxTile.Text);
            comm.Parameters.AddWithValue("@genre", txtGenre.Text);
            comm.Parameters.AddWithValue("@publicationYear", txtYear.Text);
            comm.Parameters.AddWithValue("@isbn", txtISBN.Text);

            int rowsAffected = comm.ExecuteNonQuery(); 

            MessageBox.Show($"{rowsAffected} entry(s) have been added.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            conn.Close();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtBoxTile.Clear();
            txtGenre.Text = " ";
            txtISBN.Text = " ";
            txtYear.Text = " ";
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            NewMenuForm.NewMenuForm home = new NewMenuForm.NewMenuForm();
            home.Show();
            home.Hide();
        }

        private void AddBookForm_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnback_Click_1(object sender, EventArgs e)
        {

            this.Close();
                


        }
    }
}
