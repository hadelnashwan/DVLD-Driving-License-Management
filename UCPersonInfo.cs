using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BussinsLayer;

namespace DVLD_Project
{
    public partial class UCPersonInfo : UserControl
    {
       private int _personID=-1;clsPersonBussinsLayer Person;
        public int personID { get { return _personID; } set { _personID = value; } }

        public clsPersonBussinsLayer SelectedPersonInfo
        { get { return Person; } }



        private void _LoadPersonImage()
        {
            if (pictureBox1.Image == null)
            {
                if (Person.Gendor == 0)
                    pictureBox1.Image = Properties.Resources.icons8_inquiry_48;
                else
                    pictureBox1.Image = Properties.Resources.icons8_ask_48;
            }

            string ImagePath = Person.ImagePath;
            if (!string.IsNullOrEmpty(ImagePath))
                if (File.Exists(ImagePath))
                    pictureBox1.ImageLocation = ImagePath;
                else
                    MessageBox.Show("Could not found this Image: = " + ImagePath);
        }

        
        public void LoadPersonInfo(int personID)
        {
            _personID = personID;

            Person = clsPersonBussinsLayer.FindPersonByID(personID);
            if (Person == null)
            {
                ResetPersonInfo();
                MessageBox.Show("No Person Found With this ID = " + personID.ToString());
                return;
            }
            _FillPersonInfo();
        }

        public void LoadPersonInfo(string NationalNo)
        {
            Person = clsPersonBussinsLayer.FindPersonByNationalNo(NationalNo);
            if (Person == null)
            {
                ResetPersonInfo();
                MessageBox.Show("No Person Found With this NationalNo = " + NationalNo);
                return;
            }
            _personID= Person.ID;
            _FillPersonInfo();
        }

        private void _FillPersonInfo()
        {
           
            if(Person!=null)
            {
               lbPersonID.Text = Person.ID.ToString();
                
                lbEditPersonInfo.Enabled = true;
                lbPersonID.Text = personID.ToString();
                lbName.Text = Person.FirstName + " " + Person.SecondName + " " + Person.ThirdName + " " + Person.LastName;
                lbEmail.Text = Person.Email;
                lbAddress.Text = Person.Address;
                lbPhone.Text = Person.Phone;
                lbNationalNo.Text = Person.NationalNo;
                if (Person.Gendor == 0)
                    lbGendor.Text = "Male";
                else
                    lbGendor.Text = "Female";
                lbDateOfBirth.Text = Person.DateOfBirth.ToString();
                lbCountry.Text = CountriesBussinesLayer.Find(Person.NationalityCountryID).CountryName;
                _LoadPersonImage();
            }
        }

        public void ResetPersonInfo()
        {
            lbAddress.Text = "[????]";
            lbCountry.Text = "[????]";
            lbName.Text = "[????]";
            lbGendor.Text = "[????]";
            lbEmail.Text = "[????]";
            lbDateOfBirth.Text = "[????]";
            lbNationalNo.Text = "[????]";
            lbPersonID.Text = "[????]";
            lbPersonID.Text = "[????]";
            lbEditPersonInfo.Enabled = false;

            pictureBox1.Image = Properties.Resources.icons8_inquiry_48;
        }
           

        public UCPersonInfo()
        {
            InitializeComponent();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            fmAddNew form = new fmAddNew(personID);
            form.ShowDialog();

            LoadPersonInfo(_personID);
        }

        private void UCPersonInfo_Load(object sender, EventArgs e)
        {

        }
    }
}
