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
    public partial class frmManageTestType : Form
    {
        private void _RefreshLest()
        {
            dgvAllTestTypes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvAllTestTypes.DataSource = clsTestType.GetAllTestTypes();
            dgvAllTestTypes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            lblRecord.Text = dgvAllTestTypes.Rows.Count.ToString();
            
            if (dgvAllTestTypes.Rows.Count > 0 )
            {
                dgvAllTestTypes.Columns[0].HeaderText = "ID";
                dgvAllTestTypes.Columns[0].Width = 80;

                dgvAllTestTypes.Columns[1].HeaderText = "Title";
                dgvAllTestTypes.Columns[1].Width = 200;

                dgvAllTestTypes.Columns[2].HeaderText = "Description";
                dgvAllTestTypes.Columns[2].Width = 450;

                dgvAllTestTypes.Columns[3].HeaderText = "Fees";
                dgvAllTestTypes.Columns[3].Width = 90;
            }
        }
        public frmManageTestType()
        {
            InitializeComponent();
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void frmManageTestType_Load(object sender, EventArgs e)
        {
            _RefreshLest();
        }
        private void dToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEditTestType frm = new frmEditTestType(clsTestType.Find((clsTestType.enTestType)dgvAllTestTypes.CurrentRow.Cells[0].Value));
            frm.ShowDialog();
            _RefreshLest();
        }
    }
}
