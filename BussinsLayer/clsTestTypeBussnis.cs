using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace BussinsLayer
{
    public class clsTestTypeBussnis
    {
       public int ID {  get; set; }

        public string TestName {  get; set; }
        public string TestDescription { get; set; }

        public double fees {  get; set; }

        public enum enMode { AddNewTest=0,UpdateTest=1 };
        public enMode _mode=enMode.AddNewTest;

        public enum enTestType {VisionTest=1,WrittenTest=2,StreetTest=3 };
        public clsTestTypeBussnis.enTestType id { get; set; }
        public clsTestTypeBussnis(clsTestTypeBussnis.enTestType id, string name,string description,double fees)
        {
            this.id = id;
            this.TestDescription = description;
            this.TestName = name;
            this.fees = fees;
            _mode=enMode.UpdateTest;

        }
        public clsTestTypeBussnis()
        {
            this.id = 0;
            this.TestDescription = "";
            this.TestName = "";
            this.fees = 0;
            _mode = enMode.AddNewTest;
        }

        static public clsTestTypeBussnis FindTestType(clsTestTypeBussnis.enTestType id)
        {
            string name = ""; double fees = 0.0; string description = "";
            if (clsTestType.FindTestType((int)id, ref name, ref description, ref fees))
                return new clsTestTypeBussnis( id, name, description, fees);

            else
                return null;
        }

        public static DataTable GetAllTestType()
        {
            return clsTestType.GetAllTests();
        }

        private bool _UpdateTestType()
        {
            return clsTestType.UpdateTest((int)this.id, this.TestName, this.TestDescription, this.fees);
        }

        private bool _AddNewTestType()
        {
            this.id=(enTestType)clsTestType.AddNewTest(this.TestName, this.TestDescription, this.fees);
            return (this.id > 0);
        }

        public bool Save()
        {
            switch (_mode)
            {
                case enMode.AddNewTest:
                {
                   if (_AddNewTestType())
                   {
                     _mode=enMode.UpdateTest;
                        return true;
                   }
                   else
                       return false;
                }
                case enMode.UpdateTest:
                {

                  if (_UpdateTestType())
                      return true;
                  else
                     return false;
                }
            }
            return false;
        }

    }
}
