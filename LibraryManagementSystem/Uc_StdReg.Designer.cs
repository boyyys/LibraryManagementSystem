namespace LibraryManagementSystem
{
    partial class Uc_StdReg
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
            label2 = new Label();
            groupBox1 = new GroupBox();
            stdName = new TextBox();
            groupBox2 = new GroupBox();
            stdId = new TextBox();
            label3 = new Label();
            groupBox3 = new GroupBox();
            stdSem = new TextBox();
            label4 = new Label();
            groupBox4 = new GroupBox();
            stdDept = new TextBox();
            label5 = new Label();
            groupBox5 = new GroupBox();
            stdContact = new TextBox();
            label6 = new Label();
            std_save = new Button();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox5.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(252, 246, 217);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.ForeColor = Color.Black;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(952, 112);
            panel1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(329, 27);
            label1.Name = "label1";
            label1.Size = new Size(310, 41);
            label1.TabIndex = 0;
            label1.Text = "Student Registration";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(73, 149);
            label2.Name = "label2";
            label2.Size = new Size(167, 31);
            label2.TabIndex = 2;
            label2.Text = "Student Name";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Transparent;
            groupBox1.Controls.Add(stdName);
            groupBox1.Location = new Point(283, 129);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(601, 64);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            // 
            // stdName
            // 
            stdName.BackColor = Color.FromArgb(64, 64, 64);
            stdName.BorderStyle = BorderStyle.None;
            stdName.Font = new Font("Segoe UI", 12F);
            stdName.ForeColor = SystemColors.WindowText;
            stdName.Location = new Point(15, 24);
            stdName.Name = "stdName";
            stdName.Size = new Size(573, 27);
            stdName.TabIndex = 4;
            stdName.TextChanged += textBox1_TextChanged;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(stdId);
            groupBox2.Location = new Point(283, 204);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(601, 64);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            groupBox2.Enter += groupBox2_Enter;
            // 
            // stdId
            // 
            stdId.BackColor = Color.FromArgb(64, 64, 64);
            stdId.BorderStyle = BorderStyle.None;
            stdId.Font = new Font("Segoe UI", 12F);
            stdId.ForeColor = SystemColors.WindowText;
            stdId.Location = new Point(15, 23);
            stdId.Name = "stdId";
            stdId.Size = new Size(573, 27);
            stdId.TabIndex = 4;
            stdId.TextChanged += textBox2_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(73, 225);
            label3.Name = "label3";
            label3.Size = new Size(128, 31);
            label3.TabIndex = 4;
            label3.Text = "Student ID";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(stdSem);
            groupBox3.Location = new Point(283, 283);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(601, 64);
            groupBox3.TabIndex = 9;
            groupBox3.TabStop = false;
            groupBox3.Enter += groupBox3_Enter;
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
            label4.Location = new Point(73, 304);
            label4.Name = "label4";
            label4.Size = new Size(112, 31);
            label4.TabIndex = 8;
            label4.Text = "Semester";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(stdDept);
            groupBox4.Location = new Point(283, 353);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(601, 64);
            groupBox4.TabIndex = 11;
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
            stdDept.Size = new Size(573, 27);
            stdDept.TabIndex = 4;
            stdDept.TextChanged += stdDept_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(73, 374);
            label5.Name = "label5";
            label5.Size = new Size(144, 31);
            label5.TabIndex = 10;
            label5.Text = "Department";
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(stdContact);
            groupBox5.Location = new Point(283, 428);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(601, 64);
            groupBox5.TabIndex = 13;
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
            label6.Location = new Point(73, 449);
            label6.Name = "label6";
            label6.Size = new Size(135, 31);
            label6.TabIndex = 12;
            label6.Text = "Contact No";
            // 
            // std_save
            // 
            std_save.BackColor = Color.FromArgb(252, 246, 217);
            std_save.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            std_save.ForeColor = Color.Black;
            std_save.Location = new Point(452, 537);
            std_save.Name = "std_save";
            std_save.Size = new Size(238, 52);
            std_save.TabIndex = 14;
            std_save.Text = "Save";
            std_save.UseVisualStyleBackColor = false;
            std_save.Click += std_save_Click;
            // 
            // Uc_StdReg
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(64, 64, 64);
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
            Name = "Uc_StdReg";
            Size = new Size(952, 665);
            Load += Uc_StdReg_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label label2;
        private GroupBox groupBox1;
        private TextBox stdName;
        private GroupBox groupBox2;
        private TextBox stdId;
        private Label label3;
        private GroupBox groupBox3;
        private TextBox stdSem;
        private Label label4;
        private GroupBox groupBox4;
        private TextBox stdDept;
        private Label label5;
        private GroupBox groupBox5;
        private TextBox stdContact;
        private Label label6;
        private Button std_save;
    }
}
