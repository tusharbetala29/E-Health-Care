using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace E_Health_Care
{
    public partial class Doctor_details : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-I7SKLSC6;Initial Catalog=health_care;Integrated Security=True");
        SqlCommand cmd;
        SqlDataReader dr;
        int indexrow;
        public Doctor_details()
        {
            InitializeComponent();
        }
        public void showgrid()
        {
            try
            {
                con.Open();
                string s = "select * from doctor1_details ";
                cmd = new SqlCommand(s, con);
                dr = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(dr);
                dg5.DataSource = dt;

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
        private void Doctor_details_Load(object sender, EventArgs e)
        {
            showgrid();
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                String s="insert into doctor1_details values(@Dname,@Dage,@Dgender,@Dyear,@Dmob_no,@Dadd)";
                cmd = new SqlCommand(s, con);
                cmd.Parameters.AddWithValue("Dname", txtname.Text);
                cmd.Parameters.AddWithValue("Dage", txtage.Text);
                cmd.Parameters.AddWithValue("Dgender", comboBox1.Text);
                cmd.Parameters.AddWithValue("Dyear", txtyear.Text);
                cmd.Parameters.AddWithValue("Dmob_no", txtph.Text);
                cmd.Parameters.AddWithValue("Dadd", txtadd.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Doctor Detail Added Successfully ");
                txtname.Clear();
                txtage.Clear();
                comboBox1.Text = string.Empty;
                txtyear.Clear();
                txtph.Clear();
                txtadd.Clear();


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

        private void btnref_Click(object sender, EventArgs e)
        {
            showgrid();
            txtsearch.Clear();
        }

        private void txtsearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                string s = "select * from doctor1_details where Dname LIKE '" + txtsearch.Text + "%'";
                cmd = new SqlCommand(s, con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                cmd.Parameters.AddWithValue("@Dname", txtname.Text);
                da.Fill(ds);
                dg5.DataSource = ds.Tables[0];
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

        private void btn2_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                string s = "update doctor1_details set Dname=@Dname,Dage=@Dage,Dgender=Dgender,Dyear=@Dyear,Dmob_no=@Dmob_no,Dadd=@Dadd where Did=@Did";
                //string s1="update patient set pname='abc' where pid=1";
                cmd = new SqlCommand(s, con);
                cmd.Parameters.AddWithValue("@Did", txtid.Text);
                cmd.Parameters.AddWithValue("@Dname", txtname.Text);
                cmd.Parameters.AddWithValue("@Dage", txtage.Text);
                cmd.Parameters.AddWithValue("@Dgender", comboBox1.Text);
                //cmd.Parameters.AddWithValue("@Dyear", txtyear.Text);
                cmd.Parameters.AddWithValue("@Dyear", txtyear.Text);
                cmd.Parameters.AddWithValue("@Dmob_no", txtph.Text);
                cmd.Parameters.AddWithValue("@Dadd", txtadd.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Updated Successfully");
                comboBox1.Text = string.Empty;
                txtname.Clear();
                comboBox1.Text = string.Empty;
                txtyear.Clear();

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

        private void btn3_Click(object sender, EventArgs e)
        {
            try{
            con.Open();
                String s = "delete doctor1_details where Did=@Did";
                cmd = new SqlCommand(s, con);
                cmd.Parameters.AddWithValue("@Did", txtid.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Deleted Successfully");
                //txt_id.Clear();
                comboBox1.Text = string.Empty;
                txtname.Clear();
//                comboBox2.Text = string.Empty;

                txtph.Clear();
                //doctorname.Text = string.Empty;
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

        private void dg5_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            indexrow = e.RowIndex;
            DataGridViewRow row = dg5.Rows[indexrow];
            txtid.Text = row.Cells[0].Value.ToString();
            txtname.Text = row.Cells[1].Value.ToString();
            txtage.Text = row.Cells[2].Value.ToString();
            comboBox1.Text = row.Cells[3].Value.ToString();
            txtyear.Text = row.Cells[4].Value.ToString();
            txtph.Text = row.Cells[5].Value.ToString();
            txtadd.Text = row.Cells[6].Value.ToString();
        }

        
    }
}
