using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Runtime.Remoting.Messaging;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class clsUserDataAccessLayer
    {
        public static DataTable GetAllUsers()
        {
            DataTable users = new DataTable();
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string query = "SELECT     Users.UserID,  People.FirstName + ' ' + People.SecondName + ' ' + ISNULL(People.ThirdName, '') + ' ' + People.LastName AS FullName , Users.UserName, Users.PersonID, Users.Password ,  Users.IsActive  FROM Users    INNER JOIN People ON Users.PersonID = People.PersonID";
            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    users.Load(reader);
                }
                reader.Close();
            }
            catch
            {

            }
            finally
            {
                connection.Close();
            }
            return users;
        }

        static public bool UpdateUser(int UserID, int PersonID, string UserName, string Password, bool IsActive)
        {
            int result = -1;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string Query = "Update  Users  set PersonID=@PersonID,UserName=@UserName,Password=@Password,IsActive=@IsActive where UserID=@UserID; ";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@IsActive", IsActive);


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

        static public bool DeleteUser(int UserID)
        {
            int result = -1;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string Query = "Delete from Users where UserID=@UserID; ";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);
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
        

        static public bool FindUserByPersonID(int PersonID, ref int UserID, ref string UserName, ref string Password, ref bool IsActive)
        {

            bool find = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string query = "Select *from Users where PersonID=@PersonID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {

                    UserID = (int)reader["UserID"];
                    UserName = reader["UserName"].ToString();
                    Password = reader["Password"].ToString();
                    IsActive = Convert.ToBoolean(reader["IsActive"]);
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
        static public bool FindUserBy(int UserID, ref int PersonID, ref string UserName, ref string Password, ref bool IsActive)
        {

            bool find = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string query = "Select *from Users where UserID=@UserID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {

                    PersonID = (int)reader["PersonID"];
                    UserName = reader["UserName"].ToString();
                    Password = reader["Password"].ToString();
                    IsActive = Convert.ToBoolean(reader["IsActive"]);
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
        static public bool FindUserBy(string UserName , ref int PersonID, ref int UserID, ref string Password, ref bool IsActive)
        {

            bool find = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string query = "Select *from Users where UserName=@UserName";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserName", UserName);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {

                    PersonID = (int)reader["PersonID"];
                    UserID =Convert.ToInt32( reader["UserID"]);
                    Password = reader["Password"].ToString();
                    IsActive = Convert.ToBoolean(reader["IsActive"]);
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
        static public bool FindUserBy( int PersonID, ref string UserName, ref int UserID, ref string Password, ref bool IsActive)
        {

            bool find = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string query = "Select *from Users where PersonID=@PersonID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {

                    UserName = reader["Username"].ToString();
                    UserID = (int)reader["UserID"];
                    Password = reader["Password"].ToString();
                    IsActive = (bool)reader["IsActive"];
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

        static public bool FindUserBy(string UserName, string Password, ref int PersonID,  ref int UserID, ref bool IsActive)
        {

            bool find = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string query = "Select *from Users where UserName=@UserName and Password=@Password ";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {

                    UserName = reader["Username"].ToString();
                    UserID = (int)reader["UserID"];
                    Password = reader["Password"].ToString();
                    IsActive = (bool)reader["IsActive"];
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

        static public bool IsUserExist(int UserID)
        {
            bool isExist = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string query = "select *from Users where UserID=@UserID ";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);


            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    isExist = true;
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

            return isExist;
        }

        static public bool IsUserExist(string UserName)
        {
            bool isExist = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string query = "select *from Users where UserName=@UserName ";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserName", UserName);


            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    isExist = true;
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

            return isExist;
        }

        static public bool IsUserExistForPersonID(int PersonID)
        {
            bool isExist = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string query = "select *from Users where PersonID=@PersonID ";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);


            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    isExist = true;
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

            return isExist;
        }
        static public bool AddNewUser(int PersonID, string UserName, string Password, bool IsActive)
        {
            int AddedSusscusfuly = -1;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string query = "Insert into Users (PersonID,UserName,Password,IsActive) Values(@PersonID,@UserName,@Password,@IsActive); SELECT SCOPE_IDENTITY(); ";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@IsActive", IsActive);
            try
            {
                connection.Open();
                object id = command.ExecuteNonQuery();
                if (id != null && int.TryParse(id.ToString(), out int IdInserted))
                {
                    AddedSusscusfuly = IdInserted;
                }

            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }
            return (AddedSusscusfuly > 0);
        }

        static public bool ChangePassword(int UserID, string NewPassword)
        {
            int result = 0;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string query = "Update Users Set Password=@NewPassword Where UserID=@UserID ";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@NewPassword", NewPassword);
            command.Parameters.AddWithValue("@UserID", UserID);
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
    }
}
