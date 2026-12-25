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

namespace DVLD_Project.License
{
    public partial class ctrDriverLicenseHistory : UserControl
    {
        private int _DriverID;
        private DriverBusnis _Driver;
        private DataTable _dtDriverLocalLicenseHistory;
        private DataTable _dtDriverInternationalLicenseHistory;



        public ctrDriverLicenseHistory()
        {
            InitializeComponent();
        }

        private void _LoadLocalLicenseInfo()
        {
            _dtDriverLocalLicenseHistory = DriverBusnis.GetLicenses(_DriverID);

            dgvLocal.DataSource = _dtDriverLocalLicenseHistory;
            lbNumberOfRecords.Text=dgvLocal.Rows.Count.ToString();

            if (dgvLocal.Rows.Count > 0)
            {
                dgvLocal.Columns[0].HeaderText = "Lic ID";
                dgvLocal.Columns[0].Width = 80;

                dgvLocal.Columns[1].HeaderText = "App ID";
                dgvLocal.Columns[1].Width = 90;

                dgvLocal.Columns[2].HeaderText = "Class Name";
                dgvLocal.Columns[2].Width = 190;

                dgvLocal.Columns[3].HeaderText = "Issue Date";
                dgvLocal.Columns[3].Width = 150;

                dgvLocal.Columns[4].HeaderText = "Expiration Date";
                dgvLocal.Columns[4].Width = 180;

                dgvLocal.Columns[5].HeaderText = "Is Active";
                dgvLocal.Columns[5].Width = 80;
            }


        }
        
        private void _LoadInternationalLicenseInfo()
        {
           _dtDriverInternationalLicenseHistory = DriverBusnis.GetInternationalLicenses(_DriverID);

           dgvInternatonalLicense.DataSource = _dtDriverInternationalLicenseHistory;
            lbNumberOfRecords.Text = dgvInternatonalLicense.Rows.Count.ToString();
            dgvInternatonalLicense.Columns[7].Visible = false;
            dgvInternatonalLicense.Columns[3].Visible = false;


            if (dgvInternatonalLicense.Rows.Count > 0)
            {
                dgvInternatonalLicense.Columns[0].HeaderText = "Int.Lic ID";
                dgvInternatonalLicense.Columns[0].Width = 80;

                dgvInternatonalLicense.Columns[1].HeaderText = "App ID";
                dgvInternatonalLicense.Columns[1].Width = 90;

                dgvInternatonalLicense.Columns[3].HeaderText = "L.License ID";
                dgvInternatonalLicense.Columns[3].Width = 80;

                dgvInternatonalLicense.Columns[4].HeaderText = "Issue Date";
                dgvInternatonalLicense.Columns[4].Width = 150;

                dgvInternatonalLicense.Columns[5].HeaderText = "Expiration Date";
                dgvInternatonalLicense.Columns[5].Width = 180;

                dgvInternatonalLicense.Columns[6].HeaderText = "Is Active";
                dgvInternatonalLicense.Columns[6].Width = 80;
            }


        }

        public void LoadInfo(int DriverID)
        {
            _DriverID = DriverID;
            _Driver=DriverBusnis.FindDriverByID(_DriverID);
            if (_Driver == null)
            {
                MessageBox.Show("There is no driver with id = " + _DriverID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            _LoadLocalLicenseInfo();
            _LoadInternationalLicenseInfo();
        }


        public void LoadInfoByPersonID(int PersonID)
        {
            _Driver=DriverBusnis.FindDriverByPersonID(PersonID);

            if (_Driver == null)
            {
                MessageBox.Show("There is no driver linked with person id = " + PersonID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _DriverID = _Driver.DriverID;

            _LoadInternationalLicenseInfo();
            _LoadLocalLicenseInfo();
        }

        public void Clear()
        {
            _dtDriverLocalLicenseHistory.Clear();
            _dtDriverInternationalLicenseHistory.Clear();
        }
        private void ctrDriverLicenseHistory_Load(object sender, EventArgs e)
        {
            
            
        }

        private void LocalDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseID = (int)dgvLocal.CurrentRow.Cells[0].Value;
            fmLicenseInfo form = new fmLicenseInfo(LocalDrivingLicenseID);
            form.ShowDialog();
        }

        private void internatonalDrivingLicenseToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            int InternationalLicenseID = (int)dgvInternatonalLicense.CurrentRow.Cells[0].Value;
            fmLicenseInfo form = new fmLicenseInfo(InternationalLicenseID);
            form.ShowDialog();
        }
    }
}
