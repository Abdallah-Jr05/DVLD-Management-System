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
using DVLD.PresentationLayer.Licenses;
using DVLD.PresentationLayer.Licenses.Local_Licenses;

namespace DVLD.PresentationLayer
{
    public partial class frmLocalDrivingLicenseApplications : Form
    {
        private BindingSource _bs = new BindingSource();
        private clsUser _user = new clsUser();
        public frmLocalDrivingLicenseApplications(clsUser User)
        {
            InitializeComponent();
            _user = User;
            
        }
        private void _RefreshList()
        {
            DataTable Local = clsLocalDrivingLicenseApplication.GetAllLocalDrivingLicenseApplications();
            dgvAllLocalLicences.DataSource = Local;
            lblRecord.Text = dgvAllLocalLicences.Rows.Count.ToString();
            dgvAllLocalLicences.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            if (dgvAllLocalLicences.Rows.Count > 0)
            {
                dgvAllLocalLicences.Columns[0].HeaderText = "L.D.L.AppID";
                dgvAllLocalLicences.Columns[0].Width = 100;

                dgvAllLocalLicences.Columns[1].HeaderText = "Driving Class";
                dgvAllLocalLicences.Columns[1].Width = 200;

                dgvAllLocalLicences.Columns[2].HeaderText = "National No.";
                dgvAllLocalLicences.Columns[2].Width = 120;

                dgvAllLocalLicences.Columns[3].HeaderText = "Full Name";
                dgvAllLocalLicences.Columns[3].Width = 250;

                dgvAllLocalLicences.Columns[4].HeaderText = "Application Date";
                dgvAllLocalLicences.Columns[4].Width = 150;

                dgvAllLocalLicences.Columns[5].HeaderText = "Passed Tests";
                dgvAllLocalLicences.Columns[5].Width = 110;
            }

            cbFilter.SelectedIndex = 0;
            _bs.DataSource = Local;
            dgvAllLocalLicences.DataSource = Local;
        }
        private void frmLocalDrivingLicenseApplications_Load(object sender, EventArgs e)
        {
            _RefreshList();            
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            frmNewLocalLicense frm = new frmNewLocalLicense(new clsLocalDrivingLicenseApplication());
            frm.ShowDialog();
            _RefreshList();
        }
        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilter.Text == "[None]")
            {
                txtFilter.Visible = false;
                _RefreshList();
            }
            else
            {
                txtFilter.Visible = true;
            }
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFilter.Text))
            {
                _bs.RemoveFilter();
                return;
            }

            string selectedColumn = cbFilter.SelectedItem.ToString();
            string filterValue = txtFilter.Text.Replace("'", "''");
            if (selectedColumn == "L.D.L.App ID")
                _bs.Filter = string.Format("{0} = {1}", "LocalDrivingLicenseApplicationID", txtFilter.Text);
            else if(selectedColumn == "National No.")
                _bs.Filter = string.Format("{0} LIKE '{1}%'", "NationalNo", txtFilter.Text);
            else if (selectedColumn == "Full Name")
                _bs.Filter = string.Format("{0} LIKE '{1}%'", "FullName", txtFilter.Text);
            else if (selectedColumn == "Status")
                _bs.Filter = string.Format("{0} LIKE '{1}%'", "Status", txtFilter.Text);

            dgvAllLocalLicences.DataSource = _bs;
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowLocalLicenseInfo frm = new frmShowLocalLicenseInfo((int)dgvAllLocalLicences.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _RefreshList();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure do want to delete this application?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            int LocalDrivingLicenseApplicationID = (int)dgvAllLocalLicences.CurrentRow.Cells[0].Value;

            clsLocalDrivingLicenseApplication LocalDrivingLicenseApplication =
                clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseAppID(LocalDrivingLicenseApplicationID);

            if (LocalDrivingLicenseApplication != null)
            {
                if (LocalDrivingLicenseApplication.Delete())
                {
                    MessageBox.Show("Application Deleted Successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //refresh the form again.
                    _RefreshList();
                }
                else
                    MessageBox.Show("Could not delete applicatoin, other data depends on it.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }         
        }
        private void _ScheduleTest(clsTestType.enTestType TestType)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvAllLocalLicences.CurrentRow.Cells[0].Value;
            frmListTestAppointment frm = new frmListTestAppointment(LocalDrivingLicenseApplicationID, TestType);
            frm.ShowDialog();
            //refresh
            _RefreshList();
        }
        private void vissionTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _ScheduleTest(clsTestType.enTestType.VisionTest);
        }

        private void scheduleWrittenTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _ScheduleTest(clsTestType.enTestType.WrittenTest);
        }

        private void scheduleStreetTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _ScheduleTest(clsTestType.enTestType.StreetTest);
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvAllLocalLicences.CurrentRow.Cells[0].Value;
            clsLocalDrivingLicenseApplication LocalDrivingLicenseApplication =
                    clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseAppID(LocalDrivingLicenseApplicationID);

            int TotalPassedTests = (int)dgvAllLocalLicences.CurrentRow.Cells[5].Value;

            bool LicenseExists = LocalDrivingLicenseApplication.IsLicenseIssued();

            //Enabled only if person passed all tests and Does not have license. 
            issueDrivingLicenseFirstTimeToolStripMenuItem.Enabled = (TotalPassedTests == 3) && !LicenseExists;

            showLicenseToolStripMenuItem.Enabled = LicenseExists;
            editToolStripMenuItem.Enabled = !LicenseExists && (LocalDrivingLicenseApplication.ApplicationStatus == clsApplication.enApplicationStatus.New);
            ScheduleTestsMenue.Enabled = !LicenseExists;

            //Enable/Disable Cancel Menue Item
            //We only canel the applications with status=new.
            addNewPersonToolStripMenuItem.Enabled = (LocalDrivingLicenseApplication.ApplicationStatus == clsApplication.enApplicationStatus.New);

            //Enable/Disable Delete Menue Item
            //We only allow delete incase the application status is new not complete or Cancelled.
            editToolStripMenuItem.Enabled =
                (LocalDrivingLicenseApplication.ApplicationStatus == clsApplication.enApplicationStatus.New);



            //Enable Disable Schedule menue and it's sub menue
            bool PassedVisionTest = LocalDrivingLicenseApplication.DoesPassTestType(clsTestType.enTestType.VisionTest); ;
            bool PassedWrittenTest = LocalDrivingLicenseApplication.DoesPassTestType(clsTestType.enTestType.WrittenTest);
            bool PassedStreetTest = LocalDrivingLicenseApplication.DoesPassTestType(clsTestType.enTestType.StreetTest);

            ScheduleTestsMenue.Enabled = (!PassedVisionTest || !PassedWrittenTest || !PassedStreetTest) && (LocalDrivingLicenseApplication.ApplicationStatus == clsApplication.enApplicationStatus.New);

            if (ScheduleTestsMenue.Enabled)
            {
                //To Allow Schdule vision test, Person must not passed the same test before.
                vissionTestToolStripMenuItem.Enabled = !PassedVisionTest;

                //To Allow Schdule written test, Person must pass the vision test and must not passed the same test before.
                scheduleWrittenTestToolStripMenuItem.Enabled = PassedVisionTest && !PassedWrittenTest;

                //To Allow Schdule steet test, Person must pass the vision * written tests, and must not passed the same test before.
                scheduleStreetTestToolStripMenuItem.Enabled = PassedVisionTest && PassedWrittenTest && !PassedStreetTest;

            }
        }

        private void dToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmNewLocalLicense frm = new frmNewLocalLicense(clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseAppID((int)dgvAllLocalLicences.CurrentRow.Cells[0].Value));
            frm.ShowDialog();
            _RefreshList();
        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            //we allow number incase L.D.L.AppID id is selected.
            if (cbFilter.Text == "L.D.L.AppID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void addNewPersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure do want to cancel this application?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            int LocalDrivingLicenseApplicationID = (int)dgvAllLocalLicences.CurrentRow.Cells[0].Value;

            clsLocalDrivingLicenseApplication LocalDrivingLicenseApplication =
                clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseAppID(LocalDrivingLicenseApplicationID);

            if (LocalDrivingLicenseApplication != null)
            {
                if (LocalDrivingLicenseApplication.Cancel())
                {
                    MessageBox.Show("Application Cancelled Successfully.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //refresh the form again.
                    _RefreshList();
                }
                else
                {
                    MessageBox.Show("Could not cancel applicatoin.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void issueDrivingLicenseFirstTimeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvAllLocalLicences.CurrentRow.Cells[0].Value;
            frmIssueLicenseForTheFirstTime frm = new frmIssueLicenseForTheFirstTime(LocalDrivingLicenseApplicationID);
            frm.ShowDialog();
            _RefreshList();
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseAppID((int)dgvAllLocalLicences.CurrentRow.Cells[0].Value).ApplicantPersonID);
            frm.ShowDialog();
        }

        private void showLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvAllLocalLicences.CurrentRow.Cells[0].Value;

            int LicenseID = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseAppID(
               LocalDrivingLicenseApplicationID).GetActiveLicenseID();

            if (LicenseID != -1)
            {
                frmShowLicenseInfo frm = new frmShowLicenseInfo(LicenseID);
                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show("No License Found!", "No License", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }
    }
}
