using BussinsLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project.Applications.LocalDrivingApplication
{
    public partial class ctrDrivingLicenseApplicationInfo : UserControl
    {
        private clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;

        private int _LocalDrivingLicenseApplicationID = -1;

        int _LicenseID;

        public  int LocalDrivingLicenseApplicationID
            {
            get { return _LocalDrivingLicenseApplicationID; }
            }

        public ctrDrivingLicenseApplicationInfo()
        {
            InitializeComponent();
        }

       public void LoadApplicationInfoByLocalDrivingAppID(int LocalDrivingLicenseApplicationID)
       {

            _LocalDrivingLicenseApplication=clsLocalDrivingLicenseApplication.FindByLocalDrivingAppLicenseID(LocalDrivingLicenseApplicationID);

            if(_LocalDrivingLicenseApplication==null)
            {
                _ResetLocalDrivingLicenseApplicationInfo();
                MessageBox.Show("No Application with ApplicationID= " + LocalDrivingLicenseApplicationID, "Warring");
                return;
            }

            _FillLocalDrivingLicenseApplicationInfo(); 
       }

       private void _FillLocalDrivingLicenseApplicationInfo()
       {
            _LicenseID = _LocalDrivingLicenseApplication.GetActiveLicenseID();

            linkLShowLicenseInfo.Enabled=( _LicenseID !=-1);

            lbLocaldrivinglicenseApplicationID.Text = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
            lbAppliedFor.Text = clsLicenseClass.Find(_LocalDrivingLicenseApplication.LicenseClassID).ClassName;
            lbPassedTest.Text = _LocalDrivingLicenseApplication.GetPassedTest().ToString();
            lbFees.Text=_LocalDrivingLicenseApplication.PaidFees.ToString();
            lbApplicationID.Text=_LocalDrivingLicenseApplication.ApplicationID.ToString();
            lbStatusDate.Text=_LocalDrivingLicenseApplication.LastStatusDate.ToShortDateString();
            lbType.Text=_LocalDrivingLicenseApplication.ApplicationTypeInfo.Title;
            lbDate.Text=_LocalDrivingLicenseApplication.ApplicationDate.ToShortDateString();
            lbCreatedByUser.Text=_LocalDrivingLicenseApplication.CreatedByUserInfo.UserName;
            lbStatus.Text=_LocalDrivingLicenseApplication.StatusText.ToString();
            lbApplicant.Text=clsPersonBussinsLayer.FindPersonByID(_LocalDrivingLicenseApplication.PersonID).FullName();
       }

       private void _ResetLocalDrivingLicenseApplicationInfo()
       {
            _LocalDrivingLicenseApplicationID = -1;
            lbLocaldrivinglicenseApplicationID.Text = "[????]";
            lbAppliedFor.Text = "[????]";

       }

        private void linkLShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void linklViewPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            fmAddEditShow form = new fmAddEditShow(_LocalDrivingLicenseApplication.PersonID);
            form.ShowDialog();
        }
    }
}
