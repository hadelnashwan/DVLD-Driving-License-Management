using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BussinsLayer;

namespace DVLD_Project.Applications.LocalDrivingApplication
{
    public partial class ctrDriverLicenseInfo : UserControl
    {
        private int _LicenseID;

        private clsLicenseBusiness _License;
        public clsLicenseBusiness SelectedLicenseInfo
        { get { return _License; } }
        public int LicenseID
        {
            get { return _LicenseID; }
            set { _LicenseID = value; }
        }

        clsLocalDrivingLicenseApplication app;

       
        public ctrDriverLicenseInfo()
        {
            InitializeComponent();
        }

        private void _LoadPersonImage()
        {
            if(_License.DriverInfo.Person.Gendor==0)
            {
                pbPersonInfo.Image = Properties.Resources.icons8_ask_48;
            }
            else
            {
                pbPersonInfo.Image = Properties.Resources.icons8_inquiry_48;
            }

            string imagePath = _License.DriverInfo.Person.ImagePath;
            if(imagePath!="")
                if(File.Exists(imagePath))
                    pictureBox1.Image = Image.FromFile(imagePath);
            else
                 MessageBox.Show("Could not find image file: " + imagePath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                

        }


        public void LoadData(int LicenseID)
        {
            _LicenseID = LicenseID;
            _License = clsLicenseBusiness.FindLicense(_LicenseID);

            if(_License==null)
            {
                MessageBox.Show("Could not find License ID= "+_LicenseID.ToString(),"Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                _LicenseID = -1;
                return;
            }

            lbLicenseClassID.Text = _License.LicenseID.ToString();
            lbIsActive.Text = _License.IsActive?"Yes":"No";
           lbIsDetained.Text = _License.IsDetained ? "Yes" : "No"; ;
         lbClass.Text = _License.LicenseClassInfo.ClassName;
            lbName.Text=_License.DriverInfo.Person.FullName();
            lbNationalNO.Text= _License.DriverInfo.Person.NationalNo;
            lbGendor.Text = _License.DriverInfo.Person.Gendor==0?"Male":"Female";
            lbDateOfBirth.Text = _License.DriverInfo.Person.DateOfBirth.ToShortDateString();
            lbDriverID.Text = _License.DriverInfo.DriverID.ToString();
            lbIssueDate.Text=_License.IssueDate.ToShortDateString();
            lbExpireDate.Text = _License.ExpirationDate.ToShortDateString();
            lbIssueReson.Text = _License.IssueReasonText;
            lbNotes.Text = _License.Notes==""?"No Notes":_License.Notes;

            _LoadPersonImage();
        }
    }
}
