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
    public partial class HomePage : Form
    {
        public HomePage()
        {
            InitializeComponent();
        }

        private void patientsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Patient pa = new Patient();
            pa.Show();
        }

        private void doctorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Doctor_details dt = new Doctor_details();
            dt.Show();
        }

        private void testToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Test t = new Test();
            t.Show();
        }

        private void reportToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Report r = new Report();
            r.Show();
        }

        private void diagnosisToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Diagnosis dg = new Diagnosis();
            dg.Show();
        }

        private void prescriptionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Prescription1 p = new Prescription1();
            p.Show();
        }

        private void billToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Bill b = new Bill();
            b.Show();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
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
