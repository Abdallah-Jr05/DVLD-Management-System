using System.Data;
using DVLD.DataAccessLayer;

namespace DVLD.BusinessLayer
{
    public class clsApplicationType
    {
        private bool _AddNewApplicationType()
        {
            ApplicationTypeID = clsApplicationTypeData.AddNewApplicationType(ApplicationTypeTitle, ApplicationFees);

            return (ApplicationTypeID != -1);
        }
        private bool _UpdateApplicationType()
        {
            return clsApplicationTypeData.UpdateApplicationType(ApplicationTypeID, ApplicationTypeTitle, ApplicationFees);
        }
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int ApplicationTypeID { get; set; }
        public string ApplicationTypeTitle { get; set; }
        public decimal ApplicationFees { get; set; }
       
        public clsApplicationType()
        {
            ApplicationTypeID = -1;
            ApplicationTypeTitle = "";
            ApplicationFees = 0;

            Mode = enMode.AddNew;
        }
        public clsApplicationType(int applicationTypeID, string applicationTypeTitle, decimal applicationFees)
        {
            ApplicationTypeID = applicationTypeID;
            ApplicationTypeTitle = applicationTypeTitle;
            ApplicationFees = applicationFees;

            Mode = enMode.Update;
        }
        public static clsApplicationType Find(int ApplicationTypeID)
        {
            string ApplicationTypeTitle = "";
            decimal ApplicationFees = 0;

            bool isFound = clsApplicationTypeData.GetApplicationTypeInfoByID
                (
                    ApplicationTypeID, ref ApplicationTypeTitle, ref ApplicationFees
                );

            if (isFound)
                return new clsApplicationType(ApplicationTypeID, ApplicationTypeTitle, ApplicationFees);
            else return null;
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewApplicationType())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;
                case enMode.Update:
                    return _UpdateApplicationType();
                default:
                    return false;
            }
        }
        public static bool DeleteApplicationType(int ApplicationTypeID)
        {
            return clsApplicationTypeData.DeleteApplicationType(ApplicationTypeID);
        }
        public static bool IsApplicationTypeExist(int ApplicationTypeID)
        {
            return clsApplicationTypeData.IsApplicationTypeExist(ApplicationTypeID);
        }
        public static DataTable GetAllApplicationTypes()
        {
            return clsApplicationTypeData.GetAllApplicationTypes();
        }
    }
}
