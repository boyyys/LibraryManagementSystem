using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    public partial class Uc_issueBook : UserControl
    {
        public Uc_issueBook()
        {
            InitializeComponent();
        }

        private void std_save_Paint(object sender, PaintEventArgs e)
        {

        }

        private void stdName_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void std_save_Click(object sender, EventArgs e)
        {
            string connStr = "server=127.0.0.1;port=3306;user=root;password=;database=db_pengaduan;";

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();

                string query = "INSERT INTO issue_book (student_id, student_name, book_name, author_name, issue_date) " +
                               "VALUES (@id, @name, @book, @author, @date)";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@name", stdName.Text);
                    cmd.Parameters.AddWithValue("@id", stdId.Text);
                    cmd.Parameters.AddWithValue("@book", stdBookName.Text);
                    cmd.Parameters.AddWithValue("@author", stdAuthorName.Text);
                    cmd.Parameters.AddWithValue("@date", dateTimePicker1.Value.ToString("yyyy-MM-dd"));

                    try
                    {
                        int rows = cmd.ExecuteNonQuery();

                        if (rows == 0)
                        {
                            MessageBox.Show("Query executed but NO DATA was inserted.\nCek nama tabel/kolom, foreign key, atau format date.");
                            return;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("SQL ERROR: " + ex.Message);
                        return;
                    }

                }
            }

            MessageBox.Show("Book Issued Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void stdId_TextChanged(object sender, EventArgs e)
        {

        }

        private void stdBookName_TextChanged(object sender, EventArgs e)
        {

        }

        private void stdAuthorName_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox5_Enter(object sender, EventArgs e)
        {

        }

        private void stdIssueDate_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
