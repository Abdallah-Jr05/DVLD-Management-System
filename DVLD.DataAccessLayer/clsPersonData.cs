using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DVLD.DataAccessLayer
{
    public class clsPersonData
    {
        public static bool GetPersonInfoByID(int PersonID, ref string NationalNo, ref string FirstName,
            ref string SecondName, ref string ThirdName, ref string LastName, ref DateTime DateOfBirth,
            ref byte Gender, ref string Address, ref string Phone, ref string Email,
            ref int NationalityCountryID, ref string ImagePath)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "SELECT * FROM People WHERE PersonID = @PersonID";
            SqlCommand cmd = new SqlCommand(Query, Connection);
            cmd.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                Connection.Open();
                SqlDataReader Reader = cmd.ExecuteReader();
                if (Reader.Read())
                {
                    isFound = true;
                    NationalNo = (string)Reader["NationalNo"];
                    FirstName = (string)Reader["FirstName"];
                    SecondName = (string)Reader["SecondName"];
                    if (Reader["ThirdName"] != DBNull.Value)
                        ThirdName = (string)Reader["ThirdName"];
                    else ThirdName = "";
                    LastName = (string)Reader["LastName"];
                    DateOfBirth = (DateTime)Reader["DateOfBirth"];
                    Gender = (byte)Reader["Gendor"];
                    Address = (string)Reader["Address"];
                    Phone = (string)Reader["Phone"];
                    if (Reader["Email"] != DBNull.Value)
                        Email = (string)Reader["Email"];
                    else Email = "";
                    NationalityCountryID = (int)Reader["NationalityCountryID"];
                    if (Reader["ImagePath"] != DBNull.Value)
                        ImagePath = (string)Reader["ImagePath"];
                    else ImagePath = "";
                    Reader.Close();
                }
            }
            catch (Exception) { isFound = false; }
            finally { Connection.Close(); }

            return isFound;
        }
        public static bool GetPersonInfoByNationalNo(string NationalNo, ref int PersonID, ref string FirstName,
           ref string SecondName, ref string ThirdName, ref string LastName, ref DateTime DateOfBirth,
           ref byte Gender, ref string Address, ref string Phone, ref string Email,
           ref int NationalityCountryID, ref string ImagePath)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "SELECT * FROM People WHERE NationalNo = @NationalNo";
            SqlCommand cmd = new SqlCommand(Query, Connection);
            cmd.Parameters.AddWithValue("@NationalNo", NationalNo);

            try
            {
                Connection.Open();
                SqlDataReader Reader = cmd.ExecuteReader();
                if (Reader.Read())
                {
                    isFound = true;
                    PersonID = (int)Reader["PersonID"];
                    FirstName = (string)Reader["FirstName"];
                    SecondName = (string)Reader["SecondName"];
                    if (Reader["ThirdName"] != DBNull.Value)
                        ThirdName = (string)Reader["ThirdName"];
                    else ThirdName = "";
                    LastName = (string)Reader["LastName"];
                    DateOfBirth = (DateTime)Reader["DateOfBirth"];
                    Gender = (byte) Reader["Gendor"];
                    Phone = (string)Reader["Phone"];
                    if (Reader["Email"] != DBNull.Value)
                        Email = (string)Reader["Email"];
                    else Email = "";
                    NationalityCountryID = (int)Reader["NationalityCountryID"];
                    if (Reader["ImagePath"] != DBNull.Value)
                        ImagePath = (string)Reader["ImagePath"];
                    else ImagePath = "";
                    Address = (string)Reader["Address"];
                    Reader.Close();
                }
            }
            catch (Exception) { isFound = false; }
            finally { Connection.Close(); }

            return isFound;
        }
        public static int AddNewPerson(string NationalNo, string FirstName, string SecondName,
            string ThirdName, string LastName, DateTime DateOfBirth, byte Gender, string Address,
            string Phone, string Email,int NationalityCountryID, string ImagePath)
        {
            int personID = -1;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = @"INSERT INTO [dbo].[People]
           ([NationalNo]
           ,[FirstName]
           ,[SecondName]
           ,[ThirdName]
           ,[LastName]
           ,[DateOfBirth]
           ,[Gendor]
           ,[Address]
           ,[Phone]
           ,[Email]
           ,[NationalityCountryID]
           ,[ImagePath])
     VALUES
           (@NationalNo
           ,@FirstName
           ,@SecondName
           ,@ThirdName
           ,@LastName
           ,@DateOfBirth
           ,@Gendor
           ,@Address
           ,@Phone
           ,@Email
           ,@NationalityCountryID
           ,@ImagePath);
     SELECT SCOPE_IDENTITY();";
            SqlCommand cmd = new SqlCommand(Query, Connection);

            cmd.Parameters.AddWithValue("@NationalNo", NationalNo);
            cmd.Parameters.AddWithValue("@FirstName", FirstName);
            cmd.Parameters.AddWithValue("@SecondName", SecondName);
            if (ThirdName != "")
                cmd.Parameters.AddWithValue("@ThirdName", ThirdName);
            else
                cmd.Parameters.AddWithValue("@ThirdName", DBNull.Value);
            cmd.Parameters.AddWithValue("@LastName", LastName);
            cmd.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            cmd.Parameters.AddWithValue("@Gendor", Gender);
            cmd.Parameters.AddWithValue("@Address", Address);
            cmd.Parameters.AddWithValue("@Phone", Phone);
            if (Email != "")
                cmd.Parameters.AddWithValue("@Email", Email);
            else
                cmd.Parameters.AddWithValue("@Email", DBNull.Value);
            cmd.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);
            if (Email != "")
                cmd.Parameters.AddWithValue("@ImagePath", ImagePath);
            else
                cmd.Parameters.AddWithValue("@ImagePath", DBNull.Value);

            try
            {
                Connection.Open();
                
                object result = cmd.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int InsertedId))
                    personID = InsertedId;
            }
            catch (Exception) { }
            finally { Connection.Close(); }

            return personID;
        }
        public static bool UpdatePerson(int PersonID, string NationalNo, string FirstName,
            string SecondName, string ThirdName, string LastName, DateTime DateOfBirth,short Gender,
            string Address, string Phone, string Email, int NationalityCountryID, string ImagePath)
        {
            int RawsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = @"UPDATE [dbo].[People]
                       SET [NationalNo]  = @NationalNo
                          ,[FirstName]   = @FirstName
                          ,[SecondName]  = @SecondName
                          ,[ThirdName]   = @ThirdName
                          ,[LastName]    = @LastName
                          ,[DateOfBirth] = @DateOfBirth
                          ,[Gendor]      = @Gendor
                          ,[Address]     = @Address
                          ,[Phone]       = @Phone
                          ,[Email]       = @Email
                          ,[NationalityCountryID] = @NationalityCountryID
                          ,[ImagePath] = @ImagePath
                     WHERE PersonID = @PersonID;";
            SqlCommand cmd = new SqlCommand(Query, Connection);

            cmd.Parameters.AddWithValue("@PersonID", PersonID);
            cmd.Parameters.AddWithValue("@NationalNo", NationalNo);
            cmd.Parameters.AddWithValue("@FirstName", FirstName);
            cmd.Parameters.AddWithValue("@SecondName", SecondName);
            if (ThirdName != "")
                cmd.Parameters.AddWithValue("@ThirdName", ThirdName);
            else
                cmd.Parameters.AddWithValue("@ThirdName", DBNull.Value);
            cmd.Parameters.AddWithValue("@LastName", LastName);
            cmd.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            cmd.Parameters.AddWithValue("@Gendor", Gender);
            cmd.Parameters.AddWithValue("@Address", Address);
            cmd.Parameters.AddWithValue("@Phone", Phone);
            if (Email != "")
                cmd.Parameters.AddWithValue("@Email", Email);
            else
                cmd.Parameters.AddWithValue("@Email", DBNull.Value);
            cmd.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);
            if (Email != "")
                cmd.Parameters.AddWithValue("@ImagePath", ImagePath);
            else
                cmd.Parameters.AddWithValue("@ImagePath", DBNull.Value);

            try
            {
                Connection.Open();
                RawsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception) { }
            finally { Connection.Close(); }

            return RawsAffected > 0;
        }
        public static DataTable GetAllPeople()
        {
            DataTable result = new DataTable();
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = @"SELECT    People.PersonID, People.FirstName, People.SecondName,
                        People.ThirdName, People.LastName, 
                        Gender = 
                        Case
                            when People.Gendor = 0 then 'Male'
                            when People.Gendor = 1 then 'Female'
                            else 'Unknown'
                        End,
                        People.DateOfBirth, Countries.CountryName as Nationality, People.Phone, People.Email
                        FROM         People INNER JOIN
                      Countries ON People.NationalityCountryID = Countries.CountryID";
            SqlCommand cmd = new SqlCommand(Query, Connection);

            try
            {
                Connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                    result.Load(reader);

                reader.Close();
            }
            catch (Exception) { }
            finally { Connection.Close(); }

            return result;
        }
        public static bool DeletePerson(int PersonID)
        {
            int RawsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "DELETE FROM [dbo].[People] WHERE PersonID = @PersonID;";
            SqlCommand cmd = new SqlCommand(Query, Connection);

            cmd.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                Connection.Open();
                RawsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception) { }
            finally { Connection.Close(); }

            return RawsAffected > 0;
        }

        //Extra from me-----------------------------------------------
        public static bool IsPeronExist(int PersonID)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "SELECT Found = 1 FROM People WHERE PersonID = @PersonID";
            SqlCommand cmd = new SqlCommand(Query, Connection);
            cmd.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                Connection.Open();
                SqlDataReader Reader = cmd.ExecuteReader();
                isFound = Reader.HasRows;
                Reader.Close();
            }
            catch (Exception) { }
            finally { Connection.Close(); }

            return isFound;
        }
        public static bool IsPeronExist(string NationalNo)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "SELECT Found = 1 FROM People WHERE NationalNo = @NationalNo";
            SqlCommand cmd = new SqlCommand(Query, Connection);
            cmd.Parameters.AddWithValue("@NationalNo", NationalNo);

            try
            {
                Connection.Open();
                SqlDataReader Reader = cmd.ExecuteReader();
                isFound = Reader.HasRows;
                Reader.Close();
            }
            catch (Exception) { }
            finally { Connection.Close(); }

            return isFound;
        }
        public static int CheckClassApplication(int PersonID,int ClassID)
        {
            int AppID = -1;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = @"SELECT   LocalDrivingLicenseApplications.ApplicationID
FROM         LocalDrivingLicenseApplications INNER JOIN
                      Applications ON LocalDrivingLicenseApplications.ApplicationID = Applications.ApplicationID
                      where Applications.ApplicantPersonID = @PersonID and LocalDrivingLicenseApplications.LicenseClassID = @ClassID and 
                      Applications.ApplicationStatus in (1,3);";
            SqlCommand cmd = new SqlCommand(Query, Connection);
            cmd.Parameters.AddWithValue("@PersonID", PersonID);
            cmd.Parameters.AddWithValue("@ClassID", ClassID);

            try
            {
                Connection.Open();
                object result = cmd.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int InsertedId))
                    AppID = InsertedId;
            }
            catch (Exception) { }
            finally { Connection.Close(); }

            return AppID;
        }
        public static DataTable GetAllPeopleWithPersonID(int PersonID)
        {
            DataTable result = new DataTable();
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = @"select * from (SELECT    People.PersonID, People.FirstName, People.SecondName,
People.ThirdName, People.LastName, 
Gender = 
Case
    when People.Gendor = 0 then 'Male'
    when People.Gendor = 1 then 'Female'
    else 'Unknown'
End,
People.DateOfBirth, Countries.CountryName as Nationality, People.Phone, People.Email
FROM         People INNER JOIN
                      Countries ON People.NationalityCountryID = Countries.CountryID) R1
