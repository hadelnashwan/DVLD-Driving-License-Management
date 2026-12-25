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

namespace DVLD_Project.License.Local_License.Controls
{
    public partial class ctrDriverLicenseInfoWithFilters : UserControl
    {
        public event Action<int>OnLicenseSelected;

        protected virtual void LicenseSelected(int licenseID)
        {
            Action<int> hander = OnLicenseSelected;
            if (hander != null)
            {
                hander(licenseID);
            }
        }
            

        public ctrDriverLicenseInfoWithFilters()
        {
            InitializeComponent();
        }

        protected bool _FilterEnabled = true;
        public bool FilterEnabled { get { return _FilterEnabled; } set { _FilterEnabled = value; gbFilter.Enabled = _FilterEnabled; } }

        private int _LicenseID=-1;
        public int LicenseID {  get { return ctrDriverLicenseInfo1.LicenseID; } }

        public clsLicenseBusiness SelectedLicenseInfo
        { get {  return ctrDriverLicenseInfo1.SelectedLicenseInfo;} }

        public void LoadLicenseInfo(int LicenseID)
        {

           textLicenseID.Text=LicenseID.ToString();
            ctrDriverLicenseInfo1.LoadData(LicenseID);
            _LicenseID=ctrDriverLicenseInfo1.LicenseID ;
            if(OnLicenseSelected!=null && FilterEnabled)
                OnLicenseSelected(LicenseID);
        }

        private void textLicenseID_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
            if(e.KeyChar==(char)13)
            {
                btnFind.PerformClick();
            }

        }

        private void btnFind_Click(object sender, EventArgs e)
        {
           if(!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid!, put the mouse over the red icon","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                textLicenseID.Focus();
                return;
            }
           _LicenseID=int.Parse(textLicenseID.Text);
            LoadLicenseInfo(_LicenseID);
        }
        public void txtLicenseIDFocus()
        {
            textLicenseID.Focus();
        }
        private void textLicenseID_Validating(object sender, CancelEventArgs e)
        {
            if(textLicenseID.Text=="")
            {
                e.Cancel = true;
                errorProvider1.SetError(textLicenseID, "Enter ID");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(textLicenseID, "");
            }
        }
    }
}
