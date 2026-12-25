using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BussinsLayer;
using DVLD_Project.License;

namespace DVLD_Project.Drivers
{
    public partial class fmListdrivers : Form
    {
        public fmListdrivers()
        {
            InitializeComponent();
        }

        private void fmListdrivers_Load(object sender, EventArgs e)
        {
            DataTable dt = DriverBusnis.GetAllDrivers();

            dgvDrivers.DataSource = dt;
            cbFilterBy.SelectedIndex = 0;
            lbNumberOfRecord.Text=dgvDrivers.Rows.Count.ToString();
            if(dgvDrivers.Rows.Count>0)
            {
                dgvDrivers.Columns[0].HeaderText = "Driver ID";
                dgvDrivers.Columns[0].Width = 60;

                dgvDrivers.Columns[1].HeaderText = "Person ID";
                dgvDrivers.Columns[1].Width = 90;


                dgvDrivers.Columns[2].HeaderText = "National No.";
                dgvDrivers.Columns[2].Width = 100;

                dgvDrivers.Columns[3].HeaderText = "Full Name";
                dgvDrivers.Columns[3].Width = 198;

                dgvDrivers.Columns[4].HeaderText = "Date";
                dgvDrivers.Columns[4].Width = 130;


                dgvDrivers.Columns[5].HeaderText = "Is Active";
                dgvDrivers.Columns[5].Width = 60;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void showPersonInfpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fmAddEditShow form = new fmAddEditShow(Convert.ToInt32(dgvDrivers.CurrentRow.Cells["PersonID"].Value));
            form.ShowDialog();
        }

        private void showLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fmShowLicenseHisotry form = new fmShowLicenseHisotry(Convert.ToInt32(dgvDrivers.CurrentRow.Cells["PersonID"].Value)) ;
            form.ShowDialog();
        }
    }
}
