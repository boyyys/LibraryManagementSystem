namespace LibraryManagementSystem
{
    partial class UserControl1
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserControl1));
            panel1 = new Panel();
            label1 = new Label();
            txtadmin_user = new TextBox();
            groupBox1 = new GroupBox();
            pictureBox1 = new PictureBox();
            contextMenuStrip1 = new ContextMenuStrip(components);
            groupBox2 = new GroupBox();
            pictureBox2 = new PictureBox();
            txtadmin_pass = new TextBox();
            label2 = new Label();
            label4 = new Label();
            label3 = new Label();
            btn_adminLogin = new Button();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Gray;
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(408, 66);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(127, 12);
            label1.Name = "label1";
            label1.Size = new Size(169, 37);
            label1.TabIndex = 0;
            label1.Text = "Admin Login";
            label1.Click += label1_Click;
            // 
            // txtadmin_user
            // 
            txtadmin_user.BorderStyle = BorderStyle.None;
            txtadmin_user.ForeColor = Color.Black;
            txtadmin_user.Location = new Point(57, 22);
            txtadmin_user.Multiline = true;
            txtadmin_user.Name = "txtadmin_user";
            txtadmin_user.Size = new Size(222, 33);
            txtadmin_user.TabIndex = 1;
            txtadmin_user.TextChanged += textBox1_TextChanged;
            txtadmin_user.Leave += textBox1_Leave;
            txtadmin_user.MouseLeave += textBox1_MouseLeave;
            txtadmin_user.MouseHover += textBox1_MouseHover;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(pictureBox1);
            groupBox1.Controls.Add(txtadmin_user);
            groupBox1.Location = new Point(65, 84);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(285, 66);
            groupBox1.TabIndex = 2;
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
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(pictureBox2);
            groupBox2.Controls.Add(txtadmin_pass);
            groupBox2.Location = new Point(65, 153);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(285, 64);
            groupBox2.TabIndex = 4;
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
            // txtadmin_pass
            // 
            txtadmin_pass.ForeColor = Color.Black;
            txtadmin_pass.Location = new Point(57, 20);
            txtadmin_pass.Multiline = true;
            txtadmin_pass.Name = "txtadmin_pass";
            txtadmin_pass.PasswordChar = '*';
            txtadmin_pass.Size = new Size(222, 34);
            txtadmin_pass.TabIndex = 1;
            txtadmin_pass.TextChanged += textBox2_TextChanged;
            txtadmin_pass.MouseLeave += textBox2_MouseLeave;
            txtadmin_pass.MouseHover += textBox2_MouseHover;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.White;
            label2.Location = new Point(89, 234);
            label2.Name = "label2";
            label2.Size = new Size(97, 20);
            label2.TabIndex = 5;
            label2.Text = "New Register";
            label2.Click += label2_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.White;
            label4.Location = new Point(192, 234);
            label4.Name = "label4";
            label4.Size = new Size(13, 20);
            label4.TabIndex = 7;
            label4.Text = "|";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.White;
            label3.Location = new Point(211, 234);
            label3.Name = "label3";
            label3.Size = new Size(117, 20);
            label3.TabIndex = 8;
            label3.Text = "Forget Password";
            // 
            // btn_adminLogin
            // 
            btn_adminLogin.BackColor = Color.Gray;
            btn_adminLogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_adminLogin.ForeColor = Color.Black;
            btn_adminLogin.Location = new Point(100, 279);
            btn_adminLogin.Name = "btn_adminLogin";
            btn_adminLogin.Size = new Size(207, 47);
            btn_adminLogin.TabIndex = 9;
            btn_adminLogin.Text = "Login";
            btn_adminLogin.UseVisualStyleBackColor = false;
            // 
            // UserControl1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            Controls.Add(btn_adminLogin);
            Controls.Add(label3);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(panel1);
            Name = "UserControl1";
            Size = new Size(408, 456);
            Load += UserControl1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private TextBox txtadmin_user;
        private GroupBox groupBox1;
        private PictureBox pictureBox1;
        private ContextMenuStrip contextMenuStrip1;
        private GroupBox groupBox2;
        private PictureBox pictureBox2;
        private TextBox txtadmin_pass;
        private Label label2;
        private Label label4;
        private Label label3;
        private Button btn_adminLogin;
    }
}
