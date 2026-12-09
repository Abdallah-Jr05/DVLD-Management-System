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
using BCrypt.Net;

namespace DVLD.PresentationLayer
{
    public partial class frmAddNewUser : Form
    {
        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _mode;
        private int _UserID;
        private clsUser _user;
        public frmAddNewUser(clsUser user)
        {
            InitializeComponent();
            _user = user;
            _UserID = _user.UserID;
            if (_UserID == -1)
                _mode = enMode.AddNew;
            else
                _mode = enMode.Update;
        }
        private void _LoadData()
        {
            if (_mode == enMode.AddNew)
            {
                lblTitle.Text = "Add New User";
                tbLoginInfo.Enabled = false;
                return;
            }

            lblTitle.Text = "Update User";
            ctrlPersonInfoWithFilter1.FilterEnabled = false;
            ctrlPersonInfoWithFilter1.FillPersonInfo(_user.PersonID);
            txtUserName.Text = _user.UserName;
            txtPassword.Text = _user.Password;
            txtConfirmPassword.Text = _user.Password;
            lblUserID.Text = _user.UserID.ToString();
        }
        private void btnNext_Click(object sender, EventArgs e)
        {
            if (_mode == enMode.Update)
            {
                btnSave.Enabled = true;
                tbLoginInfo.Enabled = true;
                tabControl1.SelectedIndex = 1;
                return;
            }

            if (ctrlPersonInfoWithFilter1.PersonID == 0)
            {
                MessageBox.Show("Please Select a Person", "Select a Person", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if(clsUser.IsUserExistByPersonID(ctrlPersonInfoWithFilter1.PersonID))
            {
                MessageBox.Show("Selected Person already has a user, choose another one.", "Select another Person", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            tbLoginInfo.Enabled = true;
            tabControl1.SelectedIndex = 1;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                //Here we dont continue becuase the form is not valid
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            _user.PersonID = ctrlPersonInfoWithFilter1.PersonID;
            _user.UserName = txtUserName.Text.Trim();
            _user.Password = txtPassword.Text.Trim();
            _user.IsActive = chkIsActive.Checked;
            

            if (_user.Save())
            {
                lblUserID.Text = _user.UserID.ToString();
                //change form mode to update.
                _mode = enMode.Update;
                lblTitle.Text = "Update User";
                this.Text = "Update User";

                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void frmAddNewUser_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtUserName.Text.Trim()))
            {
                e.Cancel = true;
                epCheck.SetError(txtUserName, "Username cannot be blank");
                return;
            }
            else
            {
                epCheck.SetError(txtUserName, null);
            }
            ;


            if (_mode == enMode.AddNew)
            {

                if (clsUser.IsUserExist(txtUserName.Text.Trim()))
                {
                    e.Cancel = true;
                    epCheck.SetError(txtUserName, "username is used by another user");
                }
                else
                {
                    epCheck.SetError(txtUserName, null);
                }
                ;
            }
            else
            {
                //incase update make sure not to use anothers user name
                if (_user.UserName != txtUserName.Text.Trim())
                {
                    if (clsUser.IsUserExist(txtUserName.Text.Trim()))
                    {
                        e.Cancel = true;
                        epCheck.SetError(txtUserName, "username is used by another user");
                        return;
                    }
                    else
                    {
                        epCheck.SetError(txtUserName, null);
                    }
                    ;
                }
            }
        }
        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtPassword.Text.Trim()))
            {
                e.Cancel = true;
                epCheck.SetError(txtPassword, "Password cannot be blank");
            }
            else
            {
                epCheck.SetError(txtPassword, null);
            }
            
        }
        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if (txtConfirmPassword.Text.Trim() != txtPassword.Text.Trim())
            {
                e.Cancel = true;
                epCheck.SetError(txtConfirmPassword, "Password Confirmation does not match Password!");
            }
            else
            {
                epCheck.SetError(txtConfirmPassword, null);
            }
            ;
        }

        private void frmAddNewUser_Activated(object sender, EventArgs e)
        {
            ctrlPersonInfoWithFilter1.FilterFocus();
        }
    }
}
