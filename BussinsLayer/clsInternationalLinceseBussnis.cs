using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using static BussinsLayer.clsLicenseBusiness;

namespace BussinsLayer
{
    public class clsInternationalLinceseBussnis : clsApplicationsBusiness
    {
        public int LicenseID { get; set; }
        public int ApplicationID { get; set; }
        public int DriverID { get; set; }
        public int LicenseClass { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
      public int IssueLocalDrivingLincese { get; set; }
        public int InternationalLicenseID { get; set; }
        public bool IsActive { get; set; }
      
        public int CreatedByUserID { get; set; }

        public enum enMode { Add = 0, Update = 1 }
        public enMode mode;

        public DriverBusnis DriverInfo;

        public clsInternationalLinceseBussnis()
        {
            this.IssueLocalDrivingLincese = -1;
            this.InternationalLicenseID = -1;
            this.ApplicationID = -1;
            this.DriverID = -1;
            this.LicenseClass = -1;
            this.IsActive = false;
            this.CreatedByUserID = -1;
            this.ExpirationDate = DateTime.Now;
            this.IssueDate = DateTime.Now;
            this.LicenseID = -1;
            mode = enMode.Add;
        }

        public clsInternationalLinceseBussnis(int ApplicationID,int ApplicationPersonID,DateTime ApplicationDate,enApplicationStatus ApplicationStatus,DateTime LastStatusDate ,float PaidFees,int CreatedByUserID,int InternationalLicenseID,int DriverID,int IssuedUsingLocalLicense,DateTime IssueDate,DateTime ExpirationDate,bool IsActive)
        {
            //for base class
            base.ApplicationID = ApplicationID;
            base.ApplicationPersonID = ApplicationPersonID;
            base.ApplicationDate = ApplicationDate;
            base.ApplicationStatus = (int)ApplicationStatus;
            base.PaidFees= PaidFees;
            base.CreatedByUserID= CreatedByUserID;


            //for international license
            this.ApplicationID= ApplicationID;
            this.IssueLocalDrivingLincese = IssueLocalDrivingLincese;
            this.InternationalLicenseID = InternationalLicenseID;
            this.DriverID = DriverID;
            this.LicenseClass = LicenseClass;
            this.IsActive = IsActive;
            this.CreatedByUserID = CreatedByUserID;
            this.ExpirationDate = ExpirationDate;
            this.IssueDate = IssueDate;
            mode = enMode.Update;
            this.LicenseID = LicenseID;
            this.DriverInfo = DriverBusnis.FindDriverByID(DriverID);
            

        }


        public static DataTable GetAllInternationalLicenses()
        {
            return clsInternationalLicense.GetAllInternationalLicenses();
        }

        private bool _AddNewLicense()
        {
            this.InternationalLicenseID = clsInternationalLicense.AddNewLicense(this.InternationalLicenseID,this.ApplicationID, this.DriverID, this.IssueLocalDrivingLincese, this.IssueDate, this.ExpirationDate,  this.IsActive,  this.CreatedByUserID);
            return (this.InternationalLicenseID != -1);
        }

        private bool _UpdateLicense()
        {
            return clsInternationalLicense.UpdateLicense(this.InternationalLicenseID, this.ApplicationID, this.DriverID, this.IssueLocalDrivingLincese, this.IssueDate, this.ExpirationDate, this.IsActive, this.CreatedByUserID);
        }

        public bool Save()
        {
            //we should call the save mode in the base class and then here
            base._mode = (clsApplicationsBusiness.enMode)mode;
            base.CreatedByUserID = this.CreatedByUserID;
            if(!base.Save())
                return false;

            this.ApplicationID=base.ApplicationID;
            switch (mode)
            {
                case enMode.Add:
                    if (_AddNewLicense())
                    {
                        mode = enMode.Update;
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return _UpdateLicense();
            }
            return false;
        }

        public static clsInternationalLinceseBussnis FindLicense(int InternationalLicenseID)
        {
            int ApplicationID = -1 , ApplicationPersonID=-1, DriverID = -1, IssueLocalDrivingLinceseID = -1, CreatedByUserID = -1;
            DateTime IssueDate = DateTime.Now, ExpirationDate = DateTime.Now;
           

           
            bool IsActive = true;

            if (clsInternationalLicense.FindLicense(InternationalLicenseID, ref ApplicationID, ref DriverID,ref IssueLocalDrivingLinceseID, ref IssueDate, ref ExpirationDate,ref IsActive, ref CreatedByUserID))
            {
                clsApplicationsBusiness app = clsApplicationsBusiness.FindApplication(ApplicationID);
                DateTime ApplicationDate = app.ApplicationDate, LastStatusDate = app.LastStatusDate; float PaidFees = Convert.ToSingle(app.PaidFees);
                clsApplicationsBusiness.enApplicationStatus ApplicationStatus = (clsApplicationsBusiness.enApplicationStatus)app.ApplicationStatus;
                return new clsInternationalLinceseBussnis(ApplicationID,ApplicationPersonID,ApplicationDate,ApplicationStatus,LastStatusDate,PaidFees,CreatedByUserID,InternationalLicenseID, DriverID, IssueLocalDrivingLinceseID,IssueDate, ExpirationDate,IsActive);
            }
            return null;
        }

        

        public static int GetActiveInternationalDriverLicenses(int DriverID)
        {
            return clsInternationalLicense.GetActiveInternationalLicenseIDByDriverID(DriverID);
        }

        public Boolean IsLicenseExpired()
        {
            return (this.ExpirationDate < DateTime.Now);
        }

        public bool DeactivateCurrentLicense()
        {
            return (clsInternationalLicense.DeactivateLicense(this.InternationalLicenseID));
        }

        public DataTable GetActiveInternationalLicense(int DriverID)
        {
            return clsInternationalLicense.GetInternationalLicenseByDriverID(DriverID);
        }

   

    }
}
