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
    public partial class Diagnosis : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-I7SKLSC6;Initial Catalog=health_care;Integrated Security=True");
        SqlCommand cmd;
        SqlDataReader dr;
        int indexrow;
        public Diagnosis()
        {
            InitializeComponent();
        }
        public void  show_id()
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
       public void show_test()
        {
            try
            {
                con.Open();
                string s = "select tname from test1_details";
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
        private void Diagnosis_Load(object sender, EventArgs e)
        {
            show_id();
            show_test();
            showgrid();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                string s = "select pname,tname from test1_details where pid=" + comboBox1.SelectedItem.ToString();
                cmd = new SqlCommand(s, con);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    txt_name.Text = dr[0].ToString();
                    comboBox2.Text = dr[1].ToString();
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
        public void showgrid()
        {
            try
            {
                con.Open();
                string s = "select * from diagnosis_details ";
                cmd = new SqlCommand(s, con);
                dr = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(dr);
                dg3.DataSource = dt;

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
                String s = "insert into diagnosis_details values (@pid,@pname,@tname,@tdate,@medi)";
                cmd = new SqlCommand(s, con);
                cmd.Parameters.AddWithValue("@pid", comboBox1.Text);
                cmd.Parameters.AddWithValue("@pname", txt_name.Text);
                cmd.Parameters.AddWithValue("@tname", comboBox2.Text);
                cmd.Parameters.AddWithValue("@tdate", dt1.Text);
                cmd.Parameters.AddWithValue("@medi", txtmd.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Inserted Successfully");
                comboBox1.Text = string.Empty;
                txt_name.Clear();
                comboBox2.Text = string.Empty;
                txtmd.Clear();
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

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                String s = "delete diagnosis_details where pid=@pid";
                cmd = new SqlCommand(s, con);
                cmd.Parameters.AddWithValue("@pid", comboBox1.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Deleted Successfully");
                //txt_id.Clear();
                comboBox1.Text = string.Empty;
                txt_name.Clear();
                comboBox2.Text = string.Empty;
                txtmd.Clear();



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


        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                string s = "select * from diagnosis_details where pname LIKE '" + txt_search2.Text + "%'";
                cmd = new SqlCommand(s, con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                cmd.Parameters.AddWithValue("@pname", txt_name.Text);
                da.Fill(ds);
                dg3.DataSource = ds.Tables[0];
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

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                string s = "update diagnosis_details set pname=@pname,tname=@tname,tdate=@tdate,medi=@medi where pid=@pid";
                //string s1="update patient set pname='abc' where pid=1";
                cmd = new SqlCommand(s, con);
                cmd.Parameters.AddWithValue("@pid", comboBox1.Text);
                cmd.Parameters.AddWithValue("@pname", txt_name.Text);
                cmd.Parameters.AddWithValue("@tname", comboBox2.Text);
                cmd.Parameters.AddWithValue("@tdate", dt1.Text);
                cmd.Parameters.AddWithValue("@medi", txtmd.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Updated Successfully");
                comboBox1.Text = string.Empty;
                txt_name.Clear();
                comboBox2.Text = string.Empty;
                txtmd.Clear();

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

        private void dg3_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            indexrow = e.RowIndex;
            DataGridViewRow row = dg3.Rows[indexrow];

            comboBox1.Text = row.Cells[1].Value.ToString();
            txt_name.Text = row.Cells[2].Value.ToString();
            comboBox2.Text = row.Cells[3].Value.ToString();
            dt1.Text = row.Cells[4].Value.ToString();
            txtmd.Text = row.Cells[5].Value.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            showgrid();
            txt_search2.Clear();
        }

        }

      /* private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                string s = "select tname from test1_details where pid=" + comboBox1.SelectedItem.ToString();
                cmd = new SqlCommand(s, con);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    //txt_name.Text = dr[0].ToString();
                    comboBox2.Text = dr[0].ToString();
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
        }*/

       


        
    }

