using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BCrypt.Net;
using DVLD.BusinessLayer;
using DVLD.PresentationLayer.Global_Classes;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace DVLD.PresentationLayer
{
    public partial class frmLogin : Form
    {
        private bool _ValidateLogin()
        {
            if (string.IsNullOrWhiteSpace(txtUserName.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
                return false;

            clsGlobal.CurrentUser = clsUser.Find
                (txtUserName.Text.Trim(), clsGlobal.ComputeHash(txtPassword.Text.Trim()));

            if (clsGlobal.CurrentUser != null)
            {
                if (chbRemember.Checked)
                {
                    //store username and password
                    clsGlobal.RememberUsername
                        (txtUserName.Text.Trim());
                }
                else
                {
                    //store empty username and password
                    clsGlobal.RememberUsername("");
                }
                //incase the user is not active
                if (!clsGlobal.CurrentUser.IsActive)
                {
                    txtUserName.Focus();
                    MessageBox.Show("Your accound is not Active, Contact Admin.",
                        "In Active Account", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                return true;
            }
            else
            {
                txtUserName.Focus();
                MessageBox.Show("Invalid Username/Password.", "Wrong Credintials",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                string UserName = txtUserName.Text.Trim();
                return false;
            }
            //if (clsUser.IsUserExist(UserName))
            //{
            //    User = clsUser.Find(UserName);
            //    if (BCrypt.Net.BCrypt.Verify(txtPassword.Text, User.Password))
            //        return true;
            //    if(!User.IsActive)
            //    {
            //        MessageBox.Show("This User Is Deactivate, Please contatct your admin.",
            //        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        return false;
            //    }
            //}

            //MessageBox.Show("Invalid username or password. Please try again.",
            //        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //return false;
        }
        public frmLogin()
        {
            InitializeComponent();
        }
       
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {            
            if (_ValidateLogin())
            {
                clsUser user = clsGlobal.CurrentUser;
                clsGlobal.WriteNewLogEvent
                    ($@"User Open the app
===================
User ID  : {user.UserID}                        
User Name: {user.UserName}
Full Name: {user.PersonInfo.FullName()}", clsGlobal.LogType.info);
                this.Hide();
                frmDashbord dashboard = new frmDashbord();
                dashboard.ShowDialog(); // wait until logout
                this.Show();
            }   
        }
        private void txtUserName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                txtPassword.Focus();
            }
        }
        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up)
            {
                e.SuppressKeyPress = true;
                txtUserName.Focus();
            }
        }
        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txtUserName.Text))
            {
                e.Cancel = true;
                txtUserName.Focus();
                epCheck.SetError(txtUserName, "Username should have value..!");
            }
            else
            {
                e.Cancel = false;
                epCheck.SetError(txtUserName, "");
            }
        }
        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                e.Cancel = true;
                txtPassword.Focus();
                epCheck.SetError(txtPassword, "Username should have value..!");
            }
            else
            {
                e.Cancel = false;
                epCheck.SetError(txtPassword, "");
            }
        }
        private void frmLogin_Load(object sender, EventArgs e)
        {
            clsGlobal.CreateEntryFirstTime();
            string UserName = "";

            if (clsGlobal.GetStoredCredential(ref UserName))
            {
                if(String.IsNullOrEmpty(UserName))
                {
                    chbRemember.Checked = false;
                    return;
                }
                txtUserName.Text = UserName;
                txtPassword.Text = "";
                chbRemember.Checked = true;
            }
            else
                chbRemember.Checked = false;
        }
    }
}
