using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class clsTestType
    {
        public  static DataTable GetAllTests()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string qury = "select * from TestTypes";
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

        public static bool FindTestType(int testId,  ref string testName,ref string testDescription,ref double fees)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string qury = "select *From TestTypes where TestTypeID=@testID ";
            SqlCommand command = new SqlCommand(qury, connection);
            command.Parameters.AddWithValue("@testID", testId);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    testName = reader["TestTypeTitle"].ToString();
                    testDescription = reader["TestTypeDescription"].ToString();
                    fees = Convert.ToDouble(reader["TestTypeFees"]); 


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
        public static bool UpdateTest(int testId, string testName, string testDescription, double fees)
        {
            int rowAffected = -1;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string qury = "Update TestTypes set TestTypeTitle=@testName ,TestTypeDescription=@testDescription,TestTypeFees=@fees  where TestTypeID=@testId";
            SqlCommand command = new SqlCommand(qury, connection);
            command.Parameters.AddWithValue("@testId", testId);
            command.Parameters.AddWithValue("@testName", testName);
            command.Parameters.AddWithValue("@testDescription", testDescription);
            command.Parameters.AddWithValue("@fees", fees);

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

        public static int AddNewTest(string TestTypeTitle, string TestTypeDescription, double TestTypeFees)
        {
            int testID = -1;
            SqlConnection connection =new SqlConnection(clsConnectionString.ConnectionString);
            string qury= "insert into TestTypes(TestTypeTitle,TestTypeDescription,TestTypeFees) values(@TestTypeTitle,@TestTypeDescription,@TestTypeFees);select SCOPE_IDENTITY();";
            SqlCommand command = new SqlCommand(qury, connection);
            command.Parameters.AddWithValue("@TestTypeTitle", TestTypeTitle);
            command.Parameters.AddWithValue("@TestTypeDescription", TestTypeDescription);
            command.Parameters.AddWithValue("@TestTypeFees", TestTypeFees);

            try
            {
                connection.Open();
                object result = command.ExecuteNonQuery();
                if(result!=null&& int.TryParse(result.ToString(),out testID))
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


    }
}
