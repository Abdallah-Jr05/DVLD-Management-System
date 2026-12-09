using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD.BusinessLayer;
using DVLD.PresentationLayer.Global_Classes;
using DVLD.PresentationLayer.Properties;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace DVLD.PresentationLayer
{
    public partial class frmEditPerson : Form
    {
        // Declare a delegate
        public delegate void DataBackEventHandler(object sender, int PersonID);
        // Declare an event using the delegate
        public event DataBackEventHandler DataBack;

        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _mode;
        
        private int _PersonID;
        private clsPerson _Person;
        private void _ConfigureDateOfBirthPicker()
        {
            dtpDateOfBirth.MinDate = DateTime.Now.AddYears(-100);
            dtpDateOfBirth.MaxDate = DateTime.Now.AddYears(-18);
            dtpDateOfBirth.Value = dtpDateOfBirth.MaxDate;
        }
        private bool _IsAtLeast18(DateTime dateOfBirth)
        {
            DateTime today = DateTime.Today;
            int age = today.Year - dateOfBirth.Year;

            if (dateOfBirth.Date > today.AddYears(-age))
                age--;

            return age >= 18;
        }        
        public frmEditPerson(clsPerson person)
        {
            InitializeComponent();
            _Person = person;
            _PersonID = person.PersonID;

            if (_PersonID == -1)
                _mode = enMode.AddNew;
            else
                _mode = enMode.Update;
        }
        private void _FillCountriesInComboBox()
        {
            DataTable dt = clsCountry.GetAllCountries();

            foreach (DataRow Row in dt.Rows)
            {
                cbCountry.Items.Add(Row[1].ToString());
            }
        }
        private void _LoadData()
        {
            _FillCountriesInComboBox();
            cbCountry.SelectedIndex = 0;

            if (_mode == enMode.AddNew)
            {
                lblTitle.Text = "Add New Person";
                cbCountry.SelectedItem = "Palestine";
                return;
            }

            lblTitle.Text = "Update Person";
            lblPersonID.Text = _PersonID.ToString();
            txtFirstName.Text = _Person.FirstName;
            txtSecondName.Text = _Person.SecondName;
            txtThirdName.Text = _Person.ThirdName;
            txtLastName.Text = _Person.LastName;
            txtEmail.Text = _Person.Email;
            txtAddress.Text = _Person.Address;
            txtPhone.Text = _Person.Phone;
            txtNationalNo.Text = _Person.NationalNo;
            if (_Person.Gender == 0)
            {
                rbMale.Checked = true;
                rbFemale.Checked = false;
            }
            else
            {
                rbFemale.Checked = true;
                rbMale.Checked = false;
            }
            dtpDateOfBirth.Value = _Person.DateOfBirth;

            if (_Person.ImagePath != "")
                pbPersonPhoto.Load(_Person.ImagePath);

            llblRemove.Visible = (_Person.ImagePath != "");
            //cbCountry.SelectedIndex = cbCountry.FindString(clsCountry.Find(_Contact.CountryID).CountryName);
            cbCountry.SelectedIndex = cbCountry.FindString(_Person.CountryInfo.CountryName);
        }
        private void llblEditPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string selectedFilePath = openFileDialog1.FileName;

                pbPersonPhoto.Load(selectedFilePath);
            }
            llblRemove.Visible = true;
        }
        private void llblRemove_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pbPersonPhoto.ImageLocation = null;
            llblRemove.Visible = false;
        }
        private void frmEditPerson_Load(object sender, EventArgs e)
        {
            _LoadData();
            _ConfigureDateOfBirthPicker();
            
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private bool _HandlePersonImage()
        {

            //this procedure will handle the person image,
            //it will take care of deleting the old image from the folder
            //in case the image changed. and it will rename the new image with guid and 
            // place it in the images folder.


            //_Person.ImagePath contains the old Image, we check if it changed then we copy the new image
            if (_Person.ImagePath != pbPersonPhoto.ImageLocation)
            {
                if (_Person.ImagePath != "")
                {
                    //first we delete the old image from the folder in case there is any.

                    try
                    {
                        File.Delete(_Person.ImagePath);
                    }
                    catch (IOException)
                    {
                        // We could not delete the file.
                        //log it later   
                    }
                }

                if (pbPersonPhoto.ImageLocation != null)
                {
                    //then we copy the new image to the image folder after we rename it
                    string SourceImageFile = pbPersonPhoto.ImageLocation.ToString();

                    if (clsUtil.CopyImageToProjectImagesFolder(ref SourceImageFile))
                    {
                        pbPersonPhoto.ImageLocation = SourceImageFile;
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Error Copying Image File", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }

            }
            return true;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                //Here we dont continue becuase the form is not valid
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }
            if (!_HandlePersonImage())
                return;

            if (!_IsAtLeast18(dtpDateOfBirth.Value))
            {
                MessageBox.Show("User must be at least 18 years old.");
                return;
            }
            int ID = clsCountry.Find(cbCountry.Text).CountryID;
            _Person.FirstName = txtFirstName.Text;
            _Person.SecondName = txtSecondName.Text;
            _Person.ThirdName = txtThirdName.Text;
            _Person.LastName = txtLastName.Text;
            _Person.Email = txtEmail.Text;
            _Person.Address = txtAddress.Text;
            _Person.Phone = txtPhone.Text;
            _Person.DateOfBirth = dtpDateOfBirth.Value;
            _Person.NationalityCountryID = ID;
            _Person.NationalNo = txtNationalNo.Text;
            if (rbMale.Checked)
                _Person.Gender = 0;
            else
                _Person.Gender = 1;

            if (pbPersonPhoto.ImageLocation != null)
                _Person.ImagePath = pbPersonPhoto.ImageLocation;
            else
                _Person.ImagePath = "";

            if (_Person.Save())
            {
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _mode = enMode.Update;
                lblTitle.Text = "Update Person";
                lblPersonID.Text = _Person.PersonID.ToString();
                DataBack?.Invoke(this, _Person.PersonID);
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        private void txtNationalNo_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNationalNo.Text))
            {
                e.Cancel = true;
                txtNationalNo.Focus();
                epCheck.SetError(txtNationalNo, "NationalNo should have value..!");
            }
            else
            {
                e.Cancel = false;
                epCheck.SetError(txtNationalNo, "");
            }

            if (txtNationalNo.Text.Trim() != _Person.NationalNo && clsPerson.IsPersonExist(txtNationalNo.Text))
            {
                e.Cancel = true;
                txtNationalNo.Focus();
                epCheck.SetError(txtNationalNo, "NationalNo Is Exist in the system..!");
            }
            else
            {
                e.Cancel = false;
                epCheck.SetError(txtNationalNo, "");
            }
        }
        private void rbMale_CheckedChanged(object sender, EventArgs e)
        {
            llblRemove.Visible = false;
            pbPersonPhoto.Image = Resources.Male;
        }
        private void rbFemale_CheckedChanged(object sender, EventArgs e)
        {
            llblRemove.Visible = false;
            pbPersonPhoto.Image = Resources.Female;
        }
        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {
            if(!clsValidation.ValidateEmail(txtEmail.Text.Trim()))
            {
                e.Cancel = true;
                txtEmail.Focus();
                epCheck.SetError(txtEmail, "Invalid Email Address Format..!");
            }
            else
            {
                e.Cancel = false;
                epCheck.SetError(txtEmail, "");
            }
        }
        private void ValidateEmptyTextBox(object sender, CancelEventArgs e)
        {

            // First: set AutoValidate property of your Form to EnableAllowFocusChange in designer 
            TextBox Temp = ((TextBox)sender);
            if (string.IsNullOrEmpty(Temp.Text.Trim()))
            {
                e.Cancel = true;
                epCheck.SetError(Temp, "This field is required!");
            }
            else
            {
                //e.Cancel = false;
                epCheck.SetError(Temp, null);
            }

        }

    }
}
