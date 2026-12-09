using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD.BusinessLayer;
using DVLD.PresentationLayer.Properties;

namespace DVLD.PresentationLayer.Licenses.International_Licenses
{
    public partial class ctrlInternationalLicenseInfo : UserControl
    {
        private clsInternationalLicense _InternatonalLicense = new clsInternationalLicense();
        private int _InternationalLicenseID = -1;
        public int InternationalLicenseID { get { return _InternationalLicenseID; } }
        private void _LoadPersonImage()
        {
            if (_InternatonalLicense.DriverInfo.PersonInfo.Gender == 0)
                pbPersonImage.Image = Resources.Male;
            else
                pbPersonImage.Image = Resources.Female;

            string ImagePath = _InternatonalLicense.DriverInfo.PersonInfo.ImagePath;

            if (ImagePath != "")
                if (File.Exists(ImagePath))
                    pbPersonImage.Load(ImagePath);
                else
                    MessageBox.Show("Could not find this image: = " + ImagePath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        public void LoadDriverLicense(int ID)
        {
            if (clsInternationalLicense.IsInternationalLicenseExist(ID))
            {
                _InternatonalLicense = clsInternationalLicense.Find(ID);
                _InternationalLicenseID = ID;
                lblLicenseID.Text = _InternatonalLicense.IssuedUsingLocalLicenseID.ToString();  
                lblAppID.Text = _InternatonalLicense.ApplicationID.ToString();
                lblIsActive.Text = _InternatonalLicense.IsActive.ToString();
                lblInternationalLicenseID.Text = _InternatonalLicense.InternationalLicenseID.ToString();
                lblName.Text = _InternatonalLicense.DriverInfo.PersonInfo.FullName();
                lblNationalNo.Text = _InternatonalLicense.DriverInfo.PersonInfo.NationalNo;
                lblGender.Text = _InternatonalLicense.DriverInfo.PersonInfo.Gender == 1 ? "Female" : "Male";
                lblDateOfBirth.Text = _InternatonalLicense.DriverInfo.PersonInfo.DateOfBirth.ToString("dd/MM/yyyy");
                
                lblDriverID.Text = _InternatonalLicense.DriverID.ToString();
                lblIssueDate.Text = _InternatonalLicense.IssueDate.ToString("dd/MM/yyyy");
                lblExpirationDate.Text = _InternatonalLicense.ExpirationDate.ToString("dd/MM/yyyy");
                
                _LoadPersonImage();
            }
            else
                MessageBox.Show($"There is No License with ID = {ID}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        public ctrlInternationalLicenseInfo()
        {
            InitializeComponent();
        }
    }
}
