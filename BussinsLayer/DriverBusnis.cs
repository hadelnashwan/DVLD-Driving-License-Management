using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static BussinsLayer.clsPersonBussinsLayer;

namespace BussinsLayer
{
    public class DriverBusnis
    {
        public int PersonID { get; set; }
        public int DriverID { get; set; }

        public DateTime CreatedDate {  get; }
        public int CreatedByUserID { get; set; }

        public enum enMode { Add=0, Update=1 }
        public enMode mode;
        public clsPersonBussinsLayer Person { get; set; }

        public DriverBusnis()
        {
            this.PersonID = -1;
            this.CreatedDate = DateTime.Now;
            this.CreatedByUserID = -1;
            this.DriverID = -1;
            mode=enMode.Add;
        }

        public DriverBusnis(int DriverID,int PersonID,int CreatedByUserID,DateTime CreatedDate)
        {
            this.PersonID =PersonID ;
            this.CreatedDate = CreatedDate;
            this.CreatedByUserID = CreatedByUserID;
            this.DriverID = DriverID;
            Person= clsPersonBussinsLayer.FindPersonByID(PersonID);
            mode = enMode.Update;
        }

        public static DataTable GetAllDrivers()
        {
            return DriversData.GetAllDrivers();
        }

        public static DataTable GetLicenses(int DriverID)
        {
            return DriversData.GetLicenses(DriverID);
        }

        public static DataTable GetInternationalLicenses(int DriverID)
        {
            return DriversData.GetInternationalLicenses(DriverID);
        }
        public static DriverBusnis FindDriverByPersonID(int PersonID)
        {
            int DriverID = -1, CreatedByUserID = -1;DateTime CreatedDate=DateTime.Now;

            if (DriversData.FindDriverByPersonID(PersonID, ref DriverID, ref CreatedByUserID, ref CreatedDate))
                return new DriverBusnis( DriverID,  PersonID,  CreatedByUserID,  CreatedDate);
            else
                return null;
        }

        public static DriverBusnis FindDriverByID(int DriverID)
        {
            int PersonID = -1, CreatedByUserID = -1; DateTime CreatedDate = DateTime.Now;

            if (DriversData.FindDriver(DriverID, ref PersonID, ref CreatedByUserID, ref CreatedDate))
                return new DriverBusnis(DriverID, PersonID, CreatedByUserID, CreatedDate);
            else
                return null;
        }

        private int AddNewDriver()
        {
            return DriversData.AddNewDriver(this.PersonID,this.CreatedByUserID,this.CreatedDate);
        }

        private bool UpdateDriver()
        {
            return DriversData.UpdateDriver(this.DriverID,this.PersonID, this.CreatedByUserID, this.CreatedDate);
        }

        public bool Save()
        {
            switch (mode)
            {
                case enMode.Add:
                   this.DriverID= AddNewDriver();
                    if (DriverID>-1)
                    {
                        mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }



                case enMode.Update:
                    return UpdateDriver();

            }
            return false;
        }

        public bool DeleteDriver(int DriverID)
        {
            return DriversData.DeleteDriver(DriverID);
        }
    }
}
