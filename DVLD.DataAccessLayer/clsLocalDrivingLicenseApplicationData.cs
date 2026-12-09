using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace DVLD.DataAccessLayer
{
    public class clsLocalDrivingLicenseApplicationData
    {
        public static bool GetLocalDrivingLicenseApplicationInfoByID(int LocalDrivingLicenseApplicationID,
            ref int ApplicationID, ref int LicenseClassID)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "SELECT * FROM LocalDrivingLicenseApplications WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID";
            SqlCommand cmd = new SqlCommand(Query, Connection);
            cmd.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

            try
            {
                Connection.Open();
                SqlDataReader Reader = cmd.ExecuteReader();
                if (Reader.Read())
                {
                    isFound = true;
                    ApplicationID = (int)Reader["ApplicationID"];
                    LicenseClassID = (int)Reader["LicenseClassID"];

                    Reader.Close();
                }
            }
            catch (Exception) { isFound = false; }
            finally { Connection.Close(); }

            return isFound;
        }
        public static bool GetLocalDrivingLicenseApplicationInfoByApplicationID(ref int LocalDrivingLicenseApplicationID,
            int ApplicationID, ref int LicenseClassID)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "SELECT * FROM LocalDrivingLicenseApplications WHERE ApplicationID = @ApplicationID";
            SqlCommand cmd = new SqlCommand(Query, Connection);
            cmd.Parameters.AddWithValue("@ApplicationID", ApplicationID);

            try
            {
                Connection.Open();
                SqlDataReader Reader = cmd.ExecuteReader();
                if (Reader.Read())
                {
                    isFound = true;
                    LocalDrivingLicenseApplicationID = (int)Reader["LocalDrivingLicenseApplicationID"];
                    LicenseClassID = (int)Reader["LicenseClassID"];

                    Reader.Close();
                }
            }
            catch (Exception) { isFound = false; }
            finally { Connection.Close(); }

            return isFound;
        }
        public static int AddNewLocalDrivingLicenseApplication(int ApplicationID, int LicenseClassID)
        {
            int LocalDrivingLicenseApplicationID = -1;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = @"INSERT INTO [dbo].[LocalDrivingLicenseApplications]
                           ([ApplicationID]
                           ,[LicenseClassID])
                        VALUES
                           (@ApplicationID
                           ,@LicenseClassID);
                        SELECT SCOPE_IDENTITY();";
            SqlCommand cmd = new SqlCommand(Query, Connection);

            cmd.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            cmd.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

            try
            {
                Connection.Open();
                
                object result = cmd.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int InsertedId))
                    LocalDrivingLicenseApplicationID = InsertedId;
            }
            catch (Exception) { }
            finally { Connection.Close(); }

            return LocalDrivingLicenseApplicationID;
        }
        public static bool UpdateLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID,
            int ApplicationID, int LicenseClassID)
        {
            int RawsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = @"UPDATE [dbo].[LocalDrivingLicenseApplications]
                       SET [ApplicationID] = @ApplicationID
                          ,[LicenseClassID] = @LicenseClassID
                     WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID;";
            SqlCommand cmd = new SqlCommand(Query, Connection);

            cmd.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            cmd.Parameters.AddWithValue("@ApplicationID", ApplicationID);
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
        public static bool DeleteLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID)
        {
            int RawsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "DELETE FROM [dbo].[LocalDrivingLicenseApplications] WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID;";
            SqlCommand cmd = new SqlCommand(Query, Connection);

            cmd.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

            try
            {
                Connection.Open();
                RawsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception) { }
            finally { Connection.Close(); }

            return RawsAffected > 0;
        }
        public static DataTable GetAllLocalDrivingLicenseApplications()
        {
            DataTable result = new DataTable();
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = @"SELECT *
                              FROM LocalDrivingLicenseApplications_View
                              order by ApplicationDate Desc";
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
        public static bool IsLocalDrivingLicenseApplicationExist(int LocalDrivingLicenseApplicationID)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "SELECT Found = 1 FROM LocalDrivingLicenseApplications WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID";
            SqlCommand cmd = new SqlCommand(Query, Connection);
            cmd.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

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
        public static bool DoesPassTestType(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            bool Result = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @" SELECT top 1 TestResult
                            FROM LocalDrivingLicenseApplications INNER JOIN
                                 TestAppointments ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID INNER JOIN
                                 Tests ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID
                            WHERE
                            (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID) 
                            AND(TestAppointments.TestTypeID = @TestTypeID)
                            ORDER BY TestAppointments.TestAppointmentID desc";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && bool.TryParse(result.ToString(), out bool returnedResult))
                    Result = returnedResult;
            }
            catch (Exception){ }
            finally{connection.Close();}

            return Result;

        }
        public static bool DoesAttendTestType(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @" SELECT top 1 Found=1
                            FROM LocalDrivingLicenseApplications INNER JOIN
                                 TestAppointments ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID INNER JOIN
                                 Tests ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID
                            WHERE
                            (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID) 
                            AND(TestAppointments.TestTypeID = @TestTypeID)
                            ORDER BY TestAppointments.TestAppointmentID desc";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null)
                    IsFound = true;
            }
            catch (Exception){ IsFound = false; }
            finally{connection.Close();}

            return IsFound;

        }
        public static byte TotalTrialsPerTest(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            byte TotalTrialsPerTest = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @" SELECT TotalTrialsPerTest = count(TestID)
                            FROM LocalDrivingLicenseApplications INNER JOIN
                                 TestAppointments ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID INNER JOIN
                                 Tests ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID
                            WHERE
                            (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID) 
                            AND(TestAppointments.TestTypeID = @TestTypeID)
                       ";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && byte.TryParse(result.ToString(), out byte Trials))
                    TotalTrialsPerTest = Trials;
            }
            catch (Exception) { }
            finally{connection.Close();}

            return TotalTrialsPerTest;
        }
        public static bool IsThereAnActiveScheduledTest(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            bool Result = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @" SELECT top 1 Found=1
                            FROM LocalDrivingLicenseApplications INNER JOIN
                                 TestAppointments ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID 
                            WHERE
                            (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID)  
                            AND(TestAppointments.TestTypeID = @TestTypeID) and isLocked=0
                            ORDER BY TestAppointments.TestAppointmentID desc";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null)
                    Result = true;
            }
            catch (Exception) { Result = false; }
            finally { connection.Close(); }

            return Result;
        }

        //public static DataTable GetAllLocalDrivingLicenseApplications(int LicenceID)
        //{
        //    DataTable result = new DataTable();
        //    SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
        //    string Query = @"SELECT top 1 
        //    LDLA.LocalDrivingLicenseApplicationID,
        //    LC.ClassName AS DrivingClass,
        //    P.NationalNo,
        //    A.ApplicationDate,
        //    FullName = 
        //        P.FirstName + ' ' + P.SecondName + ' ' + 
        //        P.ThirdName + ' ' + P.LastName,

        //    PassedTests =
        //        ISNULL(
        //            CASE 
        //                WHEN TT.TestTypeTitle = 'Vision Test' 
        //                     AND T.TestResult = 1 THEN 1
        //                WHEN TT.TestTypeTitle = 'Written (Theory) Test' 
        //                     AND T.TestResult = 1 THEN 2
        //                WHEN TT.TestTypeTitle = 'Practical (Street) Test' 
        //                     AND T.TestResult = 1 THEN 3
        //            END
        //        , 0),

        //    Status =
        //        CASE  
        //            WHEN A.ApplicationStatus = 1 THEN 'new'
        //            WHEN A.ApplicationStatus = 2 THEN 'Canceled'
        //            WHEN A.ApplicationStatus = 3 THEN 'Completed'
        //        END

        //FROM LocalDrivingLicenseApplications LDLA

        //INNER JOIN Applications A
        //    ON LDLA.ApplicationID = A.ApplicationID

        //INNER JOIN LicenseClasses LC
        //    ON LDLA.LicenseClassID = LC.LicenseClassID

        //INNER JOIN People P
        //    ON A.ApplicantPersonID = P.PersonID

        //LEFT JOIN TestAppointments TA
        //    ON TA.LocalDrivingLicenseApplicationID = LDLA.LocalDrivingLicenseApplicationID

        //LEFT JOIN Tests T
        //    ON TA.TestAppointmentID = T.TestAppointmentID

        //LEFT JOIN TestTypes TT
        //    ON TA.TestTypeID = TT.TestTypeID

        //WHERE LDLA.LocalDrivingLicenseApplicationID = @LicenceID
        //order by PassedTests DESC";
        //    SqlCommand cmd = new SqlCommand(Query, Connection);
        //    cmd.Parameters.AddWithValue("@LicenceID", LicenceID);
        //    try
        //    {
        //        Connection.Open();
        //        SqlDataReader reader = cmd.ExecuteReader();

        //        if (reader.HasRows)
        //            result.Load(reader);

        //        reader.Close();
        //    }
        //    catch (Exception) { }
        //    finally { Connection.Close(); }

        //    return result;
        //}
        
        //public static List<int> GetIDOfLocalLicenceByUserID(int UserID)
        //{
        //    List<int> IDList = new List<int>();
        //    DataTable result = new DataTable();
        //    SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
        //    string Query = @"SELECT    LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID
        //FROM         LocalDrivingLicenseApplications INNER JOIN
        //Applications ON LocalDrivingLicenseApplications.ApplicationID = Applications.ApplicationID
        //where Applications.CreatedByUserID = @UserID";
        //    SqlCommand cmd = new SqlCommand(Query, Connection);
        //    cmd.Parameters.AddWithValue("@UserID", UserID);
        //    try
        //    {
        //        Connection.Open();
        //        SqlDataReader reader = cmd.ExecuteReader();

        //        if (reader.HasRows)
        //            result.Load(reader);

        //        reader.Close();
        //    }
        //    catch (Exception) { }
        //    finally { Connection.Close(); }

        //    foreach (DataRow row in result.Rows)
        //    {
        //        IDList.Add(Convert.ToInt32(row[0]));
        //    }
        //    return IDList;
        //}

    }
}
