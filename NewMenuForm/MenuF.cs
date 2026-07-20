using NewAddDonations;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;





namespace NewMenuForm
{
    public partial class NewMenuForm : Form
    {
        public NewMenuForm()
        {
            InitializeComponent();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to exit?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void addBookToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddBooks.AddBookForm addBookForm = new AddBooks.AddBookForm();

            addBookForm.Show();
         
        }

        private void viewBooksToolStripMenuItem_Click(object sender, EventArgs e)
        {
            View_Books.ViewBooksForm view = new View_Books.ViewBooksForm();
            view.Show();
            
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            NewAddMembers.NewAddMembersForm add = new NewAddMembers.NewAddMembersForm();
            add.Show();
            
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            NewViewMembers.ViewMembersForm viewM = new NewViewMembers.ViewMembersForm();
            viewM.Show();
        }

        private void addAuthorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Dashboard.AddAuthor author = new Dashboard.AddAuthor();
            author.Show();
        }

        private void viewAuthorsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NewViewAuthors.frmViewAuthors view = new NewViewAuthors.frmViewAuthors();
            view.Show();
        }

        private void addDonorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Add_Donor.AddDonorForm dview = new Add_Donor.AddDonorForm();
            dview.Show();

        }

        private void addDonationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddDonationsForm ad = new AddDonationsForm();
            ad.Show();
        }

        private void viewDonorsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ViewDonors.ViewDonorsForm donarform = new ViewDonors.ViewDonorsForm();
            donarform.Show();
        }

        private void viewDonationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Dashboard.viewDonations vd = new Dashboard.viewDonations();
            vd.Show();
        }

        private void takeOutBookToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Take_out_books.TakeOutBookForm tkb = new Take_out_books.TakeOutBookForm();
            tkb.Show();
            
        }

        private void returnBookToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Return_Books.ReturnBookForm rBook = new Return_Books.ReturnBookForm();
            rBook.Show();
        }

        private void reportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NewViewReports.ReportsForm report = new NewViewReports.ReportsForm();
            report.Show();
        }

        private void helpToolStripMenuItem_Click(object sender, EventArgs e)
        {

           
            string resourceName = "NewMenuForm.Resources.UserManual.pdf";

            
            using (var stream = GetType().Assembly.GetManifestResourceStream(resourceName))
            {
                if (stream != null)
                {
                    
                    string tempFilePath = Path.Combine(Path.GetTempPath(), "UserManual.pdf");
                    using (var fileStream = new FileStream(tempFilePath, FileMode.Create, FileAccess.Write))
                    {
                        stream.CopyTo(fileStream);
                    }

                    System.Diagnostics.Process.Start(tempFilePath);
                }
                else
                {
                    MessageBox.Show("Help document not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void booksToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
