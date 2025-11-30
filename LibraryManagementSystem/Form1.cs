namespace LibraryManagementSystem
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();


            // Sembunyikan dulu saat aplikasi dibuka
            userControl11.Hide();
            uc_std1.Hide();
        }

        private void btn_std_Click(object sender, EventArgs e)
        {
            uc_std1.Show();
            uc_std1.BringToFront();
        }

        private void btn_admin_Click(object sender, EventArgs e)
        {


            userControl11.Show();
            userControl11.BringToFront();
        }


        private void userControl11_Load(object sender, EventArgs e)
        {

        }

        private void btn_std_MouseLeave(object sender, EventArgs e)
        {

        }
        private void Form1_Load_1(object sender, EventArgs e)
        {
            userControl11.Hide();
            uc_std1.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void uc_std1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox1_MouseEnter(object sender, EventArgs e)
        {
            pictureBox1.BackColor = Color.FromArgb(60, 255, 255, 255);
            pictureBox1.Size = new Size(32, 32);
        }

        private void pictureBox1_MouseLeave(object sender, EventArgs e)
        {
            pictureBox1.BackColor = Color.Transparent;
            
        }
    }
}
