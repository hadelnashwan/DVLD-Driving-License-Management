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
using DVLD_Project.Login;

namespace DVLD_Project.Applications.LocalDrivingApplication
{
    public partial class fmAddEditLocaldrivingLicenses : Form
    {

        enum enMode { AddNew = 0, Update = 1 }
        enMode mode;

        private int _LocalDrivingLicenseApplicationID = -1;
        private int _SelectedPersonID = -1;

        clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;
        public fmAddEditLocaldrivingLicenses(int LocalDrivingAppID)
        {
            _LocalDrivingLicenseApplicationID = LocalDrivingAppID;
            mode=enMode.Update;
            InitializeComponent();
        }

        public fmAddEditLocaldrivingLicenses()
        {
            mode=enMode.AddNew;
            InitializeComponent();
        }

        private void _FillLicenseInComboBox()
        {
            DataTable dtLicenseClasses = clsLicenseClass.GetAllLicenseClass();
            foreach(DataRow row in dtLicenseClasses.Rows)
            {
                cbLicenseClass.Items.Add(row["ClassName"]);
            }
        }
        private void _ResetDefaultValues()
        {
            _FillLicenseInComboBox();
            if (mode == enMode.AddNew)
            {
                lbFormMode.Text = "New Local Driving License Application ";
                this.Text = "New Local Driving License Application";
                _LocalDrivingLicenseApplication = new clsLocalDrivingLicenseApplication();
                ucPersonInfoCardWithFilter1.FilterFocus();
                tabCLocalLicense.Enabled = true;

                cbLicenseClass.SelectedIndex = 2;
                lbFees.Text = clsApplicationTypeBussins.Find((int)clsApplicationsBusiness.enApplicationType.NewDrivingLicense).Fees.ToString();
                lbApplicationDate.Text = DateTime.Now.ToShortDateString();
                lbCreatedBy.Text=clsGlobal.CurrentUser.UserName;
            }
            else
            {
                lbFormMode.Text = "Update Local Driving License Application";
                this.Text = "Update Local Driving License Application";
                tabCLocalLicense.Enabled = true;
                btnSave.Enabled = true;
            }
        }
        private void _LoadData()
        {
            //ucPersonInfoCardWithFilter1.FilterEnabled = false;
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingAppLicenseID(_LocalDrivingLicenseApplicationID);

            if(_LocalDrivingLicenseApplication==null)
            {
                MessageBox.Show("No Application with ID= " + _LocalDrivingLicenseApplicationID," Application Not Found");
                this.Close();
                return;
            }

            ucPersonInfoCardWithFilter1.LoadPersonInfo(_LocalDrivingLicenseApplication.ApplicationPersonID);
            lbID.Text = _LocalDrivingLicenseApplication.ApplicationPersonID.ToString();
            lbApplicationDate.Text = _LocalDrivingLicenseApplication.ApplicationDate.ToString();
            cbLicenseClass.SelectedIndex = cbLicenseClass.FindString(_LocalDrivingLicenseApplication.LicenseClassInfo.ClassName);
            lbFees.Text=_LocalDrivingLicenseApplication.PaidFees.ToString();
            lbCreatedBy.Text = clsUserBussinsLayer.FindUser(_LocalDrivingLicenseApplication.CreatedByUserID).ToString();
        }

        private void fmNewLocaldrivingLicensecs_Load(object sender, EventArgs e)
        {
            _ResetDefaultValues();
            if(mode==enMode.Update)
            {
                _LoadData();
            }
          
        }
     
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (mode == enMode.Update)
            {
                btnSave.Enabled = true;
                tabCLocalLicense.Enabled = true;
                tabCLocalLicense.SelectedTab = tabpApplicationInfo;
                return;
            }
            if(ucPersonInfoCardWithFilter1.PersonID!=-1)
            {
                btnSave.Enabled = true;
                tabCLocalLicense.Enabled = true;
                tabCLocalLicense.SelectedTab = tabCLocalLicense.TabPages["tabpApplicationInfo"];
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (ucPersonInfoCardWithFilter1.PersonID == -1)
            {
                MessageBox.Show("Select person first");
                return;
            }

            int licenseClassID = clsLicenseClass.Find(cbLicenseClass.Text).LicenseClassID;

            clsTestAppoinetmentBussinse test = new clsTestAppoinetmentBussinse();

            int ActiviApplicationID = clsApplicationsBusiness.GetActiveApplicationIDForLicenseClass(ucPersonInfoCardWithFilter1.PersonID, (int)clsApplicationsBusiness.enApplicationType.NewDrivingLicense, licenseClassID);
            if (ActiviApplicationID != -1)
            {
                MessageBox.Show("Chose Another License class , This person has a license with the same class with id={ucPersonInfoCardWithFilter1.PersonID}");
                cbLicenseClass.Focus();
                return;

            }

            if (!clsLicenseClass.IsLicenseExistByPersonID(_LocalDrivingLicenseApplication.LicenseClassID))
            {
                test.LocalDrivingLicenseApplicationID = _LocalDrivingLicenseApplicationID;
              test.ClassName =cbLicenseClass.Text;
              test.AppointmentDate = Convert.ToDateTime( lbApplicationDate.Text);
              test.PaidFees =float.Parse(lbFees.Text);
                test.FullName =ucPersonInfoCardWithFilter1.Name;
                test.IsLocked = false;
                test.TestTypeID = 1;
              test.CreatedByUserID =clsGlobal.CurrentUser.UserID;
                test.Save();
                _LocalDrivingLicenseApplication.ApplicationDate = Convert.ToDateTime(lbApplicationDate.Text);
                _LocalDrivingLicenseApplication.PaidFees = Convert.ToDouble(lbFees.Text);
                _LocalDrivingLicenseApplication.ApplicationPersonID = ucPersonInfoCardWithFilter1.PersonID;
                _LocalDrivingLicenseApplication.CreatedByUserID =clsUserBussinsLayer.FindUser(lbCreatedBy.Text).UserID;
                _LocalDrivingLicenseApplication.LicenseClassID = clsLicenseClass.Find(cbLicenseClass.Text).LicenseClassID;
                _LocalDrivingLicenseApplication.ApplicationStatus = 1;
                _LocalDrivingLicenseApplication.ApplicationTypeID = (int)clsApplicationsBusiness.enApplicationType.NewDrivingLicense;

                

                if (_LocalDrivingLicenseApplication.Save())
                {
                    lbID.Text = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
                    mode = enMode.Update;
                    lbFormMode.Text = "Update Local Driving License Application";
                    MessageBox.Show("Done");
                }
                else
                {
                    MessageBox.Show("Something went wrong, try again");
                }
            }
           

        }
    }
}
