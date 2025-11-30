namespace LibraryManagementSystem
{
    partial class Uc_std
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Uc_std));
            panel1 = new Panel();
            label1 = new Label();
            button1 = new Button();
            label3 = new Label();
            label4 = new Label();
            label2 = new Label();
            groupBox2 = new GroupBox();
            pictureBox2 = new PictureBox();
            txtpustaka_pass = new TextBox();
            groupBox1 = new GroupBox();
            pictureBox1 = new PictureBox();
            txtpustaka_user = new TextBox();
            panel1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Gray;
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            panel1.ForeColor = Color.Black;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(408, 66);
            panel1.TabIndex = 1;
            panel1.Paint += panel1_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(157, 12);
            label1.Name = "label1";
            label1.Size = new Size(84, 37);
            label1.TabIndex = 0;
            label1.Text = "Login";
            label1.Click += label1_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.Gray;
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.Black;
            button1.Location = new Point(100, 279);
            button1.Name = "button1";
            button1.Size = new Size(207, 47);
            button1.TabIndex = 15;
            button1.Text = "Login";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.White;
            label3.Location = new Point(211, 234);
            label3.Name = "label3";
            label3.Size = new Size(117, 20);
            label3.TabIndex = 14;
            label3.Text = "Forget Password";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.White;
            label4.Location = new Point(192, 234);
            label4.Name = "label4";
            label4.Size = new Size(13, 20);
            label4.TabIndex = 13;
            label4.Text = "|";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.White;
            label2.Location = new Point(89, 234);
            label2.Name = "label2";
            label2.Size = new Size(97, 20);
            label2.TabIndex = 12;
            label2.Text = "New Register";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(pictureBox2);
            groupBox2.Controls.Add(txtpustaka_pass);
            groupBox2.Location = new Point(65, 153);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(285, 64);
            groupBox2.TabIndex = 11;
            groupBox2.TabStop = false;
            groupBox2.Paint += groupBox2_Paint;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Gray;
            pictureBox2.BackgroundImage = (Image)resources.GetObject("pictureBox2.BackgroundImage");
            pictureBox2.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox2.ErrorImage = null;
            pictureBox2.Location = new Point(6, 20);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(45, 34);
            pictureBox2.TabIndex = 2;
            pictureBox2.TabStop = false;
            // 
            // txtpustaka_pass
            // 
            txtpustaka_pass.BorderStyle = BorderStyle.None;
            txtpustaka_pass.ForeColor = Color.Black;
            txtpustaka_pass.Location = new Point(57, 20);
            txtpustaka_pass.Multiline = true;
            txtpustaka_pass.Name = "txtpustaka_pass";
            txtpustaka_pass.PasswordChar = '*';
            txtpustaka_pass.Size = new Size(222, 34);
            txtpustaka_pass.TabIndex = 1;
            txtpustaka_pass.TextChanged += txtstd_pass_TextChanged_1;
            txtpustaka_pass.MouseLeave += textBox2_MouseLeave;
            txtpustaka_pass.MouseHover += textBox2_MouseHover;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(pictureBox1);
            groupBox1.Controls.Add(txtpustaka_user);
            groupBox1.Location = new Point(65, 84);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(285, 66);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            groupBox1.Paint += groupBox1_Paint;
            groupBox1.Enter += groupBox1_Enter;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Gray;
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.ErrorImage = null;
            pictureBox1.Location = new Point(6, 23);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(45, 33);
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // txtpustaka_user
            // 
            txtpustaka_user.BackColor = Color.WhiteSmoke;
            txtpustaka_user.BorderStyle = BorderStyle.None;
            txtpustaka_user.ForeColor = Color.Black;
            txtpustaka_user.Location = new Point(57, 22);
            txtpustaka_user.Multiline = true;
            txtpustaka_user.Name = "txtpustaka_user";
            txtpustaka_user.Size = new Size(222, 33);
            txtpustaka_user.TabIndex = 1;
            txtpustaka_user.TextChanged += txtstd_user_TextChanged;
            txtpustaka_user.MouseLeave += textBox1_MouseLeave;
            txtpustaka_user.MouseHover += textBox1_MouseHover;
            // 
            // Uc_std
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            Controls.Add(button1);
            Controls.Add(label3);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(panel1);
            ForeColor = Color.White;
            Location = new Point(57, 20);
            Name = "Uc_std";
            Size = new Size(408, 456);
            Load += Uc_std_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Button button1;
        private Label label3;
        private Label label4;
        private Label label2;
        private GroupBox groupBox2;
        private PictureBox pictureBox2;
        private TextBox txtpustaka_pass;
        private GroupBox groupBox1;
        private PictureBox pictureBox1;
        private TextBox txtpustaka_user;
    }
}
