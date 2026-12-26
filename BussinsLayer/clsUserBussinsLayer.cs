using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using DataAccessLayer;
namespace BussinsLayer
{
    public class clsUserBussinsLayer
    {
        public string Password { get; set; }
        public int UserID { get; set; }
        public string UserName { get; set; }
        public bool IsActive { get; set; }
        public int PersonID { get; set; }

        public clsPersonBussinsLayer PersonInfo;

       enum Mode { AddNewUser=0,UpdateUser=1 };
        Mode mode;

        public clsUserBussinsLayer()
        {
            UserID = 0;
            PersonID = 0;
            UserName = "";
            IsActive = false;
            Password = "";
            mode = Mode.AddNewUser;
        }
        private clsUserBussinsLayer(int UserId,int PersonID,string UserName,string Password,bool IsActive)
        {
            this.UserID =UserId;
            this.PersonID = PersonID;
            this.UserName =UserName;
            this.IsActive =IsActive;
            this.Password = Password;
            mode = Mode.UpdateUser;
            PersonInfo = clsPersonBussinsLayer.FindPersonByID(PersonID);
        }

        private bool _AddNewUser()
        {
            return clsUserDataAccessLayer.AddNewUser(this.PersonID, this.UserName, this.Password, this.IsActive); 
        }
        private bool _UpdateUser()
        {
            return clsUserDataAccessLayer.UpdateUser(this.UserID,this.PersonID,this.UserName, this.Password, this.IsActive);
        }

        public bool ChangePassword(int UserID,string newPassword)
        {
            return clsUserDataAccessLayer.ChangePassword(UserID, newPassword);
        }
        public bool Save()
        {
            switch (mode)
            { 
              case Mode.AddNewUser:
                    {
                        mode = Mode.AddNewUser;
                       return  _AddNewUser();
                    }
            
            case Mode.UpdateUser:
                    {
                        return _UpdateUser();
                    }
            
            }
            return true;
        }

        public static DataTable GetAllUsers()
        {
            return clsUserDataAccessLayer.GetAllUsers();
        }

      static  public bool IsExist(int UserID)
        {
            return clsUserDataAccessLayer.IsUserExist(UserID);
        }
        static   public bool IsExist(string UserName)
        {
            return clsUserDataAccessLayer.IsUserExist(UserName);
        }

       static  public bool IsExistByPersonID(int PersonID)
        {
            return clsUserDataAccessLayer.IsUserExistForPersonID(PersonID);
        }
      static  public clsUserBussinsLayer FindUser(int UserID)
        {
            string Password = "";bool IsActive = false;int PersonID = 0; string UserName = "";
            if(clsUserDataAccessLayer.FindUserBy(UserID,ref PersonID,ref UserName,ref Password,ref IsActive))
                return new clsUserBussinsLayer(UserID,PersonID,UserName,Password,IsActive);

          else
                return null;
        }

        static public clsUserBussinsLayer FindUserByPersonID(int PersonID)
        {
            string Password = ""; bool IsActive = false; int UserID = 0; string UserName = "";
            if (clsUserDataAccessLayer.FindUserByPersonID(PersonID, ref UserID, ref UserName, ref Password, ref IsActive))
                return new clsUserBussinsLayer(UserID, PersonID, UserName, Password, IsActive);

            else
                return null;
        }

        static  public clsUserBussinsLayer FindUser(string UserName)
        {
            string Password = "";bool IsActive = false;int PersonID = 0,UserID=0;
            if (clsUserDataAccessLayer.FindUserBy(UserName,ref PersonID, ref UserID, ref Password, ref IsActive))
                return new clsUserBussinsLayer(UserID, PersonID, UserName, Password, IsActive);

            else
                return null;
        }

      static  public clsUserBussinsLayer FindUser(string UserName,string Password)
        {
            bool IsActive = false;int PersonID = 0,UserID=0; 
            if (clsUserDataAccessLayer.FindUserBy( UserName,  Password, ref PersonID, ref  UserID, ref  IsActive))
                return new clsUserBussinsLayer(UserID, PersonID, UserName, Password, IsActive);

            else
                return null;
        }


        public bool DeleteUser(int UserID)
        {
            return clsUserDataAccessLayer.DeleteUser(UserID);
        }
    }
}
