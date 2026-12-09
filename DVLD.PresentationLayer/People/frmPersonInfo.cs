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

namespace DVLD.PresentationLayer
{
    public partial class frmPersonInfo : Form
    {
        public frmPersonInfo(clsPerson person)
        {
            InitializeComponent();
            ctrlPersonCard1.LoadPersonInfo(person);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
