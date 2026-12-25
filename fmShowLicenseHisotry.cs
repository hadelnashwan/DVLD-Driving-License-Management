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

namespace DVLD_Project.License
{
    public partial class fmShowLicenseHisotry : Form
    {
        int _PersonID = -1;
        public fmShowLicenseHisotry()
        {
            InitializeComponent();
        }
        public fmShowLicenseHisotry(int PersonID)
        {
            _PersonID = PersonID;
            InitializeComponent();
        }

        private void fmShowLicenseHisotry_Load(object sender, EventArgs e)
        {
            if (_PersonID != -1)
            {
                ucPersonInfoCardWithFilter1.LoadPersonInfo(_PersonID);
                ucPersonInfoCardWithFilter1.FilterEnabled = false;
                ctrDriverLicenseHistory1.LoadInfoByPersonID(_PersonID);
            }
            else
            {
                ucPersonInfoCardWithFilter1.Enabled = true;
                ucPersonInfoCardWithFilter1.FilterFocus();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ucPersonInfoCardWithFilter1_OnPersonSelected(int obj)
        {
            _PersonID = obj;
            if(_PersonID==-1)
            {
                ctrDriverLicenseHistory1.Clear();
            }

            else
            {
                ctrDriverLicenseHistory1.LoadInfoByPersonID(_PersonID);
            }
        }
    }
}
