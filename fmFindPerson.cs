using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project.People
{
    public partial class fmFindPerson : Form
    {
        public delegate void DataBackEventHandler(object sender, int PersonID);

        public event DataBackEventHandler DataBack;
        public fmFindPerson()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (ucPersonInfoCardWithFilter1.PersonID == -1)
            {
                MessageBox.Show("Please select a person first.");
                return;
            }

            DataBack?.Invoke(this, ucPersonInfoCardWithFilter1.PersonID);
            this.Close();
        }
    }
}
