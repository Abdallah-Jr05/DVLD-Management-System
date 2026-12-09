using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD.BusinessLayer;

namespace DVLD.PresentationLayer
{
    internal static class Luncher
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmLogin());
            //Application.Run(new frmTest());
            //Application.Run(new frmReleaseLicense(clsUser.Find(1)));
            //Application.Run(new frmDrivers());
            //Application.Run(new frmDashbord());
        }
    }
}
