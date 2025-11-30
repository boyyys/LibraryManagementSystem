namespace LibraryManagementSystem
{
    partial class Uc_StatusCheck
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
            panel1 = new Panel();
            label1 = new Label();
            groupBox5 = new GroupBox();
            stdContact = new TextBox();
            label6 = new Label();
            groupBox4 = new GroupBox();
            stdDept = new TextBox();
            label5 = new Label();
            groupBox3 = new GroupBox();
            stdSem = new TextBox();
            label4 = new Label();
            groupBox2 = new GroupBox();
            stdName = new TextBox();
            label3 = new Label();
            groupBox1 = new GroupBox();
            stdID = new TextBox();
            label2 = new Label();
            std_save = new Button();
            label7 = new Label();
            label8 = new Label();
            panel1.SuspendLayout();
            groupBox5.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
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
            panel1.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(372, 30);
            label1.Name = "label1";
            label1.Size = new Size(197, 41);
            label1.TabIndex = 0;
            label1.Text = "Check Status";
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(stdContact);
            groupBox5.Location = new Point(281, 560);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(601, 64);
            groupBox5.TabIndex = 33;
            groupBox5.TabStop = false;
            // 
            // stdContact
            // 
            stdContact.BackColor = Color.FromArgb(64, 64, 64);
            stdContact.BorderStyle = BorderStyle.None;
            stdContact.Font = new Font("Segoe UI", 12F);
            stdContact.ForeColor = SystemColors.WindowText;
            stdContact.Location = new Point(15, 23);
            stdContact.Name = "stdContact";
            stdContact.Size = new Size(573, 27);
            stdContact.TabIndex = 4;
            stdContact.TextChanged += stdContact_TextChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.White;
            label6.Location = new Point(71, 581);
            label6.Name = "label6";
            label6.Size = new Size(123, 31);
            label6.TabIndex = 32;
            label6.Text = "Issue Date";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(stdDept);
            groupBox4.Location = new Point(281, 485);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(601, 64);
            groupBox4.TabIndex = 31;
            groupBox4.TabStop = false;
            // 
            // stdDept
            // 
            stdDept.BackColor = Color.FromArgb(64, 64, 64);
            stdDept.BorderStyle = BorderStyle.None;
            stdDept.Font = new Font("Segoe UI", 12F);
            stdDept.ForeColor = SystemColors.WindowText;
            stdDept.Location = new Point(15, 23);
            stdDept.Name = "stdDept";
            stdDept.Size = new Size(573, 27);
            stdDept.TabIndex = 4;
            stdDept.TextChanged += stdDept_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(71, 506);
            label5.Name = "label5";
            label5.Size = new Size(159, 31);
            label5.TabIndex = 30;
            label5.Text = "Author Name";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(stdSem);
            groupBox3.Location = new Point(281, 415);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(601, 64);
            groupBox3.TabIndex = 29;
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
            stdSem.Size = new Size(573, 27);
            stdSem.TabIndex = 4;
            stdSem.TextChanged += stdSem_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(71, 436);
            label4.Name = "label4";
            label4.Size = new Size(139, 31);
            label4.TabIndex = 28;
            label4.Text = "Book Name";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(stdName);
            groupBox2.Location = new Point(281, 336);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(601, 64);
            groupBox2.TabIndex = 27;
            groupBox2.TabStop = false;
            // 
            // stdName
            // 
            stdName.BackColor = Color.FromArgb(64, 64, 64);
            stdName.BorderStyle = BorderStyle.None;
            stdName.Font = new Font("Segoe UI", 12F);
            stdName.ForeColor = SystemColors.WindowText;
            stdName.Location = new Point(15, 23);
            stdName.Name = "stdName";
            stdName.Size = new Size(573, 27);
            stdName.TabIndex = 4;
            stdName.TextChanged += stdName_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(71, 357);
            label3.Name = "label3";
            label3.Size = new Size(167, 31);
            label3.TabIndex = 26;
            label3.Text = "Student Name";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Transparent;
            groupBox1.Controls.Add(stdID);
            groupBox1.Location = new Point(205, 183);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(455, 64);
            groupBox1.TabIndex = 25;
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
            stdID.Size = new Size(411, 27);
            stdID.TabIndex = 4;
            stdID.TextChanged += stdID_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(71, 203);
            label2.Name = "label2";
            label2.Size = new Size(128, 31);
            label2.TabIndex = 24;
            label2.Text = "Student ID";
            // 
            // std_save
            // 
            std_save.BackColor = Color.FromArgb(252, 246, 217);
            std_save.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            std_save.ForeColor = Color.Black;
            std_save.Location = new Point(685, 193);
            std_save.Name = "std_save";
            std_save.Size = new Size(197, 52);
            std_save.TabIndex = 25;
            std_save.Text = "Check Status";
            std_save.UseVisualStyleBackColor = false;
            std_save.Click += std_save_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(190, 139);
            label7.Name = "label7";
            label7.Size = new Size(552, 31);
            label7.TabIndex = 34;
            label7.Text = " Enter The Student ID Who's Want to Check Status ";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.White;
            label8.Location = new Point(492, 287);
            label8.Name = "label8";
            label8.Size = new Size(168, 31);
            label8.TabIndex = 35;
            label8.Text = "Student Detail";
            // 
            // Uc_StatusCheck
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(64, 64, 64);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(std_save);
            Controls.Add(groupBox5);
            Controls.Add(label6);
            Controls.Add(groupBox4);
            Controls.Add(label5);
            Controls.Add(groupBox3);
            Controls.Add(label4);
            Controls.Add(groupBox2);
            Controls.Add(label3);
            Controls.Add(groupBox1);
            Controls.Add(label2);
            Controls.Add(panel1);
            Name = "Uc_StatusCheck";
            Size = new Size(952, 665);
            Load += Uc_StatusCheck_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private GroupBox groupBox5;
        private TextBox stdContact;
        private Label label6;
        private GroupBox groupBox4;
        private TextBox stdDept;
        private Label label5;
        private GroupBox groupBox3;
        private TextBox stdSem;
        private Label label4;
        private GroupBox groupBox2;
        private TextBox stdName;
        private Label label3;
        private GroupBox groupBox1;
        private TextBox stdID;
        private Label label2;
        private Button std_save;
        private Label label7;
        private Label label8;
    }
}
