using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace manalo
{
    public partial class register_student : Form
    {
        public register_student()
        {
            InitializeComponent();
        }

        private void btnsaverecord_Click(object sender, EventArgs e)
        {
            //declare inputs
            string firstname = txtfirstname.Text;
            string lastname = txtlastname.Text;
            string course = cmbcourse.SelectedItem.ToString();
            string section = cmbsection.SelectedItem.ToString();
            int age;

            //Validate inputs
            if (string.IsNullOrEmpty(firstname) || string.IsNullOrEmpty(lastname) || string.IsNullOrEmpty(course) || string.IsNullOrEmpty(section))
             {
                MessageBox.Show("please fill all fields.");
                return;
            }
            //Validate inputs age
            if (int.TryParse(firstname, out age)) 
            {
                MessageBox.Show("Please enter a valid age.");
            }
            //call connection string
            DBConnect db = new DBConnect();
            try
            {
                db.Open();
                //create query to insert record to the database
                string query = "INSERT INTO students (firstname, lastname, course, section, age)" +
                    "VALUES (@firstname, @lastname, @course, @section, @age)";
                //create mysql command
                MySql.Data.MySqlClient.MySqlCommand cmd
                    = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);
                //add parameters to prevent SQL injection
                cmd.Parameters.AddWithValue("@fistname", firstname);
                cmd.Parameters.AddWithValue("@lastname", lastname);
                cmd.Parameters.AddWithValue("@course", course);
                cmd.Parameters.AddWithValue("@section", section);
                cmd.Parameters.AddWithValue("@age", age);

                //execute the command
                cmd.ExecuteNonQuery();

                MessageBox.Show("students registered successfully!");
                //clear fields after save
                txtfirstname.Clear();
                txtlastname.Clear();
                cmbcourse.SelectedItem = -1;
                cmbsection.SelectedItem = -1;
                txtage.Clear();
               
            }
            catch (Exception ex)
            {
                //show error message if something goes wrong
                MessageBox.Show(ex.Message);
            }
            finally 
            { 
              db.Close(); // close database connection
            }   
            







        }
    }
}
