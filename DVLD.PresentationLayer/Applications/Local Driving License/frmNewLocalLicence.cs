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
using DVLD.PresentationLayer.Global_Classes;

namespace DVLD.PresentationLayer
{
    
    public partial class frmNewLocalLicense : Form
    {
        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;
        private int _LocalDrivingLicenseApplicationID = -1;
        private int _SelectedPersonID = -1;
        private clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;

        private void _FillClassesInComboBox()
        {
            DataTable dt = clsLicenseClass.GetAllLicenseClasses();

            foreach (DataRow Row in dt.Rows)
            {
                cbClasses.Items.Add(Row[1].ToString());
            }
        }
        private void _ResetDefualtValues()
        {
            //this will initialize the reset the defaule values
            _FillClassesInComboBox();
            if (_Mode == enMode.AddNew)
            {
                lblTitle.Text = "New Local Driving License Application";
                this.Text = "New Local Driving License Application";
                _LocalDrivingLicenseApplication = new clsLocalDrivingLicenseApplication();
                ctrlPersonInfoWithFilter1.FilterFocus();
                tpApplicationInfo.Enabled = false;

                cbClasses.SelectedIndex = 2;
                lblFee.Text = clsApplicationType.Find((int)clsApplication.enApplicationType.NewDrivingLicense).ApplicationFees.ToString();
                lblDate.Text = DateTime.Now.ToShortDateString();
                lblCreatedBy.Text = clsGlobal.CurrentUser.UserName;
            }
            else
            {
                lblTitle.Text = "Update Local Driving License Application";
                this.Text = "Update Local Driving License Application";
                tpApplicationInfo.Enabled = true;
                btnSave.Enabled = true;
            }
        }
        private void _LoadData()
        {
            ctrlPersonInfoWithFilter1.FilterEnabled = false;
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseAppID(_LocalDrivingLicenseApplicationID);

            if (_LocalDrivingLicenseApplication == null)
            {
                MessageBox.Show("No Application with ID = " + _LocalDrivingLicenseApplicationID, "Application Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();

                return;
            }
            ctrlPersonInfoWithFilter1.FillPersonInfo(_LocalDrivingLicenseApplication.ApplicantPersonID);
            lblAppID.Text = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
            lblDate.Text = clsFormat.DateToShort(_LocalDrivingLicenseApplication.ApplicationDate);
            cbClasses.SelectedIndex = cbClasses.FindString(clsLicenseClass.Find(_LocalDrivingLicenseApplication.LicenseClassID).ClassName);
            lblFee.Text = _LocalDrivingLicenseApplication.PaidFees.ToString();
            lblCreatedBy.Text = clsUser.Find(_LocalDrivingLicenseApplication.CreatedByUserID).UserName;
        }
        public frmNewLocalLicense(clsLocalDrivingLicenseApplication l)
        {
            InitializeComponent();
            _LocalDrivingLicenseApplication = l;
            _LocalDrivingLicenseApplicationID = l.LocalDrivingLicenseApplicationID;

            if (_LocalDrivingLicenseApplicationID == -1)
                _Mode = enMode.AddNew;
            else
                _Mode = enMode.Update;
        }
        private void btnNext_Click(object sender, EventArgs e)
        {
            if (_Mode == enMode.Update)
            {
                btnSave.Enabled = true;
                tpApplicationInfo.Enabled = true;
                tabControl1.SelectedIndex = 1;
                return;
            }


            //incase of add new mode.
            if (ctrlPersonInfoWithFilter1.PersonID != -1)
            {
                btnSave.Enabled = true;
                tpApplicationInfo.Enabled = true;
                tabControl1.SelectedIndex = 1;
            }
            else
            {
                MessageBox.Show("Please Select a Person", "Select a Person", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ctrlPersonInfoWithFilter1.FilterFocus();
            }

            //if (ctrlPersonInfoWithFilter1.PersonID == 0)
            //{
            //    MessageBox.Show("You should select a person");
            //    return;
            //}
            //tabControl1.SelectedIndex = 1;
            //lblDate.Text = DateTime.Now.ToString("MM/dd/yyyy");
            //lblCreatedBy.Text = _user.UserName;
            //lblFee.Text = "15";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //int ID = clsPerson.CheckClassApplication(ctrlPersonInfoWithFilter1.PersonID, cbClasses.SelectedIndex + 1);
            //if (ID != -1)
            //{
            //    MessageBox.Show($"Choose Another License Class, The Selected Person Already have an " +
            //        $"Active Application For The Selected Class With ID = {ID}","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
            //}
            //_App.ApplicantPersonID = ctrlPersonInfoWithFilter1.PersonID;
            //_App.ApplicationDate = DateTime.Now;
            //_App.ApplicationStatus = 1;
            //_App.ApplicationTypeID = 1;
            //_App.CreatedByUserID = _user.UserID;
            //_App.LastStatusDate = DateTime.Now;
            //_App.PaidFees = clsApplicationType.Find(_App.ApplicationTypeID).ApplicationFees;
            //if (_App.Save())
            //{
            //    MessageBox.Show("Data Saved Successfully..");
            //    clsLocalDrivingLicenseApplication cls = new clsLocalDrivingLicenseApplication();
            //    cls.ApplicationID = _App.ApplicationID;
            //    cls.LicenseClassID = cbClasses.SelectedIndex + 1;
            //    cls.Save();
            //}
            //else
            //    MessageBox.Show("Error: Data Is not saved successfully");
            //lblAppID.Text = _App.ApplicationID.ToString();
            int LicenseClassID = clsLicenseClass.Find(cbClasses.Text).LicenseClassID;
            int ActiveApplicationID = clsApplication.GetActiveApplicationIDForLicenseClass
                (_SelectedPersonID, clsApplication.enApplicationType.NewDrivingLicense, LicenseClassID);

            if (ActiveApplicationID != -1)
            {
                MessageBox.Show("Choose another License Class, the selected Person Already have" +
                    " an active application for the selected class with id=" + ActiveApplicationID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cbClasses.Focus();
                return;
            }
            //check if user already have issued license of the same driving  class.
            if (clsLicense.IsLicenseExistByPersonID(ctrlPersonInfoWithFilter1.PersonID, LicenseClassID))
            {
                MessageBox.Show("Person already have a license with the same applied driving class, Choose diffrent driving class", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _LocalDrivingLicenseApplication.ApplicantPersonID = ctrlPersonInfoWithFilter1.PersonID; ;
            _LocalDrivingLicenseApplication.ApplicationDate = DateTime.Now;
            _LocalDrivingLicenseApplication.ApplicationTypeID = 1;
            _LocalDrivingLicenseApplication.ApplicationStatus = clsApplication.enApplicationStatus.New;
            _LocalDrivingLicenseApplication.LastStatusDate = DateTime.Now;
            _LocalDrivingLicenseApplication.PaidFees = Convert.ToDecimal(lblFee.Text);
            _LocalDrivingLicenseApplication.CreatedByUserID = clsGlobal.CurrentUser.UserID;
            _LocalDrivingLicenseApplication.LicenseClassID = LicenseClassID;


            if (_LocalDrivingLicenseApplication.Save())
            {
                lblAppID.Text = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
                _Mode = enMode.Update;
                lblTitle.Text = "Update Local Driving License Application";
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void frmNewLocalLicense_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();

            if (_Mode == enMode.Update)
            {
                _LoadData();
            }
        }

        private void ctrlPersonInfoWithFilter1_OnPersonSelected(int obj)
        {
            _SelectedPersonID = obj;
        }

        private void frmNewLocalLicense_Activated(object sender, EventArgs e)
        {
            ctrlPersonInfoWithFilter1.FilterFocus();
        }
    }
}
