using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace BussinsLayer
{
    public class clsApplicationTypeBussins
    {

        public string Title { get; set; }
        public double Fees {  get; set; }
        public int ID {  get; set; }

        enum enMode { _AddNew=0,Update=1};
        enMode _mode;

        public clsApplicationTypeBussins()
        {
            this.ID = 0;
            this.Title = "";
            this.Fees = 0.0;
            _mode = enMode._AddNew;
        }
        public clsApplicationTypeBussins(int ID,string Title,double Fess)
        {
            this.ID = ID;
            this.Title = Title;
            this.Fees = Fess;
            _mode = enMode.Update;
        }

        static public DataTable GetAllApplicatios()
        {
             return ApplicationTypeDataAccessLayer.GetAllApplications();
        }

        static public clsApplicationTypeBussins Find(int ID)
        {
            string title = "";double fees = 0.0;
            if(ApplicationTypeDataAccessLayer.FindApplication(ID,ref title, ref fees))
                return new clsApplicationTypeBussins(ID,title,fees);
            else
                return null;
        }

        private bool UpdateApplication()
        {
            return ApplicationTypeDataAccessLayer.UpdateApplicationInfo(this.ID,this.Title,this.Fees);
        }

        private bool AddNewApplication()
        {
            return ApplicationTypeDataAccessLayer.AddNewApplication(this.Title, this.Fees);
        }
        public bool Save()
        {
            switch (_mode)
            {
                case enMode._AddNew:
                 {
                        if (AddNewApplication())
                        {
                            _mode = enMode.Update;
                            return true;
                        }
                        else
                            return false;
                       
                 }



                case enMode.Update:
                {
                        return UpdateApplication();
                }
            }
            return false;
        }
    }
}
