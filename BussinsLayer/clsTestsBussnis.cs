using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinsLayer
{
    public class clsTestsBussnis
    {

      public  int TestId {  get; set; }
      public  int TestAppointmentID {  get; set; }
      public  bool TestResult {  get; set; }
            
      public string Notes {  get; set; }
      public   int CreatedByUserID {  get; set; }

      public enum enMode { Add=0, Update=1 }
       public enMode mode;

        public clsTestAppoinetmentBussinse TestAppointmentInfo { get; set; }
        public clsTestsBussnis()
        {
            this.TestResult = false;
            this.TestId = -1;

            this.TestAppointmentID =-1;
            this.Notes = "";
            this.CreatedByUserID = -1;

            mode=enMode.Add;
        }
        public clsTestsBussnis(int TestId, int TestAppointmentID, bool TestResult, string Notes, int CreatedByUserID)
        {

            this.TestResult =TestResult;
            this.TestId = TestId;
            TestAppointmentInfo= clsTestAppoinetmentBussinse.FindTestAppoientment(TestAppointmentID);
            this.TestAppointmentID = TestAppointmentID;
            this.Notes = Notes;
            this.CreatedByUserID = CreatedByUserID;
            mode = enMode.Update;
        }

        public static DataTable GetAllTests()
        {
            return clsTests.GetAllTests();
        }

        private int AddNewTest()
        {
            TestId = clsTests.AddNewTest( this.TestAppointmentID, this.TestResult, this.Notes,  this.CreatedByUserID);

            return TestId;
        }

        private bool UpdateTest()
        {
            return clsTests.UpdateTest(this.TestId,this.TestAppointmentID, this.TestResult, this.Notes, this.CreatedByUserID);
        }

        public bool Save()
        {
            switch (mode)
            {
                case enMode.Add:
                    if (AddNewTest() > 0)
                    {
                        mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }



                case enMode.Update:
                    return UpdateTest();

            }
            return false;
        }


        public static clsTestsBussnis FindTestByTestAppointmentID(int TestAppointmentID)
        {
            int TestId = -1;  bool TestResult=false; string Notes=""; int CreatedByUserID = -1;

            if (clsTests.FindTest(TestAppointmentID,ref TestId,ref TestResult,ref Notes,ref CreatedByUserID))
                return new clsTestsBussnis(TestId, TestAppointmentID, TestResult, Notes, CreatedByUserID);
            else
                return null;

        }

        public static clsTestsBussnis GetLastTestByPersonAndTestTypeAndLicenseClass(int PersonID)
        {
            int LicenseClassID =0; int TestTypeID=-1; int TestID = 0; int TestAppointmentID=0; bool TestResult=false; string Notes=""; int CreatedByUserID=0;
            if (clsTests.GetLastTestByPersonAndTestTypeAndLicenseClass(PersonID, LicenseClassID, TestTypeID, ref TestID, ref TestAppointmentID, ref TestResult, ref Notes, ref CreatedByUserID))
                return new clsTestsBussnis(  TestID,  TestAppointmentID,  TestResult,  Notes,  CreatedByUserID);
            else
                return null;
        }
        public static clsTestsBussnis FindTestByTestID(int TestID)
        {
            int TestAppointmentID = -1; bool TestResult = false; string Notes = ""; int CreatedByUserID = -1;

            if (clsTests.FindTestByID(TestID,ref TestAppointmentID, ref TestResult, ref Notes, ref CreatedByUserID))
                return new clsTestsBussnis(TestID, TestAppointmentID, TestResult, Notes, CreatedByUserID);
            else
                return null;

        }

        public static byte GetPassedTestResult(int LocalDrivingLicenseApplicationID)
        {
            return clsTests.GetPassedTestResult(LocalDrivingLicenseApplicationID);
        }


    }
}
