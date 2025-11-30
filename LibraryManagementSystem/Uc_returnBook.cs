using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace LibraryManagementSystem
{
    public partial class Uc_returnBook : UserControl
    {
        string connStr;
        String username;

        public Uc_returnBook()
        {
            InitializeComponent();
        }

        private void Uc_returnBook_Load(object sender, EventArgs e)
        {

        }

        private void std_save_Click(object sender, EventArgs e)
        {
            string connStr = "server=127.0.0.1;port=3306;user=root;password=;database=db_pengaduan;";

            string studentID = stdID.Text.Trim();
            string bookName = stdSem.Text.Trim();
            string authorName = stdDept.Text.Trim();

            if (studentID == "" || bookName == "" || authorName == "")
            {
                MessageBox.Show("Please fill all fields before returning a book!",
                                "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                try
                {
                    conn.Open();

                    // Cek apakah buku pernah di-issue dan belum dikembalikan
                    string checkQuery = @"
                SELECT id FROM issue_book
                WHERE student_id = @id 
                AND book_name = @book 
                AND author_name = @auth 
                AND return_status = 'Pending'
                LIMIT 1";

                    int recordID = -1;

                    using (MySqlCommand cmd = new MySqlCommand(checkQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", studentID);
                        cmd.Parameters.AddWithValue("@book", bookName);
                        cmd.Parameters.AddWithValue("@auth", authorName);

                        object result = cmd.ExecuteScalar();

                        if (result != null)
                        {
                            recordID = Convert.ToInt32(result);
                        }
                    }

                    if (recordID == -1)
                    {
                        MessageBox.Show("No issued book found for this data OR the book is already returned.",
                                        "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    // Update status return
                    string updateQuery = "UPDATE issue_book SET return_status = 'Returned' WHERE id = @rid";

                    using (MySqlCommand cmd2 = new MySqlCommand(updateQuery, conn))
                    {
                        cmd2.Parameters.AddWithValue("@rid", recordID);
                        cmd2.ExecuteNonQuery();
                    }

                    MessageBox.Show("Book Returned Successfully!",
                                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Kosongkan field
                    stdID.Text = "";
                    stdSem.Text = "";
                    stdDept.Text = "";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message,
                                    "SQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void stdID_TextChanged(object sender, EventArgs e)
        {

        }

        private void stdSem_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void stdDept_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
