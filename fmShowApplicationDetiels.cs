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
    public partial class fmShowApplicationDetiels : Form
    {
        int id = -1;
        public fmShowApplicationDetiels(int L_D_L_AppID)
        {
            id = L_D_L_AppID;
            InitializeComponent();
        }

        private void ctrDrivingLicenseApplicationInfo1_Load(object sender, EventArgs e)
        {
        }

        private void fmShowApplicationDetiels_Load(object sender, EventArgs e)
        {
            ctrDrivingLicenseApplicationInfo1.LoadApplicationInfoByLocalDrivingAppID(id);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
