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
    public partial class Report : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-I7SKLSC6;Initial Catalog=health_care;Integrated Security=True");
        SqlCommand cmd;
        SqlDataReader dr;
        public Report()
        {
            InitializeComponent();
        }

       

        private void Report_Load(object sender, EventArgs e)
        {

            this.reportViewer1.RefreshReport();
        }

        private DataTable Test_Details()
        {
            DataTable dt = new DataTable();
            con.Open();
            cmd = new SqlCommand("select pid,pname,tname,tdate,tcost,Dname from test1_details where tdate between'"+dateTimePicker1.Text+"'and '"+dateTimePicker2.Text+"'",con);
            dr = cmd.ExecuteReader();
            dt.Load(dr);
            return dt;
            //con.Close();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            ReportDataSource test_details = new ReportDataSource("DataSet1",Test_Details());
            reportViewer1.LocalReport.ReportPath = @"C:\Users\ASUS\documents\visual studio 2010\Projects\E Health Care\Report2.rdlc";
            reportViewer1.LocalReport.DataSources.Add(test_details);
            reportViewer1.RefreshReport();
        }
    }
}
