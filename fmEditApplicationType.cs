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

namespace DVLD_Project.Application_Types
{
    public partial class fmEditApplicationType : Form
    {
        clsApplicationTypeBussins appType;
        int id;
        public fmEditApplicationType(int ID)
        {
            id = ID;
            InitializeComponent();
           
        }
        void _LoadData(int ID) 
        {
            appType = clsApplicationTypeBussins.Find(ID);

            if(appType!=null)
            {
                textbFees.Text = appType.Fees.ToString();
                textbTitle.Text = appType.Title;
                lbIDNumber.Text = ID.ToString();
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            if(!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid put the mouse over the red icon(s)");
                return;
            }
            appType.Title=textbTitle.Text;
            appType.Fees = Convert.ToDouble(textbFees.Text);
            appType.ID = id;
            if(appType.Save())
            {
                MessageBox.Show("Update Done Successfully");
                return;
            }
            else
            {
                MessageBox.Show("Something went wrong try again ");
                return;
            }
        }

        private void fmEditApplicationType_Load(object sender, EventArgs e)
        {
            _LoadData(id);
        }

        private void textbTitle_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(textbTitle.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(textbTitle, "Please enter title and the title should be text");
                return;
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(textbTitle, null);
            }
        }

        private void textbFees_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(textbFees.Text) || !double.TryParse(textbFees.Text, out double fees))
            {
                e.Cancel = true;
                errorProvider1.SetError(textbFees, "Please enter fees and the fees should be number");
                return;
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(textbFees, null);
            }
        }
    }
}
