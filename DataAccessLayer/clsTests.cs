using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class clsTests
    {

        public static DataTable GetAllTests()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string qury = "select * from Tests";
            SqlCommand command = new SqlCommand(qury, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                dt.Load(reader);
                reader.Close();

            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }

        public static bool FindTest( int TestAppointmentID, ref int TestId, ref bool TestResult, ref string Notes,ref int CreatedByUserID)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string qury = "select *From Tests where TestAppointmentID=@TestAppointmentID ";
            SqlCommand command = new SqlCommand(qury, connection);
            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    TestId = Convert.ToInt32(reader["TestId"]);
                    TestResult = Convert.ToBoolean(reader["TestResult"]);
                    Notes = reader["Notes"].ToString();
                    CreatedByUserID =Convert.ToInt32( reader["CreatedByUserID"]);

                     isFound = true;
                }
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

        public static bool GetLastTestByPersonAndTestTypeAndLicenseClass(int PersonID, int LicenseClassID,int TestTypeID,ref int TestID,ref int TestAppointmentID,ref bool TestResult,ref string Notes ,ref int CreatedByUserID)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string query = @"
                                   SELECT TOP 1
                                  Tests.TestID,
                       Tests.TestAppointmentID,
    Tests.TestResult,
    Tests.Notes,
    Tests.CreatedByUserID,
    Applications.ApplicantPersonID
FROM LocalDrivingLicenseApplications
INNER JOIN Applications
    ON LocalDrivingLicenseApplications.ApplicationID = Applications.ApplicationID
INNER JOIN TestAppointments
    ON TestAppointments.LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID
INNER JOIN Tests
    ON Tests.TestAppointmentID = TestAppointments.TestAppointmentID
WHERE Applications.ApplicantPersonID = @PersonID
    AND LocalDrivingLicenseApplications.LicenseClassID = @LicenseClassID
    AND TestAppointments.TestTypeID = @TestTypeID
ORDER BY Tests.TestAppointmentID DESC;";
            
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    LicenseClassID = Convert.ToInt32(reader["LicenseClassID"]);
                    TestTypeID = Convert.ToInt32(reader["TestTypeID"]);
                    Notes = reader["Notes"].ToString();
                    CreatedByUserID = Convert.ToInt32(reader["CreatedByUserID"]);
                    TestID=Convert.ToInt32(reader["TestID"]);
                    TestAppointmentID=Convert.ToInt32(reader["TestAppointmentID"]);
                    Notes = reader["Notes"].ToString();
                    isFound = true;
                }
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
        public static bool FindTestByID(int TestId, ref int TestAppointmentID,   ref bool TestResult, ref string Notes, ref int CreatedByUserID)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string qury = "select *From Tests where TestId=@TestId ";
            SqlCommand command = new SqlCommand(qury, connection);
            command.Parameters.AddWithValue("@TestId", TestId);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    TestAppointmentID = Convert.ToInt32(reader["TestAppointmentID"]);
                    TestResult = Convert.ToBoolean(reader["TestResult"]);
                    Notes = reader["Notes"].ToString();
                    CreatedByUserID = Convert.ToInt32(reader["CreatedByUserID"]);

                    isFound = true;
                }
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
        public static bool UpdateTest(int TestId,  int TestAppointmentID,  bool TestResult,  string Notes,  int CreatedByUserID)
        {
            int rowAffected = -1;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string qury = "Update Tests set TestAppointmentID=@TestAppointmentID ,TestResult=@TestResult,Notes=@Notes,CreatedByUserID=@CreatedByUserID   where TestID=@TestID";
            SqlCommand command = new SqlCommand(qury, connection);
            command.Parameters.AddWithValue("@TestId", TestId);
            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
            command.Parameters.AddWithValue("@TestResult", TestResult);
            command.Parameters.AddWithValue("@Notes", Notes);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);


            try
            {
                connection.Open();
                rowAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }

            return (rowAffected > 0);

        }

        public static int AddNewTest( int TestAppointmentID, bool TestResult, string Notes, int CreatedByUserID)
        {
            int testID = -1;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string qury = "insert into Tests(TestAppointmentID,TestResult,Notes,CreatedByUserID) values(@TestAppointmentID,@TestResult,@Notes,@CreatedByUserID)   Update TestAppointments set IsLocked=1 where TestAppointmentID=@TestAppointmentID ;select SCOPE_IDENTITY();";
            SqlCommand command = new SqlCommand(qury, connection);
            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
            command.Parameters.AddWithValue("@TestResult", TestResult);

            if(Notes=="")
            command.Parameters.AddWithValue("@Notes", DBNull.Value);
            else
                command.Parameters.AddWithValue("@Notes", Notes);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);


            try
            {
                connection.Open();
                object result = command.ExecuteNonQuery();
                if (result != null && int.TryParse(result.ToString(), out testID))
                {
                    return testID;
                }

            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }
            return testID;
        }

        public static byte GetPassedTestResult(int LocalDrivingLicenseApplicationID)
        {
            byte PassedTestCount = 0;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);

            string query = @"Select PassedTestCount=count(TestTypeID) from Tests inner join TestAppointments on Tests.TestAppointmentID=TestAppointments.TestAppointmentID  where LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            try
            {
                object result=command.ExecuteScalar();
                if (result != null && byte.TryParse(result.ToString(), out PassedTestCount))
                {
                    return PassedTestCount;
                }
            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }


            return PassedTestCount; ;
        }

    }
}
