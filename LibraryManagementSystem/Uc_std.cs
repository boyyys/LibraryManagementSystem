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
    public partial class Uc_std : UserControl
    {
        public Uc_std()
        {
            InitializeComponent();
        }

        private void textBox1_MouseHover(object sender, EventArgs e)
        {
            if (txtstd_user.Text == "UserName")
            {
                txtstd_user.Text = "";
                txtstd_user.ForeColor = Color.Silver;
            }
        }

        private void textBox1_MouseLeave(object sender, EventArgs e)
        {
            if (txtstd_user.Text == "")
            {
                txtstd_user.Text = "UserName";
                txtstd_user.ForeColor = Color.Silver;
            }
        }

        private void textBox2_MouseHover(object sender, EventArgs e)
        {
            if (txtstd_pass.Text == "Password")
            {
                txtstd_pass.Text = "";
                txtstd_pass.ForeColor = Color.Silver;
            }
        }

        private void txtstd_pass_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_MouseLeave(object sender, EventArgs e)
        {
            if (txtstd_pass.Text == "")
            {
                txtstd_pass.Text = "Password";
                txtstd_pass.ForeColor = Color.Silver;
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
            this.Hide();
            if (txtstd_user.Text == "Student" && txtstd_pass.Text == "Student")
            {
                Form2 f = new Form2();
                f.Show();
            }
            else
            {
                MessageBox.Show("Invalid Username or Password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtstd_user_TextChanged(object sender, EventArgs e)
        {
            txtstd_user.ForeColor = Color.Black;
        }

        private void txtstd_pass_TextChanged_1(object sender, EventArgs e)
        {
            txtstd_pass.ForeColor = Color.Black;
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
    }
}
