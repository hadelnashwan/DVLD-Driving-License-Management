using BussinsLayer;
using DVLD_Project.License;
using DVLD_Project.Tests.Test_Type;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DVLD_Project.Applications.LocalDrivingApplication
{
    public partial class fmLocalDrivingLiecsensApplication : Form
    {
        private DataTable _dtAllLocalDrivingLicenseApplications;
        clsApplicationsBusiness App;

        public fmLocalDrivingLiecsensApplication()
        {
            InitializeComponent();
        }

        private void fmLocalDrivingLiecsensApplication_Load(object sender, EventArgs e)
        {
            _dtAllLocalDrivingLicenseApplications = clsLocalDrivingLicenseApplication.GetAllLocalDrivingLicenseApplications();
            dgvLocalDrivingLicense.DataSource = _dtAllLocalDrivingLicenseApplications;
            cbFilter.Text = "None";
            lbNumberOfRecords.Text = dgvLocalDrivingLicense.Rows.Count.ToString();
            if (dgvLocalDrivingLicense.Columns.Count > 0)
            {
                dgvLocalDrivingLicense.Columns[0].HeaderText = "L.D.LAppID";
                dgvLocalDrivingLicense.Columns[0].Width = 80;

                dgvLocalDrivingLicense.Columns[1].HeaderText = "Driving Class";
                dgvLocalDrivingLicense.Columns[1].Width = 200;

                dgvLocalDrivingLicense.Columns[2].HeaderText = "National No.";
                dgvLocalDrivingLicense.Columns[2].Width = 90;


                dgvLocalDrivingLicense.Columns[3].HeaderText = "Full Name";
                dgvLocalDrivingLicense.Columns[3].Width = 200;


                dgvLocalDrivingLicense.Columns[4].HeaderText = "Application Date ";
                dgvLocalDrivingLicense.Columns[4].Width = 120;

                dgvLocalDrivingLicense.Columns[5].HeaderText = "Passed Tests";
                dgvLocalDrivingLicense.Columns[5].Width = 90;

                dgvLocalDrivingLicense.Columns[6].HeaderText = "Status";
                dgvLocalDrivingLicense.Columns[6].Width = 100;

            }

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            fmAddEditLocaldrivingLicenses form = new fmAddEditLocaldrivingLicenses();
            form.ShowDialog();
            fmLocalDrivingLiecsensApplication_Load(null,null);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            textbFilterValue.Visible = (cbFilter.Text != "None");
            if (cbFilter.Visible)
            {
                textbFilterValue.Text = "";
                textbFilterValue.Focus();
            }
        }

        private void textbFilterValue_TextChanged(object sender, EventArgs e)
        {
          
            string FilterCoulmmn = "";
            switch (cbFilter.Text)
            {
                case "L.D.L.AppID":
                    FilterCoulmmn = "LocalDrivingLicenseApplicationID";
                    break;

                case "National No.":
                    FilterCoulmmn = "NationalNo";
                    break;

                case "Full Name":
                    FilterCoulmmn = "FullName";
                    break;


                case "status":
                    FilterCoulmmn = "Status";
                    break;

                default:
                    FilterCoulmmn = "None";
                    break;
            }
            if (textbFilterValue.Text.Trim() == "" || FilterCoulmmn == "None")
            {
                _dtAllLocalDrivingLicenseApplications.DefaultView.RowFilter = "";
                lbNumberOfRecords.Text = dgvLocalDrivingLicense.Rows.Count.ToString();
                return;
            }
            if (FilterCoulmmn == "LocalDrivingLicenseApplicationID")
                _dtAllLocalDrivingLicenseApplications.DefaultView.RowFilter = string.Format("[{0}]={1}", FilterCoulmmn, textbFilterValue.Text);
            else
                _dtAllLocalDrivingLicenseApplications.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterCoulmmn, textbFilterValue.Text);
            lbNumberOfRecords.Text = dgvLocalDrivingLicense.Rows.Count.ToString();
        }

        private void deleteApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure you want to delete this application ", "Warring", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            App = new clsApplicationsBusiness();
            App = clsLocalDrivingLicenseApplication.FindByLocalDrivingAppLicenseID(Convert.ToInt32(dgvLocalDrivingLicense.CurrentRow.Cells[0].Value));
            if (App.DeleteApplication(App.ApplicationID))
            {
                MessageBox.Show("Deleted successfully ");
                fmLocalDrivingLiecsensApplication_Load(null,null);
                return;
            }
            else
            {
                MessageBox.Show("Something went wrong try again");
            }
        }

        private void showApplicationDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fmShowApplicationDetiels form=new fmShowApplicationDetiels(Convert.ToInt32(dgvLocalDrivingLicense.CurrentRow.Cells[0].Value));
            form.ShowDialog();
        }

        private void cancelApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure you want to Cancel this application ", "Warring", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            App = clsLocalDrivingLicenseApplication.FindByLocalDrivingAppLicenseID(Convert.ToInt32(dgvLocalDrivingLicense.CurrentRow.Cells[0].Value));

            if(App.Cancel())
            {

                MessageBox.Show("Application Canceled Successfully ", "Message", MessageBoxButtons.OK);
                fmLocalDrivingLiecsensApplication_Load(null, null);
                    return;

            }
            else
            {
                MessageBox.Show("Something went wrong try again ", "Error", MessageBoxButtons.OK);
                return;
            }
        }

        private void editApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fmAddEditLocaldrivingLicenses form = new fmAddEditLocaldrivingLicenses(Convert.ToInt32(dgvLocalDrivingLicense.CurrentRow.Cells[0].Value));
            form.ShowDialog();
            fmLocalDrivingLiecsensApplication_Load(null, null);
        }

        private void contextMLocalDriving_Opening(object sender, CancelEventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvLocalDrivingLicense.CurrentRow.Cells[0].Value;
            clsLocalDrivingLicenseApplication LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingAppLicenseID(LocalDrivingLicenseApplicationID);

            int TotalPassedTests = Convert.ToInt32(dgvLocalDrivingLicense.CurrentRow.Cells["PassedTestCount"].Value);

            bool LicensesExist = LocalDrivingLicenseApplication.IsLicenseIssued();

            issueDrivingLicenseFirstTimeToolStripMenuItem.Enabled = (TotalPassedTests == 3) && !LicensesExist;
            editApplicationToolStripMenuItem.Enabled = !LicensesExist && (LocalDrivingLicenseApplication.ApplicationStatus == (int)clsApplicationsBusiness.enApplicationStatus.New);
            scheduleStreetTestToolStripMenuItem.Enabled = !LicensesExist;
            showLicenseToolStripMenuItem.Enabled = LicensesExist;

            cancelApplicationToolStripMenuItem.Enabled = (LocalDrivingLicenseApplication.ApplicationStatus == (int)clsApplicationsBusiness.enApplicationStatus.New);
            deleteApplicationToolStripMenuItem.Enabled = !(LocalDrivingLicenseApplication.ApplicationStatus == (int)clsApplicationsBusiness.enApplicationStatus.Completed);

            bool PassedVisionTest = LocalDrivingLicenseApplication.DoesPassTestTestType(clsTestTypeBussnis.enTestType.VisionTest);
            bool PassedWrittenTest = LocalDrivingLicenseApplication.DoesPassTestTestType(clsTestTypeBussnis.enTestType.WrittenTest);
            bool PassedStreetTest = LocalDrivingLicenseApplication.DoesPassTestTestType(clsTestTypeBussnis.enTestType.StreetTest);

            sechduleTestsToolStripMenuItem.Enabled=((!PassedVisionTest || !PassedWrittenTest|| !PassedStreetTest)&& (LocalDrivingLicenseApplication.ApplicationStatus==(int)clsLocalDrivingLicenseApplication.enApplicationStatus.New));

            if(sechduleTestsToolStripMenuItem.Enabled)
            {
                scheduleVirsionTestToolStripMenuItem.Enabled = !PassedVisionTest;

                scheduleStreetTestToolStripMenuItem.Enabled =  PassedWrittenTest &&PassedVisionTest &&!PassedStreetTest;

                scheduleWrittenTestToolStripMenuItem.Enabled = PassedVisionTest &&!PassedWrittenTest;

            }


        }

        private void scheduleVirsionTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fmVisionTestAppoietment form = new fmVisionTestAppoietment(Convert.ToInt32(dgvLocalDrivingLicense.CurrentRow.Cells[0].Value),clsTestTypeBussnis.enTestType.VisionTest);
            form.ShowDialog();
        }

        private void scheduleWrittenTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fmVisionTestAppoietment form = new fmVisionTestAppoietment(Convert.ToInt32(dgvLocalDrivingLicense.CurrentRow.Cells[0].Value), clsTestTypeBussnis.enTestType.WrittenTest);
            form.ShowDialog();
        }

        private void scheduleStreetTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fmVisionTestAppoietment form = new fmVisionTestAppoietment(Convert.ToInt32(dgvLocalDrivingLicense.CurrentRow.Cells[0].Value), clsTestTypeBussnis.enTestType.StreetTest);
            form.ShowDialog();
        }

        private void showLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsLocalDrivingLicenseApplication app = clsLocalDrivingLicenseApplication.FindByLocalDrivingAppLicenseID(Convert.ToInt32(dgvLocalDrivingLicense.CurrentRow.Cells[0].Value));
            clsLicenseBusiness License = clsLicenseBusiness.FindLicenseByApplicationID(app.ApplicationID);
            fmLicenseInfo form=new fmLicenseInfo(Convert.ToInt32(License.LicenseID ));
            form.ShowDialog();
        }

        private void issueDrivingLicenseFirstTimeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fmIssueDrivingLicense form = new fmIssueDrivingLicense(Convert.ToInt32(dgvLocalDrivingLicense.CurrentRow.Cells["LocalDrivingLicenseApplicationID"].Value));
            form.ShowDialog();
            fmLocalDrivingLiecsensApplication_Load(null, null);
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fmShowLicenseHisotry form = new fmShowLicenseHisotry();
            form.ShowDialog();
        }
    }
}
