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
    public partial class Uc_StdReg : UserControl
    {
        public Uc_StdReg()
        {
            InitializeComponent();

        }

        private void Uc_StdReg_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void std_save_Click(object sender, EventArgs e)
        {
            string connStr = "server=127.0.0.1;port=3306;user=root;password=;database=db_pengaduan;";
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = "INSERT INTO students (student_name, student_id, semester, department, contact_no) " +
                               "VALUES (@name, @id, @sem, @dept, @contact)";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@name", stdName.Text);
                    cmd.Parameters.AddWithValue("@id", stdId.Text);
                    cmd.Parameters.AddWithValue("@sem", stdSem.Text);
                    cmd.Parameters.AddWithValue("@dept", stdDept.Text);
                    cmd.Parameters.AddWithValue("@contact", stdContact.Text);

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Student Registered Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        private void stdSem_TextChanged(object sender, EventArgs e)
        {

        }

        private void stdDept_TextChanged(object sender, EventArgs e)
        {
                        
        }

        private void stdContact_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }
    }
}
