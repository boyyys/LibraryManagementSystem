namespace LibraryManagementSystem
{
    partial class Uc_returnBook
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Uc_returnBook));
            panel1 = new Panel();
            label1 = new Label();
            groupBox1 = new GroupBox();
            stdID = new TextBox();
            label2 = new Label();
            groupBox3 = new GroupBox();
            stdSem = new TextBox();
            label4 = new Label();
            groupBox4 = new GroupBox();
            stdDept = new TextBox();
            label5 = new Label();
            pictureBox1 = new PictureBox();
            std_save = new Button();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(252, 246, 217);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(952, 112);
            panel1.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(372, 30);
            label1.Name = "label1";
            label1.Size = new Size(193, 41);
            label1.TabIndex = 0;
            label1.Text = "Return Book";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Transparent;
            groupBox1.Controls.Add(stdID);
            groupBox1.Location = new Point(37, 182);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(455, 64);
            groupBox1.TabIndex = 27;
            groupBox1.TabStop = false;
            // 
            // stdID
            // 
            stdID.BackColor = Color.FromArgb(64, 64, 64);
            stdID.BorderStyle = BorderStyle.None;
            stdID.Font = new Font("Segoe UI", 12F);
            stdID.ForeColor = SystemColors.WindowText;
            stdID.Location = new Point(15, 24);
            stdID.Name = "stdID";
            stdID.Size = new Size(422, 27);
            stdID.TabIndex = 4;
            stdID.TextChanged += stdID_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(37, 158);
            label2.Name = "label2";
            label2.Size = new Size(128, 31);
            label2.TabIndex = 26;
            label2.Text = "Student ID";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(stdSem);
            groupBox3.Location = new Point(37, 293);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(455, 64);
            groupBox3.TabIndex = 31;
            groupBox3.TabStop = false;
            // 
            // stdSem
            // 
            stdSem.BackColor = Color.FromArgb(64, 64, 64);
            stdSem.BorderStyle = BorderStyle.None;
            stdSem.Font = new Font("Segoe UI", 12F);
            stdSem.ForeColor = SystemColors.WindowText;
            stdSem.Location = new Point(15, 23);
            stdSem.Name = "stdSem";
            stdSem.Size = new Size(422, 27);
            stdSem.TabIndex = 4;
            stdSem.TextChanged += stdSem_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(37, 269);
            label4.Name = "label4";
            label4.Size = new Size(139, 31);
            label4.TabIndex = 30;
            label4.Text = "Book Name";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(stdDept);
            groupBox4.Location = new Point(36, 408);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(456, 64);
            groupBox4.TabIndex = 33;
            groupBox4.TabStop = false;
            groupBox4.Enter += groupBox4_Enter;
            // 
            // stdDept
            // 
            stdDept.BackColor = Color.FromArgb(64, 64, 64);
            stdDept.BorderStyle = BorderStyle.None;
            stdDept.Font = new Font("Segoe UI", 12F);
            stdDept.ForeColor = SystemColors.WindowText;
            stdDept.Location = new Point(15, 23);
            stdDept.Name = "stdDept";
            stdDept.Size = new Size(423, 27);
            stdDept.TabIndex = 4;
            stdDept.TextChanged += stdDept_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(36, 384);
            label5.Name = "label5";
            label5.Size = new Size(159, 31);
            label5.TabIndex = 32;
            label5.Text = "Author Name";
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(591, 166);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(326, 365);
            pictureBox1.TabIndex = 34;
            pictureBox1.TabStop = false;
            // 
            // std_save
            // 
            std_save.BackColor = Color.FromArgb(252, 246, 217);
            std_save.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            std_save.ForeColor = Color.Black;
            std_save.Location = new Point(169, 511);
            std_save.Name = "std_save";
            std_save.Size = new Size(197, 52);
            std_save.TabIndex = 35;
            std_save.Text = "Return Book";
            std_save.UseVisualStyleBackColor = false;
            std_save.Click += std_save_Click;
            // 
            // Uc_returnBook
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(64, 64, 64);
            Controls.Add(std_save);
            Controls.Add(pictureBox1);
            Controls.Add(label5);
            Controls.Add(label2);
            Controls.Add(label4);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox1);
            Controls.Add(panel1);
            Name = "Uc_returnBook";
            Size = new Size(952, 665);
            Load += Uc_returnBook_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private GroupBox groupBox1;
        private TextBox stdID;
        private Label label2;
        private GroupBox groupBox3;
        private TextBox stdSem;
        private Label label4;
        private GroupBox groupBox4;
        private TextBox stdDept;
        private Label label5;
        private PictureBox pictureBox1;
        private Button std_save;
    }
}
