using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace BussinsLayer
{
    public class CountriesBussinesLayer
    {
        public int ID { set; get; }
        public string CountryName { set; get; }

        public CountriesBussinesLayer()
        {
            ID = -1;
            CountryName = "";
        }
        private CountriesBussinesLayer(int ID,string CountryName)
        {
            this.ID = ID;
            this.CountryName = CountryName;
        }
      static  public DataTable GetAllCountries()
        {
          return  CountryDataAccessLayer.GetAllCountries();
        }

        public static CountriesBussinesLayer Find(int id)
        {
            string countryName="";
            if (CountryDataAccessLayer.GetCountryInfoByID(id, ref countryName))
                return new CountriesBussinesLayer(id, countryName);
            else
                return null;
            
        }
        public static CountriesBussinesLayer Find(string CountryName)
        {
            int id = 0;
            if (CountryDataAccessLayer.GetCountryInfoByName(CountryName, ref id))
                return new CountriesBussinesLayer(id, CountryName);
            else
                return null;
        }


    }
}
