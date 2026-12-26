using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class ApplicationTypeDataAccessLayer
    {

        public static DataTable GetAllApplications()
        {
            DataTable dataTable=new DataTable();
            SqlConnection connection=new SqlConnection(clsConnectionString.ConnectionString);
            string query = "Select *from ApplicationTypes";
            SqlCommand command=new SqlCommand(query,connection);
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

        public static bool FindApplication(int ID , ref string ApplicationTypeTitle,ref double ApplicationFees)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string qury = "select *From ApplicationTypes where ApplicationTypeID=@ID ";
            SqlCommand command = new SqlCommand(qury,connection);
            command.Parameters.AddWithValue("@ID", ID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    ApplicationTypeTitle = reader["ApplicationTypeTitle"].ToString();
                    ApplicationFees =Convert.ToDouble( reader["ApplicationFees"]);
                        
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

        public static bool UpdateApplicationInfo(int ID ,string title,double fees)
        {
            int rowAffected = -1;
            SqlConnection connection=new SqlConnection(clsConnectionString.ConnectionString);
            string qury = "Update ApplicationTypes set ApplicationTypeTitle=@title,ApplicationFees=@fees  where ApplicationTypeID=@ID";
            SqlCommand command = new SqlCommand( qury,connection);
            command.Parameters.AddWithValue("@ID", ID);
            command.Parameters.AddWithValue("@title", title);
            command.Parameters.AddWithValue("@fees", fees);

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

            return (rowAffected > 0);
        }


        public static bool AddNewApplication(string title,double fees)
        {
            int rowAffected = -1;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string qury = "insert into ApplicationTypes ( ApplicationTypeTitle,ApplicationFees) Values (@title,@fees); SELECT SCOPE_IDENTITY(); ";
            SqlCommand command = new SqlCommand(qury, connection);
          
            command.Parameters.AddWithValue("@title", title);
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

    }
}
