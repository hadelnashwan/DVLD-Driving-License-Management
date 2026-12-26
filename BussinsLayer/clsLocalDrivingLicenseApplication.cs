using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace BussinsLayer
{
    public class clsLocalDrivingLicenseApplication : clsApplicationsBusiness
    {
       
        public int LocalDrivingLicenseApplicationID{get;set;}
        public int LicenseClasssID{get;set;}
        public int ApplicationID{get;set;}

        public clsLicenseClass LicenseClassInfo;
      public string PersonFullName { get { return base.FullName; } }
       public enum enMode { AddNew=0,Update=1};
        enMode mode = enMode.AddNew;

        public int PersonID{get;set;}


        public clsLocalDrivingLicenseApplication()
        {
            this.LocalDrivingLicenseApplicationID = -1;
            this.LicenseClassID = -1;
            mode= enMode.AddNew;
        }

        private clsLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID,int LicenseClassID,int ApplicationID,DateTime ApplicationDate,int ApplicationTypeID,enApplicationStatus ApplicationSatatus,DateTime LastStatusDate,double PaidFees,int CreatedByUserID,int PersonID)
    : base(
        ApplicationID,
        PersonID,
        ApplicationDate,
        ApplicationTypeID,
        (int)ApplicationSatatus,
        LastStatusDate,
        PaidFees,
        CreatedByUserID)
        {
            this.LocalDrivingLicenseApplicationID= LocalDrivingLicenseApplicationID;
            this.LicenseClassID= LicenseClassID;
            this.ApplicationID= ApplicationID;
            this.ApplicationDate= ApplicationDate;
            this.ApplicationTypeID= ApplicationTypeID;
            this.ApplicationStatus = (int)ApplicationSatatus;
            this.LastStatusDate= LastStatusDate;
            this.PaidFees= PaidFees;
            this.CreatedByUserID= CreatedByUserID;
            this.LicenseClasssID=LicenseClassID;
            this.LicenseClassInfo = clsLicenseClass.Find(LicenseClassID);
            this.PersonID= PersonID;
            mode = enMode.Update;
        }

        public static DataTable GetAllLocalDrivingLicenseApplications()
        {
            return clsLocalDrivingLicenseApplicationData.GetAllLocalDrivingLicenseApplications();
        }
        private bool _AddNewLocalDrivingApplication()
        {
            this.LocalDrivingLicenseApplicationID = clsLocalDrivingLicenseApplicationData.AddNewLocalDrivingLicenseApplication(this.ApplicationID,this.LicenseClassID);
            return (this.LocalDrivingLicenseApplicationID != -1);
        }

        private bool _UpdateLocalDrivingApplication()
        {
            return clsLocalDrivingLicenseApplicationData.UpdateLocaldrivingLicenseApplication(this.LocalDrivingLicenseApplicationID,this.ApplicationID,this.LicenseClassID);
        }

        public static clsLocalDrivingLicenseApplication FindByLocalDrivingAppLicenseID(int LocalDrivingLicenseClassID)
        {
            int ApplicationID = -1, LicenseClassID = -1;

            bool IsFound = clsLocalDrivingLicenseApplicationData.GetLocalDrivingLicenseApplicationInfoByID(LocalDrivingLicenseClassID,ref ApplicationID,ref LicenseClassID);

            if(IsFound)
            {
                clsApplicationsBusiness application = clsApplicationsBusiness.FindApplication(ApplicationID);
                return new clsLocalDrivingLicenseApplication(LocalDrivingLicenseClassID, LicenseClassID, application.ApplicationID, application.ApplicationDate, application.ApplicationTypeID, (enApplicationStatus)application.ApplicationStatus, application.LastStatusDate, application.PaidFees, application.CreatedByUserID,application.ApplicationPersonID);
            }
            else
                return null;
        }

        public static clsLocalDrivingLicenseApplication FindByLocalApplicationID(int ApplicationID)
        {
            int LicenseClassID = -1, LocalDrivingLicenseClassID = -1;

            bool IsFound = clsLocalDrivingLicenseApplicationData.GetLocalDrivingLicenseApplicationInfoByApplicationID( ApplicationID,ref LocalDrivingLicenseClassID, ref LicenseClassID);

            if (IsFound)
            {
                clsApplicationsBusiness application = clsApplicationsBusiness.FindApplication(ApplicationID);
                return new clsLocalDrivingLicenseApplication(LocalDrivingLicenseClassID, application.LicenseClassID, application.ApplicationID, application.ApplicationDate, application.ApplicationTypeID, (enApplicationStatus)application.ApplicationStatus, application.LastStatusDate, application.PaidFees, application.CreatedByUserID,application.ApplicationPersonID);
            }
            else
                return null;
        }

        public static bool DeleteLocalDrivingApplication(int ApplicationID)
        {
            return clsLocalDrivingLicenseApplicationData.DeleteLocaldrivingLicenseApplication(ApplicationID);
        }

        public bool Save()
        {
            base._mode = (clsApplicationsBusiness.enMode)_mode;
            if(!base.Save())
                return false;


            switch (mode)
            {
                case enMode.AddNew:
                    {
                        this.ApplicationID = base.ApplicationID;
                        if (_AddNewLocalDrivingApplication())
                        {

                            mode = enMode.Update;
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }

                case enMode.Update:
                    {
                       return  _UpdateLocalDrivingApplication();
                    }
            
            }
            return false;
        }

        public int GetPassedTest()
        {
            return clsLocalDrivingLicenseApplicationData.GetPassedTest(this.LocalDrivingLicenseApplicationID,1);
        }

        public bool DoesPassTestTestType(clsTestTypeBussnis.enTestType type)
        {
            return clsLocalDrivingLicenseApplicationData.DoesPassTestType(LocalDrivingLicenseApplicationID, (int)type);
        }

        public bool PssedAllTests()
        {
            return (clsLocalDrivingLicenseApplicationData.DoesPassTestType(LocalDrivingLicenseApplicationID, 1) && clsLocalDrivingLicenseApplicationData.DoesPassTestType(LocalDrivingLicenseApplicationID, 2) && clsLocalDrivingLicenseApplicationData.DoesPassTestType(LocalDrivingLicenseApplicationID, 3));
        }

        public bool DoesAttendTestType(clsTestTypeBussnis.enTestType TestTypeID)
        {
            return clsLocalDrivingLicenseApplicationData.DoesAttendTestType(LocalDrivingLicenseApplicationID, (int)TestTypeID);
        }

        public int TotalTrialsPerTest(clsTestTypeBussnis.enTestType TestTypeID)
        {
            return clsLocalDrivingLicenseApplicationData.TotalTrialPerTest(LocalDrivingLicenseApplicationID, (int)TestTypeID);
        }

        public bool IsThereAnActiveScheduledTest(clsTestTypeBussnis.enTestType TestTypeID)
        {
            return clsLocalDrivingLicenseApplicationData.IsThereAnActiveScheduledTest(LocalDrivingLicenseApplicationID, (int)TestTypeID);
        }

        public clsTestsBussnis GetLastTestPerTestType(clsTestTypeBussnis.enTestType testType)
        {
            int testID = -1, appointmentID = -1, userID = -1;
            bool result = false;
            string notes = "";

            if (clsLocalDrivingLicenseApplicationData.GetLastTestPerTestType(this.LocalDrivingLicenseApplicationID,(int)testType))
            {
                return new clsTestsBussnis(testID, appointmentID, result, notes, userID);  
            }
            return null;   
        }

        public  int IssueLicenseForFirstTime(string Notes,int CreatedByUserID)
        {
            int DriverID = -1;
            DriverBusnis Driver=DriverBusnis.FindDriverByPersonID(this.ApplicationPersonID);
            if(Driver==null)
            {
                Driver = new DriverBusnis();

                Driver.PersonID = this.ApplicationPersonID;
                Driver.CreatedByUserID = CreatedByUserID;
                if(Driver.Save())
                {
                    DriverID = Driver.DriverID;
                }
                else
                {
                    return -1;
                }
            }
            else
            {
                DriverID = Driver.DriverID;
            }

            clsLicenseBusiness License = new clsLicenseBusiness();
            License.ApplicationID = this.ApplicationID;
            License.DriverID = DriverID;
            License.LicenseClass = this.LicenseClassID;
            License.IssueDate = DateTime.Now;
            License.ExpirationDate = DateTime.Now.AddYears(this.LicenseClassInfo.DefaultValidityLength);
            License.Notes = Notes;
            License.PaidFees = this.LicenseClassInfo.ClassFees;
            License.IsActive = true;
            License.eIssueReason = clsLicenseBusiness.enIssueReason.FirstTime;
            License.CreatedByUserID = CreatedByUserID;
            if (License.Save())
            {
                this.SetComplete();
                return License.LicenseID;
            }

            return License.LicenseID;
        }

    }
}
