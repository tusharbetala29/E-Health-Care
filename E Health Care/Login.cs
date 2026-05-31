using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace E_Health_Care
{
    public partial class Login : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-I7SKLSC6;Initial Catalog=health_care;Integrated Security=True");
  

        public Login()
        {
            InitializeComponent(); 
        }

        private void btn_Login_Click(object sender, EventArgs e)
        {
            String name, password;
            try
            {
                con.Open();
                String querry = "select * from login where uname='" + txt_uname.Text + "'AND pass='" + txt_pass.Text + "'";
                SqlDataAdapter sda = new SqlDataAdapter(querry, con);
                DataTable dtable = new DataTable();
                sda.Fill(dtable);

                if (dtable.Rows.Count > 0)
                {
                    name = txt_uname.Text;
                    password = txt_pass.Text;

                    //page that load next
                    HomePage hp = new HomePage();
                    hp.Show();

                }
                else
                {
                    MessageBox.Show("Invalid Details");

                    txt_uname.Clear();
                    txt_pass.Clear();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("invalid details"+ex.Message);
                
            }
            finally
            {
                con.Close();
            }
        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            txt_uname.Clear();
            txt_pass.Clear();
        }

        private void btn_exit_Click(object sender, EventArgs e)
        {
            DialogResult res;
            res = MessageBox.Show("Do you want to Exit", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                Application.Exit();
            }
            else
            {
                this.Show();
            }
        }

        
        

              

    }
}
