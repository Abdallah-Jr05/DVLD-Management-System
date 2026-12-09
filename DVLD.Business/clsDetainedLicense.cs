using System;
using System.ComponentModel;
using System.Data;
using DVLD.DataAccessLayer;

namespace DVLD.BusinessLayer
{
    public class clsDetainedLicense
    {
        private bool _AddNewDetainedLicens()
        {
            DetainedID = clsDetainedLicenseData.AddNewDetainedLicens
                (
                    LicenseID, DetainDate, FineFees, CreatedByUserID, IsReleased,
                    ReleaseDate, ReleasedByUserID, ReleaseApplicationID
                );

            return (DetainedID != -1);
        }
        private bool _UpdateDetainedLicens()
        {
            return clsDetainedLicenseData.UpdateDetainedLicens
                (
                    DetainedID, LicenseID, DetainDate, FineFees, CreatedByUserID,
                    IsReleased, ReleaseDate, ReleasedByUserID, ReleaseApplicationID
                );
        }

        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int DetainedID { get; set; }
        public int LicenseID { get; set; }
        public DateTime DetainDate { get; set; }
        public decimal FineFees { get; set; }
        public int CreatedByUserID { get; set; }
        public clsUser CreatedByUserInfo { set; get; }
        public bool IsReleased { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public int ReleasedByUserID { get; set; }
        public clsUser ReleasedByUserInfo { set; get; }
        public int ReleaseApplicationID { get; set; }

        public clsDetainedLicense()
        {
            DetainedID = -1;
            LicenseID = -1;
            DetainDate = DateTime.Now;
            FineFees = 0;
            IsReleased = false;
            CreatedByUserID = -1;
            ReleaseDate = null;
            ReleasedByUserID = -1;
            ReleaseApplicationID = -1;

            Mode = enMode.AddNew;
        }
        public clsDetainedLicense(int detainedID, int licenseID, DateTime detainDate,
            decimal fineFees, int createdByUserID, bool isReleased, DateTime? releaseDate,
            int releasedByUserID, int releaseApplicationID)
        {
            DetainedID = detainedID;
            LicenseID = licenseID;
            DetainDate = detainDate;
            FineFees = fineFees;
            CreatedByUserID = createdByUserID;
            CreatedByUserInfo = clsUser.Find(createdByUserID);
            IsReleased = isReleased;
            ReleaseDate = releaseDate;
            ReleasedByUserID = releasedByUserID;
            ReleasedByUserInfo = clsUser.Find(releasedByUserID);
            ReleaseApplicationID = releaseApplicationID;

            Mode = enMode.Update;
        }

        public static clsDetainedLicense Find(int DetainedID)
        {
            int licenseID = -1, createdByUserID = -1, releaseApplicationID = -1, releasedByUserID = -1;
            DateTime releaseDate = DateTime.Now, detainDate = DateTime.Now;
            decimal fineFees = 0;
            bool isReleased = false;

            bool isFound = clsDetainedLicenseData.GetDetainedLicensInfoByID
                (
                    DetainedID, ref licenseID, ref detainDate,
                    ref fineFees, ref createdByUserID, ref isReleased, ref releaseDate,
                    ref releasedByUserID, ref releaseApplicationID
                );

            if (isFound)
                return new clsDetainedLicense(
                    DetainedID, licenseID, detainDate,
                    fineFees, createdByUserID, isReleased, releaseDate,
                    releasedByUserID, releaseApplicationID
                );
            else return null;
        }
        public static clsDetainedLicense FindByLicenseID(int licenseID)
        {
            int DetainedID = -1, createdByUserID = -1, releaseApplicationID = -1, releasedByUserID = -1;
            DateTime? releaseDate = DateTime.Now;
            DateTime detainDate = DateTime.Now;
            decimal fineFees = 0;
            bool isReleased = false;

            bool isFound = clsDetainedLicenseData.GetDetainedLicensInfoByLicenseID
                (
                    ref DetainedID, licenseID, ref detainDate,
                    ref fineFees, ref createdByUserID, ref isReleased, ref releaseDate,
                    ref releasedByUserID, ref releaseApplicationID
                );

            if (isFound)
                return new clsDetainedLicense(
                    DetainedID, licenseID, detainDate,
                    fineFees, createdByUserID, isReleased, releaseDate,
                    releasedByUserID, releaseApplicationID
                );
            else return null;
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewDetainedLicens())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;
                case enMode.Update:
                    return _UpdateDetainedLicens();
                default:
                    return false;
            }
        }
        public static bool DeleteDetainedLicens(int DetainedLicensID)
        {
            return clsDetainedLicenseData.DeleteDetainedLicens(DetainedLicensID);
        }
        public static bool IsDetainedLicensExist(int DetainedLicensID)
        {
            return clsDetainedLicenseData.IsDetainedLicensExist(DetainedLicensID);
        }
        public static DataTable GetAllDetainedLicenses()
        {
            return clsDetainedLicenseData.GetAllDetainedLicenses();
        }
        public static bool IsLicenseDetained(int LicenseID)
        {
            return clsDetainedLicenseData.IsLicenseDetained(LicenseID);
        }

        public bool ReleaseDetainedLicense(int ReleasedByUserID, int ReleaseApplicationID)
        {
            return clsDetainedLicenseData.ReleaseDetainedLicense(this.DetainedID,
                   ReleasedByUserID, ReleaseApplicationID);
        }
    }
}
