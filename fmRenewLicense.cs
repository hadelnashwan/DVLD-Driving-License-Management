using BussinsLayer;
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

namespace DVLD_Project.License.Local_License
{
    public partial class fmRenewLicense : Form
    {
        private int _LicenseID=-1,_NewLicenseID=-1;
        public fmRenewLicense()
        {
            InitializeComponent();
        }

        private void linklbLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            fmShowLicenseHisotry form = new fmShowLicenseHisotry(_LicenseID);
            form.ShowDialog();
        }

        private void linklbShowNewLicense_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            fmLicenseInfo form = new fmLicenseInfo(_NewLicenseID);
            form.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void fmRenewLicense_Load(object sender, EventArgs e)
        {
            ctrDriverLicenseInfoWithFilters1.txtLicenseIDFocus();

            lbApplicationDate.Text = DateTime.Now.ToShortDateString();
            lbIssueDate.Text=lbApplicationDate.Text;

            lbExpireationDate.Text = "???";
            lbApplicationFees.Text = clsApplicationTypeBussins.Find((int)clsApplicationsBusiness.enApplicationType.RenewDrivingLicense).Fees.ToString();
            lbCreatedBy.Text = clsGlobal.CurrentUser.UserName;
        }

        private void ctrDriverLicenseInfoWithFilters1_OnLicenseSelected(int obj)
        {
            int SelectedLicenseID = obj;
            _LicenseID = ctrDriverLicenseInfoWithFilters1.LicenseID;
            lbOldLicenseID.Text = SelectedLicenseID.ToString();
            linklbLicenseHistory.Enabled = (SelectedLicenseID != -1);

            if(SelectedLicenseID==-1)
            {
                return;
            }

            int DefaultValidityLength = ctrDriverLicenseInfoWithFilters1.SelectedLicenseInfo.DefaultValidityLength;
            lbExpireationDate.Text=DateTime.Now.AddYears(DefaultValidityLength).ToShortDateString();
            lbLicenseFees.Text = (Convert.ToSingle(lbApplicationFees.Text)).ToString();
            tbNotes.Text = ctrDriverLicenseInfoWithFilters1.SelectedLicenseInfo.Notes;


            if(!ctrDriverLicenseInfoWithFilters1.SelectedLicenseInfo.IsLicenseExpired())
            {
                MessageBox.Show("Selected License is not yet expired , it will Expire on: " + ctrDriverLicenseInfoWithFilters1.SelectedLicenseInfo.ExpirationDate.ToShortDateString(), "Not allowed",MessageBoxButtons.OK,MessageBoxIcon.Error);
                btnRenew.Enabled = false;
                return;
            }

            if(!ctrDriverLicenseInfoWithFilters1.SelectedLicenseInfo.IsActive)
            {
                MessageBox.Show("Selected License is not Not Active , Choose ", "Not alowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRenew.Enabled = false;
                return;
            }

            btnRenew.Enabled = true;
        }

        private void btnRenew_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are you sure you want to Renew the license?","Confirm",MessageBoxButtons.YesNo,MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            clsLicenseBusiness NewLicense = ctrDriverLicenseInfoWithFilters1.SelectedLicenseInfo.RenewLicense(tbNotes.Text,clsGlobal.CurrentUser.UserID);

            if (NewLicense == null)
            {
                MessageBox.Show("Faild to Renew the License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lbApplicationDate.Text=clsApplicationsBusiness.FindApplication(NewLicense.ApplicationID).ApplicationDate.ToString();
            _NewLicenseID = NewLicense.LicenseID;
            lbRenewLicenseID.Text = _NewLicenseID.ToString();
            MessageBox.Show("Licenseed Renewed SuccessFully with ID=" + _NewLicenseID, "Information",MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnRenew.Enabled = false;
            ctrDriverLicenseInfoWithFilters1.FilterEnabled = false;
            ctrDriverLicenseInfoWithFilters1.FilterEnabled = true;


        }
    }
}
