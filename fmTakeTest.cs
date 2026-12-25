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
using BussinsLayer;

namespace DVLD_Project.Tests
{
    public partial class fmTakeTest : Form
    {
        int TestAppoimentID = -1,ldlAppID , newTestID=-1;
        clsTestTypeBussnis.enTestType TestType;
        clsLocalDrivingLicenseApplication TestApp;
        clsTestsBussnis _Test;
        public fmTakeTest(int TestAppID,clsTestTypeBussnis.enTestType testType )
        {
            TestAppoimentID=TestAppID;
            TestType = testType;
            InitializeComponent();
   
        }

        
        private void fmTakeTest_Load(object sender, EventArgs e)
        {
            ctrScheduleTests1.TestTypeID = TestType;
            ctrScheduleTests1.LoadData(ldlAppID, TestAppoimentID);

            if (ctrScheduleTests1.TestAppoientmentID == -1)
                btnSave.Enabled = false;
            else
                btnSave.Enabled = true;

            int _TestID = ctrScheduleTests1.TestID;
            if (_TestID != -1)
            {
                _Test = clsTestsBussnis.FindTestByTestID(_TestID);

                if (_Test == null)
                {
                    MessageBox.Show("Test not found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    btnSave.Enabled = false;
                    return;
                }

                if (_Test.TestResult)
                    rbPass.Checked = true;
                else
                    rbFall.Checked = true;

                tbNotes.Text = _Test.Notes;

                lbUserMessage.Visible = true;
                rbFall.Enabled = false;
                rbPass.Enabled = false;
                btnSave.Enabled = false;
            }
            else
            {
                _Test = new clsTestsBussnis();
                rbPass.Enabled = true;         
                rbFall.Enabled = true;
                rbPass.Checked = true;
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {

            _Test.CreatedByUserID=clsGlobal.CurrentUser.UserID;

            if (rbFall.Checked)
                _Test.TestResult = false;
            else
                _Test.TestResult = true;
            _Test.TestAppointmentID = TestAppoimentID;

            _Test.Notes = tbNotes.Text;

            if (MessageBox.Show("Are you sure you want to save? after that you cannot change pass/fall result after you save ","Warring",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)==DialogResult.Yes)
            {
                if (_Test.Save())
                {
                    
                    MessageBox.Show(" add successfully", "Message", MessageBoxButtons.OK);
                    btnSave.Enabled = false;
                }
                else
                {
                    MessageBox.Show("Something went wrong try again ", "Error", MessageBoxButtons.OK);
                    return;
                }
            }
            else
            {
                return;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
