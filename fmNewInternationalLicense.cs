using BussinsLayer;
using DVLD_Project.License.Local_License.Controls;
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

namespace DVLD_Project.License.Internaonal_License
{
    public partial class fmNewInternationalLicense : Form
    {
        int _PersonID = -1,_InternationalLicenseID=-1,_ILID=-1;

        public fmNewInternationalLicense()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void linklbShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            fmShowLicenseHisotry form=new fmShowLicenseHisotry(_PersonID);
            form.ShowDialog();
        }

       

        private void btnIssue_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to issue","Information",MessageBoxButtons.YesNo)== DialogResult.No)
            {
               
                btnIssue.Enabled = true;
                return;
            }

            clsInternationalLinceseBussnis NewLicense = new clsInternationalLinceseBussnis();
            NewLicense.ApplicationDate = DateTime.Now;
            NewLicense.ApplicationPersonID = _PersonID;
            NewLicense.ApplicationStatus =(int) clsApplicationsBusiness.enApplicationStatus.Completed;
            NewLicense.LastStatusDate = DateTime.Now;
            NewLicense.ApplicationTypeID = (int)clsApplicationsBusiness.enApplicationType.NewInternationalLicense;
            NewLicense.PaidFees = clsApplicationTypeBussins.Find((int)clsApplicationsBusiness.enApplicationType.NewInternationalLicense).Fees;
            NewLicense.CreatedByUserID = clsGlobal.CurrentUser.UserID;




            NewLicense.IssueDate = DateTime.Now;
            NewLicense.ExpirationDate = DateTime.Now.AddYears(1);
            NewLicense.IsActive = true;
            NewLicense.DriverID = ctrDriverLicenseInfoWithFilters1.SelectedLicenseInfo.DriverID;
            NewLicense.IssueLocalDrivingLincese = ctrDriverLicenseInfoWithFilters1.SelectedLicenseInfo.LicenseID;
            NewLicense.CreatedByUserID=clsGlobal.CurrentUser.UserID;

            if (!NewLicense.Save())
            {
                MessageBox.Show("Failed to issue the License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                linklbShowLinceseInfo.Enabled = false;
                return;
            }

            _ILID = NewLicense.InternationalLicenseID;
            _InternationalLicenseID = NewLicense.InternationalLicenseID;
            lbILApplicationID.Text = NewLicense.ApplicationID.ToString();
            lbILicenseID.Text = NewLicense.InternationalLicenseID.ToString();
            lbApplicationDate.Text = DateTime.Now.ToShortDateString();
            lbExpireationDate.Text = NewLicense.ExpirationDate.ToShortDateString();
            lbIssueDate.Text = NewLicense.IssueDate.ToShortDateString();

            btnIssue.Enabled = false;
            MessageBox.Show("The License Issued Successfully", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ctrDriverLicenseInfoWithFilters1.FilterEnabled = false;
            linklbShowLinceseInfo.Enabled = true;
        }

        private void ctrDriverLicenseInfoWithFilters1_OnLicenseSelected(int obj)
        {
            _PersonID = ctrDriverLicenseInfoWithFilters1.SelectedLicenseInfo.DriverInfo.Person.ID;


            int SelectedLicenseID = obj;
          lbLocalLicenseID.Text = SelectedLicenseID.ToString();
            linklbShowLicenseHistory.Enabled = (SelectedLicenseID == -1);


            if (SelectedLicenseID == -1)
            {
                return;
            }

            lbCreatedBy.Text=clsGlobal.CurrentUser.UserName;
            lbApplicationFees.Text = clsApplicationTypeBussins.Find((int)clsApplicationsBusiness.enApplicationType.NewInternationalLicense).Fees.ToString();

            if (ctrDriverLicenseInfoWithFilters1.SelectedLicenseInfo.LicenseClass!=3)
            {
                MessageBox.Show("Selected License it should be Local driving license ", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnIssue.Enabled = false;

                return;
            }

            int ActiveInternationalLicenseID = clsInternationalLinceseBussnis.GetActiveInternationalDriverLicenses(ctrDriverLicenseInfoWithFilters1.SelectedLicenseInfo.DriverID);

            if (ActiveInternationalLicenseID!=-1)
            {
                MessageBox.Show("Person already has an active License with ID= "+ActiveInternationalLicenseID, "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnIssue.Enabled = false;
                linklbShowLinceseInfo.Enabled = false;
                _InternationalLicenseID = ActiveInternationalLicenseID;
                btnIssue.Enabled = false;
                return;
            }



          

            btnIssue.Enabled = true;
        }

        private void linklbShowLinceseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            fmDriverInternationalLicenseInfo form = new fmDriverInternationalLicenseInfo(_InternationalLicenseID);
            form.ShowDialog();
        }
    }
}
