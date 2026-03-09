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
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            //Get username and password from the textboxess, remove extra spaces
            string username = txtusername.Text.Trim();
            string password = txtpassword.Text.Trim();
            //check if username or password is empty
            if (username == "" || password == "")
            {
                MessageBox.Show("please enter username or password.");
                return; //stop the login process/program
            }

            //Call db connect string
            DBConnect db = new DBConnect();

            try
            {
                db.Open();
                //Sql query to count matching username and password
                string query = "SELECT COUNT(*) FROM users WHERE" +
                    "username=@username AND password=@password";


                //create mysql command
                MySql.Data.MySqlClient.MySqlCommand cmd
                    = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);
                //add parameters to prevent SQL injection
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);

                //Execute query and get results
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                if (count == 1)
                {
                    //if 1 record found, login successful
                    MessageBox.Show("login successfull");
                    //open dashboard
                    dashboard dashboard = new dashboard();
                    dashboard.Show();
                    this.Hide();
                }

                else
                {
                    // no match found
                    MessageBox.Show("invalid username or password");
                }


            }
            catch (Exception ex)
            {
                //show error messagee if something goes wrong
                MessageBox.Show(ex.Message);
            }
            finally
            {
                db.Close(); //close Database Connection
            }
        }
    }
}
