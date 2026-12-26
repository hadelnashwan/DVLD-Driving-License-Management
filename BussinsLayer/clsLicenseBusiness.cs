using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinsLayer
{
    public class clsLicenseBusiness
    {
        public int LicenseID { get; set; }
        public int ApplicationID { get; set; }
        public int DriverID { get; set; }
        public int LicenseClass { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string Notes { get; set; }
        public double PaidFees { get; set; }
        public bool IsActive { get; set; }
        public int IssueReason { get; set; }
        public int CreatedByUserID { get; set; }

        public enum enMode { Add=0, Update=1 }
        public enMode mode;

        public enum enIssueReason { FirstTime=1,Renew=2,DamagedReplacement=3,LostReplaceement=4,Other=5 }

        public DriverBusnis DriverInfo;
        public enIssueReason eIssueReason { set; get; }

        public int DefaultValidityLength {  get; set; }
        public string IssueReasonText { get { return GetIssueResonText(this.eIssueReason); } }
      public  clsDetainedLicensesBusiness DetainedInfo{get;set;}
        public bool IsDetained { get { return clsDetainedLicensesBusiness.IsLicenseDetained(this.LicenseID); } }


        public  clsLicenseClass LicenseClassInfo;


        public clsLicenseBusiness()
        {
            this.LicenseID = -1;
            this.ApplicationID = -1;
            this.DriverID = -1;
            this.LicenseClass = -1;
            this.IsActive = false;
            this.IssueReason = -1;
            this.CreatedByUserID = -1;
            this.ExpirationDate =DateTime.Now;
            this.IssueDate = DateTime.Now;
            this.PaidFees = -1;
            this.Notes = string.Empty;
            mode=enMode.Add;

        }

        public clsLicenseBusiness(int LicenseID, int ApplicationID, int DriverID, int LicenseClass, DateTime IssueDate, DateTime ExpirationDate, string Notes, double PaidFees, bool IsActive, int IssueReason, int CreatedByUserID)
        {
            this.LicenseID =LicenseID;
            this.ApplicationID =ApplicationID;
            this.DriverID = DriverID;
            this.LicenseClass = LicenseClass;
            this.IsActive = IsActive;
            this.IssueReason = IssueReason;
            this.CreatedByUserID = CreatedByUserID;
            this.ExpirationDate = ExpirationDate;
            this.IssueDate = IssueDate;
            this.PaidFees = PaidFees;
            this.Notes = Notes;
            mode=enMode.Update;
            this.DriverInfo=DriverBusnis.FindDriverByID(DriverID);
            this.LicenseClassInfo = clsLicenseClass.Find(this.LicenseClass);
            this.DetainedInfo=clsDetainedLicensesBusiness.FindByLicenseID(this.LicenseID);


        }

        public static DataTable GetAllLicense()
        {
            return clsLicenseData.GetAllLicense();
        }

        private bool _AddNewLicense()
        {
            this.LicenseID = clsLicenseData.AddNewLicense(this.ApplicationID, this.DriverID, this.LicenseClass,
                this.IssueDate, this.ExpirationDate, this.Notes, this.PaidFees,
                this.IsActive, (int)this.eIssueReason, this.CreatedByUserID);
            return (this.LicenseID != -1);
        }

        private bool _UpdateLicense()
        {
            return clsLicenseData.UpdateLicense(this.LicenseID, this.ApplicationID, this.DriverID, this.LicenseClass,
                this.IssueDate, this.ExpirationDate, this.Notes, this.PaidFees,
                this.IsActive, this.IssueReason, this.CreatedByUserID);
        }

        public bool Save()
        {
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

        public static clsLicenseBusiness FindLicense(int LicenseID)
        {
            int ApplicationID = -1, DriverID = -1, LicenseClass = -1, IssueReason = 1, CreatedByUserID = -1;
            DateTime IssueDate = DateTime.Now, ExpirationDate = DateTime.Now;
            string Notes = "";
            double PaidFees = 0;
            bool IsActive = true;

            if (clsLicenseData.FindLicense(LicenseID, ref ApplicationID, ref DriverID, ref LicenseClass,
                ref IssueDate, ref ExpirationDate, ref Notes, ref PaidFees,
                ref IsActive, ref IssueReason, ref CreatedByUserID))
            {
                return new clsLicenseBusiness(LicenseID, ApplicationID, DriverID, LicenseClass,
                    IssueDate, ExpirationDate, Notes, PaidFees,
                    IsActive, IssueReason, CreatedByUserID);
            }
            return null;
        }

        public static clsLicenseBusiness FindLicenseByApplicationID(int ApplicationID)
        {
            int LicenseID = -1, DriverID = -1, LicenseClass = -1, IssueReason = 1, CreatedByUserID = -1;
            DateTime IssueDate = DateTime.Now, ExpirationDate = DateTime.Now;
            string Notes = "";
            double PaidFees = 0;
            bool IsActive = true;

            if (clsLicenseData.FindLicenseByApplicationID(ApplicationID, ref LicenseID, ref DriverID, ref LicenseClass,
                ref IssueDate, ref ExpirationDate, ref Notes, ref PaidFees,
                ref IsActive, ref IssueReason, ref CreatedByUserID))
            {
                return new clsLicenseBusiness(LicenseID, ApplicationID, DriverID, LicenseClass,
                    IssueDate, ExpirationDate, Notes, PaidFees,
                    IsActive, IssueReason, CreatedByUserID);
            }
            return null;
        }

        public static DataTable FindLicenseBy(int ApplicationID)
        {
           return clsLicenseData.FindLicenseBy(ApplicationID);
        }

        public static int GetActiveLicenseIDByPersonID(int PersonID, int LicenseClassID)
        {
            return clsLicenseData.GetActiveLicenseIDByPersonID(PersonID, LicenseClassID);
        }

        public static DataTable GetDriverLicenses(int DriverID)
        {
            return clsLicenseData.GetDriverLicenses(DriverID);
        }

        public Boolean IsLicenseExpired()
        {
            return (this.ExpirationDate < DateTime.Now);
        }

        public bool DeactivateCurrentLicense()
        {
            return (clsLicenseData.DeactivateLicense(this.LicenseID));
        }

        public int Detain(float FineFees, int CreatedByUserID)
        {
            clsDetainedLicensesBusiness DetainLicense = new clsDetainedLicensesBusiness();
            DetainLicense.LicenseID = this.LicenseID;
            DetainLicense.DetainDate = DateTime.Now;
            DetainLicense.FineFees = FineFees;
            DetainLicense.CreatedByUserID = CreatedByUserID;

            if (!DetainLicense.Save())
            {
                return -1;
            }
            return DetainLicense.DetainID;
        }
        public static string GetIssueResonText(enIssueReason IssueReason)
        {
            switch (IssueReason)
            {
                case enIssueReason.FirstTime:
                    return "First Time";

                case enIssueReason.LostReplaceement:
                    return "Lost Replaceement";


                case enIssueReason.DamagedReplacement:
                    return "Damaged Replacement";

                case enIssueReason.Renew:
                    return "Renew";

                default:
                    return "First Time";
            }

        }

        //public int Detain(float FineFees,int CreatedByUserID)
        //public bool ReleaseDetainedLicense(int ReleasedByUserID,ref int ApplicationID,)

        public clsLicenseBusiness RenewLicense(string Notes,int CreatedByUserID)
        {
            clsApplicationsBusiness Application = new clsApplicationsBusiness();
            Application.ApplicationPersonID = this.DriverInfo.PersonID;
            Application.ApplicationDate=DateTime.Now;
            Application.ApplicationTypeID = (int)clsApplicationsBusiness.enApplicationType.RenewDrivingLicense;
            Application.ApplicationStatus = (int)clsApplicationsBusiness.enApplicationStatus.New;
            Application.LastStatusDate = DateTime.Now;
            Application.PaidFees = clsApplicationTypeBussins.Find((int)clsApplicationsBusiness.enApplicationType.RenewDrivingLicense).Fees;
            Application.CreatedByUserID= CreatedByUserID;

            if(!Application.Save())
            {
                return null;
            }

            clsLicenseBusiness NewLicense = new clsLicenseBusiness();
            NewLicense.ApplicationID = Application.ApplicationID;
            NewLicense.DriverID = this.DriverID;
            NewLicense.LicenseClass=this.LicenseClass;
            NewLicense.IssueDate = DateTime.Now;

            int DefaultValidityLength = this.LicenseClassInfo.DefaultValidityLength;
            NewLicense.ExpirationDate=DateTime.Now.AddYears(DefaultValidityLength);
            NewLicense.Notes = this.Notes;
            NewLicense.PaidFees= this.LicenseClassInfo.ClassFees;
            NewLicense.IsActive = true;
            NewLicense.eIssueReason = clsLicenseBusiness.enIssueReason.Renew;
            NewLicense.CreatedByUserID = CreatedByUserID;

            if(!NewLicense.Save())
                { return null; }

            DeactivateCurrentLicense();


            return NewLicense;
        }


        public clsLicenseBusiness Replace(enIssueReason IssueReson,int CreatedByUserID,DateTime ExpirationDate= default)
        {
            clsApplicationsBusiness Application = new clsApplicationsBusiness();
           
            Application.ApplicationPersonID = this.DriverInfo.PersonID;
            Application.ApplicationDate = DateTime.Now;

            Application.ApplicationTypeID = (IssueReson == enIssueReason.DamagedReplacement?(int)clsApplicationsBusiness.enApplicationType.ReplaceDamagedDrivingLicense : (int)clsApplicationsBusiness.enApplicationType.RenewLostDrivingLicense);

            Application.ApplicationStatus =(int) clsApplicationsBusiness.enApplicationStatus.Completed;
            Application.LastStatusDate=DateTime.Now;
            Application.PaidFees = clsApplicationTypeBussins.Find(Application.ApplicationTypeID).Fees;
            Application.CreatedByUserID = CreatedByUserID;
            if(!Application.Save())
                { return null; }

            clsLicenseBusiness NewLicense=new clsLicenseBusiness();

            NewLicense.ApplicationID=Application.ApplicationID;
            NewLicense.DriverID = this.DriverID;
            NewLicense.LicenseClass = this.LicenseClass;
            NewLicense.CreatedByUserID= CreatedByUserID;
            NewLicense.ExpirationDate = ExpirationDate;


            if (!NewLicense.Save())
            { return null; }

            DeactivateCurrentLicense();

            return NewLicense;

        }
        public bool Release( int CreatedByUserID,ref int ApplicationID)
        {
            clsApplicationsBusiness Application = new clsApplicationsBusiness();
            Application.ApplicationPersonID = this.DriverInfo.PersonID;
            Application.ApplicationDate = DateTime.Now;
            Application.ApplicationTypeID = (int)clsApplicationsBusiness.enApplicationType.RenewDrivingLicense;
            Application.ApplicationStatus = (int)clsApplicationsBusiness.enApplicationStatus.New;
            Application.LastStatusDate = DateTime.Now;
            Application.PaidFees = clsApplicationTypeBussins.Find((int)clsApplicationsBusiness.enApplicationType.RenewDrivingLicense).Fees;
            Application.CreatedByUserID = CreatedByUserID;

            if (!Application.Save())
            {
                ApplicationID = -1;
                return false;
            }
               

            ApplicationID = Application.ApplicationID;
            this.DetainedInfo.ReleaseApplicationID = Application.ApplicationID;
            this.DetainedInfo.ReleaseDate = DateTime.Now;
            this.DetainedInfo.ReleasedByUserID = CreatedByUserID;
            this.DetainedInfo.IsReleased = true;

           

            return this.DetainedInfo.ReleaseDetainLicense(CreatedByUserID,ApplicationID);
        }


    }
}
