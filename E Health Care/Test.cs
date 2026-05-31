using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace E_Health_Care
{
    public partial class Test : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-I7SKLSC6;Initial Catalog=health_care;Integrated Security=True");
        SqlCommand cmd;
        SqlDataReader dr;
        int indexrow;
        public Test()
        {
            InitializeComponent();
        }
        private void Test_Load(object sender, EventArgs e)
        {
            Add_Id();
            Add_testname();
            showgrid();
            Add_name();

        }
        public void Add_Id()
        {
            try
            {
                con.Open();
                string s = "select pid from patient";
                cmd = new SqlCommand(s, con);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    comboBox1.Items.Add(dr[0]);
                }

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


        public void Add_testname()
        {
            try
            {
                con.Open();
                string s = "select tname from testname_details";
                cmd = new SqlCommand(s, con);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    comboBox2.Items.Add(dr[0]);
                }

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
        


        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                string s = "select pname from patient where pid=" + comboBox1.SelectedItem.ToString();
                cmd = new SqlCommand(s, con);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    txt_name.Text = dr[0].ToString();
                }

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

        

        private void button1_Click(object sender, EventArgs e)
        {
            testname_details td = new testname_details();
            td.Show();
        }
        public void showgrid()
        {
            try
            {
                con.Open();
                string s = "select * from test1_details ";
                cmd = new SqlCommand(s, con);
                dr = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(dr);
                dg2.DataSource = dt;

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

        private void btn_save_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                String s = "insert into test1_details values (@pid,@pname,@tname,@tdate,@tcost,@Dname)";
                cmd = new SqlCommand(s, con);
                cmd.Parameters.AddWithValue("@pid", comboBox1.Text);
                cmd.Parameters.AddWithValue("@pname", txt_name.Text);
                cmd.Parameters.AddWithValue("@tname", comboBox2.Text);
                cmd.Parameters.AddWithValue("@tdate", dateTimePicker1.Text);
                cmd.Parameters.AddWithValue("@tcost", txt_cost.Text);
                cmd.Parameters.AddWithValue("@Dname", doctorname.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Added Successfully");
                comboBox1.Text = string.Empty;
                txt_name.Clear();
                comboBox2.Text = string.Empty;
                txt_cost.Clear();
                doctorname.Text = string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
            showgrid();
        }

        

        private void btn_delete_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                String s = "delete test1_details where tname=@tname";
                cmd = new SqlCommand(s, con);
                cmd.Parameters.AddWithValue("@tname", comboBox2.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Deleted Successfully");
                //txt_id.Clear();
                comboBox1.Text = string.Empty;
                txt_name.Clear();
                comboBox2.Text = string.Empty;

                txt_cost.Clear();
                doctorname.Text = string.Empty;
                //txt_phone.Clear();
                //txt_add.Clear();


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
            showgrid();
        }

        private void txt_search1_TextChanged(object sender, EventArgs e)
        {
             try
            {
                con.Open();
                string s = "select * from test1_details where pname LIKE '" + txt_search1.Text + "%'";
                cmd = new SqlCommand(s, con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                cmd.Parameters.AddWithValue("@pname", txt_name.Text);
                da.Fill(ds);
                dg2.DataSource = ds.Tables[0];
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

        private void btn_refresh_Click(object sender, EventArgs e)
        {

            comboBox2.Items.Clear();
            Add_testname1();
        }
        public void Add_testname1()
        {

            try
            {
                con.Open();
                string s = "select tname from testname_details";
                cmd = new SqlCommand(s, con);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    comboBox2.Items.Add(dr[0]);
                }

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

        private void dg2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            indexrow = e.RowIndex;
            DataGridViewRow row = dg2.Rows[indexrow];
            comboBox1.Text = row.Cells[1].Value.ToString();
            txt_name.Text = row.Cells[2].Value.ToString();
            comboBox2.Text = row.Cells[3].Value.ToString();
            dateTimePicker1.Text = row.Cells[4].Value.ToString();
            txt_cost.Text = row.Cells[5].Value.ToString();
            doctorname.Text = row.Cells[6].Value.ToString();
            
        }

       

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                string s = "select tcost from testname_details where tname='" + comboBox2.SelectedItem.ToString() + "'";
                cmd = new SqlCommand(s, con);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    txt_cost.Text = dr[0].ToString();
                }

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
        public void Add_name()
        {
            try
            {
                con.Open();
                string s = "select Dname  from doctor1_details";
                cmd = new SqlCommand(s, con);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    doctorname.Items.Add(dr[0]);
                }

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

        private void doctorname_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                string s = "select Dname from doctor1_details where Did=" + doctorname.SelectedItem.ToString();
                cmd = new SqlCommand(s, con);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    doctorname.Text = dr[0].ToString();
                }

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

        private void btn_search_Click(object sender, EventArgs e)
        {
            showgrid();
            txt_search1.Clear();
        }

        

        

        
        

       
        }
    }


