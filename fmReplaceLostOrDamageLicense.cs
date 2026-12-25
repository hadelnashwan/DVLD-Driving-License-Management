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

namespace DVLD_Project.Applications.Replace_Lost___Demaged_License
{
    public partial class fmReplaceLostOrDamageLicense : Form
    {
        private int _LicenseID = -1, _NewLicenseID = -1;
        clsLicenseBusiness oldLicense;
        public fmReplaceLostOrDamageLicense()
        {
            InitializeComponent();
        }

        private void linkLbLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            fmShowLicenseHisotry form = new fmShowLicenseHisotry(_LicenseID);
            form.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private int _GetApplicationTypeID()
        {
            if (rbDamageLicense.Checked)
                return (int)clsApplicationsBusiness.enApplicationType.ReplaceDamagedDrivingLicense;
            else
                return (int)clsApplicationsBusiness.enApplicationType.RenewLostDrivingLicense;
        }

        private clsLicenseBusiness.enIssueReason _GetIssueReason()
        {
            if (rbDamageLicense.Checked)
               return  clsLicenseBusiness.enIssueReason.DamagedReplacement;
            else if (rbLostLicense.Checked)
               return clsLicenseBusiness.enIssueReason.LostReplaceement;

            return 0;
        }
        private void fmReplaceLostOrDamageLicense_Load(object sender, EventArgs e)
        {

            lbApplicationDate.Text = DateTime.Now.ToShortDateString();
            lbCreatedBy.Text = clsGlobal.CurrentUser.UserName;
            rbDamageLicense.Checked = true;
            
        }

        private void btnIssueReplaecment_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Renew the license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }
            oldLicense = clsLicenseBusiness.FindLicense(_LicenseID);
                clsLicenseBusiness NewLicense = ctrDriverLicenseInfoWithFilters1.SelectedLicenseInfo.Replace(_GetIssueReason(), clsGlobal.CurrentUser.UserID, oldLicense.ExpirationDate);

            if (NewLicense == null)
            {
                MessageBox.Show("Faild to Renew the License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lbApplicationDate.Text = clsApplicationsBusiness.FindApplication(NewLicense.ApplicationID).ApplicationDate.ToString();
            _NewLicenseID = NewLicense.LicenseID;
            MessageBox.Show("Licenseed Renewed SuccessFully with ID=" + _NewLicenseID, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            lbReplacedLicenseID.Text=_NewLicenseID.ToString();
            lbLRApplicationID.Text=NewLicense.ApplicationID.ToString();
            btnIssueReplaecment.Enabled = false;
            ctrDriverLicenseInfoWithFilters1.FilterEnabled = false;
            ctrDriverLicenseInfoWithFilters1.FilterEnabled = true;

        }

        private void ctrDriverLicenseInfoWithFilters1_OnLicenseSelected(int obj)
        {
            int SelectedID = obj;
            lbOldLicenseID.Text = SelectedID.ToString();
           _LicenseID= ctrDriverLicenseInfoWithFilters1.LicenseID;
            linkLbLicenseHistory.Enabled = (SelectedID != -1);
            if(SelectedID==-1)
            {
                return;
            }

            
            lbCreatedBy.Text=clsGlobal.CurrentUser.UserName;
            lbApplicationDate.Text = DateTime.Now.ToShortDateString();
            if (!ctrDriverLicenseInfoWithFilters1.SelectedLicenseInfo.IsActive)
            {
                MessageBox.Show("Selected License is not Not Active , Choose ", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnIssueReplaecment.Enabled = false;
                return;
            }

            btnIssueReplaecment.Enabled = true;
        }

        private void rbDamageLicense_CheckedChanged(object sender, EventArgs e)
        {

            lbTitle.Text = "Replacement for Damaged License";
            this.Text=lbTitle.Text;
            lbApplicationFees.Text =clsApplicationTypeBussins.Find(_GetApplicationTypeID()).Fees.ToString();

        }

        private void rbLostLicense_CheckedChanged(object sender, EventArgs e)
        {
            lbTitle.Text = "Replacement for Lost License";
            this.Text = lbTitle.Text;
            lbApplicationFees.Text = clsApplicationsBusiness.FindApplication(_GetApplicationTypeID()).PaidFees.ToString();

        }

        private void linkLbNewLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            fmLicenseInfo form = new fmLicenseInfo(_NewLicenseID);
            form.ShowDialog();
        }


    }
}
