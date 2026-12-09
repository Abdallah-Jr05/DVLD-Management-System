using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLD.DataAccessLayer
{
    public class clsApplicationTypeData
    {
        public static bool GetApplicationTypeInfoByID(int ApplicationTypeID, ref string ApplicationTypeTitle,
            ref decimal ApplicationFees)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "SELECT * FROM ApplicationTypes WHERE ApplicationTypeID = @ApplicationTypeID";
            SqlCommand cmd = new SqlCommand(Query, Connection);
            cmd.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);

            try
            {
                Connection.Open();
                SqlDataReader Reader = cmd.ExecuteReader();
                if (Reader.Read())
                {
                    isFound = true;
                    ApplicationFees = (decimal)(Reader["ApplicationFees"]);
                    ApplicationTypeTitle = (string)Reader["ApplicationTypeTitle"];
                    
                    Reader.Close();
                }
            }
            catch (Exception) { isFound = false; }
            finally { Connection.Close(); }

            return isFound;
        }
        public static int AddNewApplicationType(string ApplicationTypeTitle, decimal ApplicationFees)
        {
            int ApplicationTypeID = -1;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = @"INSERT INTO [dbo].[ApplicationTypes]
           ([ApplicationTypeTitle]
           ,[ApplicationFees])
         VALUES
           (@ApplicationTypeTitle
           ,@ApplicationFees);
        SELECT SCOPE_IDENTITY();";
            SqlCommand cmd = new SqlCommand(Query, Connection);

            cmd.Parameters.AddWithValue("@ApplicationTypeTitle", ApplicationTypeTitle);
            cmd.Parameters.AddWithValue("@ApplicationFees", ApplicationFees);

            try
            {
                Connection.Open();
                cmd.ExecuteNonQuery();
                object result = cmd.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int InsertedId))
                    ApplicationTypeID = InsertedId;
            }
            catch (Exception) { }
            finally { Connection.Close(); }

            return ApplicationTypeID;
        }
        public static bool UpdateApplicationType(int ApplicationTypeID, string ApplicationTypeTitle,
            decimal ApplicationFees)
        {
            int RawsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = @"UPDATE [dbo].[ApplicationTypes]
                        SET [ApplicationTypeTitle]  = @ApplicationTypeTitle
                           ,[ApplicationFees]  = @ApplicationFees
                        WHERE ApplicationTypeID = @ApplicationTypeID;";
            SqlCommand cmd = new SqlCommand(Query, Connection);

            cmd.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
            cmd.Parameters.AddWithValue("@ApplicationTypeTitle", ApplicationTypeTitle);
            cmd.Parameters.AddWithValue("@ApplicationFees", ApplicationFees);
            
            try
            {
                Connection.Open();
                RawsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception) { }
            finally { Connection.Close(); }

            return RawsAffected > 0;
        }
        public static bool DeleteApplicationType(int ApplicationTypeID)
        {
            int RawsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "DELETE FROM [dbo].[ApplicationTypes] WHERE ApplicationTypeID = @ApplicationTypeID;";
            SqlCommand cmd = new SqlCommand(Query, Connection);
            cmd.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);

            try
            {
                Connection.Open();
                RawsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception) { }
            finally { Connection.Close(); }

            return RawsAffected > 0;
        }
        public static DataTable GetAllApplicationTypes()
        {
            DataTable result = new DataTable();
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "SELECT * FROM ApplicationTypes order by ApplicationTypeID";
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
        public static bool IsApplicationTypeExist(int ApplicationTypeID)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "SELECT Found = 1 FROM ApplicationTypes WHERE ApplicationTypeID = @ApplicationTypeID";
            SqlCommand cmd = new SqlCommand(Query, Connection);
            cmd.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);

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
