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
    public partial class frmManageUsers : Form
    {
        private BindingSource _bs = new BindingSource();

        public frmManageUsers()
        {
            InitializeComponent();
        }
        private void _RefreshUsersList()
        {
            DataTable dt = clsUser.GetAllUsers();
            _bs.DataSource = dt;
            dgvAllUsers.DataSource = _bs;
            dgvAllUsers.DataSource = clsUser.GetAllUsers();
            
            cbFilter.SelectedIndex = 0;
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void frmManageUsers_Load(object sender, EventArgs e)
        {
            cbFilter.SelectedIndex = 0;
            lblRecord.Text = dgvAllUsers.Rows.Count.ToString();
            dgvAllUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            if (dgvAllUsers.Rows.Count > 0)
            {
                dgvAllUsers.Columns[0].HeaderText = "User ID";
                dgvAllUsers.Columns[0].Width = 110;

                dgvAllUsers.Columns[1].HeaderText = "Person ID";
                dgvAllUsers.Columns[1].Width = 120;

                dgvAllUsers.Columns[2].HeaderText = "Full Name";
                dgvAllUsers.Columns[2].Width = 350;

                dgvAllUsers.Columns[3].HeaderText = "UserName";
                dgvAllUsers.Columns[3].Width = 120;

                dgvAllUsers.Columns[4].HeaderText = "Is Active";
                dgvAllUsers.Columns[4].Width = 120;
            }
            _RefreshUsersList();
        }
        private void btnAddNew_Click(object sender, EventArgs e)
        {
            frmAddNewUser frm = new frmAddNewUser(new clsUser());
            frm.ShowDialog();
            _RefreshUsersList();
        }
        private void phoneCallToolStripMenuItem(object sender, EventArgs e)
        {
            MessageBox.Show("Phone Call is on work");
        }
        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUserInfo frm = new frmUserInfo(clsUser.Find((int)dgvAllUsers.CurrentRow.Cells[0].Value));
            frm.ShowDialog();
        }
        private void addNewPersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddNewUser frm = new frmAddNewUser(new clsUser());
            frm.ShowDialog();
            this.frmManageUsers_Load(null, null);
            //_RefreshUsersList();
        }
        private void dToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddNewUser frm = new frmAddNewUser(clsUser.Find((int)dgvAllUsers.CurrentRow.Cells[0].Value));
            frm.ShowDialog();
            _RefreshUsersList();
        }
        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show($"Are you sure you want to delete person [{dgvAllUsers.CurrentRow.Cells[0].Value}]","Delete Person",MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                if (clsUser.DeleteUser((int)dgvAllUsers.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("User has been deleted successfully", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _RefreshUsersList();
                }
                else
                    MessageBox.Show("User is not delted due to data connected to it.", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void sendEmailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Send Email is on work");
        }    
        private void callPhoneToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Phone Call is on work");
        }
        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilter.Text == "Is Active")
            {
                txtFilter.Visible = false;
                chkIsActive.Visible = true;
            }
            else if (cbFilter.Text == "[None]")
            {
                txtFilter.Visible = false;
                chkIsActive.Visible = false;
                _RefreshUsersList();
            }
            else
            {
                txtFilter.Visible = true;
                chkIsActive.Visible = false;
            }
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFilter.Text))
            {
                _bs.RemoveFilter();
                return;
            }

            string selectedColumn = cbFilter.SelectedItem.ToString();
            string filterValue = txtFilter.Text.Replace("'", "''");
            if(selectedColumn == "PersonID" ||
                selectedColumn == "UserID")
            {
                if (!int.TryParse(txtFilter.Text, out int value))
                {
                    _bs.RemoveFilter(); // أو return;
                    txtFilter.Clear();
                    return;
                }
                _bs.Filter = string.Format("{0} = {1}", selectedColumn, txtFilter.Text);
            }
            else
                _bs.Filter = string.Format("{0} LIKE '{1}%'", selectedColumn, filterValue);

            dgvAllUsers.DataSource = _bs;
        }
        private void chkIsActive_CheckedChanged(object sender, EventArgs e)
        {
            if (chkIsActive.Checked)
                _bs.Filter = string.Format("{0} = {1}", "IsActive", 1);
            else
                _bs.Filter = string.Format("{0} = {1}", "IsActive", 0);

            dgvAllUsers.DataSource = _bs;
        }
        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChangePassword frm = new frmChangePassword(clsUser.Find((int)dgvAllUsers.CurrentRow.Cells[0].Value));
            frm.ShowDialog();
        }
        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilter.Text == "Person ID" || cbFilter.Text == "User ID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
        private void dgvAllUsers_DoubleClick(object sender, EventArgs e)
        {
            frmUserInfo frm = new frmUserInfo(clsUser.Find((int)dgvAllUsers.CurrentRow.Cells[0].Value));
            frm.ShowDialog();
        }
    }
}
