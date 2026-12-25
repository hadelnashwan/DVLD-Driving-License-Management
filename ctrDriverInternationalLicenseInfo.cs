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
using System.IO;

namespace DVLD_Project.License.Internaonal_License.Controls
{
    public partial class ctrDriverInternationalLicenseInfo : UserControl
    {
        private int _IntLicenseID;

        private clsInternationalLinceseBussnis _License;
        public clsInternationalLinceseBussnis SelectedLicenseInfo
        { get { return _License; } }
        public int LicenseID
        {
            get { return _IntLicenseID; }
            set { _IntLicenseID = value; }
        }


        private void _LoadPersonImage()
        {
            if (_License.DriverInfo.Person.Gendor == 0)
            {
                pbPersonImage.Image = Properties.Resources.icons8_ask_48;
            }
            else
            {
                pbPersonImage.Image = Properties.Resources.icons8_inquiry_48;
            }

            string imagePath = _License.DriverInfo.Person.ImagePath;
            if (imagePath != "")
                if (File.Exists(imagePath))
                    pbPersonImage.Image = Image.FromFile(imagePath);
                else
                    MessageBox.Show("Could not find image file: " + imagePath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);


        }


        public void LoadData(int IntLicenseID)
        {
            _IntLicenseID = IntLicenseID;
            _License = clsInternationalLinceseBussnis.FindLicense(_IntLicenseID);

            if (_License == null)
            {
                MessageBox.Show("Could not find License ID= " + _IntLicenseID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _IntLicenseID = -1;
                return;
            }

            lbIntLicenseID.Text= _IntLicenseID.ToString();
            lbIntLicenseID.Text=_License.LicenseID.ToString();
            lbLicenseClassID.Text = _License.LicenseID.ToString();
            lbIsActive.Text = _License.IsActive ? "Yes" : "No";
            lbName.Text = _License.DriverInfo.Person.FullName();
            lbNationalNO.Text = _License.DriverInfo.Person.NationalNo;
            lbGendor.Text = _License.DriverInfo.Person.Gendor == 0 ? "Male" : "Female";
            lbDateOfBirth.Text = _License.DriverInfo.Person.DateOfBirth.ToShortDateString();
            lbDriverID.Text = _License.DriverInfo.DriverID.ToString();
            lbIssueDate.Text = _License.IssueDate.ToShortDateString();
            lbExpireDate.Text = _License.ExpirationDate.ToShortDateString();
           

            _LoadPersonImage();
        }
        public ctrDriverInternationalLicenseInfo()
        {
            InitializeComponent();
        }
    }
}
