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
    public partial class Uc_StatusCheck : UserControl
    {
        public Uc_StatusCheck()
        {
            InitializeComponent();
        }

        private void Uc_StatusCheck_Load(object sender, EventArgs e)
        {

        }

        private void std_save_Click(object sender, EventArgs e)
        {
            string connStr = "server=127.0.0.1;port=3306;user=root;password=;database=db_pengaduan;";

            // Pastikan user memasukkan ID
            if (string.IsNullOrWhiteSpace(stdID.Text))
            {
                MessageBox.Show("Masukkan Student ID terlebih dahulu!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Reset fields terlebih dahulu (opsional)
            SafeSet(stdName, "");
            SafeSet(stdSem, "");
            SafeSet(stdDept, "");
            SafeSet(stdContact, "");

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();

                    string query = @"
                SELECT student_name, book_name, author_name, issue_date, return_status
                FROM issue_book
                WHERE student_id = @id
                ORDER BY id DESC
                LIMIT 1
            ";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", stdID.Text.Trim());

                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                // Cek apakah kolom ada dan bukan DBNull sebelum mengakses
                                if (HasColumn(dr, "student_name") && !dr.IsDBNull(dr.GetOrdinal("student_name")))
                                    SafeSet(stdName, dr.GetString(dr.GetOrdinal("student_name")));
                                else
                                    SafeSet(stdName, "");

                                if (HasColumn(dr, "book_name") && !dr.IsDBNull(dr.GetOrdinal("book_name")))
                                    SafeSet(stdSem, dr.GetString(dr.GetOrdinal("book_name")));
                                else
                                    SafeSet(stdSem, "");

                                if (HasColumn(dr, "author_name") && !dr.IsDBNull(dr.GetOrdinal("author_name")))
                                    SafeSet(stdDept, dr.GetString(dr.GetOrdinal("author_name")));
                                else
                                    SafeSet(stdDept, "");

                                if (HasColumn(dr, "issue_date") && !dr.IsDBNull(dr.GetOrdinal("issue_date")))
                                {
                                    DateTime dt = dr.GetDateTime(dr.GetOrdinal("issue_date"));
                                    SafeSet(stdContact, dt.ToString("yyyy-MM-dd"));
                                }
                                else
                                    SafeSet(stdContact, "");

                                // contoh: tampilkan status pengembalian jika ada (opsional)
                                if (HasColumn(dr, "return_status") && !dr.IsDBNull(dr.GetOrdinal("return_status")))
                                {
                                    string status = dr.GetString(dr.GetOrdinal("return_status"));
                                    // misal ada label: lblReturnStatus
                                    if (this.Controls.ContainsKey("lblReturnStatus"))
                                    {
                                        var ctl = this.Controls["lblReturnStatus"] as Label;
                                        if (ctl != null) ctl.Text = status;
                                    }
                                }
                            }
                            else
                            {
                                MessageBox.Show("No record found for this Student ID!", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }
                }
            }
            catch (MySqlException mex)
            {
                MessageBox.Show("Database error: " + mex.Message, "SQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void SafeSet(Control ctl, string text)
        {
            if (ctl == null) return;
            // Jika TextBox atau MaskedTextBox
            if (ctl is TextBoxBase tb) tb.Text = text ?? "";
            else ctl.Text = text ?? "";
        }

        // Helper: cek apakah reader mengandung kolom tertentu
        private bool HasColumn(IDataRecord reader, string columnName)
        {
            try
            {
                return reader.GetOrdinal(columnName) >= 0;
            }
            catch (IndexOutOfRangeException)
            {
                return false;
            }
        }
        private void stdID_TextChanged(object sender, EventArgs e)
        {

        }

        private void stdSem_TextChanged(object sender, EventArgs e)
        {

        }

        private void stdDept_TextChanged(object sender, EventArgs e)
        {

        }

        private void stdName_TextChanged(object sender, EventArgs e)
        {

        }

        private void stdContact_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
