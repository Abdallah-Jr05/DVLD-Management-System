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
    public partial class frmEditAppType : Form
    {
        private clsApplicationType _ApplicationType;
        public frmEditAppType(clsApplicationType app)
        {
            InitializeComponent();
            _ApplicationType = app;
        }

        private void frmEditAppType_Load(object sender, EventArgs e)
        {
            lblAppTypeID.Text = _ApplicationType.ApplicationTypeID.ToString();
            txtFees.Text = _ApplicationType.ApplicationFees.ToString();
            txtTitle.Text = _ApplicationType.ApplicationTypeTitle;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                //Here we dont continue becuase the form is not valid
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            if (Decimal.TryParse(txtFees.Text.Trim(), out decimal fees))
                _ApplicationType.ApplicationFees = fees;
            else
            {
                MessageBox.Show("Invalid fees..!");
                return;
            }
            _ApplicationType.ApplicationTypeTitle = txtTitle.Text.Trim();
            if(_ApplicationType.Save())
                MessageBox.Show("Data Saved Successfully..");
            else
                MessageBox.Show("Error: Data Is not saved successfully");
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void txtTitle_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtTitle.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtTitle, "Title cannot be empty!");
            }
            else
            {
                errorProvider1.SetError(txtTitle, null);
            }
            ;
        }
        private void txtFees_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtFees.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFees, "Fees cannot be empty!");
                return;
            }
            else
            {
                errorProvider1.SetError(txtFees, null);

            }
            ;
            if (!clsValidation.IsNumber(txtFees.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFees, "Invalid Number.");
            }
            else
            {
                errorProvider1.SetError(txtFees, null);
            }
            ;
        }
    }
}
