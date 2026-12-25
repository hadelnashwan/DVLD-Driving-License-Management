using BussinsLayer;
using DVLD_Project.License;
using DVLD_Project.Login;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project.Detined
{
    public partial class fmDetainLicense : Form
    {
        int _LicenseID = -1, _PersonID = -1; int _DetainedID=-1;
        public fmDetainLicense()
        {
            InitializeComponent();
        }

       
        private void fmDetainLicense_Load(object sender, EventArgs e)
        {
            lbDetainDate.Text= DateTime.Now.ToShortDateString();
            lbCretedBy.Text=clsGlobal.CurrentUser.UserName;
        }

        private void ctrDriverLicenseInfoWithFilters1_OnLicenseSelected(int obj)
        {
            _LicenseID= obj;

            lbLicenseID.Text = _LicenseID.ToString();

            linklbShowLinkHistory.Enabled = (_LicenseID != -1);

            if(_LicenseID==-1)
            {
                return;
            }

            _PersonID = ctrDriverLicenseInfoWithFilters1.SelectedLicenseInfo.DriverInfo.PersonID;

            if(ctrDriverLicenseInfoWithFilters1.SelectedLicenseInfo.IsDetained)
            {
                MessageBox.Show("Selected License Is Already detained , choose another one","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                btnDetain.Enabled = false;
                return;
            }

          


            tbFineFees.Focus();
            btnDetain.Enabled = true;

        }

        private void linklbShowPerson_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            fmLicenseInfo form = new fmLicenseInfo(_LicenseID);
            form.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       

        private void btnDetain_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to detain the license ", "Warring", MessageBoxButtons.YesNo) == DialogResult.No)
            {
                return;
            }

            _DetainedID = ctrDriverLicenseInfoWithFilters1.SelectedLicenseInfo.Detain(Convert.ToSingle(tbFineFees.Text),clsGlobal.CurrentUser.UserID);
          
            if(_DetainedID==-1)
            {
                MessageBox.Show("Something went wrong try again","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                btnDetain.Enabled = false;
                return;
            }
            lbDetainID.Text = _DetainedID.ToString();
            MessageBox.Show("License Detained Successfully with id=" + _DetainedID.ToString(), "Information", MessageBoxButtons.OK);
            btnDetain.Enabled = false;
            ctrDriverLicenseInfoWithFilters1.FilterEnabled = false;
            tbFineFees.Enabled = false;
            linklbShowPerson.Enabled = true;
        }

        private void linklbShowLinkHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            fmShowLicenseHisotry form= new fmShowLicenseHisotry(_PersonID);
            form.ShowDialog();
        }
    }
}
