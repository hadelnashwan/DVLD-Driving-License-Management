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

namespace DVLD_Project.Application_Types
{
    public partial class fmListApplicationType : Form
    {
        DataTable dataApplication= clsApplicationTypeBussins.GetAllApplicatios();
        public fmListApplicationType()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGVApplicationType_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void fmListApplicationType_Load(object sender, EventArgs e)
        {
            dataGVApplicationType.DataSource = dataApplication;
            lbNumberOfRecords.Text=dataGVApplicationType.Rows.Count.ToString();

            dataGVApplicationType.Columns["ApplicationTypeID"].SortMode = DataGridViewColumnSortMode.Automatic;
            dataGVApplicationType.Columns["ApplicationTypeTitle"].SortMode = DataGridViewColumnSortMode.Automatic;
            dataGVApplicationType.Columns["ApplicationFees"].SortMode = DataGridViewColumnSortMode.Automatic;

            if (dataApplication.Rows.Count > 0)
            {
                dataGVApplicationType.Columns[0].HeaderText = "ID";
                dataGVApplicationType.Columns[0].Width = 100;

                dataGVApplicationType.Columns[1].HeaderText = "Title";
                dataGVApplicationType.Columns[1].Width = 220;

                dataGVApplicationType.Columns[2].HeaderText = "Fees";
                dataGVApplicationType.Columns[2].Width = 100;
            }
        }

        private void editApplicationTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fmEditApplicationType form= new fmEditApplicationType(Convert.ToInt32(dataGVApplicationType.CurrentRow.Cells[0].Value));
            form.ShowDialog();
            fmListApplicationType_Load(null, null);
        }
    }
}
