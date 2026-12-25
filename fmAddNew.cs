using BussinsLayer;
using DVLD_Project.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project
{
    public partial class fmAddNew : Form
    {
        clsPersonBussinsLayer person; int PersonID=-1;string PathImage = "";

        public delegate void  DataBackEventHandler (object sender, int PersonID);
        public event DataBackEventHandler DataBack;

        enum Mode { _AddNew = 0, _Update = 1 };
        Mode mode;
        public fmAddNew(int ID)
        {
            InitializeComponent();
            PersonID = ID;
            mode= Mode._Update;
          //  _LoadData();
        }
        public fmAddNew()
        {
            InitializeComponent();
            mode= Mode._AddNew;
        }

        private void _LoadData()
        {
            person = clsPersonBussinsLayer.FindPersonByID(PersonID);
            if (person == null)
            {
                MessageBox.Show("Person With this Id Not Found");
                this.Close();
                return;
            }

            tbFirstName.Text = person.FirstName;
            tbSecoundName.Text = person.SecondName;
            tbThirdName.Text = person.ThirdName;
            tbLastName.Text = person.LastName;
            tbEmail.Text=person.Email;
            tbAddress.Text = person.Address;
            tbNataionaNo.Text=person.NationalNo;
            tbPhone.Text=person.Phone;
            dateTimePicker1.Value = person.DateOfBirth;
            lbPersonID.Text = person.ID.ToString();
            if (person.Gendor==0)
                 rbMale.Checked = true;
            else
              rbFemale.Checked = true;

            if (!string.IsNullOrEmpty(person.ImagePath) && File.Exists(person.ImagePath))
            {
                pictureBox1.ImageLocation = person.ImagePath;
                lbRemoveImage.Visible = true;
            }

            //_HandelPersonImage();
            cbCountries.SelectedItem = CountriesBussinesLayer.Find(person.NationalityCountryID).CountryName;

        }

        private void _ResetDefualtValues()
        {
            FillCountriesInComboBox();

            if (mode == Mode._AddNew)
            {
                lbFormMode.Text = "Add New Person";
                person = new clsPersonBussinsLayer();
            }
            else
            {
                lbFormMode.Text = "Update Person";
            }

            if (rbMale.Checked)
            {
                pictureBox1.Image = Resources.icons8_inquiry_48;
            }
            else
            {
                pictureBox1.Image = Resources.icons8_ask_48;
            }

            lbRemoveImage.Visible = (pictureBox1.ImageLocation != null);
            dateTimePicker1.MaxDate = DateTime.Now.AddYears(-18);
            dateTimePicker1.Value = dateTimePicker1.MaxDate;
            dateTimePicker1.MinDate = DateTime.Now.AddYears(-100);
            cbCountries.SelectedIndex =cbCountries.FindString("Iraq");

            tbFirstName.Text ="";
            tbSecoundName.Text = "";
            tbThirdName.Text = "";
            tbLastName.Text = "";
            tbEmail.Text = "";
            tbAddress.Text = "";
            tbNataionaNo.Text = "";
            tbPhone.Text = "";
            rbFemale.Checked = true;



        }

        private void personInfoControl1_Load(object sender, EventArgs e)
        {

        }

        private void ValidateEmptyTextBox(object sender,CancelEventArgs e)
        {
            TextBox temp = ((TextBox)sender);
            if(string.IsNullOrEmpty(temp.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(temp, "This field is required!");
            }
            else
            {
                errorProvider1.SetError(temp, null);
            }
        }

        private void Save()
        {
            // person = new clsPersonBussinsLayer();
            string path;

            if (string.IsNullOrEmpty(pictureBox1.Image.ToString()))
            {


                if (rbMale.Checked)
                {

                    path = Resources.icons8_inquiry_48.ToString();
                }
                else
                {
                    path = Resources.icons8_ask_48.ToString();
                }
            }
            else
            { 
            path = pictureBox1.ImageLocation;
            }
           

            if (!_HandelPersonImage())
                return;
            person.ID =PersonID;
            person.FirstName = tbFirstName.Text;
            person.SecondName = tbSecoundName.Text;
            person.ThirdName = tbThirdName.Text;
            person.LastName = tbLastName.Text;
            person.Email = tbEmail.Text;
            person.Address = tbAddress.Text;
            person.NationalNo = tbNataionaNo.Text;
            person.Phone = tbPhone.Text;
            person.DateOfBirth = dateTimePicker1.Value;
            person.ImagePath = path;

            person.NationalityCountryID = CountriesBussinesLayer.Find(cbCountries.Text).ID;

            if(rbMale.Checked)
               person.Gendor = 0;
            else
                person.Gendor = 1;


                path = openFileDialog1.FileName;

            if (person.Save())
            {
                MessageBox.Show("Person Saved Susseccufully 👍😊 ");
                DataBack?.Invoke(this, person.ID);

            }
            else
                MessageBox.Show("Something went wrong try again 😢");

        }

        private bool _HandelPersonImage()
        {
            //this procedure will handle the person image,
            //it will take care of deleting the old image from the folder
            //in case the image changed. and it will rename the new image with guid and
            // place it in the images folder.

            //_Person.ImagePath contains the old Image, we check if it changed

            if (person.ImagePath != pictureBox1.ImageLocation)
            {
                if (person.ImagePath != "")
                {
                    //first we delete the old image from the folder in case there is any.

                    try
                    {
                        File.Delete(person.ImagePath);

                        
                    }
                    catch (IOException)
                    {
                        //we could not delete the file
                    }
                }

                if (pictureBox1.ImageLocation != null)
                {
                    //then we copy the new image to the image folder after we rename it
                    string SourceImageFile = pictureBox1.ImageLocation.ToString();
                    if (clsUtil.CopyImageToProjectImagesFolder(ref SourceImageFile))
                    {
                        pictureBox1.ImageLocation = SourceImageFile;
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Error Copying Image File ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }

                }
            }
            return true;
        }
        private void lbRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pictureBox1.ImageLocation = null;
            if (rbMale.Checked)
                pictureBox1.Image = Resources.icons8_inquiry_48;
            else
                pictureBox1.Image = Resources.icons8_ask_48;

            lbRemoveImage.Visible = false;
        }

        private void tbEmail_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void tbNataionaNo_TextChanged(object sender, EventArgs e)
        {
           
        }
        void FillCountriesInComboBox()
        {
            DataTable dt = CountriesBussinesLayer.GetAllCountries();
          foreach(DataRow row in dt.Rows)
            {
                cbCountries.Items.Add(row["CountryName"]);
            }
        }
        private void lbSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.InitialDirectory = @"D:\";
            openFileDialog1.Title = "Open File";
            openFileDialog1.Filter = "Image Files|*.jpg;*.png;*.bmp;*.gif";
            openFileDialog1.FilterIndex = 1;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                PathImage = openFileDialog1.FileName;
                pictureBox1.ImageLocation = PathImage;
                lbRemoveImage.Visible = true;
            }
        }

        private void fmAddNew_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();
            if(mode==Mode._Update)
                _LoadData();
        }

        private void tbNataionaNo_Validating(object sender, CancelEventArgs e)
        {
            var person = new clsPersonBussinsLayer();
            bool isFound = person.isEsistByNationalNo(tbNataionaNo.Text);

            if(string.IsNullOrEmpty(tbNataionaNo.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(tbNataionaNo, "This Field is required!");
                return;
            }
            else
            {
                errorProvider1.SetError(tbNataionaNo,null);
            }

            if (isFound == false)
            {
                errorProvider1.SetError(tbNataionaNo, "This Notional Number is Exist Try anouther one");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(tbNataionaNo, "");
            }
        }

        public static bool ValidateEmail(string email)
        {
            //this function will be moved to another class when i do a validating class;
            var pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            var regex = new Regex(pattern);
            return regex.IsMatch(email);
        }
        private void tbEmail_Validating(object sender, CancelEventArgs e)
        {
            if (tbEmail.Text.Trim() == "")
                return;
              if(!ValidateEmail(tbEmail.Text))
              {
                 e.Cancel = true;
                errorProvider1.SetError(tbEmail, "Invalid Email Address Format!");

              }
              else
            {
                errorProvider1.SetError(tbEmail, null);
            }
              
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
           this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Save();
        }

        private void rbMale_CheckedChanged(object sender, EventArgs e)
        {
            if (pictureBox1.Image == null)
                pictureBox1.Image = Resources.icons8_inquiry_48;
        }

        private void rbFemale_CheckedChanged(object sender, EventArgs e)
        {
            if (pictureBox1.Image == null)
                pictureBox1.Image = Resources.icons8_ask_48;
        }
    }
}
