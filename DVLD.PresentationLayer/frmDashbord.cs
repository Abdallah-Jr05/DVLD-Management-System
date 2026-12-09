using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD.BusinessLayer;
using DVLD.PresentationLayer.Applications.International_License;
using DVLD.PresentationLayer.Global_Classes;
using DVLD.PresentationLayer.Licenses.Detain_License;

namespace DVLD.PresentationLayer
{
    public partial class frmDashbord : Form
    {   
        public frmDashbord()
        {
            InitializeComponent();
        }
        private void frmDashbord_Load(object sender, EventArgs e)
        {
            //clsGlobal.CurrentUser = clsUser.Find(1);
            lblUserName.Text = clsGlobal.CurrentUser.UserName;

            this.Refresh();
        }
        private void logOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void currentUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUserInfo frm = new frmUserInfo(clsGlobal.CurrentUser);
            frm.ShowDialog();
        }
        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChangePassword frm = new frmChangePassword(clsGlobal.CurrentUser);
            frm.ShowDialog();
        }
        private void manageApplicationTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManageAppTypes frmManageAppTypes = new frmManageAppTypes();
            frmManageAppTypes.ShowDialog();
        }
        private void manageTestTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManageTestType frm = new frmManageTestType();
            frm.ShowDialog();
        }
        private void renewDrivingLicenceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRenewLicenseApp frm = new frmRenewLicenseApp(clsGlobal.CurrentUser);
            frm.ShowDialog();
        }
        private void replacementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReplacementForDamagedOrLost frm = new frmReplacementForDamagedOrLost(clsGlobal.CurrentUser);
            frm.ShowDialog();
        }
        private void releaseDetainedDrivingLicenceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReleaseLicense frm = new frmReleaseLicense(clsGlobal.CurrentUser);
            frm.ShowDialog();
        }
        private void retakeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLocalDrivingLicenseApplications frm = new frmLocalDrivingLicenseApplications(clsGlobal.CurrentUser);
            frm.ShowDialog();
        }
        private void localLicenceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmNewLocalLicense frm = new frmNewLocalLicense(new clsLocalDrivingLicenseApplication());
            frm.ShowDialog();
        }
        private void localDrivingLicenceApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLocalDrivingLicenseApplications frm = new frmLocalDrivingLicenseApplications(clsGlobal.CurrentUser);
            frm.ShowDialog();
        }
        private void internationalLicenceApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListInternationalLicenses frm = new frmListInternationalLicenses();
            frm.ShowDialog();
        }
        private void manangeDetainedLicensesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManageDetainedLicenses frm = new frmManageDetainedLicenses();
            frm.ShowDialog();
        }
        private void detainLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDetainLicense frm = new frmDetainLicense(clsGlobal.CurrentUser);
            frm.ShowDialog();
        }
        private void releaseDetainedLicensesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReleaseLicense frm = new frmReleaseLicense(clsGlobal.CurrentUser);
            frm.ShowDialog();
        }
        private void internationalLicenceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmInternationalLicenseApp frm = new frmInternationalLicenseApp(clsGlobal.CurrentUser);
            frm.ShowDialog();
        }
        private void tmsiPeople_Click(object sender, EventArgs e)
        {
            frmPeople frm = new frmPeople();
            frm.ShowDialog();
        }
        private void tmsiDrivers_Click(object sender, EventArgs e)
        {
           frmDrivers frm = new frmDrivers();
            frm.ShowDialog();
        }
        private void tmsiUsers_Click(object sender, EventArgs e)
        {
            frmManageUsers frm = new frmManageUsers();
            frm.ShowDialog();
        }
    }
}
