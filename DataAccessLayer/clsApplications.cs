using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace DataAccessLayer
{
    public class clsApplications
    {

        
        public static DataTable GetAllApplications()
        {
            DataTable dataTable= new DataTable();
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string qury = "Select *from Applications ";
            SqlCommand command=new SqlCommand(qury, connection);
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
    
        public static int AddNewApplication(int ApplicationPersonID,DateTime ApplicationDate,int ApplicationTypeID,int ApplicationStatus,DateTime LastStatusDate,double PaidFees,int CreatedByUserID)
        {
            int id = -1;
            SqlConnection connection= new SqlConnection(clsConnectionString.ConnectionString);
            string query = "insert into Applications (ApplicantPersonID,ApplicationDate,ApplicationTypeID,ApplicationStatus,LastStatusDate,PaidFees,CreatedByUserID) Values (@ApplicationPersonID,@ApplicationDate,@ApplicationTypeID,@ApplicationStatus,@LastStatusDate,@PaidFees,@CreatedByUserID) ;  SELECT SCOPE_IDENTITY(); ";
            SqlCommand command=new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationPersonID", ApplicationPersonID);
            command.Parameters.AddWithValue("@ApplicationDate", ApplicationDate);
            command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
            command.Parameters.AddWithValue("@ApplicationStatus", ApplicationStatus);
            command.Parameters.AddWithValue("@LastStatusDate", LastStatusDate);
            command.Parameters.AddWithValue("@PaidFees", PaidFees);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int Id))
                    id=Id;
            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }
            return id;
        }

        public  static bool UpdateApplications(int ApplicationID ,  int ApplicationStatus, DateTime LastStatusDate)
        {
            int rowAffect = -1;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string query = "Update  Applications set ApplicationStatus=@ApplicationStatus ,LastStatusDate=@LastStatusDate where ApplicationID=@ApplicationID;; ";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@ApplicationStatus", ApplicationStatus);
            command.Parameters.AddWithValue("@LastStatusDate", LastStatusDate);
        
            try
            {
                connection.Open();
                rowAffect = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }
            return (rowAffect>0);
        }

        public static bool DeleteApplication(int ApplicationID) 
        {
            int rowAffect = -1;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string query = "Delete from Applications where ApplicationID=@ApplicationID; ";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            

            try
            {
                connection.Open();
                rowAffect = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }
            return (rowAffect > 0);
        }

        public static bool FindApplication(int ApplicationID, ref int ApplicationPersonID, ref DateTime ApplicationDate, ref int ApplicationTypeID, ref int ApplicationStatus, ref DateTime LastStatusDate, ref double PaidFees, ref int CreatedByUserID)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string query = "select *from Applications where ApplicationID=@ApplicationID; ";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);


            try
            {
                connection.Open();
                SqlDataReader reader= command.ExecuteReader();  

                if(reader.Read())
                {
                    ApplicationPersonID = Convert.ToInt32(reader["ApplicantPersonID"]);
                    ApplicationDate = Convert.ToDateTime(reader["ApplicationDate"]);
                    ApplicationTypeID = Convert.ToInt32(reader["ApplicationTypeID"]);
                    ApplicationStatus = Convert.ToInt32(reader["ApplicationStatus"]);
                    LastStatusDate = Convert.ToDateTime(reader["LastStatusDate"]);
                    PaidFees = Convert.ToDouble(reader["PaidFees"]);
                    CreatedByUserID = Convert.ToInt32(reader["CreatedByUserID"]);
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

        public static bool FindApplicationByPersonID( int ApplicantPersonID, ref int ApplicationID, ref DateTime ApplicationDate, ref int ApplicationTypeID, ref int ApplicationStatus, ref DateTime LastStatusDate, ref double PaidFees, ref int CreatedByUserID)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string query = "select *from Applications where ApplicantPersonID=@ApplicantPersonID; ";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicantPersonID", ApplicantPersonID);


            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    ApplicationID = Convert.ToInt32(reader["ApplicationID"]);
                    ApplicationDate = Convert.ToDateTime(reader["ApplicationDate"]);
                    ApplicationTypeID = Convert.ToInt32(reader["ApplicationTypeID"]);
                    ApplicationStatus = Convert.ToInt32(reader["ApplicationStatus"]);
                    LastStatusDate = Convert.ToDateTime(reader["LastStatusDate"]);
                    PaidFees = Convert.ToDouble(reader["PaidFees"]);
                    CreatedByUserID = Convert.ToInt32(reader["CreatedByUserID"]);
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

        public static bool IsApplicationExist(int ApplicationID)
        {
            bool isFound = false;
            SqlConnection conncetion = new SqlConnection(clsConnectionString.ConnectionString);

            string query = "select Found=1 From Applications where ApplicationID=@ApplicationID";
            SqlCommand command=new SqlCommand(query, conncetion);

            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            try
            {
                conncetion.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    isFound = true;
                }
                reader.Close();
            }
            catch (Exception ex)
            {
            }
            finally
            {
                conncetion.Close();
            }
            return isFound;
        }

        public static bool DoesPersonHaveActiveApplication(int PersonID,int ApplicationID)
        {
            return (GetActiveApplicationID(PersonID, ApplicationID)!=-1);
        }

        public static int GetActiveApplicationID(int personID,int ApplicationTypeID)
        {
            int ActiveApplicationID = -1;
            SqlConnection connection=new SqlConnection(clsConnectionString.ConnectionString);
            string query = "Select ActiveApplicationID=ApplicationID from Applications where ApplicantPersonID=@ApplicantPersonID and ApplicationTypeID=@ApplicationTypeID and ApplicationStatus=1 ";

            SqlCommand command =new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicantPersonID", personID);
            command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);

            try
            {
                connection.Open();
                SqlDataReader reader=command.ExecuteReader();
                if(reader.Read())
                {
                    ActiveApplicationID = Convert.ToInt32(reader["ActiveApplicationID"]);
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
            return ActiveApplicationID;
        }

        public static int GetActiveLicenseID(int LocalDrivingLicenseApplicationID)
        {
            int ActiveID = -1;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string query = @"SELECT LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID
                     FROM LocalDrivingLicenseApplications
                     INNER JOIN Applications
                         ON LocalDrivingLicenseApplications.ApplicationID = Applications.ApplicationID
                     WHERE LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID
                       AND Applications.ApplicationStatus = 1";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int id))
                    ActiveID = id;
            }
            catch (Exception ex)
            {
                // MessageBox.Show(ex.Message);
            }
            finally
            {
                connection.Close();
            }
            return ActiveID;
        }
        public static int GetActiveApplicationIDForLicenseClass(int PersonID, int ApplicationTypeID, int LicenseClassID)
        {
            int ActiveApplicationID = -1;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string query = @"SELECT ActiveApplicationID = Applications.ApplicationID
                     FROM Applications
                     INNER JOIN LocalDrivingLicenseApplications
                         ON Applications.ApplicationID = LocalDrivingLicenseApplications.ApplicationID
                     WHERE ApplicantPersonID = @ApplicantPersonID
                       AND ApplicationTypeID = @ApplicationTypeID
                       AND LocalDrivingLicenseApplications.LicenseClassID = @LicenseClassID
                       AND ApplicationStatus = 1";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicantPersonID", PersonID);
            command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    ActiveApplicationID = Convert.ToInt32(reader["ActiveApplicationID"]);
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
            return ActiveApplicationID;
        }

        public static bool UpdateStatus(int ApplicationID,short NewStatus)
        {
            int rowAffected = 0;
            SqlConnection connection=new SqlConnection(clsConnectionString.ConnectionString);
            string query = @"Update Applications set ApplicationStatus=@NewStatus , LastStatusDate=@LastStatusDate  where ApplicationID=@ApplicationID;";
            SqlCommand command=new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@NewStatus", NewStatus);
            command.Parameters.AddWithValue("@LastStatusDate", DateTime.Now);

            try
            {
                connection.Open(); 
                rowAffected=command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }
            return (rowAffected>0);
        }

        public  static bool IsLicenseIssued(int ApplicationID)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);

            string query = "select found=1  from Applications where ApplicationID=@ApplicationID and ApplicationStatus=3;  ";

            SqlCommand command= new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null)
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


    }
}
