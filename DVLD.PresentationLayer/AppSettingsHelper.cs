using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace DVLD.PresentationLayer
{
    public class AppSettingsHelper
    {
        public static string LastUsername
        {
            get
            {
                return ConfigurationManager.AppSettings["LastUsername"] ?? "";
            }
            set
            {
                Configuration config =
                    ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

                if (config.AppSettings.Settings["LastUsername"] == null)
                {
                    config.AppSettings.Settings.Add("LastUsername", value);
                }
                else
                {
                    config.AppSettings.Settings["LastUsername"].Value = value;
                }

                config.Save(ConfigurationSaveMode.Modified);
                ConfigurationManager.RefreshSection("appSettings");
            }
        }
    }
}