Where PersonID = @PersonID";
            SqlCommand cmd = new SqlCommand(Query, Connection);
            cmd.Parameters.AddWithValue("@PersonID", PersonID);
            try
            {
                Connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                    result.Load(reader);

                reader.Close();
            }
            catch (Exception) { }
            finally { Connection.Close(); }

            return result;
        }
        public static DataTable GetAllPeopleWithNationalNo(string NationalNo)
        {
            DataTable result = new DataTable();
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = $@"select * from (SELECT    People.PersonID, People.FirstName, People.SecondName,
People.ThirdName, People.LastName, 
Gender = 
Case
    when People.Gendor = 0 then 'Male'
    when People.Gendor = 1 then 'Female'
    else 'Unknown'
End,
People.DateOfBirth, Countries.CountryName as Nationality, People.Phone, People.Email
FROM         People INNER JOIN
                      Countries ON People.NationalityCountryID = Countries.CountryID) R1
Where NationalNo like '{NationalNo}%'";
            SqlCommand cmd = new SqlCommand(Query, Connection);
            try
            {
                Connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                    result.Load(reader);

                reader.Close();
            }
            catch (Exception) { }
            finally { Connection.Close(); }

            return result;
        }
        public static DataTable GetAllPeopleWithFirstName(string FirstName)
        {
            DataTable result = new DataTable();
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = $@"select * from (SELECT    People.PersonID, People.FirstName, People.SecondName,
People.ThirdName, People.LastName, 
Gender = 
Case
    when People.Gendor = 0 then 'Male'
    when People.Gendor = 1 then 'Female'
    else 'Unknown'
End,
People.DateOfBirth, Countries.CountryName as Nationality, People.Phone, People.Email
FROM         People INNER JOIN
                      Countries ON People.NationalityCountryID = Countries.CountryID) R1
