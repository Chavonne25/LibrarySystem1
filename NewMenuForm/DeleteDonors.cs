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

namespace DeleteDonor
{
    public partial class DeleteDonorForm : Form
    {
        SqlConnection con = new SqlConnection(
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False");
        public DeleteDonorForm()
        {
            InitializeComponent();
        }

        private void LoadDonors()
        {
            try
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT DonorID, FirstName, LastName FROM Donors", con);
                DataTable dt = new DataTable();
                da.Fill(dt);

               
                viewData.DataSource = dt;

                cBoxDonors.DataSource = dt;
                cBoxDonors.DisplayMember = "DonorID";
                cBoxDonors.ValueMember = "DonorID";

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading donors: " + ex.Message);
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            LoadDonors();
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (cBoxDonors.SelectedValue == null)
            {
                MessageBox.Show("Please select a donor to delete.");
                return;
            }

            int donorId = Convert.ToInt32(cBoxDonors.SelectedValue);

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to delete donor ID {donorId}?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM Donors WHERE DonorID=@id", con);
                    cmd.Parameters.AddWithValue("@id", donorId);
                    int rows = cmd.ExecuteNonQuery();
                    con.Close();

                    if (rows > 0)
                    {
                        MessageBox.Show("Donor deleted successfully.");
                        LoadDonors();
                    }
                    else
                    {
                        MessageBox.Show("Donor not found.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting donor: " + ex.Message);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            cBoxDonors.SelectedIndex = -1;
            viewData.ClearSelection();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            NewMenuForm.NewMenuForm menu = new NewMenuForm.NewMenuForm(); 
            menu.Show();
        }
    }
}
