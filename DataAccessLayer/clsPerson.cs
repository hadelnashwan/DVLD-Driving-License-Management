using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;


namespace DataAccessLayer
{
    public class clsPerson
    {
        static public bool AddNewPerson(string NationalNo, string FirstName, string SecondName, string ThirdName, string LastName, string Address, DateTime DateOfBirth, int Gendor, string Phone, string Email, int NationalityCountryID, string ImagePath)
        {
            int result = -1;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string Query = "Insert into People (NationalNo,FirstName,SecondName,ThirdName,LastName ,DateOfBirth,Gendor,Address,Phone,Email,NationalityCountryID ,ImagePath) values (@NationalNo,@FirstName,@SecondName,@ThirdName,@LastName ,@DateOfBirth,@Gendor,@Address,@Phone,@Email,@NationalityCountryID ,@ImagePath);  SELECT SCOPE_IDENTITY(); ";
            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@NationalNo", NationalNo);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@SecondName", SecondName);
            command.Parameters.AddWithValue("@ThirdName", ThirdName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@Gendor", Gendor);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);
            command.Parameters.AddWithValue("@ImagePath", (object)ImagePath ?? DBNull.Value);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);

            try
            {
                connection.Open();
                object id=command.ExecuteNonQuery();
                if(id!=null && int.TryParse(id.ToString(),out int IdInserted))
                {
                    result = IdInserted;
                }
            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }
            return (result > 0);
        }

        static public bool UpdatePerson(int PersonID, string NationalNo, string FirstName, string SecondName, string ThirdName, string LastName, string Address, DateTime DateOfBirth, int Gendor, string Phone, string Email, int NationalityCountryID, string ImagePath)
        {
            int result = -1;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string Query = "Update  People  set NationalNo=@NationalNo,FirstName=@FirstName,SecondName=@SecondName,ThirdName=@ThirdName,LastName=@LastName ,DateOfBirth=@DateOfBirth,Gendor=@Gendor,Address=@Address,Phone=@Phone,Email=@Email,NationalityCountryID=@NationalityCountryID ,ImagePath=@ImagePath where PersonID=@PersonID; ";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@NationalNo", NationalNo);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@SecondName", SecondName);
            command.Parameters.AddWithValue("@ThirdName", ThirdName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@Gendor", Gendor);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);
            command.Parameters.AddWithValue("@ImagePath", ImagePath);

            try
            {
                connection.Open();
                result = command.ExecuteNonQuery();
                //if (id != null && int.TryParse(id.ToString(), out int IdInserted))
                //{
                //    result = IdInserted;
                //}
            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }
            return (result > 0);
        }

        static public  bool DeletePerson(int PersonID) 
        {
            int result = -1;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string Query = "Delete from People where PersonID=@PersonID; ";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            try
            {
                connection.Open();
                object id = command.ExecuteNonQuery();
                if (id != null && int.TryParse(id.ToString(), out int IdInserted))
                {
                    result = IdInserted;
                }
            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }
            return (result > 0);

        }

        static public bool FindPersonById(int personID, ref string NationalNo, ref string FirstName, ref string SecondName, ref string ThirdName, ref string LastName, ref string Address, ref DateTime DateOfBirth, ref int Gendor, ref string Phone, ref string Email, ref int NationalityCountryID, ref string ImagePath)
        {
            bool find = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string query = "Select *from People where PersonID=@personID";
            SqlCommand command=new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", personID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if(reader.Read())
                {

                    NationalNo = reader["NationalNo"].ToString();
                    FirstName = reader["FirstName"].ToString();
                    SecondName = reader["SecondName"].ToString();
                    ThirdName = reader["ThirdName"].ToString();
                    LastName = reader["LastName"].ToString();
                    Address = reader["Address"].ToString();
                    DateOfBirth = Convert.ToDateTime(reader["DateOfBirth"]);
                    Gendor = Convert.ToInt32(reader["Gendor"]);
                    Phone = reader["Phone"].ToString();
                    Email = reader["Email"].ToString();
                    NationalityCountryID = Convert.ToInt32(reader["NationalityCountryID"]);
                    ImagePath = reader["ImagePath"].ToString();
                    find = true;
                }
                reader.Close();
            }
            catch(Exception ex)
            {

            }
            finally
            {
                connection.Close();
            }
            return find;
        }

        static public bool GetPersonByNationalNo(string NationalNo,ref int PersonID, ref string FirstName, ref string SecondName, ref string ThirdName, ref string LastName, ref string Address, ref DateTime DateOfBirth, ref int Gendor, ref string Phone, ref string Email, ref int NationalityCountryID, ref string ImagePath)
        {
            bool find = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string query = "Select *from People where NationalNo=@NationalNo";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@NationalNo", NationalNo);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    PersonID = Convert.ToInt32(reader["PersonID"]);
                    FirstName = reader["FirstName"].ToString();
                    SecondName = reader["SecondName"].ToString();
                    if(reader["ThirdName"]!=DBNull.Value)
                    {
                        ThirdName = reader["ThirdName"].ToString();
                    }
                    else
                    {
                        ThirdName = "";
                    }
                    LastName = reader["LastName"].ToString();
                    Address = reader["Address"].ToString();
                    DateOfBirth = Convert.ToDateTime(reader["DateOfBirth"]);
                    Gendor = Convert.ToInt32(reader["Gendor"]);
                    Phone = reader["Phone"].ToString();
                    if (reader["Email"]!=DBNull.Value)
                    {
                        Email = reader["Email"].ToString();
                    }
                    else
                    {
                        Email = "";
                    }
                    NationalityCountryID = Convert.ToInt32(reader["NationalityCountryID"]);
                    ImagePath = reader["ImagePath"].ToString();
                    find = true;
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
            return find;
        }

        static public DataTable GetAllPersons()
        {
            DataTable dataTable=new DataTable();
            SqlConnection connection=new SqlConnection(clsConnectionString.ConnectionString);
            string query = @"Select  People.PersonID , People.NationalNo,People.FirstName,People.SecondName,People.ThirdName,People.LastName,People.DateOfBirth,People.Gendor,
             CASE
             When People.Gendor=0 Then 'Male'
             Else 'Female'
             End As GendorCaption,
            People.Address,People.Phone,People.Email,People.NationalityCountryID,Countries.CountryName,People.ImagePath
            From People inner join Countries on People.NationalityCountryID=Countries.CountryID
            Order by People.FirstName";

            
            SqlCommand command = new SqlCommand(query, connection);
            try
            {
                connection.Open();
                SqlDataReader reader= command.ExecuteReader();
                if(reader.HasRows)
                {
                    dataTable.Load(reader);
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
            return dataTable;
        }

       
        static public bool IsExistNotaionalNo(string notaionalno)
        {
            bool isFound = true;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string query = "select *from People where NationalNo=@notaionalno ";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@notaionalno", notaionalno);


            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    isFound = false;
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
        static public bool IsPersonExistByID(int  PersonID)
        {
            bool isFound = true;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string query = "select *from People where PersonID=@PersonID ";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);


            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    isFound = false;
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


    }
}
