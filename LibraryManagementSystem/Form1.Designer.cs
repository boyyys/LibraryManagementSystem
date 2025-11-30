namespace LibraryManagementSystem
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            btn_admin = new Button();
            label1 = new Label();
            btn_std = new Button();
            userControl11 = new UserControl1();
            uc_std1 = new Uc_std();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btn_admin
            // 
            btn_admin.BackColor = Color.Black;
            btn_admin.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_admin.ForeColor = SystemColors.ButtonFace;
            btn_admin.Location = new Point(423, 140);
            btn_admin.Name = "btn_admin";
            btn_admin.Size = new Size(184, 55);
            btn_admin.TabIndex = 0;
            btn_admin.Text = "Admin";
            btn_admin.UseVisualStyleBackColor = false;
            btn_admin.Click += btn_admin_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(449, 30);
            label1.Name = "label1";
            label1.Size = new Size(364, 54);
            label1.TabIndex = 1;
            label1.Text = "Peminjaman Buku";
            label1.Click += label1_Click;
            // 
            // btn_std
            // 
            btn_std.BackColor = Color.Black;
            btn_std.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_std.ForeColor = SystemColors.ButtonFace;
            btn_std.Location = new Point(663, 140);
            btn_std.Name = "btn_std";
            btn_std.Size = new Size(170, 55);
            btn_std.TabIndex = 2;
            btn_std.Text = "Student";
            btn_std.UseVisualStyleBackColor = false;
            btn_std.Click += btn_std_Click;
            btn_std.MouseLeave += btn_std_MouseLeave;
            // 
            // userControl11
            // 
            userControl11.BackColor = Color.Black;
            userControl11.Location = new Point(423, 220);
            userControl11.Name = "userControl11";
            userControl11.Size = new Size(410, 375);
            userControl11.TabIndex = 3;
            userControl11.Load += userControl11_Load;
            // 
            // uc_std1
            // 
            uc_std1.BackColor = Color.Black;
            uc_std1.ForeColor = Color.FromArgb(252, 246, 217);
            uc_std1.Location = new Point(423, 220);
            uc_std1.Name = "uc_std1";
            uc_std1.Size = new Size(410, 375);
            uc_std1.TabIndex = 4;
            uc_std1.Load += uc_std1_Load;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(1221, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(30, 31);
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            pictureBox1.MouseEnter += pictureBox1_MouseEnter;
            pictureBox1.MouseLeave += pictureBox1_MouseLeave;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1263, 665);
            Controls.Add(pictureBox1);
            Controls.Add(uc_std1);
            Controls.Add(userControl11);
            Controls.Add(btn_std);
            Controls.Add(label1);
            Controls.Add(btn_admin);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_admin;
        private Label label1;
        private Button btn_std;
        private UserControl1 userControl11;
        private Uc_std uc_std1;
        private PictureBox pictureBox1;
    }
}
