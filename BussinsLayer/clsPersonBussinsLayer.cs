using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;


namespace BussinsLayer
{
    public class clsPersonBussinsLayer
    {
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
        private string _ImagePath { get; set; }

        public string ImagePath
        {   get { return _ImagePath; }
            set { _ImagePath = value; }
        }

        public int ID { get; set; }

        public CountriesBussinesLayer CountryInfo;
        
      public  enum Mode { _AddNew=0,_Update=1};
      public  Mode _Mode;

        public clsPersonBussinsLayer()
        {
            NationalNo = "";
            FirstName = "";
            SecondName = "";
            ThirdName = "";
            LastName = "";
            Address = "";
           DateOfBirth =DateTime.Now;
            Gendor = 0;
            Phone = "";
            Email = "";
           NationalityCountryID = 0;
            ImagePath = "";
            _Mode = Mode._AddNew;
      }
        private clsPersonBussinsLayer(string NationalNo,int PersonID ,string FirstName, string SecondName, string ThirdName, string LastName, string Address, DateTime DateOfBirth, int Gendor, string Phone, string Email, int NationalityCountryID, string ImagePath)
        {
            this.NationalNo = NationalNo;
          this.FirstName =FirstName ;
            this.SecondName = SecondName;
           this. ThirdName = ThirdName;
           this. LastName =LastName;
           this. Address = Address;
           this. DateOfBirth = DateOfBirth;
            this.Gendor = Gendor;
            this. Phone = Phone;
            this.Email = Email;
           this.NationalityCountryID =NationalityCountryID;
           this. ImagePath =ImagePath;
            this.ID = PersonID;
            _Mode =Mode._Update;
            this.CountryInfo = CountriesBussinesLayer.Find(NationalityCountryID);
        }
        // DateTime.Now; DateTime? ExistDate;
        private bool AddNewPerson()
        {
            return clsPerson.AddNewPerson(this.NationalNo, this.FirstName, this.SecondName, this.ThirdName, this.LastName, this.Address, this.DateOfBirth, this.Gendor, this.Phone,this.Email,this.NationalityCountryID, this.ImagePath);
        }

        public  string FullName()
        {
            return FirstName+" "+SecondName+" "+ThirdName+" "+LastName;
        }
      static  public clsPersonBussinsLayer FindPersonByID(int PersonID)
        {
            string NationalNo1 = "", FirstName = "", SecondName = "", ThirdName = "", LastName = "", Address = ""; DateTime DateOfBirth = DateTime.Now;
              int Gendor = 0; string Phone = ""; string Email = ""; int NationalityCountryID = 0; string ImagePath = "";
            if (clsPerson.FindPersonById(PersonID, ref NationalNo1, ref FirstName, ref SecondName, ref ThirdName, ref LastName, ref Address, ref DateOfBirth, ref Gendor, ref Phone, ref Email, ref NationalityCountryID, ref ImagePath))
                return new clsPersonBussinsLayer(NationalNo1, PersonID,FirstName, SecondName, ThirdName, LastName, Address, DateOfBirth, Gendor, Phone, Email, NationalityCountryID,ImagePath);
            else
                return null;
        }

        static public clsPersonBussinsLayer FindPersonByNationalNo(string NationalNo)
        {
            string FirstName = "", SecondName = "", ThirdName = "", LastName = "", Address = ""; DateTime DateOfBirth = DateTime.Now;
            int Gendor = 0 , PersonID=-1; string Phone = ""; string Email = ""; int NationalityCountryID = 0; string ImagePath = "";
            if (clsPerson.GetPersonByNationalNo(NationalNo,ref  PersonID, ref FirstName, ref SecondName, ref ThirdName, ref LastName, ref Address, ref DateOfBirth, ref Gendor, ref Phone, ref Email, ref NationalityCountryID, ref ImagePath))
                return new clsPersonBussinsLayer(NationalNo, PersonID,FirstName, SecondName, ThirdName, LastName, Address, DateOfBirth, Gendor, Phone, Email, NationalityCountryID, ImagePath);
            else
                return null;
        }
       

        private bool UpdatePerson()
        {
            return clsPerson.UpdatePerson(this.ID, this.NationalNo, this.FirstName, this.SecondName, this.ThirdName, this.LastName, this.Address, this.DateOfBirth, this.Gendor, this.Phone, this.Email, this.NationalityCountryID, this.ImagePath);
        }

        static public DataTable GetAllPerson()
        {
            return clsPerson.GetAllPersons();
        }

      

        public bool isEsistByNationalNo(string NNumber)
        {
            return clsPerson.IsExistNotaionalNo(NNumber);
        }

        public bool DeletePerson(int id)
        {
            return clsPerson.DeletePerson(id);
        }
        public bool Save()
        {
            switch (_Mode)
            {
                case Mode._AddNew:
                    if (AddNewPerson())
                    {
                        _Mode = Mode._Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }



                case Mode._Update:
                            return UpdatePerson();

                        }
            return false;
        }

       public bool IsPersonExistByID(int personid)
        {
               return clsPerson.IsPersonExistByID(personid);
        }



    }
}
