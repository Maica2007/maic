namespace manalo
{
    partial class dashboard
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
            btnregisterstudent = new Button();
            btnstudentlist = new Button();
            SuspendLayout();
            // 
            // btnregisterstudent
            // 
            btnregisterstudent.Location = new Point(94, 147);
            btnregisterstudent.Name = "btnregisterstudent";
            btnregisterstudent.Size = new Size(262, 80);
            btnregisterstudent.TabIndex = 0;
            btnregisterstudent.Text = "REGISTER STUDENT";
            btnregisterstudent.UseVisualStyleBackColor = true;
            btnregisterstudent.Click += btnregisterstudent_Click;
            // 
            // btnstudentlist
            // 
            btnstudentlist.Location = new Point(387, 147);
            btnstudentlist.Name = "btnstudentlist";
            btnstudentlist.Size = new Size(287, 80);
            btnstudentlist.TabIndex = 1;
            btnstudentlist.Text = "STUDENT LIST";
            btnstudentlist.UseVisualStyleBackColor = true;
            btnstudentlist.Click += btnstudentlist_Click;
            // 
            // dashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnstudentlist);
            Controls.Add(btnregisterstudent);
            Name = "dashboard";
            Text = "dashboard";
            ResumeLayout(false);
        }

        #endregion

        private Button btnregisterstudent;
        private Button btnstudentlist;
    }
}