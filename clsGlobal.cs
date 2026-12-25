using BussinsLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace DVLD_Project.Login
{
    internal class clsGlobal
    {
        public static clsUserBussinsLayer CurrentUser ;

        private static string path = @"C:\Users\Lenovo\source\repos\DVLD Project\Login\txtFileRemembermePasswordandUsername.txt";

        public static bool RemembermeAndPassword(string UserName,string Password)
        {
            try
            {
                File.WriteAllText(path, UserName + "#//#" + Password);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static bool GetStoredCredential(ref string UserName,ref string Password)
        {

            try
            {
                if (!File.Exists(path))
                    return false;

                string line = File.ReadAllText(path);
                string[] data = line.Split(new string[] { "#//#" }, StringSplitOptions.None);

                if (data.Length < 2 || data[0] == "" || data[1] == "")
                    return false;

                UserName = data[0];
                Password = data[1];
                return true;
            }
            catch
            {
                return false;
            }

        }


    }
}
