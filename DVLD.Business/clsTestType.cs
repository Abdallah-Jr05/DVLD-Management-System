using System.Data;
using DVLD.DataAccessLayer;

namespace DVLD.BusinessLayer
{
    public class clsTestType
    {
        private bool _AddNewTestType()
        {
            TestTypeID = (clsTestType.enTestType)clsTestTypeData.AddNewTestType(TestTypeTitle, TestTypeDescription, TestTypeFees);

            return (TestTypeTitle !="");
        }
        private bool _UpdateTestType()
        {
            return clsTestTypeData.UpdateTestType((int)TestTypeID, TestTypeTitle, TestTypeDescription, TestTypeFees);
        }

        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;
        public enum enTestType { VisionTest = 1, WrittenTest = 2, StreetTest = 3 };
        public clsTestType.enTestType TestTypeID { get; set; }
        public string TestTypeTitle { get; set; }
        public string TestTypeDescription { get; set; }
        public decimal TestTypeFees { get; set; }


        public clsTestType()
        {
            TestTypeID = clsTestType.enTestType.VisionTest;
            TestTypeTitle = "";
            TestTypeFees = 0;
            TestTypeDescription = "";

            Mode = enMode.AddNew;
        }

        public clsTestType(clsTestType.enTestType testTypeID, string testTypeTitle, string testTypeDescription, 
            decimal testTypeFees)
        {
            TestTypeID = testTypeID;
            TestTypeTitle = testTypeTitle;
            TestTypeDescription = testTypeDescription;
            TestTypeFees = testTypeFees;

            Mode = enMode.Update;
        }

        public static clsTestType Find(clsTestType.enTestType TestTypeID)
        {
            string testTypeTitle = "", testTypeDescription = "";
            decimal testTypeFees = 0;

            bool isFound = clsTestTypeData.GetTestTypeInfoByID
                (
                    (int)TestTypeID, ref testTypeTitle, ref testTypeDescription, ref testTypeFees
                );

            if (isFound)
                return new clsTestType(TestTypeID, testTypeTitle, testTypeDescription, testTypeFees);
            else return null;
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewTestType())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;
                case enMode.Update:
                    return _UpdateTestType();
                default:
                    return false;
            }
        }
        public static bool DeleteTestType(clsTestType.enTestType TestTypeID)
        {
            return clsTestTypeData.DeleteTestType((int)TestTypeID);
        }
        public static bool IsTestTypeExist(clsTestType.enTestType TestTypeID)
        {
            return clsTestTypeData.IsTestTypeExist((int)TestTypeID);
        }
        public static DataTable GetAllTestTypes()
        {
            return clsTestTypeData.GetAllTestTypes();
        }
    }
}
