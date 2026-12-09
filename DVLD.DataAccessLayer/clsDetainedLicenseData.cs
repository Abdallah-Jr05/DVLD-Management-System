using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;

namespace DVLD.DataAccessLayer
{
    public class clsDetainedLicenseData
    {
        public static bool GetDetainedLicensInfoByID(int DetainedID, ref int LicenseID, 
            ref DateTime DetainDate, ref decimal FineFees, ref int CreatedByUserID,
            ref bool IsReleased, ref DateTime ReleaseDate, ref int ReleasedByUserID, 
            ref int ReleaseApplicationID)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "SELECT * FROM DetainedLicenses WHERE DetainedLicensID = @DetainedLicensID";
            SqlCommand cmd = new SqlCommand(Query, Connection);
            cmd.Parameters.AddWithValue("@DetainedLicensID", DetainedID);

            try
            {
                Connection.Open();
                SqlDataReader Reader = cmd.ExecuteReader();
                if (Reader.Read())
                {
                    isFound = true;
                    LicenseID = (int)Reader["LicenseID"];
                    DetainDate = (DateTime)Reader["DetainDate"];
                    FineFees = (decimal)Reader["FineFees"];
                    CreatedByUserID = (int)Reader["CreatedByUserID"];
                    IsReleased = (bool)Reader["IsReleased"];
                    ReleaseDate = (DateTime)Reader["ReleaseDate"];
                    ReleasedByUserID = (int)Reader["ReleasedByUserID"];
                    ReleaseApplicationID = (int)Reader["ReleaseApplicationID"];

                    Reader.Close();
                }
            }
            catch (Exception) { isFound = false; }
            finally { Connection.Close(); }

            return isFound;
        }
        public static bool GetDetainedLicensInfoByLicenseID(ref int DetainedID, int LicenseID,
            ref DateTime DetainDate, ref decimal FineFees, ref int CreatedByUserID,
            ref bool IsReleased, ref DateTime ?ReleaseDate, ref int ReleasedByUserID,
            ref int ReleaseApplicationID)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = @"SELECT top 1 * FROM DetainedLicenses WHERE
                            LicenseID = @LicenseID
                            order by DetainID desc;";
            SqlCommand cmd = new SqlCommand(Query, Connection);
            cmd.Parameters.AddWithValue("@LicenseID", LicenseID);

            try
            {
                Connection.Open();
                SqlDataReader Reader = cmd.ExecuteReader();
                if (Reader.Read())
                {
                    isFound = true;
                    DetainedID = (int)Reader["DetainID"];
                    DetainDate = (DateTime)Reader["DetainDate"];
                    FineFees = (decimal)Reader["FineFees"];
                    CreatedByUserID = (int)Reader["CreatedByUserID"];
                    IsReleased = (bool)Reader["IsReleased"];
                    if(Reader["ReleaseDate"] == DBNull.Value)
                        ReleaseDate = null;
                    else
                        ReleaseDate = (DateTime)Reader["ReleaseDate"];
                    if (Reader["ReleasedByUserID"] == DBNull.Value)
                        ReleasedByUserID = -1;
                    else
                        ReleasedByUserID = (int)Reader["ReleasedByUserID"];
                    if (Reader["ReleaseApplicationID"] == DBNull.Value)
                        ReleaseApplicationID = -1;
                    else
                        ReleaseApplicationID = (int)Reader["ReleaseApplicationID"];

                    Reader.Close();
                }
            }
            catch (Exception) { isFound = false; }
            finally { Connection.Close(); }

