using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using DataAccessLayer;

namespace BussinsLayer
{
    public class clsLicenseClass
    {
        public string ClassName {  get; set; }  
        public string ClassDescription { get; set; }
        public int LicenseClassID { get; set; }
        public int MinimumAllowAge { get; set; }
        public double ClassFees { get; set; }

        public int DefaultValidityLength { get; set; }


      public  enum enMode { AddNew=0,Update=1}
        public enMode _mode=enMode.AddNew;

        public clsLicenseClass()
        {
            this.ClassName = "";
            this.ClassDescription = "";
            this.LicenseClassID = -1;
            this.MinimumAllowAge = -1;
            this.ClassFees = 0.0;
            this.DefaultValidityLength = -1;
            _mode = enMode.AddNew;

        }
        private clsLicenseClass(int LicenseClassID,string ClassName,string ClassDescription,int MinimumAllowAge,int DefaultValidityLength, double ClassFees)
        {

            this.ClassName =ClassName;
            this.ClassDescription = ClassDescription;
            this.LicenseClassID = LicenseClassID;
            this.MinimumAllowAge = MinimumAllowAge;
            this.ClassFees = ClassFees;
            this.DefaultValidityLength = DefaultValidityLength;
            _mode =enMode.Update;

        }


        public static DataTable GetAllLicenseClass()
        {
            return clsLicenseClassData.GetAllLicenseClass();
        }
        public static clsLicenseClass Find(int LicenseClassID)
        {
             string ClassName="", ClassDescription=""; int MinimumAllowedAge=0, DefaultValidityLenght=0; double PaidFees = 0.0;

            if (clsLicenseClassData.FindLicenseClass(LicenseClassID, ref ClassName, ref ClassDescription, ref MinimumAllowedAge, ref DefaultValidityLenght, ref PaidFees))
                return new clsLicenseClass(LicenseClassID,  ClassName,  ClassDescription,  MinimumAllowedAge,  DefaultValidityLenght,  PaidFees);


            else
                return null;
        }

        public static clsLicenseClass Find(string ClassName)
        {
            int LicenseClassID = 0; string  ClassDescription = ""; int MinimumAllowedAge = 0, DefaultValidityLenght = 0; double PaidFees = 0.0;

            if (clsLicenseClassData.FindLicenseClass(ClassName, ref LicenseClassID, ref ClassDescription, ref MinimumAllowedAge, ref DefaultValidityLenght, ref PaidFees))
                return new clsLicenseClass(LicenseClassID, ClassName, ClassDescription, MinimumAllowedAge, DefaultValidityLenght, PaidFees);


            else
                return null;
        }
        private int _AddNewLicenseClass()
        {
            return clsLicenseClassData.AddNewLicenseClass(  this.ClassName,  this.ClassDescription,  this.MinimumAllowAge, this.DefaultValidityLength,  this.ClassFees);
        }

        private bool _UpdateLicenseClass()
        {
            return clsLicenseClassData.UpdateLicenseClass(this.LicenseClassID,this.ClassName, this.ClassDescription, this.MinimumAllowAge, this.DefaultValidityLength, this.ClassFees);
        }
        public static bool IsLicenseExistByPersonID(int LicenseClassID)
        {
            return clsLicenseClassData.IsLicenseExistByPersonID(LicenseClassID);
        }
        public bool Save()
        {
            switch (_mode)
            {
                case enMode.AddNew:
                    {
                        this.LicenseClassID = _AddNewLicenseClass();
                        _mode = enMode.Update;
                        return (this.LicenseClassID>0);
                    }
                case enMode.Update:
                    {
                        return _UpdateLicenseClass();
                    }
            
            }
            return false;
        }

        //public static bool DeleteLicenseClass(int licenseClassID)
        //{
        //    return clsLicenseClassData.DeleteLicenseClass(licenseClassID);
        //}

        

    }
}
