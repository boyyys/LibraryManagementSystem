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
    public partial class Uc_std : UserControl
    {
        string connStr;
        public static string kode_user;
        public static string username;
        public static string nama_user;
        public static string role;
        MySqlConnection conn;
        public Uc_std()
        {
            InitializeComponent();
            string connStr = "server=127.0.0.1;port=3306;user=root;password=;database=db_pengaduan;";
            conn = new MySqlConnection(connStr);
        }

        private void textBox1_MouseHover(object sender, EventArgs e)
        {
            if (txtpustaka_user.Text == "UserName")
            {
                txtpustaka_user.Text = "";
                txtpustaka_user.ForeColor = Color.Silver;
            }
        }

        private void textBox1_MouseLeave(object sender, EventArgs e)
        {
            if (txtpustaka_user.Text == "")
            {
                txtpustaka_user.Text = "UserName";
                txtpustaka_user.ForeColor = Color.Silver;
            }
        }

        private void textBox2_MouseHover(object sender, EventArgs e)
        {
            if (txtpustaka_pass.Text == "Password")
            {
                txtpustaka_pass.Text = "";
                txtpustaka_pass.ForeColor = Color.Silver;
            }
        }

        private void txtstd_pass_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_MouseLeave(object sender, EventArgs e)
        {
            if (txtpustaka_pass.Text == "")
            {
                txtpustaka_pass.Text = "Password";
                txtpustaka_pass.ForeColor = Color.Silver;
            }
        }

        private void Uc_std_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            {
                if (txtpustaka_user.Text == "" || txtpustaka_pass.Text == "")
                {
                    MessageBox.Show("Username atau Password tidak boleh kosong!",
                                    "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    conn.Open();

                    string query = "SELECT * FROM tbl_user WHERE username=@user AND pwd=@pass";
                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@user", txtpustaka_user.Text);
                    cmd.Parameters.AddWithValue("@pass", txtpustaka_pass.Text);

                    MySqlDataReader rd = cmd.ExecuteReader();

                    if (rd.Read())
                    {
                      
                        // Buka form Menu
                        Form2 form2 = new Form2();
                        form2.Show();
                        Form1 parentForm = this.FindForm() as Form1;
                        parentForm.Hide();     // sembunyikan dulu
                        

                    }
                    else
                    {
                        MessageBox.Show("Username atau Password salah!",
                                        "Gagal Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    rd.Close();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void txtstd_user_TextChanged(object sender, EventArgs e)
        {
            txtpustaka_user.ForeColor = Color.Black;
        }

        private void txtstd_pass_TextChanged_1(object sender, EventArgs e)
        {
            txtpustaka_pass.ForeColor = Color.Black;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox1_Paint(object sender, PaintEventArgs e)
        {
            GroupBox box = (GroupBox)sender;
            e.Graphics.Clear(this.BackColor);           // Hapus border default
            TextRenderer.DrawText(
                e.Graphics,
                box.Text,
                box.Font,
                new Point(10, 0),                        // posisi teks
                box.ForeColor);
        }

        private void groupBox2_Paint(object sender, PaintEventArgs e)
        {
            GroupBox box = (GroupBox)sender;
            e.Graphics.Clear(this.BackColor);           // Hapus border default
            TextRenderer.DrawText(
                e.Graphics,
                box.Text,
                box.Font,
                new Point(10, 0),                        // posisi teks
                box.ForeColor);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
