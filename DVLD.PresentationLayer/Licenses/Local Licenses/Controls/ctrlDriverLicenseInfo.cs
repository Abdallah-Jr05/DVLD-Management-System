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

namespace DVLD.PresentationLayer.Controls
{
    public partial class ctrlDriverLicenseInfo : UserControl
    {
        private clsLicense _License = new clsLicense();
        private int _LicenseID = -1;
        public clsLicense SelectedLicenseInfo { get { return _License; } }
        public int LicenseID { get{ return _LicenseID; } }
        private void _LoadPersonImage()
        {
            if (_License.DriverInfo.PersonInfo.Gender == 0)
                pbPersonImage.Image = Resources.Male;
            else
                pbPersonImage.Image = Resources.Female;

            string ImagePath = _License.DriverInfo.PersonInfo.ImagePath;

            if (ImagePath != "")
                if (File.Exists(ImagePath))
                    pbPersonImage.Load(ImagePath);
                else
                    MessageBox.Show("Could not find this image: = " + ImagePath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        public void LoadDriverLicense(int ID)
        {
            if (clsLicense.IsLicenseExist(ID))
            {
                _License = clsLicense.Find(ID);
                _LicenseID = ID;
                lblLicenseID.Text = _License.LicenseID.ToString();
                lblIssueDate.Text = _License.IssueDate.ToString("dd/MM/yyyy");
                lblExpirationDate.Text = _License.ExpirationDate.ToString("dd/MM/yyyy");
                lblNotes.Text = _License.Notes == ""?"No Notes":_License.Notes.ToString();
                lblIsActive.Text = _License.IsActive? "Yes" : "No";
                lblDriverID.Text = _License.DriverID.ToString();
                lblIssueReason.Text = _License.IssueReason.ToString();
                lblName.Text = _License.DriverInfo.PersonInfo.FullName();
                lblNationalNo.Text = _License.DriverInfo.PersonInfo.NationalNo;
                lblGender.Text = _License.DriverInfo.PersonInfo.Gender == 1 ? "Female" : "Male";
                lblDateOfBirth.Text = _License.DriverInfo.PersonInfo.DateOfBirth.ToString("dd/MM/yyyy");
                lblIssueReason.Text = _License.IssueReasonText;
                lblClass.Text =_License.LicenseClassInfo.ClassName;
                lblIsDetained.Text = _License.IsDetained ? "Yes" : "No";
                _LoadPersonImage();
            }
            else
                MessageBox.Show($"There is No License with ID = {ID}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        public ctrlDriverLicenseInfo()
        {
            InitializeComponent();
        }

        
    }
}
