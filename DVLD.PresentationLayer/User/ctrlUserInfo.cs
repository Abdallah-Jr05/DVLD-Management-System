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

namespace DVLD.PresentationLayer.Controls
{
    public partial class ctrlUserInfo : UserControl
    {
        private clsUser _User;
        private int _UserID = -1;

        public int UserID
        {
            get { return _UserID; }
        }

        public ctrlUserInfo()
        {
            InitializeComponent();
        }
        public void LoadUserInfo(clsUser user)
        {
            _User = user;
            _UserID = user.UserID;

            ctrlPersonCard1.LoadPersonInfo(user.PersonInfo);
            lblUserID.Text = user.UserID.ToString();
            lblUserName.Text = user.UserName.ToString();
            if (user.IsActive)
            {
                lblIsActive.ForeColor = Color.Green;
                lblIsActive.Text = "Yes";
            }
            else
            {
                lblIsActive.ForeColor = Color.Red;
                lblIsActive.Text = "No";
            }
        }
    }
}
