using BussinsLayer;
using DVLD_Project.License;
using DVLD_Project.Login;
using DVLD_Project.People.Controls;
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
    public partial class fmReleaseDetainedLicense : Form
    {
        int _LicenseID = -1, _PersonID = -1;
        public fmReleaseDetainedLicense()
        {
            InitializeComponent();
        }
        public fmReleaseDetainedLicense(int LicenseID)
        {
            InitializeComponent();
            _LicenseID = LicenseID;
            ctrDriverLicenseInfoWithFilters1.LoadLicenseInfo(_LicenseID);
            ctrDriverLicenseInfoWithFilters1.FilterEnabled = false;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void linklbShowLicense_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            fmLicenseInfo form = new fmLicenseInfo(_LicenseID);
            form.ShowDialog();
        }

        private void ctrDriverLicenseInfoWithFilters1_OnLicenseSelected(int obj)
        {
            _LicenseID= obj;
            _PersonID = ctrDriverLicenseInfoWithFilters1.SelectedLicenseInfo.DriverInfo.PersonID;
            lbLicenseID.Text = _LicenseID.ToString();
            linklbShowLicense.Enabled = (_LicenseID != -1);

            if(_LicenseID==-1)
            {
                return;
            }

            if (!ctrDriverLicenseInfoWithFilters1.SelectedLicenseInfo.IsDetained)
            {
                MessageBox.Show("Selected License Is Not  detained , choose another one", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRelease.Enabled = false;
                return;
            }

            lbApplicationFees.Text = clsApplicationTypeBussins.Find((int) clsApplicationsBusiness.enApplicationType.ReleaseDetainedDrivingLicense).Fees.ToString();
            lbCretedBy.Text = clsGlobal.CurrentUser.UserName;
            lbDetainDate.Text = ctrDriverLicenseInfoWithFilters1.SelectedLicenseInfo.DetainedInfo.DetainDate.ToShortDateString() ;
            lbDetainID.Text = ctrDriverLicenseInfoWithFilters1.SelectedLicenseInfo.DetainedInfo.DetainID.ToString();
            lbLicenseID.Text = ctrDriverLicenseInfoWithFilters1.SelectedLicenseInfo.LicenseID.ToString();
            lbCretedBy.Text = ctrDriverLicenseInfoWithFilters1.SelectedLicenseInfo.DetainedInfo.CreatedByUserID.ToString();
            lbFineFees.Text = ctrDriverLicenseInfoWithFilters1.SelectedLicenseInfo.DetainedInfo.FineFees.ToString();
            lbTotalFees.Text = (Convert.ToSingle(lbApplicationFees.Text) + Convert.ToSingle(lbFineFees.Text)).ToString();  

            btnRelease.Enabled = true;
        }

        private void btnRelease_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to detain the license ", "Warring", MessageBoxButtons.YesNo) == DialogResult.No)
            {
                return;
            }

            int ApplicationID = -1;

            bool IsReleased = ctrDriverLicenseInfoWithFilters1.SelectedLicenseInfo.Release(clsGlobal.CurrentUser.UserID,ref ApplicationID);
            if (IsReleased)
            {
                MessageBox.Show("Released Successfully " , "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
             
            }
            else
            {
                MessageBox.Show("Something went wrong try again", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRelease.Enabled = false;
                return;
            }
            lbApplicationID.Text=ApplicationID.ToString();
            btnRelease.Enabled = false;
            ctrDriverLicenseInfoWithFilters1.FilterEnabled = false;
            linklbShowLicense.Enabled = true;
            
        }

        private void linklbShowLinkHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            fmShowLicenseHisotry form = new fmShowLicenseHisotry(_PersonID);
            form.ShowDialog();
        }
    }
    
}