Where FirstName like '{FirstName}%'";
            SqlCommand cmd = new SqlCommand(Query, Connection);
            try
            {
                Connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                    result.Load(reader);

                reader.Close();
            }
            catch (Exception) { }
            finally { Connection.Close(); }

            return result;
        }
        public static DataTable GetAllPeopleWithSecondName(string SecondName)
        {
            DataTable result = new DataTable();
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = $@"select * from (SELECT    People.PersonID, People.FirstName, People.SecondName,
People.ThirdName, People.LastName, 
Gender = 
Case
    when People.Gendor = 0 then 'Male'
    when People.Gendor = 1 then 'Female'
    else 'Unknown'
End,
People.DateOfBirth, Countries.CountryName as Nationality, People.Phone, People.Email
FROM         People INNER JOIN
                      Countries ON People.NationalityCountryID = Countries.CountryID) R1
Where SecondName like '{SecondName}%'";
            SqlCommand cmd = new SqlCommand(Query, Connection);
            try
            {
                Connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                    result.Load(reader);

                reader.Close();
            }
            catch (Exception) { }
            finally { Connection.Close(); }

            return result;
        }
        public static DataTable GetAllPeopleWithThirdName(string ThirdName)
        {
            DataTable result = new DataTable();
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = $@"select * from (SELECT    People.PersonID, People.FirstName, People.SecondName,
People.ThirdName, People.LastName, 
Gender = 
Case
    when People.Gendor = 0 then 'Male'
    when People.Gendor = 1 then 'Female'
    else 'Unknown'
End,
People.DateOfBirth, Countries.CountryName as Nationality, People.Phone, People.Email
FROM         People INNER JOIN
                      Countries ON People.NationalityCountryID = Countries.CountryID) R1
