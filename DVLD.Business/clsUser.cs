using System;
using System.Data;
using DVLD.DataAccessLayer;

namespace DVLD.BusinessLayer
{
    public class clsUser
    {
        private bool _AddNewUser()
        {
            UserID = clsUserData.AddNewUser(PersonID, UserName, Password, IsActive);

            return (UserID != -1);
        }
        private bool _UpdateUser()
        {
            return clsUserData.UpdateUser(UserID, PersonID, UserName, Password, IsActive);
        }

        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public clsPerson PersonInfo;
        public int UserID { get; set; }
        public int PersonID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }

        public clsUser()
        {
            UserID = -1;
            UserName = "";
            Password = "";
            IsActive = false;
            PersonID = -1;
            PersonInfo = new clsPerson();
            Mode = enMode.AddNew;
        }
        public clsUser(int userID, int personID, string userName, string password, bool isActive)
        {
            PersonInfo = clsPerson.Find(personID);
            UserID = userID;
            PersonID = personID;
            UserName = userName;
            Password = password;
            IsActive = isActive;
            Mode = enMode.Update;
        }
        public static clsUser FindByPersonID(int PersonID)
        {
            string userName = "", password = "";
            int userID = -1;
            bool isActive = false;

            bool isFound = clsUserData.GetUserInfoByPersonID
                (
                    ref userID, PersonID, ref userName, ref password, ref isActive
                );

            if (isFound)
                return new clsUser(userID, PersonID, userName, password, isActive);
            else return null;
        }
        public static clsUser Find(int UserID)
        {
            string userName = "", password = "";
            int personID = -1;
            bool isActive = false;

            bool isFound = clsUserData.GetUserInfoByID
                (
                    UserID, ref personID, ref userName, ref password,  ref isActive
                );

            if (isFound)
                return new clsUser(UserID, personID, userName,  password,   isActive);
            else return null;
        }
        public static clsUser Find(string UserName)
        {
            string password = "";
            int personID = -1, userID = -1;
            bool isActive = false;

            bool isFound = clsUserData.GetUserInfoByUserName
                (
                    ref userID, ref personID, UserName, ref password, ref isActive
                );

            if (isFound)
                return new clsUser(userID, personID, UserName, password, isActive);
            else return null;
        }
        public static clsUser Find(string UserName,string password)
        {        
            int personID = -1, userID = -1;
            bool isActive = false;

            bool isFound = clsUserData.GetUserInfoByUserNameAndPassword
                (
                    ref userID, ref personID, UserName,password, ref isActive
                );

            if (isFound)
                return new clsUser(userID, personID, UserName, password, isActive);
            else return null;
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewUser())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;
                case enMode.Update:
                    return _UpdateUser();
                default:
                    return false;
            }
        }
        public static bool DeleteUser(int UserID)
        {
            return clsUserData.DeleteUser(UserID);
        }
        public static bool IsUserExist(int UserID)
        {
            return clsUserData.IsUserExist(UserID);
        }
        public static bool IsUserExist(string UserName)
        {
            return clsUserData.IsUserExist(UserName);
        }
        public static bool IsUserExistByPersonID(int PersonID)
        {
            return clsUserData.IsUserExistByPersonID(PersonID);
        }
        public static DataTable GetAllUsers()
        {
            return clsUserData.GetAllUsers();
        }
    }
}
