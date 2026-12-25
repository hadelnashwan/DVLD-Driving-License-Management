using BussinsLayer;
using DVLD_Project.License;
using DVLD_Project.People;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Lifetime;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project.Detined
{
    public partial class fmListDetainLicense : Form
    {
        DataTable dtLicense;
        public fmListDetainLicense()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void fmListDetainLicense_Load(object sender, EventArgs e)
        {
            dtLicense = clsDetainedLicensesBusiness.GetAllLicense();
            cbFilterBy.SelectedIndex = 0;
            dgvDetainLicense.DataSource = dtLicense;
            lbNumberOfRecords.Text= dgvDetainLicense.Rows.Count.ToString();
            if (dgvDetainLicense.Rows.Count > 0)
            {
                dgvDetainLicense.Columns["ReleaseApplicationID"].Visible = false;

                dgvDetainLicense.Columns[0].HeaderText = "D.ID";
                dgvDetainLicense.Columns[0].Width = 70;

                dgvDetainLicense.Columns[1].HeaderText = "L.ID";
                dgvDetainLicense.Columns[1].Width = 70;

                dgvDetainLicense.Columns[2].HeaderText = "D.Date";
                dgvDetainLicense.Columns[2].Width = 100;

                dgvDetainLicense.Columns[3].HeaderText = "Is Released";
                dgvDetainLicense.Columns[3].Width = 90;

                dgvDetainLicense.Columns[4].HeaderText = "Fine Fees";
                dgvDetainLicense.Columns[4].Width = 100;

                dgvDetainLicense.Columns[5].HeaderText = "Release Date";
                dgvDetainLicense.Columns[5].Width = 100;

                dgvDetainLicense.Columns[6].HeaderText = "N.No.";
                dgvDetainLicense.Columns[6].Width = 70;

                dgvDetainLicense.Columns[7].HeaderText = "Full Name";
                dgvDetainLicense.Columns[7].Width = 70;

            }

        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            dtLicense.DefaultView.RowFilter = "";
            tbFilterValue.Visible = (cbFilterBy.Text != "None");
            cbIsReleasedFilter.Visible = false;
            if (cbFilterBy.Text!= "Is Released" && cbFilterBy.Text!="None")
            {
                    tbFilterValue.Text = "";
                    tbFilterValue.Focus();
                cbIsReleasedFilter.Visible = false;
            }
            else if(cbFilterBy.Text == "Is Released")
            {
                cbIsReleasedFilter.SelectedIndex = 0;
                tbFilterValue.Visible=false;
                cbIsReleasedFilter.Visible=true;
            }

        }

        private void tbFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            switch (cbFilterBy.Text)
            {
                case "Detain ID":
                    FilterColumn = "DetainID";
                    break;

                case "Is Released":
                    FilterColumn = "IsReleased";
                    break;

                case "National No.":
                    FilterColumn = "NationalNo";
                    break;

                case "Full Name":
                    FilterColumn = "FullName";
                    break;

                case "Release Application ID":
                    FilterColumn = "ReleaseApplicationID";
                    break;
            }

            if (tbFilterValue.Text.Trim() == "" || cbFilterBy.Text == "None")
            {
                dtLicense.DefaultView.RowFilter = "";
                lbNumberOfRecords.Text = dgvDetainLicense.Rows.Count.ToString();
                return;
            }
            if (FilterColumn == "DetainID" || FilterColumn == "ReleaseApplicationID")
            {

                dtLicense.DefaultView.RowFilter = string.Format("[{0}]={1}", FilterColumn, tbFilterValue.Text);
            }

           
            else
                dtLicense.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, tbFilterValue.Text);
            lbNumberOfRecords.Text = dgvDetainLicense.Rows.Count.ToString();
        }

        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fmReleaseDetainedLicense form = new fmReleaseDetainedLicense(Convert.ToInt32(dgvDetainLicense.CurrentRow.Cells["LicenseID"].Value));
            form.ShowDialog();
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsPersonBussinsLayer person = clsPersonBussinsLayer.FindPersonByNationalNo(Convert.ToString( dgvDetainLicense.CurrentRow.Cells["NationalNo"].Value));
            fmShowLicenseHisotry form=new fmShowLicenseHisotry(person.ID);
            form.ShowDialog();
        }

        private void showLicenseDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fmLicenseInfo from = new fmLicenseInfo(Convert.ToInt32(dgvDetainLicense.CurrentRow.Cells["LicenseID"].Value));
            from.ShowDialog();
        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fmAddEditShow form = new fmAddEditShow(Convert.ToString(dgvDetainLicense.CurrentRow.Cells["NationalNo"].Value));
                form.ShowDialog(); 
        }

        private void btnDetain_Click(object sender, EventArgs e)
        {
            fmDetainLicense form = new fmDetainLicense();
            form.ShowDialog();
        }

        private void btnReleaseDetain_Click(object sender, EventArgs e)
        {
            fmReleaseDetainedLicense form = new fmReleaseDetainedLicense();
            form.ShowDialog();
        }

        private void cbFilterBy_TextChanged(object sender, EventArgs e)
        {
          
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            if (dgvDetainLicense.CurrentRow == null)
            {
                e.Cancel = true;
                return;
            }
            releaseDetainedLicenseToolStripMenuItem.Enabled = !(bool)dgvDetainLicense.CurrentRow.Cells[3].Value;
        }

        private void cbIsReleasedFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
             if (cbFilterBy.Text == "Is Released")
            {
                if (cbIsReleasedFilter.Text == "Yes")
                    dtLicense.DefaultView.RowFilter = "IsReleased = true";

                else if (cbIsReleasedFilter.Text == "No")
                    dtLicense.DefaultView.RowFilter = "IsReleased = false";

                else
                    dtLicense.DefaultView.RowFilter = "";


                lbNumberOfRecords.Text=dgvDetainLicense.Rows.Count.ToString();
            }
        }

        private void tbFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(cbFilterBy.Text== "Detain ID" || cbFilterBy.Text== "ReleaseApplication ID")
            {

                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
        }
    }
}