            return isFound;
        }
        public static int AddNewDetainedLicens(int LicenseID,DateTime DetainDate,
            decimal FineFees, int CreatedByUserID, bool IsReleased, DateTime? ReleaseDate,
            int ReleasedByUserID, int ReleaseApplicationID)
        {
            int DetainedLicensID = -1;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = @"INSERT INTO [dbo].[DetainedLicenses]
           ([LicenseID]
           ,[DetainDate]
           ,[FineFees]
           ,[CreatedByUserID]
           ,[IsReleased]
           ,[ReleaseDate]
           ,[ReleasedByUserID]
           ,[ReleaseApplicationID])
     VALUES
           (@LicenseID
           ,@DetainDate
           ,@FineFees
           ,@CreatedByUserID
           ,@IsReleased
           ,@ReleaseDate
           ,@ReleasedByUserID
           ,@ReleaseApplicationID);
        SELECT SCOPE_IDENTITY();";
            SqlCommand cmd = new SqlCommand(Query, Connection);

            cmd.Parameters.AddWithValue("@LicenseID", LicenseID);
            cmd.Parameters.AddWithValue("@DetainDate", DetainDate);
            cmd.Parameters.AddWithValue("@FineFees", FineFees);
            cmd.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            cmd.Parameters.AddWithValue("@IsReleased", IsReleased);
            if (ReleaseDate == null)
                cmd.Parameters.AddWithValue("@ReleaseDate", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@ReleaseDate", ReleaseDate);
            if (ReleasedByUserID == -1)
                cmd.Parameters.AddWithValue("@ReleasedByUserID", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@ReleasedByUserID", ReleasedByUserID);
            if (ReleaseApplicationID == -1)
                cmd.Parameters.AddWithValue("@ReleaseApplicationID", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@ReleaseApplicationID", ReleaseApplicationID);

            try
            {
                Connection.Open();
                
                object result = cmd.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int InsertedId))
                    DetainedLicensID = InsertedId;
            }
            catch (Exception) { }
            finally { Connection.Close(); }

            return DetainedLicensID;
        }
        public static bool UpdateDetainedLicens(int DetainedID, int LicenseID,
            DateTime DetainDate, decimal FineFees, int CreatedByUserID, bool IsReleased,
            DateTime? ReleaseDate, int ReleasedByUserID, int ReleaseApplicationID)
        {
            int RawsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = @"UPDATE [dbo].[DetainedLicenses]
                       SET [LicenseID] = @LicenseID
                          ,[DetainDate] = @DetainDate
                          ,[FineFees] = @FineFees]
                          ,[CreatedByUserID] = @CreatedByUserID 
                          ,[IsReleased] = @IsReleased
                          ,[ReleaseDate] = @ReleaseDate
                          ,[ReleasedByUserID] = @ReleasedByUserID
                          ,[ReleaseApplicationID] = @ReleaseApplicationID
                        WHERE [DetainID] = @DetainedLicensID";
            SqlCommand cmd = new SqlCommand(Query, Connection);

            cmd.Parameters.AddWithValue("@DetainedLicensID", DetainedID);
            cmd.Parameters.AddWithValue("@LicenseID", LicenseID);
            cmd.Parameters.AddWithValue("@DetainDate", DetainDate);
            cmd.Parameters.AddWithValue("@FineFees", FineFees);
            cmd.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            if(IsReleased)
                cmd.Parameters.AddWithValue("@IsReleased", 1);
            else
                cmd.Parameters.AddWithValue("@IsReleased", 0);
            if (ReleaseDate == null)
                cmd.Parameters.AddWithValue("@ReleaseDate", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@ReleaseDate", ReleaseDate);
            if(ReleasedByUserID == -1)
                cmd.Parameters.AddWithValue("@ReleasedByUserID", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@ReleasedByUserID", ReleasedByUserID);
            if(ReleaseApplicationID == -1)
                cmd.Parameters.AddWithValue("@ReleaseApplicationID", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@ReleaseApplicationID", ReleaseApplicationID);
            try
                {
                    Connection.Open();
                    RawsAffected = cmd.ExecuteNonQuery();
                }
                catch (Exception) { }
                finally { Connection.Close(); }

            return RawsAffected > 0;
        }
        public static bool DeleteDetainedLicens(int DetainedLicensID)
        {
            int RawsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "DELETE FROM [dbo].[DetainedLicenses] WHERE DetainedLicensID = @DetainedLicensID;";
            SqlCommand cmd = new SqlCommand(Query, Connection);

            cmd.Parameters.AddWithValue("@DetainedLicensID", DetainedLicensID);

            try
            {
                Connection.Open();
                RawsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception) { }
            finally { Connection.Close(); }

            return RawsAffected > 0;
        }
        public static DataTable GetAllDetainedLicenses()
        {
            DataTable result = new DataTable();
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "select * from detainedLicenses_View order by IsReleased ,DetainID";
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
        public static bool IsDetainedLicensExist(int DetainedLicensID)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "SELECT Found = 1 FROM DetainedLicenses WHERE DetainedLicensID = @DetainedLicensID";
            SqlCommand cmd = new SqlCommand(Query, Connection);
            cmd.Parameters.AddWithValue("@DetainedLicensID", DetainedLicensID);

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

        public static bool ReleaseDetainedLicense(int DetainID,
                 int ReleasedByUserID, int ReleaseApplicationID)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"UPDATE dbo.DetainedLicenses
                              SET IsReleased = 1, 
                              ReleaseDate = @ReleaseDate, 
                              ReleaseApplicationID = @ReleaseApplicationID   
                              WHERE DetainID=@DetainID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@DetainID", DetainID);
            command.Parameters.AddWithValue("@ReleasedByUserID", ReleasedByUserID);
            command.Parameters.AddWithValue("@ReleaseApplicationID", ReleaseApplicationID);
            command.Parameters.AddWithValue("@ReleaseDate", DateTime.Now);
            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception) { return false; }
            finally{connection.Close();}

            return (rowsAffected > 0);
        }

        public static bool IsLicenseDetained(int LicenseID)
        {
            bool IsDetained = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"select IsDetained=1 
                            from detainedLicenses 
                            where 
                            LicenseID=@LicenseID 
                            and IsReleased=0;";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LicenseID", LicenseID);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null)
                    IsDetained = Convert.ToBoolean(result);
            }
            catch (Exception) { }
            finally{connection.Close();}

            return IsDetained;        
        }
    }
}
