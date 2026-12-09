using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD.BusinessLayer;
using Microsoft.Win32;
using System.Security.Cryptography;
using static System.Net.WebRequestMethods;

namespace DVLD.PresentationLayer.Global_Classes
{
    internal class clsGlobal
    {
        public enum LogType { info = 1, Warning = 2, Error = 3 }

        public static string AppSourceName = "DVLD";
        public static clsUser CurrentUser;
        public static bool RememberUsername(string Username)
        {

            //try
            //{
            //    //this will get the current project directory folder.
            //    string currentDirectory = System.IO.Directory.GetCurrentDirectory();


            //    // Define the path to the text file where you want to save the data
            //    string filePath = currentDirectory + "\\data.txt";

            //    //incase the username is empty, delete the file
            //    if (Username == "" && File.Exists(filePath))
            //    {
            //        File.Delete(filePath);
            //        return true;

            //    }

            //    // concatonate username and passwrod withe seperator.
            //    string dataToSave = Username + "#//#" + Password;

            //    // Create a StreamWriter to write to the file
            //    using (StreamWriter writer = new StreamWriter(filePath))
            //    {
            //        // Write the data to the file
            //        writer.WriteLine(dataToSave);

            //        return true;
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show($"An error occurred: {ex.Message}");
            //    return false;
            //}
            try
            {
                string filePath = @"HKEY_CURRENT_USER\Software\DVLDCredential";
                // concatonate username and passwrod withe seperator.
                string dataToSave = Username;

                Registry.SetValue(filePath, "DVLDCredential", dataToSave, RegistryValueKind.String);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;
            }
        }
        public static bool GetStoredCredential(ref string Username)
        {
            ////this will get the stored username and password and will return true if found and false if not found.
            //try
            //{
            //    //gets the current project's directory
            //    string currentDirectory = System.IO.Directory.GetCurrentDirectory();

            //    // Path for the file that contains the credential.
            //    string filePath = currentDirectory + "\\data.txt";

            //    // Check if the file exists before attempting to read it
            //    if (File.Exists(filePath))
            //    {
            //        // Create a StreamReader to read from the file
            //        using (StreamReader reader = new StreamReader(filePath))
            //        {
            //            // Read data line by line until the end of the file
            //            string line;
            //            while ((line = reader.ReadLine()) != null)
            //            {
            //                Console.WriteLine(line); // Output each line of data to the console
            //                string[] result = line.Split(new string[] { "#//#" }, StringSplitOptions.None);

            //                Username = result[0];
            //                Password = result[1];
            //            }
            //            return true;
            //        }
            //    }
            //    else
            //    {
            //        return false;
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show($"An error occurred: {ex.Message}");
            //    return false;
            //}
            try
            {
                string filePath = @"HKEY_CURRENT_USER\Software\DVLDCredential";
                string Value = Registry.GetValue(filePath, "DVLDCredential", null) as string;
                if (Value != null)
                {
                    Username = Value.Trim();
                    return true;
                }
                else
                    return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;
            }
        }
        public static bool CreateEntryFirstTime()
        {
            if (!EventLog.SourceExists(AppSourceName))
            {
                EventLog.CreateEventSource(AppSourceName, "Application");
                return true;
            }
            return false;
        }
        public static bool WriteNewLogEvent(string Data, LogType logType)
        {
            switch(logType)
            {  
                case LogType.Error:
                    EventLog.WriteEntry(AppSourceName, Data, EventLogEntryType.Error);
                    return true;
                case LogType.Warning:
                    EventLog.WriteEntry(AppSourceName, Data, EventLogEntryType.Warning);
                    return true;
                case LogType.info:
                    EventLog.WriteEntry(AppSourceName, Data, EventLogEntryType.Information);
                    return true;
                default:
                    return false;
            }
        }
        public static string ComputeHash(string input)
        {
            //SHA is Secutred Hash Algorithm.
            // Create an instance of the SHA-256 algorithm
            using (SHA256 sha256 = SHA256.Create())
            {
                // Compute the hash value from the UTF-8 encoded input string
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));

                // Convert the byte array to a lowercase hexadecimal string
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }
    }
}
