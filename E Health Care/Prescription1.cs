using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using Microsoft.Reporting.WinForms;

namespace E_Health_Care
{
    public partial class Prescription1 : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-I7SKLSC6;Initial Catalog=health_care;Integrated Security=True");
        SqlCommand cmd1,cmd,cmd2;
        SqlDataReader dr1,dr,dr2;
        public Prescription1()
        {
            InitializeComponent();
        }

        private void Prescription1_Load(object sender, EventArgs e)
        {
            id();

            this.reportViewer1.RefreshReport();
        }
        public void id()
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

        private DataTable Patient_details()
        {
            DataTable dt = new DataTable();
            con.Open();
            cmd1 = new SqlCommand("select pname,page,pmob,pgender,padd from patient where pid=@pid",con);
            cmd1.Parameters.AddWithValue("@pid",comboBox1.SelectedItem.ToString());
            dr1 = cmd1.ExecuteReader();
            dt.Load(dr1);
            return dt;
        }
        private DataTable Diagnosis_details()
        {
            DataTable dt = new DataTable();
            //con.Open();
            cmd2 = new SqlCommand("select tname,medi from diagnosis_details where pid=@pid", con);
            cmd2.Parameters.AddWithValue("@pid", comboBox1.SelectedItem.ToString());
            dr2 = cmd2.ExecuteReader();
            dt.Load(dr2);
            return dt;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ReportDataSource patient = new ReportDataSource("DataSet1", Patient_details());
            ReportDataSource diagnosis = new ReportDataSource("DataSet2", Diagnosis_details());
            reportViewer1.LocalReport.ReportPath = @"C:\Users\ASUS\documents\visual studio 2010\Projects\E Health Care\Report3.rdlc";
            reportViewer1.LocalReport.DataSources.Add(patient);
            reportViewer1.LocalReport.DataSources.Add(diagnosis);
            reportViewer1.RefreshReport();
        }
    }
}
