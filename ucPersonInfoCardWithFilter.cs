using BussinsLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project.People.Controls
{
    public partial class ucPersonInfoCardWithFilter : UserControl
    {
        public event Action<int> OnPersonSelected;


        protected virtual void PersonSelected(int PersonID)
        {
            Action<int> hander = OnPersonSelected;
            if(hander!=null)
            {
                hander(PersonID);
            }
        }

        private bool _ShowAddPerson = true;
        public bool ShowAddPerson { get { return _ShowAddPerson; } set { _ShowAddPerson = value; btnAdd.Visible = _ShowAddPerson; } }

        private bool _FilterEnabled = true;

        public bool FilterEnabled { get { return _FilterEnabled; } set { _FilterEnabled = value; gbFilter.Enabled = _FilterEnabled; } }

        public ucPersonInfoCardWithFilter()
        {
            InitializeComponent();
        }

        private int _PersonID=-1;
        public int PersonID { get { return ucPersonInfo1.personID; } }

        public clsPersonBussinsLayer SelectedPersonInfo { get { return ucPersonInfo1.SelectedPersonInfo; } }

        public void LoadPersonInfo(int personID)
        {
            
            cbFilterBy.SelectedIndex = 1;
            tbFindByValue.Text=personID.ToString();
            _PersonID = personID;
           gbFilter.Enabled = false;
            FindNow();
        

        }
        private void FindNow()
        {
            switch (cbFilterBy.Text)
            {
                case "PersonID":
                    if (int.Parse(tbFindByValue.Text)==-1)
                    {
                        ucPersonInfo1.LoadPersonInfo(_PersonID);
                        ucPersonInfo1.personID = Convert.ToInt32(tbFindByValue.Text);
                     
                        break;
                    }
                    else
                    {
                        ucPersonInfo1.LoadPersonInfo(int.Parse(tbFindByValue.Text));
                        ucPersonInfo1.personID = Convert.ToInt32(tbFindByValue.Text);
                        break;
                    }

                case "National No.":
                    ucPersonInfo1.LoadPersonInfo(tbFindByValue.Text);
                    break;

                default:
                    break;
            
            }
           
            if (ucPersonInfo1.personID != -1 && FilterEnabled)
                PersonSelected(ucPersonInfo1.personID);
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            tbFindByValue.Text = "";
            tbFindByValue.Focus();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if(!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid!,put the mouse over the red icon ", "Error",MessageBoxButtons.OK);
                    return;
            }
            FindNow();
        }

        private void ucPersonInfoCardWithFilter_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
            tbFindByValue.Focus();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            fmAddNew form = new fmAddNew();
            form.DataBack += DataBackEvent;
            form.ShowDialog();
        }
        private void DataBackEvent(object sender , int PersonID)
        {
            cbFilterBy.SelectedIndex = 1;
            tbFindByValue.Text = PersonID.ToString();
            ucPersonInfo1.LoadPersonInfo(PersonID);
        }


        public void FilterFocus()
        {
            tbFindByValue.Focus();
        }

        private void tbFindByValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar==(char)13)
            {
                btnSearch.PerformClick();
            }
            if (cbFilterBy.Text == "PersonID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }



    }
}
