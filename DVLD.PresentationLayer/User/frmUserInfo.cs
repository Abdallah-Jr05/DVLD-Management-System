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
    public partial class frmUserInfo : Form
    {
        private clsUser _user;
        public frmUserInfo(clsUser user)
        {
            InitializeComponent();
            _user = user;
            ctrlUserInfo1.LoadUserInfo(_user);
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
