using System.Data;
using DVLD.DataAccessLayer;

namespace DVLD.BusinessLayer
{
    public class clsCountry
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;
        public int CountryID { get; set; }
        public string CountryName { get; set; }
        public clsCountry()
        {
            this.CountryID = -1;
            this.CountryName = "";
           
            Mode = enMode.AddNew;
        }
        private clsCountry(int CountryID, string countryName)
        {
            this.CountryID = CountryID;
            CountryName = countryName;
           
            Mode = enMode.Update;
        }
        public static clsCountry Find(int CountryID)
        {
            string CountryName = "";

            if (clsCountryData.GetCountryById(CountryID, ref CountryName))
                return new clsCountry(CountryID, CountryName);
            else
                return null;
        }
        public static clsCountry Find(string countryName)
        {
            int id = -1;

            if (clsCountryData.GetCountryByName(countryName, ref id))
                return new clsCountry(id, countryName);
            else
                return null;
        }
        public static DataTable GetAllCountries()
        {
            return clsCountryData.GetAllCountries();
        }

        //private bool _AddNewCountry()
        //{
        //    CountryID = clsCountryData.AddNewCountry(CountryName);

        //    return (CountryID != -1);
        //}
        //private bool _UpdateCountry()
        //{
        //    return clsCountryData.UpdateCountry(CountryID, CountryName);
        //}

        //public bool Save()
        //{
        //    switch (Mode)
        //    {
        //        case enMode.AddNew:
        //            if (_AddNewCountry())
        //            {
        //                Mode = enMode.Update;
        //                return true;
        //            }
        //            else
        //                return false;
        //        case enMode.Update:
        //            return _UpdateCountry();
        //        default:
        //            return false;
        //    }
        //}
        //public static bool DeleteCountry(int CountryID)
        //{
        //    return clsCountryData.DeleteCountry(CountryID);
        //}
        //public static bool IsCountryExist(int CountryID)
        //{
        //    return clsCountryData.IsCountryExist(CountryID);
        //}
        //public static bool IsCountryExist(string CountryName)
        //{
        //    return clsCountryData.IsCountryExist(CountryName);
        //}
    }
}
