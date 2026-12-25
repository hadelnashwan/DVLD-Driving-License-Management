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
using System.IO;
using System.Net.Mail;

namespace DVLD_Project
{
    public partial class PersonInfoControl : UserControl
    {
        clsPersonBussinsLayer person; string PathImage = "";

        public string NationalNo { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public string LastName { get; set; }
        public string Address { get; set; }
        public DateTime DateOfBirth { get; set; }
        public int Gendor { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public int NationalityCountryID { get; set; }
        public string ImagePath { get; set; }
        public int ID { get; set; }
        public PersonInfoControl()
        {
            InitializeComponent();

        }
        public PersonInfoControl(string NationalNo, string FirstName, string SecondName, string ThirdName, string LastName, string Address, DateTime DateOfBirth, int Gendor, string Phone, string Email, int NationalityCountryID, string ImagePath)
        {
            InitializeComponent();
            tbFirstName.Text=FirstName;
            tbSecoundName.Text=SecondName;
           tbThirdName.Text=ThirdName;
            tbLastName.Text=LastName;
            tbEmail.Text=Email;
            tbAddress.Text=Address;
            tbNataionaNo.Text=NationalNo;
           tbPhone.Text=Phone;
            dateTimePicker1.Value=DateOfBirth;
           
            if(Gendor==0)
            {
                rbMale.Checked=true;
            }
            else
            {
                rbFemale.Checked = true;
            }

            countries();
             string path;
            if (Gendor==0)
            {
              
                path = @"C:\Users\Lenovo\Downloads\icons8-male-user-64.png";
            }
            else
            {
                path = @"C:\\Users\\Lenovo\\Downloads\\icons8-ask-48.png\";
               
            }

           if(ImagePath==null)
            {
               pictureBox1.Image = Image.FromFile(path);
            }
           else
            {
                pictureBox1.Image =Image.FromFile( path);
            }



        }
        private void Save()
        {
            person = new clsPersonBussinsLayer();
            int gender;string path;
            if (rbMale.Checked)
            {
                gender = 0;
                path = @"C:\\Users\\Lenovo\\Downloads\\icons8-male-user-64.png\";
            }
            else
            {
                path = @"C:\\Users\\Lenovo\\Downloads\\icons8-ask-48.png\";
                gender = 1;
            }
          

            person.FirstName = tbFirstName.Text;
            person.SecondName = tbSecoundName.Text;
            person.ThirdName = tbThirdName.Text;
            person.LastName = tbLastName.Text;
            person.Email = tbEmail.Text;
            person.Address = tbAddress.Text;
            person.NationalNo = tbNataionaNo.Text;
            person.Phone = tbPhone.Text;
            person.DateOfBirth = dateTimePicker1.Value;

            if (cbCountries.SelectedIndex == 0)
                person.NationalityCountryID = 1;
            else
            {
                person.NationalityCountryID = cbCountries.SelectedIndex;
            }
            person.Gendor = gender;
            if (pictureBox1.Tag != null)
            {
                person.ImagePath = pictureBox1.Image.ToString();
            }
            else
            { person.ImagePath = path; }

                
            path = openFileDialog1.FileName;

            string destinationPath = Path.Combine(
                @"D:\DVLDPictures",
                Path.GetFileName(path)
            );

            File.Copy(path, destinationPath, true);

            if (person.Save())
                MessageBox.Show("Person Saved Susseccufully 👍😊 ");
            else
                MessageBox.Show("Something went wrong try again 😢");

        }
        private void PersonInfoControl_Load(object sender, EventArgs e)
        {
            countries();
            dateTimePicker1.MaxDate = DateTime.Now.AddYears(-18);
        }



        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
           
        }
        void countries()
        {
            DataTable dt = new DataTable();
            dt = CountriesBussinesLayer.GetAllCountries();
            cbCountries.DataSource = dt;
            cbCountries.DisplayMember = "CountryName";
        }
        private void cbCountries_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.InitialDirectory = @"c:\";
            openFileDialog1.Title = "Open File";
            openFileDialog1.Filter = "Image Files|*.jpg;*.png;*.bmp;8.gif";
            openFileDialog1.FilterIndex = 1;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                PathImage = openFileDialog1.FileName;
                pictureBox1.Image = Image.FromFile(PathImage);
            }
        

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Save();
        }

        private void tbNataionaNo_Validating(object sender, CancelEventArgs e)
        {
            person = new clsPersonBussinsLayer();
            bool isFound = person.isEsistByNationalNo(tbNataionaNo.Text);
            if(isFound==false)
            {
                errorProvider1.SetError(tbNataionaNo, "This Notional Number is Exist Try anouther one");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(tbNataionaNo, "");
            }
            
        }

        private void tbEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbEmail_Validating(object sender, CancelEventArgs e)
        {
            try
            {
                var Addr = new MailAddress(tbEmail.Text);
                errorProvider2.SetError(tbEmail, "");
            }
            catch
            {
                errorProvider2.SetError(tbEmail, "the Email Is not Correct");
                e.Cancel = true;
            }
        }
    }
}
