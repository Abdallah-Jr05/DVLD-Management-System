using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLD.DataAccessLayer
{
    public class clsLicenseClassData
    {
        public static bool GetLicenseClassInfoByID(int LicenseClassID, ref string ClassName, 
            ref string ClassDescription, ref byte MinimumAllowedAge, ref byte DefaultValidityLength,
            ref decimal ClassFees)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "SELECT * FROM LicenseClasses WHERE LicenseClassID = @LicenseClassID";
            SqlCommand cmd = new SqlCommand(Query, Connection);
            cmd.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

            try
            {
                Connection.Open();
                SqlDataReader Reader = cmd.ExecuteReader();
                if (Reader.Read())
                {
                    isFound = true;
                    ClassName = (string)Reader["ClassName"];
                    ClassDescription = (string)Reader["ClassDescription"];
                    MinimumAllowedAge = (byte)Reader["MinimumAllowedAge"];
                    DefaultValidityLength = (byte)Reader["DefaultValidityLength"];
                    ClassFees = (decimal)Reader["ClassFees"];
                    Reader.Close();
                }
            }
            catch (Exception) { isFound = false; }
            finally { Connection.Close(); }

            return isFound;
        }
        public static bool GetLicenseClassInfoByClassName(ref int LicenseClassID, string ClassName,
            ref string ClassDescription, ref byte MinimumAllowedAge, ref byte DefaultValidityLength,
            ref decimal ClassFees)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "SELECT * FROM LicenseClasses WHERE ClassName = @ClassName";
            SqlCommand cmd = new SqlCommand(Query, Connection);
            cmd.Parameters.AddWithValue("@ClassName", ClassName);

            try
            {
                Connection.Open();
                SqlDataReader Reader = cmd.ExecuteReader();
                if (Reader.Read())
                {
                    isFound = true;
                    LicenseClassID = (int)Reader["LicenseClassID"];
                    ClassDescription = (string)Reader["ClassDescription"];
                    MinimumAllowedAge = (byte)Reader["MinimumAllowedAge"];
                    DefaultValidityLength = (byte)Reader["DefaultValidityLength"];
                    ClassFees = (decimal)Reader["ClassFees"];
                    Reader.Close();
                }
            }
            catch (Exception) { isFound = false; }
            finally { Connection.Close(); }

            return isFound;
        }
        public static int AddNewLicenseClass(string ClassName, string ClassDescription,
            byte MinimumAllowedAge, byte DefaultValidityLength, decimal ClassFees) 
        {
            int LicenseClassID = -1;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = @"INSERT INTO [dbo].[LicenseClasses]
           ([ClassName]
           ,[ClassDescription]
           ,[MinimumAllowedAge]
           ,[DefaultValidityLength]
           ,[ClassFees])
     VALUES
           (@ClassName
           ,@ClassDescription
           ,@MinimumAllowedAge
           ,@DefaultValidityLength
           ,@ClassFees);
     SELECT SCOPE_IDENTITY();";
            SqlCommand cmd = new SqlCommand(Query, Connection);

            cmd.Parameters.AddWithValue("@ClassDescription", ClassDescription);
            cmd.Parameters.AddWithValue("@ClassName", ClassName);
            cmd.Parameters.AddWithValue("@MinimumAllowedAge", MinimumAllowedAge);
            cmd.Parameters.AddWithValue("@DefaultValidityLength", DefaultValidityLength);
            cmd.Parameters.AddWithValue("@ClassFees", ClassFees);

            try
            {
                Connection.Open();
                cmd.ExecuteNonQuery();
                object result = cmd.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int InsertedId))
                    LicenseClassID = InsertedId;
            }
            catch (Exception) { }
            finally { Connection.Close(); }

            return LicenseClassID;
        }
        public static bool UpdateLicenseClass(int LicenseClassID, string ClassName,
            string ClassDescription,byte MinimumAllowedAge, byte DefaultValidityLength,
            decimal ClassFees)
        {
            int RawsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = @"UPDATE [dbo].[People]
                        SET [ClassDescription]  = @ClassDescription
                           ,[ClassName]  = @ClassName
                           ,[MinimumAllowedAge]  = @MinimumAllowedAge
                           ,[DefaultValidityLength]  = @DefaultValidityLength
                           ,[ClassFees]  = @ClassFees
                        WHERE LicenseClassID = @LicenseClassID;";
            SqlCommand cmd = new SqlCommand(Query, Connection);

            cmd.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
            cmd.Parameters.AddWithValue("@ClassName", ClassName);
            cmd.Parameters.AddWithValue("@ClassDescription", ClassDescription);
            cmd.Parameters.AddWithValue("@MinimumAllowedAge", MinimumAllowedAge);
            cmd.Parameters.AddWithValue("@DefaultValidityLength", DefaultValidityLength);
            cmd.Parameters.AddWithValue("@ClassFees", ClassFees);

            try
            {
                Connection.Open();
                RawsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception) { }
            finally { Connection.Close(); }

            return RawsAffected > 0;
        }
        public static bool DeleteLicenseClass(int LicenseClassID)
        {
            int RawsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "DELETE FROM [dbo].[LicenseClasses] WHERE LicenseClassID = @LicenseClassID;";
            SqlCommand cmd = new SqlCommand(Query, Connection);
            cmd.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

            try
            {
                Connection.Open();
                RawsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception) { }
            finally { Connection.Close(); }

            return RawsAffected > 0;
        }
        public static DataTable GetAllLicenseClasses()
        {
            DataTable result = new DataTable();
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "SELECT * FROM LicenseClasses order by LicenseClassID";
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
        public static bool IsLicenseClassExist(int LicenseClassID)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "SELECT Found = 1 FROM LicenseClasses WHERE LicenseClassID = @LicenseClassID";
            SqlCommand cmd = new SqlCommand(Query, Connection);
            cmd.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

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

    }
}
