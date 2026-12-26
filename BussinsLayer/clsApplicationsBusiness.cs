using BussinsLayer;
using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using BussinsLayer;

namespace BussinsLayer
{
    public class clsApplicationsBusiness
    {
        
        public int ApplicationID { get; set; }
        public int ApplicationPersonID { get; set; }
        public DateTime ApplicationDate { get; set; }
        public int ApplicationTypeID { get; set; }
        public int ApplicationStatus { get; set; }
        public DateTime LastStatusDate { get; set; }
        public double PaidFees { get; set; }
        public int CreatedByUserID { get; set; }
        public int LicenseClassID { get; set; }

        public clsPersonBussinsLayer PersonInfo { get; set; }
        public string FullName { get { return PersonInfo.FullName(); } }

        public clsUserBussinsLayer CreatedByUserInfo;

        public clsApplicationTypeBussins ApplicationTypeInfo;

        public enum enApplicationType { NewDrivingLicense=1,RenewDrivingLicense=2,RenewLostDrivingLicense=3,ReplaceDamagedDrivingLicense=4,ReleaseDetainedDrivingLicense=5,NewInternationalLicense=6,RetakeTest=7};
        public enum enApplicationStatus { New=1,Cancelled=2,Completed=3};

        public enum enMode { AddNewApplication=0,Update=1};
        public enMode _mode=enMode.AddNewApplication;

        public enApplicationStatus AppStatus {get;set;}
        public string StatusText
        {
            get
            {
                switch (AppStatus)
                {
                    case enApplicationStatus.New:
                              return "New";

                    case enApplicationStatus.Cancelled:
                        return "Cancelled";

                    case enApplicationStatus.Completed:
                        return "Completed";

                    default:
                        return "Unknown";
                }

            }
        }

       public clsApplicationsBusiness()
        {
            this.ApplicationID = -1;
            this.ApplicationPersonID = -1;
            this.ApplicationStatus = -1;
            this.LastStatusDate = DateTime.Now;
            this.CreatedByUserID = -1;
            this.ApplicationDate = DateTime.Now;
            this.ApplicationTypeID = -1;
            _mode=enMode.AddNewApplication;
        }
        public clsApplicationsBusiness(int ApplicationID,  int ApplicationPersonID,  DateTime ApplicationDate,  int ApplicationTypeID,  int ApplicationStatus,  DateTime LastStatusDate,  double PaidFees,  int CreatedByUserID)
        {
            this.ApplicationID =ApplicationID;
            this.ApplicationPersonID = ApplicationPersonID;
            this.ApplicationStatus = ApplicationStatus;
            this.LastStatusDate = LastStatusDate;
            this.CreatedByUserID = CreatedByUserID;
            this.ApplicationDate = ApplicationDate;
            this.ApplicationTypeID =ApplicationTypeID;
            this.PaidFees = PaidFees;
            _mode = enMode.Update;
            this.AppStatus = (enApplicationStatus)ApplicationStatus;
            this.ApplicationTypeInfo=clsApplicationTypeBussins.Find(ApplicationTypeID);
            this.CreatedByUserInfo=clsUserBussinsLayer.FindUser(CreatedByUserID);
            this.PersonInfo =clsPersonBussinsLayer.FindPersonByID(ApplicationPersonID);
        }
        static public DataTable GetAllApplications()
        {
            return DataAccessLayer.clsApplications.GetAllApplications();
        }

        public int GetActiveLicenseID()
        {
            return clsApplications.GetActiveLicenseID(this.ApplicationID);
        }

