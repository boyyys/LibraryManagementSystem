namespace LibraryManagementSystem
{
    partial class Uc_issueBook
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
            label6 = new Label();
            groupBox4 = new GroupBox();
            stdAuthorName = new TextBox();
            label5 = new Label();
            groupBox3 = new GroupBox();
            stdBookName = new TextBox();
            label4 = new Label();
            groupBox2 = new GroupBox();
            stdId = new TextBox();
            label3 = new Label();
            groupBox1 = new GroupBox();
            stdName = new TextBox();
            label2 = new Label();
            std_save = new Button();
            dateTimePicker1 = new DateTimePicker();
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
            panel1.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(372, 30);
            label1.Name = "label1";
            label1.Size = new Size(168, 41);
            label1.TabIndex = 0;
            label1.Text = "Issue Book";
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(dateTimePicker1);
            groupBox5.Location = new Point(281, 450);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(601, 64);
            groupBox5.TabIndex = 23;
            groupBox5.TabStop = false;
            groupBox5.Enter += groupBox5_Enter;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.White;
            label6.Location = new Point(71, 471);
            label6.Name = "label6";
            label6.Size = new Size(123, 31);
            label6.TabIndex = 22;
            label6.Text = "Issue Date";
            label6.Click += label6_Click;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(stdAuthorName);
            groupBox4.Location = new Point(281, 375);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(601, 64);
            groupBox4.TabIndex = 21;
            groupBox4.TabStop = false;
            // 
            // stdAuthorName
            // 
            stdAuthorName.BackColor = Color.FromArgb(64, 64, 64);
            stdAuthorName.BorderStyle = BorderStyle.None;
            stdAuthorName.Font = new Font("Segoe UI", 12F);
            stdAuthorName.ForeColor = SystemColors.WindowText;
            stdAuthorName.Location = new Point(15, 23);
            stdAuthorName.Name = "stdAuthorName";
            stdAuthorName.Size = new Size(573, 27);
            stdAuthorName.TabIndex = 4;
            stdAuthorName.TextChanged += stdAuthorName_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(71, 396);
            label5.Name = "label5";
            label5.Size = new Size(159, 31);
            label5.TabIndex = 20;
            label5.Text = "Author Name";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(stdBookName);
            groupBox3.Location = new Point(281, 305);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(601, 64);
            groupBox3.TabIndex = 19;
            groupBox3.TabStop = false;
            // 
            // stdBookName
            // 
            stdBookName.BackColor = Color.FromArgb(64, 64, 64);
            stdBookName.BorderStyle = BorderStyle.None;
            stdBookName.Font = new Font("Segoe UI", 12F);
            stdBookName.ForeColor = SystemColors.WindowText;
            stdBookName.Location = new Point(15, 23);
            stdBookName.Name = "stdBookName";
            stdBookName.Size = new Size(573, 27);
            stdBookName.TabIndex = 4;
            stdBookName.TextChanged += stdBookName_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(71, 326);
            label4.Name = "label4";
            label4.Size = new Size(139, 31);
            label4.TabIndex = 18;
            label4.Text = "Book Name";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(stdId);
            groupBox2.Location = new Point(281, 226);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(601, 64);
            groupBox2.TabIndex = 17;
            groupBox2.TabStop = false;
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
            stdId.TextChanged += stdId_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(71, 247);
            label3.Name = "label3";
            label3.Size = new Size(128, 31);
            label3.TabIndex = 16;
            label3.Text = "Student ID";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Transparent;
            groupBox1.Controls.Add(stdName);
            groupBox1.Location = new Point(281, 151);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(601, 64);
            groupBox1.TabIndex = 15;
            groupBox1.TabStop = false;
            groupBox1.Enter += groupBox1_Enter;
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
            stdName.TextChanged += stdName_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(71, 171);
            label2.Name = "label2";
            label2.Size = new Size(167, 31);
            label2.TabIndex = 14;
            label2.Text = "Student Name";
            // 
            // std_save
            // 
            std_save.BackColor = Color.FromArgb(252, 246, 217);
            std_save.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            std_save.ForeColor = Color.Black;
            std_save.Location = new Point(455, 548);
            std_save.Name = "std_save";
            std_save.Size = new Size(238, 52);
            std_save.TabIndex = 24;
            std_save.Text = "Issue Back";
            std_save.UseVisualStyleBackColor = false;
            std_save.Click += std_save_Click;
            std_save.Paint += std_save_Paint;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(338, 21);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(250, 27);
            dateTimePicker1.TabIndex = 5;
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // Uc_issueBook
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
            Name = "Uc_issueBook";
            Size = new Size(952, 665);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox5.ResumeLayout(false);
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
        private Label label6;
        private GroupBox groupBox4;
        private TextBox stdAuthorName;
        private Label label5;
        private GroupBox groupBox3;
        private TextBox stdBookName;
        private Label label4;
        private GroupBox groupBox2;
        private TextBox stdId;
        private Label label3;
        private GroupBox groupBox1;
        private TextBox stdName;
        private Label label2;
        private Button std_save;
        private DateTimePicker dateTimePicker1;
    }
}