Where ThirdName like '{ThirdName}%'";
            SqlCommand cmd = new SqlCommand(Query, Connection);
            try
            {
                Connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                    result.Load(reader);

                reader.Close();
            }
            catch (Exception) { }
            finally { Connection.Close(); }

            return result;
        }
        public static DataTable GetAllPeopleWithLastName(string LastName)
        {
            DataTable result = new DataTable();
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = $@"select * from (SELECT    People.PersonID, People.FirstName, People.SecondName,
People.ThirdName, People.LastName, 
Gender = 
Case
    when People.Gendor = 0 then 'Male'
    when People.Gendor = 1 then 'Female'
    else 'Unknown'
End,
People.DateOfBirth, Countries.CountryName as Nationality, People.Phone, People.Email
FROM         People INNER JOIN
                      Countries ON People.NationalityCountryID = Countries.CountryID) R1
Where LastName like '{LastName}%'";
            SqlCommand cmd = new SqlCommand(Query, Connection);
            try
            {
                Connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                    result.Load(reader);

                reader.Close();
            }
            catch (Exception) { }
            finally { Connection.Close(); }

            return result;
        }
        public static DataTable GetAllPeopleWithPhone(string Phone)
        {
            DataTable result = new DataTable();
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = $@"select * from (SELECT    People.PersonID, People.FirstName, People.SecondName,
People.ThirdName, People.LastName, 
Gender = 
Case
    when People.Gendor = 0 then 'Male'
    when People.Gendor = 1 then 'Female'
    else 'Unknown'
End,
People.DateOfBirth, Countries.CountryName as Nationality, People.Phone, People.Email
FROM         People INNER JOIN
                      Countries ON People.NationalityCountryID = Countries.CountryID) R1