        public static int GetActiveApplicationIDForLicenseClass(int PersonID, int ApplicationID, int LicenseClassID)
        {
            return clsApplications.GetActiveApplicationIDForLicenseClass(PersonID, ApplicationID, LicenseClassID);
        }
        static public clsApplicationsBusiness FindApplication(int ApplicationID)
        {
            int ApplicationPersonID = -1; DateTime ApplicationDate = DateTime.MinValue;
            int ApplicationTypeID = -1; int ApplicationStatus = -1; DateTime LastStatusDate = DateTime.MinValue; double PaidFees = 0.0; int CreatedByUserID = -1;
            if (DataAccessLayer.clsApplications.FindApplication(ApplicationID, ref ApplicationPersonID, ref ApplicationDate, ref ApplicationTypeID, ref ApplicationStatus, ref LastStatusDate, ref PaidFees, ref CreatedByUserID))
                return new clsApplicationsBusiness(ApplicationID, ApplicationPersonID, ApplicationDate, ApplicationTypeID, ApplicationStatus, LastStatusDate, PaidFees, CreatedByUserID);
            else
               return null;
        }

        static public clsApplicationsBusiness FindApplicationByPersonID(int ApplicationPersonID)
        {
            int ApplicationID = -1; DateTime ApplicationDate = DateTime.MinValue;
            int ApplicationTypeID = -1; int ApplicationStatus = -1; DateTime LastStatusDate = DateTime.MinValue; double PaidFees = 0.0; int CreatedByUserID = -1;
            if (DataAccessLayer.clsApplications.FindApplicationByPersonID(ApplicationPersonID, ref ApplicationID, ref ApplicationDate, ref ApplicationTypeID, ref ApplicationStatus, ref LastStatusDate, ref PaidFees, ref CreatedByUserID))
                return new clsApplicationsBusiness(ApplicationID, ApplicationPersonID, ApplicationDate, ApplicationTypeID, ApplicationStatus, LastStatusDate, PaidFees, CreatedByUserID);
            else
                return null;
        }
        private bool _UpdateApplication()
        {
            return DataAccessLayer.clsApplications.UpdateApplications(this.ApplicationID, this.ApplicationStatus, this.LastStatusDate);
        }

        private int _AddNewApplication()
        {
            return clsApplications.AddNewApplication( this.ApplicationPersonID, this.ApplicationDate, this.ApplicationTypeID, this.ApplicationStatus, this.LastStatusDate, this.PaidFees, this.CreatedByUserID);

        }

        public bool DeleteApplication(int ApplicationID)
        {
            return DataAccessLayer.clsApplications.DeleteApplication(ApplicationID);
        }

        public bool Cancel()
        {
            return clsApplications.UpdateStatus(ApplicationID, 2);
        }

        public bool SetComplete()
        {
            return clsApplications.UpdateStatus(ApplicationID, 3);
        }

        public static bool IsApplicationExist(int AppID)
        {
            return clsApplications.IsApplicationExist(AppID);
        }

     

        // ===== 1) DoesPersonHaveActiveApplication =====
        public static bool DoesPersonHaveActiveApplication(int PersonID, int ApplicationTypeID)
        {
            return clsApplications.DoesPersonHaveActiveApplication(PersonID, ApplicationTypeID);
        }

        public bool DoesPersonHaveActiveApplication(int ApplicationTypeID)
        {
            return DoesPersonHaveActiveApplication(this.ApplicationPersonID, ApplicationTypeID);
        }

        // ===== 2) GetActiveApplicationID =====
        public static int GetActiveApplicationID(int PersonID, enApplicationType app)
        {
            return DataAccessLayer.clsApplications.GetActiveApplicationID(PersonID, (int)app);
        }

        public int GetActiveApplicationID(enApplicationType app)
        {
            return GetActiveApplicationID(this.ApplicationPersonID, app);
        }
        public bool Save()
        {
            switch (_mode)
            {
                case enMode.AddNewApplication:
                    {
                        _mode = enMode.Update;
                        this.ApplicationID = _AddNewApplication();
                        return true;
                    }

                case enMode.Update:
                    {
                        return _UpdateApplication();
                    }

            }
            return true;
        }

        public bool IsLicenseIssued()
        {
            return clsApplications.IsLicenseIssued(ApplicationID);
        }

       
    }
}
