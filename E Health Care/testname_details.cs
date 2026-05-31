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
    public partial class testname_details : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-I7SKLSC6;Initial Catalog=health_care;Integrated Security=True");
        SqlCommand cmd;
        //SqlDataReader dr;

        public testname_details()
        {
            InitializeComponent();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                String s = "insert into testname_details values (@tname,@tcost)";
                cmd = new SqlCommand(s, con);
                cmd.Parameters.AddWithValue("@tname",tname.Text);
                cmd.Parameters.AddWithValue("@tcost", tcost.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Inserted Successfully");
                tname.Clear();
                tcost.Clear();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
            finally
            {
                con.Close();
            }
        }
    }
}
