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
    public partial class Bill : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-I7SKLSC6;Initial Catalog=health_care;Integrated Security=True");
        SqlCommand cmd;
        SqlDataReader dr;
        public Bill()
        {
            InitializeComponent();
        }

        private void Bill_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'health_careDataSet.test1_details' table. You can move, or remove it, as needed.
            //this.test1_detailsTableAdapter.Fill(this.health_careDataSet.test1_details);
           // srno();
            Bill_generate();
            lbldr.Visible = false;
            
        }
        /*public void srno()
        {
            string s = "select * from  bill_details where receipt_no=(select max(receipt_no) from bill_details) ";

        }*/

        public void Bill_generate()
        {
            try
            {
                con.Open();
                string s = "select pid from patient";
                //string s2 = "select Dname from test1_details";
                cmd = new SqlCommand(s, con);
                //cmd2 = new SqlCommand(s2, con);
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

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            lbldr.Visible = true;
            try
            {
                con.Open();
                string s = "select pname,pmob,padd from patient where pid=" + comboBox1.SelectedItem.ToString();
                //string s1 = "select Dname from test1_details where pid=" + comboBox1.SelectedItem.ToString();
                cmd = new SqlCommand(s, con);
                //cmd3 = new SqlCommand(s1,con);

                dr = cmd.ExecuteReader();
                //dr1 = cmd2.ExecuteReader();
                while (dr.Read())
                {
                    txt_name.Text = dr[0].ToString();
                    txt_mob.Text = dr[1].ToString();
                    txt_add.Text = dr[2].ToString();
                    //textBox1.Text = dr[3].ToString();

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
            showgrid();
            

        }

        public void showgrid()
        {

            try
            {
                con.Open();

                string s = "select tname,tdate, tcost from test1_details where pid=@pid";
                //string s = "select * from test1_details where pid=@pid";

                cmd = new SqlCommand(s, con);
                cmd.Parameters.AddWithValue("@pid", comboBox1.SelectedItem.ToString());
                //cmd.Parameters.AddWithValue("@tname", );
                dr = cmd.ExecuteReader();
                DataTable dt = new DataTable();

                //dt.Columns.Add("Sr_no", typeof(int));

                //dt.Columns["Sr_No"].AutoIncrement = true;
                //dt.Columns["Sr_No"].AutoIncrementSeed = 1;
                dt.Columns.Add("tname", typeof(string));
                dt.Columns.Add("tdate", typeof(DateTime));
                dt.Columns.Add("tcost", typeof(int));

                dt.Load(dr);
                dg4.DataSource = dt;
                /*while (dr.Read())
                {
                    DataRow drow = dt.NewRow();
                    drow["Particulars"]=dr["tname"];
                    drow["Date"] = dr["tdate"];
                    drow["Cost"] = dr["tcost"];
                    dt.Rows.Add(drow);
                }



               
                 
                dataGridView1.DataSource = dt;
                dataGridView1.databiBind();*/


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }

            total();
        }

        string Total;
        int GrandTotal;
        public void total()
        {
            con.Open();
            try
            {
                string s = "select tcost from test1_details where pid=" + comboBox1.SelectedItem.ToString();
                //string s = "select * from test1_details where pid=@pid";

                cmd = new SqlCommand(s, con);
                cmd.Parameters.AddWithValue("@pid", comboBox1.SelectedItem.ToString());
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    Total = dr[0].ToString();
                    GrandTotal = GrandTotal + int.Parse(Total);


                }
                label9.Text = GrandTotal.ToString();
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
        Bitmap bmp;
        private void button1_Click(object sender, EventArgs e)
        {
           Bill bi = new Bill();
            bi.Close();
            Graphics g = this.CreateGraphics();
            bmp = new Bitmap(this.Size.Width, this.Size.Height, g);
            Graphics mg = Graphics.FromImage(bmp);
            mg.CopyFromScreen(this.Location.X, this.Location.Y, 0, 0, this.Size);
            printPreviewDialog1.ShowDialog();
            try
            {
            con.Open();
                string s = "insert into bill_details values (@date,@pid,@pname,@padd,@pmob,@Dname,@amount)";
                cmd = new SqlCommand(s, con);
                

                cmd.Parameters.AddWithValue("@date", dateTimePicker1.Text);
                cmd.Parameters.AddWithValue("@pid", comboBox1.Text);
                cmd.Parameters.AddWithValue("@pname", txt_name.Text);
                cmd.Parameters.AddWithValue("@padd", txt_add.Text);
                cmd.Parameters.AddWithValue("@pmob", txt_mob.Text);
                cmd.Parameters.AddWithValue("@Dname", lbldr.Text);
               // cmd.Parameters.AddWithValue("@tname",dg4.DataSource);
                //cmd.Parameters.AddWithValue("@tdate",dg4.DataSource);
                //cmd.Parameters.AddWithValue("@tcost", dg4.DataSource);
                cmd.Parameters.AddWithValue("@amount", label9.Text);
                cmd.ExecuteNonQuery();
                

                MessageBox.Show("Bill Added ");
                dateTimePicker1.Text = string.Empty;
                comboBox1.Text = string.Empty;
                txt_name.Clear();
                lbldr.Text = string.Empty;
                txt_add.Clear();
                txt_mob.Clear();
                label9.Text = string.Empty;
                dg4.DataSource = string.Empty;
                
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

       

       private void printDocument1_PrintPage_1(object sender, System.Drawing.Printing.PrintPageEventArgs e)
       {
           e.Graphics.DrawImage(bmp, 100, 150);
       }

       
        

        

        

        

       
        }
    
    }

