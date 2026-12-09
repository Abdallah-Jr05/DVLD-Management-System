using System;
using System.Data;
using DVLD.DataAccessLayer;

namespace DVLD.BusinessLayer
{
    public class clsTest
    {
        private bool _AddNewTest()
        {
            TestID = clsTestData.AddNewTest(TestAppointmentID, TestResult, Notes, CreatedByUserID);

            return (TestID != -1);
        }
        private bool _UpdateTest()
        {
            return clsTestData.UpdateTest(TestID, TestAppointmentID, TestResult, Notes, CreatedByUserID);
        }

        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int TestID { get; set; }
        public int TestAppointmentID { get; set; }
        public clsTestAppointment TestAppointmentInfo { get; set; }
        public bool TestResult { get; set; }
        public string Notes { get; set; }
        public int CreatedByUserID { get; set; }
       

        public clsTest()
        {
            TestID = -1;
            TestAppointmentID = -1;
            Notes = "";
            TestResult = false;
            CreatedByUserID = -1;

            Mode = enMode.AddNew;
        }

        public clsTest(int testID, int testAppointmentID, bool testResult, string notes,
            int createdByUserID)
        {
            TestID = testID;
            TestAppointmentID = testAppointmentID;
            TestAppointmentInfo = clsTestAppointment.Find(testAppointmentID);
            TestResult = testResult;
            Notes = notes;
            CreatedByUserID = createdByUserID;

            Mode = enMode.Update;
        }

        public static clsTest Find(int TestID)
        {
            int testAppointmentID = -1, createdByUserID = -1;
            string notes = "";
            bool testResult =false;

            bool isFound = clsTestData.GetTestInfoByID
                (
                    TestID, ref testAppointmentID, ref testResult, ref notes, ref createdByUserID
                );

            if (isFound)
                return new clsTest(
                    TestID, testAppointmentID, testResult, notes, createdByUserID
                );
            else return null;
        }
        public static clsTest FindLastTestPerPersonAndLicenseClass
           (int PersonID, int LicenseClassID, clsTestType.enTestType TestTypeID)
        {
            int TestID = -1, CreatedByUserID = -1, TestAppointmentID = -1;
            bool TestResult = false; 
            string Notes = ""; 

            if (clsTestData.GetLastTestByPersonAndTestTypeAndLicenseClass
                (PersonID, LicenseClassID, (int)TestTypeID, ref TestID,
            ref TestAppointmentID, ref TestResult,
            ref Notes, ref CreatedByUserID))

                return new clsTest(TestID,
                        TestAppointmentID, TestResult,
                        Notes, CreatedByUserID);
            else
                return null;
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewTest())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;
                case enMode.Update:
                    return _UpdateTest();
                default:
                    return false;
            }
        }
        public static bool DeleteTest(int TestID)
        {
            return clsTestData.DeleteTest(TestID);
        }
        public static bool IsTestExist(int TestID)
        {
            return clsTestData.IsTestExist(TestID);
        }
        public static DataTable GetAllTests()
        {
            return clsTestData.GetAllTests();
        }
        public static byte GetPassedTestCount(int LocalDrivingLicenseApplicationID)
        {
            return clsTestData.GetPassedTestCount(LocalDrivingLicenseApplicationID);
        }

        public static bool PassedAllTests(int LocalDrivingLicenseApplicationID)
        {
            //if total passed test less than 3 it will return false otherwise will return true
            return GetPassedTestCount(LocalDrivingLicenseApplicationID) == 3;
        }
    }
}
