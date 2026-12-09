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
using DVLD.PresentationLayer.Licenses;

namespace DVLD.PresentationLayer
{
    public partial class frmDrivers : Form
    {
        private BindingSource _bs = new BindingSource();
        public frmDrivers()
        {
            InitializeComponent();
        }

        private void _RefreshUsersList()
        {
            DataTable dt = clsDriver.GetAllDrivers();
            _bs.DataSource = dt;
            dgvAllDrivers.DataSource = _bs;
            dgvAllDrivers.DataSource = clsDriver.GetAllDrivers();
            dgvAllDrivers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            cbFilter.SelectedIndex = 0;
            lblRecord.Text = dgvAllDrivers.Rows.Count.ToString();
            if (dgvAllDrivers.Rows.Count > 0)
            {
                dgvAllDrivers.Columns[0].HeaderText = "Driver ID";
                dgvAllDrivers.Columns[0].Width = 120;

                dgvAllDrivers.Columns[1].HeaderText = "Person ID";
                dgvAllDrivers.Columns[1].Width = 120;

                dgvAllDrivers.Columns[2].HeaderText = "National No.";
                dgvAllDrivers.Columns[2].Width = 140;

                dgvAllDrivers.Columns[3].HeaderText = "Full Name";
                dgvAllDrivers.Columns[3].Width = 320;

                dgvAllDrivers.Columns[4].HeaderText = "Date";
                dgvAllDrivers.Columns[4].Width = 170;

                dgvAllDrivers.Columns[5].HeaderText = "Active Licenses";
                dgvAllDrivers.Columns[5].Width = 150;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void frmDrivers_Load(object sender, EventArgs e)
        {
            _RefreshUsersList();
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilter.Visible = (cbFilter.Text != "None");
            txtFilter.Enabled = (cbFilter.Text != "None");

            txtFilter.Text = "";
            txtFilter.Focus();
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            //Map Selected Filter to real Column name 
            switch (cbFilter.Text)
            {
                case "Driver ID":
                    FilterColumn = "DriverID";
                    break;

                case "Person ID":
                    FilterColumn = "PersonID";
                    break;

                case "National No.":
                    FilterColumn = "NationalNo";
                    break;
                case "Full Name":
                    FilterColumn = "FullName";
                    break;
                default:
                    FilterColumn = "None";
                    break;
            }

            if (string.IsNullOrEmpty(txtFilter.Text))
            {
                _bs.RemoveFilter();
                return;
            }

            string filterValue = txtFilter.Text.Replace("'", "''");
            if (FilterColumn != "FullName" && FilterColumn != "NationalNo")
                //in this case we deal with numbers not string.
                _bs.Filter = string.Format("[{0}] = {1}", FilterColumn, filterValue);
            else
                _bs.Filter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, filterValue);
            

            dgvAllDrivers.DataSource = _bs;
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPersonInfo frm = new frmPersonInfo(clsPerson.Find((int)dgvAllDrivers.CurrentRow.Cells[1].Value));
            frm.ShowDialog();
        }

        private void dgvAllDrivers_DoubleClick(object sender, EventArgs e)
        {
            frmPersonInfo frm = new frmPersonInfo(clsPerson.Find((int)dgvAllDrivers.CurrentRow.Cells[1].Value));
            frm.ShowDialog();
        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilter.Text == "Driver ID" || cbFilter.Text == "Person ID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void addNewPersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmInternationalLicenseApp frm = new frmInternationalLicenseApp(clsGlobal.CurrentUser);
            frm.ShowDialog();
        }

        private void dToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory((int)dgvAllDrivers.CurrentRow.Cells[1].Value);
            frm.ShowDialog();
        }
    }
}
