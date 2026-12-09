using System;
using System.Data;
using DVLD.DataAccessLayer;

namespace DVLD.BusinessLayer
{
    public class clsTestAppointment
    {
        private bool _AddNewTestAppointment()
        {
            TestAppointmentID = clsTestAppointmentData.AddNewTestAppointment
                (
                    (int)TestTypeID, LocalDrivingLicenseApplicationID, AppointmentDate, PaidFees,
                    CreatedByUserID, IsLocked,RetakeTestApplicationID
                );

            return (TestAppointmentID != -1);
        }
        private bool _UpdateTestAppointment()
        {
            return clsTestAppointmentData.UpdateTestAppointment
                (
                    TestAppointmentID, (int)TestTypeID, LocalDrivingLicenseApplicationID, AppointmentDate,
                    PaidFees, CreatedByUserID, IsLocked, RetakeTestApplicationID
                );
        }
        private int _GetTestID()
        {
            return clsTestAppointmentData.GetTestID(TestAppointmentID);
        }
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int TestAppointmentID { get; set; }
        public clsTestType.enTestType TestTypeID { get; set; }
        public int LocalDrivingLicenseApplicationID { get; set; }
        public DateTime AppointmentDate { get; set; }
        public double PaidFees { get; set; }
        public int CreatedByUserID { get; set; }
        public short IsLocked { get; set; }
        public int RetakeTestApplicationID { get; set; }
        public clsApplication RetakeTestApplicationInfo { get; set; }
        public int TestID
        {
            get { return _GetTestID(); }
        }
        public clsTestAppointment()
        {
            TestAppointmentID = -1;
            TestTypeID = clsTestType.enTestType.WrittenTest;
            LocalDrivingLicenseApplicationID = -1;
            AppointmentDate = DateTime.Now;
            PaidFees = 0;
            CreatedByUserID = -1;
            IsLocked = 0;
            RetakeTestApplicationID = -1;

            Mode = enMode.AddNew;
        }

        public clsTestAppointment(int testAppointmentID, clsTestType.enTestType testTypeID,
            int localDrivingLicenseApplicationID, DateTime appointmentDate, double paidFees,
            int createdByUserID, short isLocked, int retakeTestApplicationID)
        {
            TestAppointmentID = testAppointmentID;
            TestTypeID = testTypeID;
            LocalDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
            AppointmentDate = appointmentDate;
            PaidFees = paidFees;
            CreatedByUserID = createdByUserID;
            IsLocked = isLocked;
            RetakeTestApplicationID = retakeTestApplicationID;
            RetakeTestApplicationInfo = clsApplication.Find(retakeTestApplicationID);

            Mode = enMode.Update;
        }

        public static clsTestAppointment Find(int TestAppointmentID)
        {
            int testTypeID = -1, localDrivingLicenseApplicationID = -1, retakeTestApplicationID = -1,
                createdByUserID = -1;
            short isLocked = 0;
            double paidFees = 0;
            DateTime appointmentDate = DateTime.Now;

            bool isFound = clsTestAppointmentData.GetTestAppointmentInfoByID
                (
                    TestAppointmentID, ref testTypeID, ref localDrivingLicenseApplicationID,
                    ref appointmentDate, ref paidFees, ref createdByUserID, ref isLocked, ref retakeTestApplicationID
                );

            if (isFound)
                return new clsTestAppointment(
                   TestAppointmentID, (clsTestType.enTestType)testTypeID, localDrivingLicenseApplicationID,
                    appointmentDate, paidFees, createdByUserID, isLocked, retakeTestApplicationID
                );
            else return null;
        }
        public static clsTestAppointment GetLastTestAppointment
            (int LocalDrivingLicenseApplicationID, clsTestType.enTestType TestTypeID)
        {
            int TestAppointmentID = -1, CreatedByUserID = -1, RetakeTestApplicationID = -1;
            DateTime AppointmentDate = DateTime.Now; 
            double PaidFees = 0;
            short IsLocked = -1;
             
            if (clsTestAppointmentData.GetLastTestAppointment
                (ref TestAppointmentID, (int)TestTypeID, LocalDrivingLicenseApplicationID, 
                ref AppointmentDate, ref PaidFees, ref CreatedByUserID, ref IsLocked,
                ref RetakeTestApplicationID))
                return new clsTestAppointment
                    (TestAppointmentID, TestTypeID, LocalDrivingLicenseApplicationID, AppointmentDate,
                    PaidFees, CreatedByUserID, IsLocked, RetakeTestApplicationID);
            else
                return null;
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewTestAppointment())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;
                case enMode.Update:
                    return _UpdateTestAppointment();
                default:
                    return false;
            }
        }
        public DataTable GetApplicationTestAppointmentsPerTestType(clsTestType.enTestType TestTypeID)
        {
            return clsTestAppointmentData.GetApplicationTestAppointmentsPerTestType
                (LocalDrivingLicenseApplicationID, (int)TestTypeID);
        }
        public static DataTable GetApplicationTestAppointmentsPerTestType
            (int LocalDrivingLicenseApplicationID, clsTestType.enTestType TestTypeID)
        {
            return clsTestAppointmentData.GetApplicationTestAppointmentsPerTestType
                (LocalDrivingLicenseApplicationID, (int)TestTypeID);
        }
        public static bool DeleteTestAppointment(int TestAppointmentID)
        {
            return clsTestAppointmentData.DeleteTestAppointment(TestAppointmentID);
        }
        public static bool IsTestAppointmentExist(int TestAppointmentID)
        {
            return clsTestAppointmentData.IsTestAppointmentExist(TestAppointmentID);
        }
        public static DataTable GetAllTestAppointments()
        {
            return clsTestAppointmentData.GetAllTestAppointments();
        }
        
    }
}
