namespace manalo
{
    partial class register_student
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtfirstname = new TextBox();
            txtlastname = new TextBox();
            cmbcourse = new ComboBox();
            cmbsection = new ComboBox();
            txtage = new TextBox();
            btnsaverecord = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(231, 49);
            label1.Name = "label1";
            label1.Size = new Size(194, 15);
            label1.TabIndex = 0;
            label1.Text = "REGISTER STUDENT INFORMATION";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(143, 112);
            label2.Name = "label2";
            label2.Size = new Size(67, 15);
            label2.TabIndex = 1;
            label2.Text = "First Name:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(143, 146);
            label3.Name = "label3";
            label3.Size = new Size(66, 15);
            label3.TabIndex = 2;
            label3.Text = "Last Name:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(143, 180);
            label4.Name = "label4";
            label4.Size = new Size(47, 15);
            label4.TabIndex = 3;
            label4.Text = "Course:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(143, 220);
            label5.Name = "label5";
            label5.Size = new Size(49, 15);
            label5.TabIndex = 4;
            label5.Text = "Section:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(143, 257);
            label6.Name = "label6";
            label6.Size = new Size(31, 15);
            label6.TabIndex = 5;
            label6.Text = "Age:";
            // 
            // txtfirstname
            // 
            txtfirstname.Location = new Point(216, 104);
            txtfirstname.Multiline = true;
            txtfirstname.Name = "txtfirstname";
            txtfirstname.Size = new Size(215, 23);
            txtfirstname.TabIndex = 6;
            // 
            // txtlastname
            // 
            txtlastname.Location = new Point(215, 143);
            txtlastname.Name = "txtlastname";
            txtlastname.Size = new Size(212, 23);
            txtlastname.TabIndex = 7;
            // 
            // cmbcourse
            // 
            cmbcourse.FormattingEnabled = true;
            cmbcourse.Location = new Point(213, 180);
            cmbcourse.Name = "cmbcourse";
            cmbcourse.Size = new Size(212, 23);
            cmbcourse.TabIndex = 8;
            // 
            // cmbsection
            // 
            cmbsection.FormattingEnabled = true;
            cmbsection.Location = new Point(213, 220);
            cmbsection.Name = "cmbsection";
            cmbsection.Size = new Size(212, 23);
            cmbsection.TabIndex = 9;
            // 
            // txtage
            // 
            txtage.Location = new Point(209, 254);
            txtage.Multiline = true;
            txtage.Name = "txtage";
            txtage.Size = new Size(222, 31);
            txtage.TabIndex = 10;
            // 
            // btnsaverecord
            // 
            btnsaverecord.BackColor = SystemColors.AppWorkspace;
            btnsaverecord.Location = new Point(218, 301);
            btnsaverecord.Name = "btnsaverecord";
            btnsaverecord.Size = new Size(207, 35);
            btnsaverecord.TabIndex = 11;
            btnsaverecord.Text = "SAVE RECORD";
            btnsaverecord.UseVisualStyleBackColor = false;
            btnsaverecord.Click += btnsaverecord_Click;
            // 
            // register_student
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnsaverecord);
            Controls.Add(txtage);
            Controls.Add(cmbsection);
            Controls.Add(cmbcourse);
            Controls.Add(txtlastname);
            Controls.Add(txtfirstname);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "register_student";
            Text = "register_student";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtfirstname;
        private TextBox txtlastname;
        private ComboBox cmbcourse;
        private ComboBox cmbsection;
        private TextBox txtage;
        private Button btnsaverecord;
    }
}