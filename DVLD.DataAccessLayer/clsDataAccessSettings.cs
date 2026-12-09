using System;

namespace DVLD.DataAccessLayer
{
    public class clsDataAccessSettings
    {
        private const string EnvironmentVariableName =
            "DVLD_CONNECTION_STRING";

        public static string ConnectionString
        {
            get
            {
                string connectionString =
                    Environment.GetEnvironmentVariable(
                        EnvironmentVariableName);

                if (string.IsNullOrWhiteSpace(connectionString))
                {
                    throw new InvalidOperationException(
                        "The database connection string is not configured. " +
                        "Please set the DVLD_CONNECTION_STRING environment variable.");
                }

                return connectionString;
            }
        }
    }
}
