using BussinsLayer;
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

namespace DVLD_Project.License.Internaonal_License
{
    public partial class fmListInternationalLicense : Form
    {
        DataTable _dt;
 
        public fmListInternationalLicense()
        {
            InitializeComponent();
        }

        
        private void btnAddNewInternationalLicense_Click(object sender, EventArgs e)
        {
            fmNewInternationalLicense form= new fmNewInternationalLicense();
            form.ShowDialog();
        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
           int PersonID = DriverBusnis.FindDriverByID(Convert.ToInt32(dgvInternationalLicense.CurrentRow.Cells["DriverID"].Value)).PersonID;

            fmAddEditShow form = new fmAddEditShow(PersonID);
            form.ShowDialog();
        }

        private void showLicenseDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fmLicenseInfo form = new fmLicenseInfo(Convert.ToInt32( dgvInternationalLicense.CurrentRow.Cells["IssuedUsingLocalLicenseID"].Value));
            form.ShowDialog();
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = DriverBusnis.FindDriverByID(Convert.ToInt32(dgvInternationalLicense.CurrentRow.Cells["DriverID"].Value)).PersonID;

            fmShowLicenseHisotry form = new fmShowLicenseHisotry(PersonID);
            form.ShowDialog();
        }

        private void fmListInternationalLicense_Load(object sender, EventArgs e)
        {
            _dt=clsInternationalLinceseBussnis.GetAllInternationalLicenses();
            dgvInternationalLicense.DataSource = _dt;
            cbFilterBy.SelectedIndex = 0;

            lbNumberOfRecords.Text=dgvInternationalLicense.Rows.Count.ToString();
            if(dgvInternationalLicense.Rows.Count>0)
            {

                dgvInternationalLicense.Columns[0].HeaderText = "International ID";
                dgvInternationalLicense.Columns[0].Width = 90;

                dgvInternationalLicense.Columns[1].HeaderText = "Application ID";
                dgvInternationalLicense.Columns[1].Width = 90;

                dgvInternationalLicense.Columns[2].HeaderText = "Driver ID";
                dgvInternationalLicense.Columns[2].Width = 90;

                dgvInternationalLicense.Columns[3].HeaderText = "L.License ID";
                dgvInternationalLicense.Columns[3].Width = 90;

                dgvInternationalLicense.Columns[4].HeaderText = "Issue Date ";
                dgvInternationalLicense.Columns[4].Width = 150;

                dgvInternationalLicense.Columns[5].HeaderText = "Expiration Date";
                dgvInternationalLicense.Columns[5].Width = 150;

                dgvInternationalLicense.Columns[6].HeaderText = "Is Active";
                dgvInternationalLicense.Columns[6].Width = 98;
            }

        }

        private void tbFilterValue_TextChanged(object sender, EventArgs e)
        {

  
            string FilterColumn = "";
            switch (cbFilterBy.Text)
            {
                case "I.License ID":
                    FilterColumn = "InternationalLicenseID";
                    break;

                case "Application ID":
                    FilterColumn = "ApplicationID";
                    break;

                case "Driver ID":
                    FilterColumn = "DriverID";
                    break;

                case "Local License ID":
                    FilterColumn = "IssuedUsingLocalLicenseID";
                    break;


            }


            if (tbFilterValue.Text.Trim() == "" || cbFilterBy.Text == "None" || FilterColumn=="")
            {
                _dt.DefaultView.RowFilter = "";
                lbNumberOfRecords.Text = dgvInternationalLicense.Rows.Count.ToString();
                return;
            }
            if (!int.TryParse(tbFilterValue.Text, out int value)) return;
            _dt.DefaultView.RowFilter = $"[{FilterColumn}] = {value}";


        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            _dt.DefaultView.RowFilter = "";
            tbFilterValue.Visible = (cbFilterBy.Text != "None");
            cbIsActive.Visible = false;
            if (cbFilterBy.Text != "Is Active" && cbFilterBy.Text != "None")
            {
                tbFilterValue.Text = "";
                tbFilterValue.Focus();
                cbIsActive.Visible = false;
            }
            else if (cbFilterBy.Text == "Is Active")
            {
                cbIsActive.SelectedIndex = 0;
                tbFilterValue.Visible = false;
                cbIsActive.Visible = true;
            }
        }

        private void tbFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            

                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                }
            
        }

        private void cbIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.Text == "Is Active")
            {
                if (cbIsActive.Text == "Yes")
                    _dt.DefaultView.RowFilter = "IsActive = true";

                else if (cbIsActive.Text == "No")
                    _dt.DefaultView.RowFilter = "IsActive = false";

                else
                    _dt.DefaultView.RowFilter = "";


                lbNumberOfRecords.Text = dgvInternationalLicense.Rows.Count.ToString();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
