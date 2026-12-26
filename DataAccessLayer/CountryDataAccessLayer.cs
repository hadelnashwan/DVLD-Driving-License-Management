using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class CountryDataAccessLayer
    {
        static public  DataTable GetAllCountries()
        {
            DataTable countries= new DataTable();
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string query = "Select *from Countries order by CountryName";

            SqlCommand command = new SqlCommand(query, connection);
            try 
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                countries.Load(reader);
                reader.Close();
            }
            catch (Exception ex)
            {
                // Handle exception
            }
            finally
            {
                connection.Close();
            }
            return countries;

        }

        static public bool GetCountryInfoByName(string CountryName,ref int ID)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string query = "Select *from Countries where CountryName=@CountryName";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@CountryName", CountryName);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
               if(reader.Read())
                {
                    ID =Convert.ToInt32( reader["CountryID"]);
                    isfound = true;
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                // Handle exception
            }
            finally
            {
                connection.Close();
            }
            return isfound;
        }

        static public bool GetCountryInfoByID(int ID,ref string CountryName)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string query = "Select *from Countries where CountryID=@ID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ID", ID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    CountryName = reader["CountryName"].ToString();
                    isfound = true;
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                // Handle exception
            }
            finally
            {
                connection.Close();
            }
            return isfound;
        }

    }
}
