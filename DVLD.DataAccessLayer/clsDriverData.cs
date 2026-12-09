using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLD.DataAccessLayer
{
    public class clsDriverData
    {
        public static bool GetDriverInfoByDriverID(int DriverID, ref int PersonID, ref int CreatedByUserID,
            ref DateTime CreatedDate)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "SELECT * FROM Drivers WHERE DriverID = @DriverID";
            SqlCommand cmd = new SqlCommand(Query, Connection);
            cmd.Parameters.AddWithValue("@DriverID", DriverID);

            try
            {
                Connection.Open();
                SqlDataReader Reader = cmd.ExecuteReader();
                if (Reader.Read())
                {
                    isFound = true;
                    PersonID = (int)Reader["PersonID"];
                    CreatedByUserID = (int)Reader["CreatedByUserID"];
                    CreatedDate = (DateTime)Reader["CreatedDate"];
                    Reader.Close();
                }
            }
            catch (Exception) { }
            finally { Connection.Close(); }

            return isFound;
        }
        public static bool GetDriverInfoByPersonID(ref int DriverID,int PersonID, ref int CreatedByUserID,
           ref DateTime CreatedDate)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "SELECT * FROM Drivers WHERE PersonID = @PersonID";
            SqlCommand cmd = new SqlCommand(Query, Connection);
            cmd.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                Connection.Open();
                SqlDataReader Reader = cmd.ExecuteReader();
                if (Reader.Read())
                {
                    isFound = true;
                    DriverID = (int)Reader["DriverID"];
                    CreatedByUserID = (int)Reader["CreatedByUserID"];
                    CreatedDate = (DateTime)Reader["CreatedDate"];
                    Reader.Close();
                }
            }
            catch (Exception) { isFound = false; }
            finally { Connection.Close(); }

            return isFound;
        }
        public static int AddNewDriver(int PersonID, int CreatedByUserID)
        {
            int DriverID = -1;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = @"INSERT INTO [dbo].[Drivers]
           ([PersonID]
           ,[CreatedByUserID]
           ,[CreatedDate])
     VALUES
           (@PersonID
           ,@CreatedByUserID
           ,@CreatedDate);
     SELECT SCOPE_IDENTITY();";
            SqlCommand cmd = new SqlCommand(Query, Connection);

            cmd.Parameters.AddWithValue("@PersonID", PersonID);
            cmd.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            cmd.Parameters.AddWithValue("@CreatedDate", DateTime.Now);

            try
            {
                Connection.Open();
                cmd.ExecuteNonQuery();
                object result = cmd.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int InsertedId))
                    DriverID = InsertedId;
            }
            catch (Exception) { }
            finally { Connection.Close(); }

            return DriverID;
        }
        public static bool UpdateDriver(int DriverID, int PersonID, int CreatedByUserID)
        {
            int RawsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = @"UPDATE [dbo].[Drivers]
                        SET [PersonID]  = @PersonID
                           ,[CreatedByUserID]  = @CreatedByUserID
                           ,[CreatedDate]  = @CreatedDate
                        WHERE DriverID = @DriverID;";
            SqlCommand cmd = new SqlCommand(Query, Connection);

            cmd.Parameters.AddWithValue("@DriverID", DriverID);
            cmd.Parameters.AddWithValue("@PersonID", PersonID);
            cmd.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            cmd.Parameters.AddWithValue("@CreatedDate", DateTime.Now);

            try
            {
                Connection.Open();
                RawsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception) { }
            finally { Connection.Close(); }

            return RawsAffected > 0;
        }
        public static bool DeleteDriver(int DriverID)
        {
            int RawsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "DELETE FROM [dbo].[Drivers] WHERE DriverID = @DriverID;";
            SqlCommand cmd = new SqlCommand(Query, Connection);
            cmd.Parameters.AddWithValue("@DriverID", DriverID);

            try
            {
                Connection.Open();
                RawsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception) { }
            finally { Connection.Close(); }

            return RawsAffected > 0;
        }
        public static DataTable GetAllDrivers()
        {
            DataTable result = new DataTable();
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "SELECT * FROM Drivers_View order by FullName";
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
        public static bool IsDriverExist(int DriverID)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "SELECT Found = 1 FROM Drivers WHERE DriverID = @DriverID";
            SqlCommand cmd = new SqlCommand(Query, Connection);
            cmd.Parameters.AddWithValue("@DriverID", DriverID);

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
