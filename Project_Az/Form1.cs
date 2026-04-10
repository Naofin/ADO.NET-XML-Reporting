using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project_Az
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void masterDetailsToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmMasterDetails frmMasterDetails = new frmMasterDetails();
            frmMasterDetails.Show();
            frmMasterDetails.MdiParent = this;
            //new frmMasterDetails { TheForm = this }.ShowDialog();
        }

        private void showDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowData frmShowData = new frmShowData();
            frmShowData.Show();
            frmShowData.MdiParent = this;
        }

        private void employeeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEmployee_SP es = new frmEmployee_SP();
            es.Show();
            es.MdiParent = this;

        }

        private void studentInfformationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmStudentReport sr = new frmStudentReport();
            sr.Show();
            sr.MdiParent = this;
        }

        private void employeeInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEmployeeReport er=new frmEmployeeReport();
            er.Show();
            er.MdiParent = this;
        }

        private void cityToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCityEntry frmCityEntry = new frmCityEntry();
            frmCityEntry.Show();
            frmCityEntry.MdiParent = this;
        }

        private void studentBasicInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmStudentBasicInformationReport sr = new frmStudentBasicInformationReport();
            sr.Show();
            sr.MdiParent = this;
        }

        private void patientInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PatientInfoRepo patientInfoRepo = new PatientInfoRepo();
            patientInfoRepo.Show();
            patientInfoRepo.MdiParent = this;
        }
    }
}
