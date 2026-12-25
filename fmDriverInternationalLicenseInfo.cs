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
    public partial class fmDriverInternationalLicenseInfo : Form
    {

        public fmDriverInternationalLicenseInfo(int LicenseID)
        {
            InitializeComponent();
            if (LicenseID != -1)
            {
                ctrDriverInternationalLicenseInfo1.LoadData(LicenseID);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
