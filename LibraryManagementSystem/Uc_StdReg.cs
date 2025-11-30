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
            std_save.ForeColor = Color.Black;

            string stdData = stdName.Text + "," + stdId.Text + "," + stdDept.Text + stdDept.Text + "," + stdContact.Text;
            StreamWriter stdDetail = new StreamWriter("StudentRec.txt", append: true);
            stdDetail.WriteLine(stdData);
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
