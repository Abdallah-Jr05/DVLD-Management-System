using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLD.DataAccessLayer
{
    public class clsCountryData
    {
        public static bool GetCountryById(int CountryID, ref string countryName)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = "SELECT * FROM Countries WHERE CountryID = @CountryID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@CountryID", CountryID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;
                    countryName = (string)reader["CountryName"];
                }

                reader.Close();
            }
            catch (Exception) { }
            finally{connection.Close();}

            return isFound;
        }
        public static bool GetCountryByName(string CountryName, ref int CountryID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = "SELECT * FROM Countries WHERE CountryName = @CountryName";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@CountryName", CountryName);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;
                    CountryID = (int)reader["CountryID"];
                }

                reader.Close();
            }
            catch (Exception){ }
            finally{connection.Close();}

            return isFound;
        }
        public static DataTable GetAllCountries()
        {
            DataTable result = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "SELECT * FROM Countries order by CountryName";
            SqlCommand command = new SqlCommand(Query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                    result.Load(reader);

                reader.Close();
            }
            catch (Exception) { }
            finally { connection.Close(); }

            return result;
        }
        //public static int AddNewCountry(string countryName)
        //{
        //    int CountryID = -1;
        //    SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
        //    string Query = @"INSERT INTO Countries(CountryName,)
        //                 VALUES(@CountryName);
        //                 SELECT SCOPE_IDENTITY();";

        //    SqlCommand command = new SqlCommand(Query, connection);
        //    command.Parameters.AddWithValue("@CountryName", countryName);

        //    try
        //    {
        //        connection.Open();

        //        object result = command.ExecuteScalar();

        //        if (result != null && int.TryParse(result.ToString(), out int InsertedId))
        //            CountryID = InsertedId;
        //    }
        //    catch (Exception) { }
        //    finally { connection.Close(); }

        //    return CountryID;
        //}
        //public static bool UpdateCountry(int CountryID, string countryName)
        //{
        //    int RawsAffected = 0;
        //    SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
        //    string Query = @"UPDATE [dbo].[Countries]
        //                SET [CountryName] = @CountryName,
        //                WHERE CountryID = @CountryID";

        //    SqlCommand command = new SqlCommand(Query, connection);

        //    command.Parameters.AddWithValue("@CountryName", countryName);
        //    command.Parameters.AddWithValue("@CountryID", CountryID);

        //    try
        //    {
        //        connection.Open();
        //        RawsAffected = command.ExecuteNonQuery();
        //    }
        //    catch (Exception) { }
        //    finally { connection.Close(); }

        //    return RawsAffected > 0;
        //}
        //public static bool DeleteCountry(int CountryID)
        //{
        //    int RawsAffected = 0;
        //    SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
        //    string Query = @"DELETE Countries
        //                WHERE CountryID = @CountryID;";
        //    SqlCommand command = new SqlCommand(Query, connection);
        //    command.Parameters.AddWithValue("@CountryID", CountryID);

        //    try
        //    {
        //        connection.Open();
        //        RawsAffected = command.ExecuteNonQuery();
        //    }
        //    catch (Exception) { }
        //    finally { connection.Close(); }

        //    return RawsAffected > 0;
        //}
        //public static bool IsCountryExist(int CountryID)
        //{
        //    bool isFound = false;

        //    SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
        //    string Query = "SELECT Found=1 FROM Countries WHERE CountryID = @CountryID";
        //    SqlCommand command = new SqlCommand(Query, connection);
        //    command.Parameters.AddWithValue("@CountryID", CountryID);

        //    try
        //    {
        //        connection.Open();
        //        SqlDataReader reader = command.ExecuteReader();
        //        isFound = reader.HasRows;
        //        reader.Close();
        //    }
        //    catch (Exception) { }
        //    finally { connection.Close(); }

        //    return isFound;
        //}
        //public static bool IsCountryExist(string CountryName)
        //{
        //    bool isFound = false;

        //    SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
        //    string Query = "SELECT Found=1 FROM Countries WHERE CountryName = @CountryName";
        //    SqlCommand command = new SqlCommand(Query, connection);
        //    command.Parameters.AddWithValue("@CountryName", CountryName);

        //    try
        //    {
        //        connection.Open();
        //        SqlDataReader reader = command.ExecuteReader();
        //        isFound = reader.HasRows;
        //        reader.Close();
        //    }
        //    catch (Exception) { }
        //    finally { connection.Close(); }

        //    return isFound;
        //}
    }


}
