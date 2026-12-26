using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class clsLocalDrivingLicenseApplicationData
    {
        public static bool GetLocalDrivingLicenseApplicationInfoByID(int LocalDrivingLicenseApplicationID,ref int ApplicationID,ref int LicenseClassID)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string query = "select *from LocalDrivingLicenseApplications where LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID ";
            SqlCommand command=new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    ApplicationID = Convert.ToInt32(reader["ApplicationID"]);
                    LicenseClassID = Convert.ToInt32(reader["LicenseClassID"]);
                    isFound = true;
                    
                }
                reader.Close();
            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }


            return isFound;
        }

        public static bool GetLocalDrivingLicenseApplicationInfoByApplicationID(int ApplicationID, ref int LocalDrivingLicenseApplicationID, ref int LicenseClassID)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string query = "select *from LocalDrivingLicenseApplications where ApplicationID=@ApplicationID ";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    LocalDrivingLicenseApplicationID = Convert.ToInt32(reader["LocalDrivingLicenseApplicationID"]);
                    LicenseClassID = Convert.ToInt32(reader["LicenseClassID"]);

                }
                reader.Close();
            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }


            return isFound;
        }

        public static DataTable GetAllLocalDrivingLicenseApplications()
        {
            DataTable dataTable = new DataTable();
            SqlConnection connection=new SqlConnection(clsConnectionString.ConnectionString);
            string query = "select *from dbo.LocalDrivingLicenseApplications_View order by ApplicationDate Desc";
            SqlCommand command=new SqlCommand(query, connection);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                
                dataTable.Load(reader);
                
                reader.Close();
            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }
            return dataTable;

        }

        public static int AddNewLocalDrivingLicenseApplication(int ApplicationID,int LicenseClassID)
        {
            int theInsertedID = 0;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string query = "Insert Into LocalDrivingLicenseApplications (ApplicationID,LicenseClassID) Values(@ApplicationID,@LicenseClassID)  SELECT SCOPE_IDENTITY(); ";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int id))
                    theInsertedID = id;

            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }
            return theInsertedID;

        }
        public static bool UpdateLocaldrivingLicenseApplication(int LocalDrivingLicenseApplicationID,int ApplicationID,int LicenseClassID)
        {
            int theInsertedID = 0;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string query = "Update  LocalDrivingLicenseApplications set ApplicationID=@ApplicationID,LicenseClassID=@LicenseClassID where LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID ";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

            try
            {
                connection.Open();
                theInsertedID = command.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }
            return (theInsertedID>0);

        }

        public static bool DeleteLocaldrivingLicenseApplication(int LocalDrivingLicenseApplicationID)
        {
            int theInsertedID = 0;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string query = "Delete *from  LocalDrivingLicenseApplications  where LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID ";
            SqlCommand command = new SqlCommand(query, connection);
           
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

            try
            {
                connection.Open();
                theInsertedID = command.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }
            return (theInsertedID > 0);

        }

        public static int GetPassedTest(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            int thePassedValue = -1;
            SqlConnection  connection=new SqlConnection(clsConnectionString.ConnectionString);
            string query = "select  count(TestResult) as PassedTest  from TestAppointments  inner join Tests on Tests.TestAppointmentID=TestAppointments.TestAppointmentID  where LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID and TestTypeID=@TestTypeID;";
            SqlCommand command=new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    thePassedValue = Convert.ToInt32(reader["PassedTest"]);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }

            return thePassedValue;
        }

        public static bool DoesPassTestType(int LocalDrivingLicenseApplicationID,int TestTypeID)
        {
            bool thePassedValue = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);

            string query = "SELECT found = 1  FROM TestAppointments     INNER JOIN Tests ON Tests.TestAppointmentID = TestAppointments.TestAppointmentID                 WHERE TestAppointments.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID                   AND TestAppointments.TestTypeID = @TestTypeID                   AND Tests.TestResult = 1; ";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            try
            {
                connection.Open();
               object result=command.ExecuteScalar();
                if (result != null)
                {
                    thePassedValue = true;
                }
            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }

            return thePassedValue;

        }

        public static bool DoesAttendTestType(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            bool AttendTestType = false;

            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);

            string query= "SELECT Found = 1   FROM TestAppointments        INNER JOIN Tests ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID     WHERE TestAppointments.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID  AND TestAppointments.TestTypeID = @TestTypeID ";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null)
                {
                    AttendTestType = true;
                }
            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();

            }
                return AttendTestType;
        }
        public static byte TotalTrialPerTest(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            byte totalTrial = 0;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);

            string query = "SELECT TotalTrials = COUNT(*)   FROM TestAppointments   INNER JOIN Tests ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID       WHERE TestAppointments.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID  AND TestAppointments.TestTypeID = @TestTypeID ";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && byte.TryParse(result.ToString(), out byte count))
                    totalTrial = count;
            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();

            }


            return totalTrial;
        }
        public static bool IsThereAnActiveScheduledTest(int LocalDrivingLicenseApplicationID,int TestTypeID)
        {
            bool IsActive = false;

            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);

            string query = " SELECT 1 FROM TestAppointments   WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID  AND TestTypeID = @TestTypeID  AND IsLocked = 0";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null)
                {
                    IsActive = true;
                }
            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }


            return IsActive;
        }

        public static bool GetLastTestPerTestType(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {

            bool LastTest = false;

            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);

            string query = " SELECT *from  TestAppointments   WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID  AND TestTypeID = @TestTypeID ";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null)
                {
                    LastTest = true;
                }
            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }


            return LastTest;
        }

      
    }
}
