using DVLD_Project.Application_Types;
using DVLD_Project.Applications.LocalDrivingApplication;
using DVLD_Project.Applications.Replace_Lost___Demaged_License;
using DVLD_Project.Detined;
using DVLD_Project.Drivers;
using DVLD_Project.License.Internaonal_License;
using DVLD_Project.License.Local_License;
using DVLD_Project.Tests;
using DVLD_Project.User;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project
{
    public partial class FmMainForm : Form
    {
        int userid;
        public FmMainForm(int id)
        {
            InitializeComponent();
            userid = id;
            this.BackColor = Color.White;
            this.ForeColor = Color.Black;
        }

        private void peopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fmListPeople f= new fmListPeople();
           
            f.Show();
        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fmManageUser form =new fmManageUser(userid);
            form.MdiParent = this;
            form.Show();
        }

        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fmLogin form=new fmLogin();
            this.Close();
            form.ShowDialog();
        }

        private void curreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fmShowUser fm = new fmShowUser(userid);
            fm.MdiParent = this;
            fm.Show();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fmChangePassword f = new fmChangePassword(userid);
            f.MdiParent = this;
            f.Show();
        }

        private void manageApplicationTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fmListApplicationType form=new fmListApplicationType();
            form.MdiParent = this;
            form.Show();
        }

        private void manageTestTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fmListTestsType form=new fmListTestsType();
            form.MdiParent = this;
            form.Show();
        }

        private void localLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fmAddEditLocaldrivingLicenses form = new fmAddEditLocaldrivingLicenses(-1);
            form.MdiParent = this;
            form.Show();
        }

        private void localDrivingLicenseApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fmLocalDrivingLiecsensApplication form = new fmLocalDrivingLiecsensApplication();
            form.MdiParent = this;
            form.Show();
        }

        private void driversToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fmListdrivers form = new fmListdrivers();
            form.MdiParent = this;
            form.Show();
        }

        private void retakeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fmLocalDrivingLiecsensApplication form=new fmLocalDrivingLiecsensApplication();
            form.MdiParent = this;
            form.Show();
        }

        private void renewDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {

            fmRenewLicense form =new fmRenewLicense();
            form.MdiParent = this;
            form.Show();
        }

        private void replacementForLostOrDamagedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fmReplaceLostOrDamageLicense form = new fmReplaceLostOrDamageLicense();
            form.MdiParent = this;
            form.Show();
        }

        private void FmMainForm_Load(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
                if (c is MdiClient)
                    c.BackColor = Color.Black;
        }

        private void internationalLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fmNewInternationalLicense form= new fmNewInternationalLicense();
            form.MdiParent = this;
            form.Show();
        }

        private void manageDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fmListDetainLicense form = new fmListDetainLicense();
            form.MdiParent = this;
            form.Show();
        }

        private void detainLicenseToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            fmDetainLicense form=new fmDetainLicense();
            form.MdiParent = this;
            form.Show();
        }

        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fmReleaseDetainedLicense form = new fmReleaseDetainedLicense();
            form.MdiParent = this;
            form.Show();
        }

        private void releaseDetainedDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fmReleaseDetainedLicense form =new fmReleaseDetainedLicense();
            form.MdiParent = this;
            form.Show();
        }

        private void internationalLicenseApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fmListInternationalLicense form = new fmListInternationalLicense();
            form.MdiParent = this;
            form.Show();
        }

      
    }
}
