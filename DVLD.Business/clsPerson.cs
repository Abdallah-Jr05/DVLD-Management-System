using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using DVLD.DataAccessLayer;

namespace DVLD.BusinessLayer
{
    public class clsPerson
    {
        private bool _AddNewPerson()
        {
            PersonID = clsPersonData.AddNewPerson(NationalNo,FirstName,SecondName
                ,ThirdName,LastName,DateOfBirth,Gender,Address,Phone,Email,NationalityCountryID
                ,ImagePath);

            return (PersonID != -1);
        }
        private bool _UpdatePerson()
        {
            return clsPersonData.UpdatePerson(PersonID, NationalNo, FirstName, SecondName
                , ThirdName, LastName, DateOfBirth, Gender, Address, Phone, Email, NationalityCountryID
                , ImagePath);
        }

        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int PersonID {  get; set; }
        public string NationalNo { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string  ThirdName { get; set; }
        public string LastName { get; set; }
        public string FullName()
        {
            return $"{FirstName} {SecondName} {ThirdName} {LastName}";
        }
        public DateTime DateOfBirth { get; set; }
        public byte Gender { get; set; }
        public string Address {  get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public int NationalityCountryID { get; set; }
        public string ImagePath { get; set; }
        public clsCountry CountryInfo;

        public clsPerson()
        {
            PersonID = -1;
            NationalNo = "";
            FirstName = "";
            SecondName = "";
            ThirdName = "";
            LastName = "";
            DateOfBirth = DateTime.Now;
            Gender = 0;
            Address = "";
            Phone = "";
            Email = "";
            NationalityCountryID = -1;
            ImagePath = "";
            Mode = enMode.AddNew;
        }
        public clsPerson(int personID, string nationalNo, string firstName, string secondName,
            string thirdName, string lastName, DateTime dateOfBirth, byte gender, string address,
            string phone, string email, int nationalityCountryID, string imagePath)
        {
            PersonID = personID;
            NationalNo = nationalNo;
            FirstName = firstName;
            SecondName = secondName;
            ThirdName = thirdName;
            LastName = lastName;
            DateOfBirth = dateOfBirth;
            Gender = gender;
            Address = address;
            Phone = phone;
            Email = email;
            NationalityCountryID = nationalityCountryID;
            ImagePath = imagePath;
            CountryInfo = clsCountry.Find(NationalityCountryID);
            Mode = enMode.Update;
        }

        public static clsPerson Find(int personID) 
        {
            string nationalNo = "", firstName = "", secondName = "", thirdName = "", lastName = ""
            , phone = "", email = "", imagePath = "",address = "";
            int nationalityCountryID = -1;
            DateTime dateOfBirth = DateTime.Now;
            byte gender = 0;

            bool isFound = clsPersonData.GetPersonInfoByID
                (
                    personID, ref nationalNo, ref firstName, ref secondName,
                    ref thirdName, ref lastName, ref dateOfBirth, ref gender, ref address,
                    ref phone, ref email, ref nationalityCountryID, ref imagePath
                );

            if( isFound ) 
                return new clsPerson(
                    personID, nationalNo, firstName, secondName,
                    thirdName, lastName, dateOfBirth, gender, address,
                    phone, email, nationalityCountryID, imagePath
                );
            else return null;
        }
        public static clsPerson Find(string nationalNo)
        {
            int personID = -1;
            string firstName = "", secondName = "", thirdName = "", lastName = ""
            , phone = "", email = "", imagePath = "", address = "";
            int nationalityCountryID = -1;
            DateTime dateOfBirth = DateTime.Now;
            byte gender = 0;

            bool isFound = clsPersonData.GetPersonInfoByNationalNo
                (
                    nationalNo, ref personID, ref firstName, ref secondName,
                    ref thirdName, ref lastName, ref dateOfBirth, ref gender, ref address,
                    ref phone, ref email, ref nationalityCountryID, ref imagePath
                );

            if (isFound)
                return new clsPerson(
                    personID, nationalNo, firstName, secondName,
                    thirdName, lastName, dateOfBirth, gender, address,
                    phone, email, nationalityCountryID, imagePath
                );
            else return null;
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewPerson())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;
                case enMode.Update:
                    return _UpdatePerson();
                default:
                    return false;
            }
        }

        public static bool DeletePerson(int personID)
        {
            return clsPersonData.DeletePerson(personID);
        }
        public static bool IsPersonExist(int personID)
        {
            return clsPersonData.IsPeronExist(personID);
        }
        public static bool IsPersonExist(string nationalNo)
        {
            return clsPersonData.IsPeronExist(nationalNo);
        }
        public static DataTable GetAllPeople()
        {
            return clsPersonData.GetAllPeople();
        }
        //---------------------------------------------
        public static DataTable GetAllPeopleWithPersonID(int PersonID)
        {
            return clsPersonData.GetAllPeopleWithPersonID(PersonID);
        }
        public static DataTable GetAllPeopleWithNationalNo(string NationalNo)
        {
            return clsPersonData.GetAllPeopleWithNationalNo(NationalNo);
        }
       
        public static DataTable GetAllPeopleWithFirstName(string FirstName)
        {
            return clsPersonData.GetAllPeopleWithFirstName(FirstName);
        }
        public static DataTable GetAllPeopleWithSecondName(string SecondName)
        {
            return clsPersonData.GetAllPeopleWithSecondName(SecondName);
        }
        public static DataTable GetAllPeopleWithThirdName(string ThirdName)
        {
            return clsPersonData.GetAllPeopleWithThirdName(ThirdName);
        }
        public static DataTable GetAllPeopleWithLastName(string LastName)
        {
            return clsPersonData.GetAllPeopleWithLastName(LastName);
        }
        public static DataTable GetAllPeopleWithNationality(string Nationality)
        {
            return clsPersonData.GetAllPeopleWithNationality(Nationality);
        }
        public static DataTable GetAllPeopleWithGender(string Gender)
        {
            return clsPersonData.GetAllPeopleWithGender(Gender);
        }
        public static DataTable GetAllPeopleWithPhone(string Phone)
        {
            return clsPersonData.GetAllPeopleWithPhone(Phone);
        }
        public static DataTable GetAllPeopleWithEmail(string Email)
        {
            return clsPersonData.GetAllPeopleWithEmail(Email);
        }

        public static int CheckClassApplication(int PersonID,int classID)
        {
            return clsPersonData.CheckClassApplication(PersonID, classID);
        }
    }
}
