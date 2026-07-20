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

namespace NewAddMembers
{
    public partial class NewAddMembersForm : Form
    {
        SqlConnection con = new SqlConnection(
           @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False"
       );
        public NewAddMembersForm()
        {
            InitializeComponent();
            btnAdd.Click += btnAdd_Click;
            btnClear.Click += btnClear_Click;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            NewMenuForm.NewMenuForm back = new NewMenuForm.NewMenuForm();
            back.Show();
            
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string fname = txtFName.Text.Trim();
            string lname = txtLName.Text.Trim();
            string phone = txtPNum.Text.Trim();
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(fname) || string.IsNullOrWhiteSpace(lname))
            {
                MessageBox.Show("First Name and Last Name are required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                con.Open();
                string query = "INSERT INTO Members (FirstName, LastName, Phone, Email) VALUES (@fn, @ln, @ph, @em)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@fn", fname);
                cmd.Parameters.AddWithValue("@ln", lname);
                cmd.Parameters.AddWithValue("@ph", phone);
                cmd.Parameters.AddWithValue("@em", email);

                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Member added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtFName.Text = "";
                txtLName.Text = "";
                txtPNum.Text = "";
                txtEmail.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding member: " + ex.Message);
            }
        }
    
        

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtFName.Text = "";
            txtLName.Text = "";
            txtPNum.Text = "";
            txtEmail.Text = "";
        }

        private void NewAddMembersForm_Load(object sender, EventArgs e)
        {

        }
    }
}
