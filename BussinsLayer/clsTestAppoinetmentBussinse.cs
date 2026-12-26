using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using static BussinsLayer.clsPersonBussinsLayer;

namespace BussinsLayer
{
    public class clsTestAppoinetmentBussinse
    {
       public int LocalDrivingLicenseApplicationID { get; set; }
       public int TestAppointmentID { get; set; }
       public string TestTypeTitle { get; set; }
        public string  ClassName  { get; set; }
       public DateTime AppointmentDate { get; set; }
        public float PaidFees { get; set; }
        public string FullName { get; set; }
        public bool IsLocked { get; set; }

        public int RetakeApplicationID { get; set; }
        public int TestTypeID { get; set; }
        public int CreatedByUserID { get; set; }

        public clsApplicationsBusiness RetakeTestAppInfo { set; get; }
      public  enum enMode { AddNew=0,Update=1 }
      public  enMode _Mode;
        public clsTestAppoinetmentBussinse()
        {
            this.LocalDrivingLicenseApplicationID = 0;
            this.TestAppointmentID = 0;
            this.TestTypeTitle = "";
            this.ClassName = "";
            this.AppointmentDate = DateTime.Now;
            this.PaidFees = 0.0F;
            this.FullName = "";
            this.IsLocked = false;
            this.RetakeApplicationID = -1;
        }

        private clsTestAppoinetmentBussinse(int LocalDrivingLicenseApplicationID,  int TestAppointmentID,  string TestTypeTitle,  string ClassName,  DateTime AppointmentDate, float PaidFees,  string FullName,  bool IsLocked, int RetakeApplicationID)
        {
            this.LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            this. TestAppointmentID =TestAppointmentID;
            this.TestTypeTitle = TestTypeTitle;
           this. ClassName = ClassName; 
            this.AppointmentDate = AppointmentDate;
            this.PaidFees = PaidFees; 
            this.FullName = FullName;
             this.IsLocked = IsLocked;
            this.RetakeApplicationID= RetakeApplicationID;
            this.RetakeTestAppInfo=clsApplicationsBusiness.FindApplication(RetakeApplicationID);
        }
        public static DataTable GetAllTestAppoientments()
        {
            return clsTestAppointmentsData.GetAllTestAppointments();
        }

        public static clsTestAppoinetmentBussinse FindTestAppoientment(int TestAppointmentID)
        {
            int LocalDrivingLicenseApplicationID = -1, RetakeApplicationID=-1; string TestTypeTitle="", ClassName="";  DateTime AppointmentDate=DateTime.Now; float PaidFees = 0.0F; string FullName = ""; bool IsLocked = false;
            if (clsTestAppointmentsData.FindTestAppointment(TestAppointmentID, ref LocalDrivingLicenseApplicationID, ref  TestTypeTitle, ref ClassName,ref  AppointmentDate, ref PaidFees,ref  FullName,ref  IsLocked))
                return new clsTestAppoinetmentBussinse(LocalDrivingLicenseApplicationID, TestAppointmentID, TestTypeTitle, ClassName, AppointmentDate, PaidFees, FullName, IsLocked, RetakeApplicationID);
            else
                return null;
        }

       private int _GetTestID()
        {
            return clsTestAppointmentsData.GetTestID(TestAppointmentID);
        }

        public bool IsTestAppointmentExitByLDLAPPID(int LocationDrivingLicenseApplicationID)
        {
            return clsTestAppointmentsData.IsTestAppointmentExistByLDLAPPID(LocationDrivingLicenseApplicationID);
        }

        public static clsTestAppoinetmentBussinse FindTestAppoientment(int TestAppointmentID,int TestTypeID)
        {
            int LocalDrivingLicenseApplicationID = -1, RetakeApplicationID = -1; string TestTypeTitle = "", ClassName = ""; DateTime AppointmentDate = DateTime.Now; float PaidFees = 0.0F; string FullName = ""; bool IsLocked = false;
            if (clsTestAppointmentsData.FindLastTestAppointment( LocalDrivingLicenseApplicationID, TestTypeID, ref TestAppointmentID, ref TestTypeTitle, ref ClassName, ref AppointmentDate, ref PaidFees, ref FullName, ref IsLocked))
                return new clsTestAppoinetmentBussinse(LocalDrivingLicenseApplicationID, TestAppointmentID, TestTypeTitle, ClassName, AppointmentDate, PaidFees, FullName, IsLocked, RetakeApplicationID);
            else
                return null;
        }

        private int AddNewTestAppoienment()
        {
            TestAppointmentID = clsTestAppointmentsData.AddNewTestAppointment(this.TestTypeID, this.LocalDrivingLicenseApplicationID, this.AppointmentDate, this.PaidFees, this.CreatedByUserID, this.IsLocked, this.RetakeApplicationID);

            return TestAppointmentID;
        }

        private bool UpdateTestAppoienment()
        {
            return clsTestAppointmentsData.UpdateTestAppointment(this.TestAppointmentID,this.TestTypeID, this.LocalDrivingLicenseApplicationID, this.AppointmentDate, this.PaidFees, this.CreatedByUserID, this.IsLocked, this.RetakeApplicationID);
        }

        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    if (AddNewTestAppoienment()>0)
                    {
                        _Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }



                case enMode.Update:
                    return UpdateTestAppoienment();

            }
            return false;
        }

        public bool IsTestAppoientmentActive(int TestAppointmentID)
        {
            return clsTestAppointmentsData.IsTestAppointmentActive(TestAppointmentID);
        }

        public static DataTable GetApplicationAllTestAppointmentsPerTestType( int LocalDrivingLicenseApplicationID,string TestType)
        {
       
            return clsTestAppointmentsData.GetApplicationAllTestAppointmentsPerTestType(LocalDrivingLicenseApplicationID, TestType);
        }


    }
}
