using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace manalo
{
    public partial class dashboard : Form
    {
        public dashboard()
        {
            InitializeComponent();
        }

        private void btnregisterstudent_Click(object sender, EventArgs e)
        {
            register_student register_Student = new register_student();
            register_Student.ShowDialog();
        }

        private void btnstudentlist_Click(object sender, EventArgs e)
        {
            student_list student_List = new student_list();
            student_List.ShowDialog();
        }
    }
}
