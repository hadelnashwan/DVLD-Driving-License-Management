using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class clsLicenseClassData
    {
        public static DataTable GetAllLicenseClass()
        {
            DataTable table = new DataTable();
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string query = "Select *from LicenseClasses";
            SqlCommand command = new SqlCommand(query, connection);
            try
            {

            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }
            return table;
        }

        public static bool FindLicenseClass(int LicenseClassID, ref string ClassName, ref string ClassDescription, ref int MinimumAllowedAge, ref int DefaultValidityLenght, ref double classFees)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string qury = "select *from LicenseClasses where LicenseClassID=@LicenseClassID";

            SqlCommand command = new SqlCommand(qury, connection);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

            try
            {
                connection.Open();
                SqlDataReader reader=command.ExecuteReader();
                if (reader.Read())
                {
                    ClassName = reader["ClassName"].ToString();
                    ClassDescription = reader["ClassDescription"].ToString();
                    MinimumAllowedAge = Convert.ToInt32(reader["MinimumAllowedAge"]);
                    DefaultValidityLenght = Convert.ToInt32(reader["DefaultValidityLength"]);
                    classFees = Convert.ToDouble(reader["classFees"]);
                    isFound = true;
                }
                reader.Close();
            }
            catch (Exception ex)
            {
            }
            finally
            {  connection.Close(); }

            return isFound;

        }

        public static bool FindLicenseClass( string ClassName,ref int LicenseClassID ,ref string ClassDescription, ref int MinimumAllowedAge, ref int DefaultValidityLenght, ref double classFees)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string qury = "select *from LicenseClasses where ClassName=@ClassName";

            SqlCommand command = new SqlCommand(qury, connection);
            command.Parameters.AddWithValue("@ClassName", ClassName);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    LicenseClassID = Convert.ToInt32(reader["LicenseClassID"]);
                    ClassDescription = reader["ClassDescription"].ToString();
                    MinimumAllowedAge = Convert.ToInt32(reader["MinimumAllowedAge"]);
                    DefaultValidityLenght = Convert.ToInt32(reader["DefaultValidityLength"]);
                    classFees = Convert.ToDouble(reader["classFees"]);
                    isFound = true;
                }
                reader.Close();
            }
            catch (Exception ex)
            {
            }
            finally
            { connection.Close(); }

            return isFound;

        }

        public static int AddNewLicenseClass(  string ClassName,  string ClassDescription,  int MinimumAllowedAge,  int DefaultValidityLenght,  double PaidFees)
        {
            int InsertedID = -1;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string qury = "Insert into LicenseClasses (ClassName,ClassDescription,MinimumAllowedAge,DefaultValidityLenght,PaidFees)values (@ClassName,@ClassDescription,@MinimumAllowedAge,@DefaultValidityLenght,@classFees) ; SELECT SCOPE_IDENTITY(); ";

            SqlCommand command = new SqlCommand(qury, connection);
            command.Parameters.AddWithValue("@ClassName", ClassName);
            command.Parameters.AddWithValue("@ClassDescription", ClassDescription);
            command.Parameters.AddWithValue("@MinimumAllowedAge", MinimumAllowedAge);
            command.Parameters.AddWithValue("@DefaultValidityLenght", DefaultValidityLenght);
            command.Parameters.AddWithValue("@classFees", PaidFees);


            try
            {
                connection.Open();
               InsertedID=command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
            }
            finally
            { connection.Close(); }

            return InsertedID;
        }

        public static bool UpdateLicenseClass(int LicenseClassID,  string ClassName,  string ClassDescription,  int MinimumAllowedAge,  int DefaultValidityLenght,  double classFees)
        {
        
            int InsertedID = -1;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string qury = "Update  LicenseClasses  set ClassName=@ClassName,ClassDescription=@ClassDescription,MinimumAllowedAge=@MinimumAllowedAge,DefaultValidityLenght=@DefaultValidityLenght,classFees=@classFees ";

            SqlCommand command = new SqlCommand(qury, connection);
            command.Parameters.AddWithValue("@LicenseClassID",LicenseClassID);
            command.Parameters.AddWithValue("@ClassName", ClassName);
            command.Parameters.AddWithValue("@ClassDescription", ClassDescription);
            command.Parameters.AddWithValue("@MinimumAllowedAge", MinimumAllowedAge);
            command.Parameters.AddWithValue("@DefaultValidityLenght", DefaultValidityLenght);
            command.Parameters.AddWithValue("@classFees", classFees);


            try
            {
                connection.Open();
                InsertedID = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
            }
            finally
            { connection.Close(); }

            return (InsertedID>0);
        }
        
        public static bool IsLicenseExistByPersonID(int LicenseClassID)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string query = "select *from LicenseClasses where LicenseClassID=@LicenseClassID ";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);


            try
            {
                connection.Open();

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
                connection.Close();
            }

            return isFound;
        }
        //public static bool DeleteLicenseClass(int LicenseClassID)
        //{
        //    int rowAffected = -1;
        //    SqlConnection connection= new SqlConnection(clsConnectionString.ConnectionString);
        //    string query = "delete *from LicenseClasses where LicenseClassID=@LicenseClassID";
        //    SqlCommand command= new SqlCommand(query, connection);
        //    command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
        //    try
        //    {
        //        connection.Open();

        //        object id = command.ExecuteNonQuery();
        //        if(id!=null&& int.TryParse(id.ToString(), out int idinserted))
        //        {
        //            rowAffected = idinserted;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //    }
        //    finally { connection.Close(); }
        //    return (rowAffected>0);
        //}
    }
}
