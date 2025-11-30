namespace LibraryManagementSystem
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            panel1 = new Panel();
            label1 = new Label();
            uc_StatusCheck1 = new Uc_StatusCheck();
            uc_returnBook1 = new Uc_returnBook();
            uc_StdReg1 = new Uc_StdReg();
            uc_issueBook1 = new Uc_issueBook();
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            btn_stdReg = new Button();
            label2 = new Label();
            button5 = new Button();
            btn_returnBook = new Button();
            btn_checkStatus = new Button();
            btn_issueBook = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(64, 64, 64);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(184, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1080, 98);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(252, 246, 217);
            label1.Location = new Point(417, 28);
            label1.Name = "label1";
            label1.Size = new Size(271, 41);
            label1.TabIndex = 0;
            label1.Text = "Peminjaman Buku";
            label1.Click += label1_Click;
            // 
            // uc_StatusCheck1
            // 
            uc_StatusCheck1.BackColor = Color.FromArgb(64, 64, 64);
            uc_StatusCheck1.Dock = DockStyle.Fill;
            uc_StatusCheck1.Location = new Point(0, 0);
            uc_StatusCheck1.Name = "uc_StatusCheck1";
            uc_StatusCheck1.Size = new Size(1263, 665);
            uc_StatusCheck1.TabIndex = 4;
            // 
            // uc_returnBook1
            // 
            uc_returnBook1.BackColor = Color.FromArgb(64, 64, 64);
            uc_returnBook1.Dock = DockStyle.Fill;
            uc_returnBook1.Location = new Point(211, 0);
            uc_returnBook1.Name = "uc_returnBook1";
            uc_returnBook1.Size = new Size(1052, 665);
            uc_returnBook1.TabIndex = 5;
            uc_returnBook1.Load += uc_returnBook1_Load;
            // 
            // uc_StdReg1
            // 
            uc_StdReg1.BackColor = Color.FromArgb(64, 64, 64);
            uc_StdReg1.Dock = DockStyle.Fill;
            uc_StdReg1.Location = new Point(0, 0);
            uc_StdReg1.Name = "uc_StdReg1";
            uc_StdReg1.Size = new Size(1263, 665);
            uc_StdReg1.TabIndex = 2;
            // 
            // uc_issueBook1
            // 
            uc_issueBook1.BackColor = Color.FromArgb(64, 64, 64);
            uc_issueBook1.Dock = DockStyle.Fill;
            uc_issueBook1.Location = new Point(0, 0);
            uc_issueBook1.Name = "uc_issueBook1";
            uc_issueBook1.Size = new Size(1263, 665);
            uc_issueBook1.TabIndex = 3;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Black;
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(177, 125);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Black;
            panel2.Controls.Add(btn_stdReg);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(button5);
            panel2.Controls.Add(btn_returnBook);
            panel2.Controls.Add(btn_checkStatus);
            panel2.Controls.Add(btn_issueBook);
            panel2.Controls.Add(pictureBox1);
            panel2.Dock = DockStyle.Left;
            panel2.ForeColor = Color.Black;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(211, 665);
            panel2.TabIndex = 1;
            panel2.Paint += panel2_Paint;
            // 
            // btn_stdReg
            // 
            btn_stdReg.BackColor = Color.FromArgb(252, 246, 217);
            btn_stdReg.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_stdReg.ForeColor = Color.Black;
            btn_stdReg.Location = new Point(24, 239);
            btn_stdReg.Name = "btn_stdReg";
            btn_stdReg.Size = new Size(162, 53);
            btn_stdReg.TabIndex = 9;
            btn_stdReg.Text = "Student Reg";
            btn_stdReg.UseVisualStyleBackColor = false;
            btn_stdReg.Click += btn_stdReg_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(252, 246, 217);
            label2.Location = new Point(29, 149);
            label2.Name = "label2";
            label2.Size = new Size(157, 37);
            label2.TabIndex = 7;
            label2.Text = "DashBoard";
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(252, 246, 217);
            button5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button5.ForeColor = Color.Black;
            button5.Location = new Point(24, 570);
            button5.Name = "button5";
            button5.Size = new Size(162, 53);
            button5.TabIndex = 6;
            button5.Text = "Logout";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // btn_returnBook
            // 
            btn_returnBook.BackColor = Color.FromArgb(252, 246, 217);
            btn_returnBook.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_returnBook.ForeColor = Color.Black;
            btn_returnBook.Location = new Point(24, 487);
            btn_returnBook.Name = "btn_returnBook";
            btn_returnBook.Size = new Size(162, 53);
            btn_returnBook.TabIndex = 5;
            btn_returnBook.Text = "Return Book";
            btn_returnBook.UseVisualStyleBackColor = false;
            btn_returnBook.Click += btn_returnBook_Click;
            // 
            // btn_checkStatus
            // 
            btn_checkStatus.BackColor = Color.FromArgb(252, 246, 217);
            btn_checkStatus.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_checkStatus.ForeColor = Color.Black;
            btn_checkStatus.Location = new Point(24, 401);
            btn_checkStatus.Name = "btn_checkStatus";
            btn_checkStatus.Size = new Size(162, 53);
            btn_checkStatus.TabIndex = 4;
            btn_checkStatus.Text = "Check Status";
            btn_checkStatus.UseVisualStyleBackColor = false;
            btn_checkStatus.Click += btn_checkStatus_Click;
            // 
            // btn_issueBook
            // 
            btn_issueBook.BackColor = Color.FromArgb(252, 246, 217);
            btn_issueBook.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_issueBook.ForeColor = Color.Black;
            btn_issueBook.Location = new Point(24, 321);
            btn_issueBook.Name = "btn_issueBook";
            btn_issueBook.Size = new Size(162, 53);
            btn_issueBook.TabIndex = 3;
            btn_issueBook.Text = " Issue Book";
            btn_issueBook.UseVisualStyleBackColor = false;
            btn_issueBook.Click += btn_issueBook_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gray;
            ClientSize = new Size(1263, 665);
            Controls.Add(uc_returnBook1);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(uc_issueBook1);
            Controls.Add(uc_StdReg1);
            Controls.Add(uc_StatusCheck1);
            ForeColor = Color.Transparent;
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Label label1;
        private PictureBox pictureBox1;
        private Button b;
        private Button button5;
        private Button btn_returnBook;
        private Button btn_checkStatus;
        private Button btn_issueBook;
        private Label label2;
        private Button btn_stdReg;
        private Uc_StdReg uc_StdReg1;
        private Uc_issueBook uc_issueBook1;
        private Uc_StatusCheck uc_StatusCheck1;
        private Uc_returnBook uc_returnBook1;
    }
}