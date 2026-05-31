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
    public partial class Patient : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-I7SKLSC6;Initial Catalog=health_care;Integrated Security=True");
        SqlCommand cmd,cmd1,cmd2,cmd3,cmd4;
        SqlDataReader dr;
        int indexrow;
        public Patient()
        {
            InitializeComponent();
        }
        public void showgrid()
        {
            try
            {
                con.Open();
                string s = "select * from patient ";
                cmd = new SqlCommand(s, con);
                dr = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(dr);
                dg1.DataSource = dt;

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
                String s = "insert into patient values (@pname,@pdob,@page,@pmob,@pgender,@padd)";
                cmd = new SqlCommand(s, con);
               
                cmd.Parameters.AddWithValue("@pname", txt_name.Text);
                cmd.Parameters.AddWithValue("@pdob", dateTimePicker1.Text);
                cmd.Parameters.AddWithValue("@page", txt_age.Text);
                cmd.Parameters.AddWithValue("@pmob", txt_phone.Text);
                cmd.Parameters.AddWithValue("@pgender", comboBox1.Text);
                cmd.Parameters.AddWithValue("@padd", txt_add.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Patient Added ");
                //txt_id.Clear();
                txt_name.Clear();
                dateTimePicker1.Text = string.Empty;
                txt_age.Clear();
                txt_phone.Clear();
                comboBox1.Text = string.Empty;
                txt_add.Clear();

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

       /* private void dg1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = this.dg1.Rows[e.RowIndex];
                txt_id.Text = row.Cells["pid"].Value.ToString();
                txt_name.Text = row.Cells["pname"].Value.ToString();
                txt_phone.Text = row.Cells["pmob"].Value.ToString();
                comboBox1.Text = row.Cells["pgender"].Value.ToString();
                txt_add.Text = row.Cells["padd"].Value.ToString();
            }
        }*/

        private void btn_edit_Click(object sender, EventArgs e)
        {
            

            try
          
            {
                con.Open();
                string s = "update patient set pname=@pname,pdob=@pdob,page=@page,pmob=@pmob,pgender=@pgender,padd=@padd where pid=@pid";
                    //string s1="update patient set pname='abc' where pid=1";
                
                cmd = new SqlCommand(s, con);
                string s2 = "update test1_details set pname=@pname where pid=@pid";
                cmd1 = new SqlCommand(s2, con);
                string s3 = "update diagnosis_details set pname=@pname where pid=@pid";
                cmd2 = new SqlCommand(s3, con);
                cmd1.Parameters.AddWithValue("@pid", txt_id.Text);
                cmd1.Parameters.AddWithValue("@pname", txt_name.Text);
                cmd2.Parameters.AddWithValue("@pid", txt_id.Text);
                cmd2.Parameters.AddWithValue("@pname", txt_name.Text);
              //cmd.Parameters.AddWithValue("@pid",comboBox2.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@pid", txt_id.Text);
                cmd.Parameters.AddWithValue("@pname", txt_name.Text);
                cmd.Parameters.AddWithValue("@pdob",dateTimePicker1.Text);
                cmd.Parameters.AddWithValue("@page",txt_age.Text);
                cmd.Parameters.AddWithValue("@pmob", txt_phone.Text);
                cmd.Parameters.AddWithValue("@pgender", comboBox1.Text);
                cmd.Parameters.AddWithValue("@padd", txt_add.Text);
                cmd.ExecuteNonQuery();
                cmd1.ExecuteNonQuery();
                cmd2.ExecuteNonQuery();
                MessageBox.Show("Updated Patient");
                //txt_id.Clear();
                txt_name.Clear();
                txt_age.Clear();
                txt_phone.Clear();
                comboBox1.Text = string.Empty;
                txt_add.Clear();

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

        private void Patient_Load(object sender, EventArgs e)
        {
            //MessageBox.Show("Welcome");
            showgrid();
            /*try
            {
                con.Open();
                string s = "select pid from patient";
                cmd = new SqlCommand(s, con);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    comboBox2.Items.Add(dr[0].ToString());
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }*/
        }

        private void btn_del_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                String s = "delete patient where pid=@pid";
                cmd = new SqlCommand(s, con);
                String s2 = "delete test1_details where pid=@pid";
                cmd3 = new SqlCommand(s2, con);
                String s3 = "delete diagnosis_detail where pid=@pid";
                cmd4 = new SqlCommand(s3, con);
                cmd.Parameters.AddWithValue("@pid", txt_id.Text);
                cmd.ExecuteNonQuery();
                cmd3.Parameters.AddWithValue("@pid", txt_id.Text);
                cmd3.ExecuteNonQuery();
                cmd4.Parameters.AddWithValue("@pid", txt_id.Text);
                cmd4.ExecuteNonQuery();
                MessageBox.Show("Patient Deleted");
                //txt_id.Clear();
                txt_name.Clear();
                txt_age.Clear();
                txt_phone.Clear();
                comboBox1.Text = string.Empty;
                txt_add.Clear();
                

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

        private void btn_search_Click(object sender, EventArgs e)
        {
            showgrid();
            txt_search.Clear();
        }

        private void txt_search_TextChanged(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                string s = "select * from patient where pname LIKE '" + txt_search.Text + "%'";
                cmd = new SqlCommand(s, con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                cmd.Parameters.AddWithValue("@pname", txt_name.Text);
                da.Fill(ds);
                dg1.DataSource = ds.Tables[0];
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

        private void dg1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            indexrow = e.RowIndex;
            DataGridViewRow row = dg1.Rows[indexrow];
            txt_id.Text = row.Cells[0].Value.ToString();
            txt_name.Text = row.Cells[1].Value.ToString();
            dateTimePicker1.Text = row.Cells[2].Value.ToString();
            txt_age.Text = row.Cells[3].Value.ToString();
            txt_phone.Text = row.Cells[4].Value.ToString();
            comboBox1.Text = row.Cells[5].Value.ToString();
            txt_add.Text = row.Cells[6].Value.ToString();

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            TimeSpan age = DateTime.Now - dateTimePicker1.Value;
            int years = DateTime.Now.Year - dateTimePicker1.Value.Year;
            if (dateTimePicker1.Value.AddYears(years) > DateTime.Now) years--;
            txt_age.Text = years.ToString();
        }















        public int PatientsName { get; set; }

        
    }
}


