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
    public partial class UserControl1 : UserControl
    {
        public UserControl1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            txtadmin_user.ForeColor = Color.Black;
        }

        private void UserControl1_Load(object sender, EventArgs e)
        {
            BackColor = Color.Black;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btn_adminLogin_Click(object sender, EventArgs e)
        {
            this.Hide();
            if (txtadmin_user.Text == "Student" && txtadmin_pass.Text == "Student")
            {
                Form2 ff = new Form2();
                ff.Show();
            }
            else
            {
                MessageBox.Show("Invalid Username or Password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBox1_MouseHover(object sender, EventArgs e)
        {
            if (txtadmin_user.Text == "UserName")
            {
                txtadmin_user.Text = "";
                txtadmin_user.ForeColor = Color.Silver;
            }
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            txtadmin_pass.ForeColor = Color.Black;
        }

        private void textBox2_MouseHover(object sender, EventArgs e)
        {
            if (txtadmin_pass.Text == "Password")
            {
                txtadmin_pass.Text = "";
                txtadmin_pass.ForeColor = Color.Silver;
            }
        }

        private void textBox2_MouseLeave(object sender, EventArgs e)
        {
            if (txtadmin_pass.Text == "")
            {
                txtadmin_pass.Text = "Passwword";
                txtadmin_pass.ForeColor = Color.Silver;
            }
        }

        private void textBox1_MouseLeave(object sender, EventArgs e)
        {
            if (txtadmin_user.Text == "")
            {
                txtadmin_user.Text = "UserName";
                txtadmin_user.ForeColor = Color.Silver;
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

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
    }
}
