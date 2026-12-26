using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class clsTestAppointmentsData
    {

        public static DataTable GetAllTestAppointments()
        {
            DataTable dataTable = new DataTable();

            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);

            string query = "select *from TestAppointments_View ";

            SqlCommand command = new SqlCommand(query, connection);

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

        public static DataTable GetApplicationAllTestAppointmentsPerTestType(int LocalDrivingLicenseApplicationID,  string TestTypeTitle)
        {
            DataTable Data = new DataTable();
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);

            string query = "SELECT TOP 1 *FROM TestAppointments_View  WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID  AND NOT EXISTS(   SELECT value    FROM STRING_SPLIT(@TestTypeTitle, ' ')    WHERE TestTypeTitle NOT LIKE '%' + value + '%')ORDER BY TestAppointmentID DESC";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeTitle", TestTypeTitle);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();
                Data.Load(reader);

                reader.Close();
            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }
            return Data;
        }

        public static bool FindTestAppointment(int TestAppointmentID, ref int LocalDrivingLicenseApplicationID, ref string TestTypeTitle, ref string ClassName, ref DateTime AppointmentDate, ref float PaidFees, ref string FullName, ref bool IsLocked)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);

            string query = "select *from TestAppointments_View where TestAppointmentID=@TestAppointmentID ";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    LocalDrivingLicenseApplicationID = Convert.ToInt32(reader["LocalDrivingLicenseApplicationID"]);
                    TestTypeTitle = reader["TestTypeTitle"].ToString();
                    ClassName = reader["ClassName"].ToString();
                    AppointmentDate = Convert.ToDateTime(reader["AppointmentDate"]);
                    PaidFees = float.Parse(reader["PaidFees"].ToString());
                    FullName = reader["FullName"].ToString();
                    IsLocked = Convert.ToBoolean(reader["IsLocked"]);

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

        public static bool FindLastTestAppointment(int LocalDrivingLicenseApplicationID, int TestTypID, ref int TestAppointmentID, ref string TestTypeTitle, ref string ClassName, ref DateTime AppointmentDate, ref float PaidFees, ref string FullName, ref bool IsLocked)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);

            string query = "select top 1 *from TestAppointments_View where (LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID) and (TestTypID=@TestTypID) order by TestAppointmentID Desc";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypID", TestTypID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    TestAppointmentID = Convert.ToInt32(reader["TestAppointmentID"]);
                    TestTypeTitle = reader["TestTypeTitle"].ToString();
                    ClassName = reader["ClassName"].ToString();
                    AppointmentDate = Convert.ToDateTime(reader["AppointmentDate"]);
                    PaidFees = float.Parse(reader["PaidFees"].ToString());
                    FullName = reader["FullName"].ToString();
                    IsLocked = Convert.ToBoolean(reader["IsLocked"]);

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
        public static int AddNewTestAppointment(int TestTypeID, int LocalDrivingLicenseApplicationID, DateTime AppointmentDate, float PaidFees, int CreatedByUserID, bool IsLocked, int RetakeTestApplicationID)
        {
            int theInsertedID = 0;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);

            string query = "insert into TestAppointments (TestTypeID,LocalDrivingLicenseApplicationID,AppointmentDate,PaidFees,CreatedByUserID,IsLocked,RetakeTestApplicationID) values(@TestTypeID,@LocalDrivingLicenseApplicationID,@AppointmentDate,@PaidFees,@CreatedByUserID,@IsLocked,@RetakeTestApplicationID) ;  SELECT SCOPE_IDENTITY();";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
            command.Parameters.AddWithValue("@PaidFees", PaidFees);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            command.Parameters.AddWithValue("@IsLocked", IsLocked);
            if (RetakeTestApplicationID == -1 || RetakeTestApplicationID == 0)
                command.Parameters.AddWithValue("@RetakeTestApplicationID", DBNull.Value);
            else
                command.Parameters.AddWithValue("@RetakeTestApplicationID", RetakeTestApplicationID);

            try
            {
                connection.Open();

                object id = command.ExecuteNonQuery();
                if (id != null && int.TryParse(id.ToString(), out int IdInserted))
                {
                    theInsertedID = IdInserted;
                }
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

        public static bool UpdateTestAppointment(int TestAppointmentID, int TestTypeID, int LocalDrivingLicenseApplicationID, DateTime AppointmentDate, float PaidFees, int CreatedByUserID, bool IsLocked, int RetakeTestApplicationID)
        {
            int rowAffeccted = 0;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);

            string query = "Update  TestAppointments set TestTypeID=@TestTypeID,LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID,AppointmentDate=@AppointmentDate,PaidFees=@PaidFees,CreatedByUserID=@CreatedByUserID,IsLocked=@IsLocked,RetakeTestApplicationID=@RetakeTestApplicationID  where TestAppointmentID=@TestAppointmentID; ";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
            command.Parameters.AddWithValue("@PaidFees", PaidFees);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            command.Parameters.AddWithValue("@IsLocked", IsLocked);
            if (RetakeTestApplicationID == -1 || RetakeTestApplicationID == 0)
                command.Parameters.AddWithValue("@RetakeTestApplicationID", DBNull.Value);
            else
                command.Parameters.AddWithValue("@RetakeTestApplicationID", RetakeTestApplicationID);


            try
            {
                connection.Open();

                object id = command.ExecuteNonQuery();
                if (id != null && int.TryParse(id.ToString(), out int row))
                {
                    rowAffeccted = row;
                }
            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }


            return (rowAffeccted > 0);
        }


        public static bool IsTestAppointmentExistByLDLAPPID(int LocationDrivingLicenseApplicationID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);

            string query = "SELECT Found = 1 FROM   TestAppointments  where  LocationDrivingLicenseApplicationID=@LocationDrivingLicenseApplicationID; ";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocationDrivingLicenseApplicationID", LocationDrivingLicenseApplicationID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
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

        public static bool IsTestAppointmentActive(int TestAppointmentID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);

            string query = "select * from TestAppointments where TestAppointmentID=@TestAppointmentID and IsLocked=0; ";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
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

        public static int GetTestID(int TestAppointmentID)
        {
            int TestID = 0;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string query = "select TestTypeID from TestAppointments where TestAppointmentID=@TestAppointmentID; ";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    TestID = Convert.ToInt32(reader["TestTypeID"]);
                }
            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }
            return TestID;
        }

      
    }
}