Where Phone like '{Phone}%'";
            SqlCommand cmd = new SqlCommand(Query, Connection);
            try
            {
                Connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                    result.Load(reader);

                reader.Close();
            }
            catch (Exception) { }
            finally { Connection.Close(); }

            return result;
        }
        public static DataTable GetAllPeopleWithEmail(string Email)
        {
            DataTable result = new DataTable();
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = $@"select * from (SELECT    People.PersonID, People.FirstName, People.SecondName,
People.ThirdName, People.LastName, 
Gender = 
Case
    when People.Gendor = 0 then 'Male'
    when People.Gendor = 1 then 'Female'
    else 'Unknown'
End,
People.DateOfBirth, Countries.CountryName as Nationality, People.Phone, People.Email
FROM         People INNER JOIN
                      Countries ON People.NationalityCountryID = Countries.CountryID) R1
Where Email like '{Email}%'";
            SqlCommand cmd = new SqlCommand(Query, Connection);
            try
            {
                Connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                    result.Load(reader);

                reader.Close();
            }
            catch (Exception) { }
            finally { Connection.Close(); }

            return result;
        }
        public static DataTable GetAllPeopleWithGender(string Gender)
        {
            DataTable result = new DataTable();
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = $@"select * from (SELECT    People.PersonID, People.FirstName, People.SecondName,
People.ThirdName, People.LastName, 
Gender = 
Case
    when People.Gendor = 0 then 'Male'
    when People.Gendor = 1 then 'Female'
    else 'Unknown'
End,
People.DateOfBirth, Countries.CountryName as Nationality, People.Phone, People.Email
FROM         People INNER JOIN
                      Countries ON People.NationalityCountryID = Countries.CountryID) R1
Where R1.Gender = @Gender";
            SqlCommand cmd = new SqlCommand(Query, Connection);
            cmd.Parameters.AddWithValue("@Gender", Gender);
            try
            {
                Connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                    result.Load(reader);

                reader.Close();
            }
            catch (Exception) { }
            finally { Connection.Close(); }

            return result;
        }
        public static DataTable GetAllPeopleWithNationality(string Nationality)
        {
            DataTable result = new DataTable();
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = $@"select * from (SELECT    People.PersonID, People.FirstName, People.SecondName,
People.ThirdName, People.LastName, 
Gender = 
Case
    when People.Gendor = 0 then 'Male'
    when People.Gendor = 1 then 'Female'
    else 'Unknown'
End,
People.DateOfBirth, Countries.CountryName as Nationality, People.Phone, People.Email
FROM         People INNER JOIN
                      Countries ON People.NationalityCountryID = Countries.CountryID) R1
Where R1.Nationality Like '{Nationality}%' ";
            SqlCommand cmd = new SqlCommand(Query, Connection);
           
            try
            {
                Connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                    result.Load(reader);

                reader.Close();
            }
            catch (Exception) { }
            finally { Connection.Close(); }

            return result;
        }
    }
}
