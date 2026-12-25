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

namespace DVLD_Project
{
    public partial class fmAddEditShow : Form
    {
        clsPersonBussinsLayer person;int personid;
        
        public fmAddEditShow(int id)
        {
            InitializeComponent();
            ucPersonInfo1.LoadPersonInfo(id);
            
        }
        public fmAddEditShow(string NationalNo)
        {
            InitializeComponent();
            ucPersonInfo1.LoadPersonInfo(NationalNo);

        }



        private void personInfoControl1_Load(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ucPersonInfo1_Load(object sender, EventArgs e)
        {

        }
    }
}
