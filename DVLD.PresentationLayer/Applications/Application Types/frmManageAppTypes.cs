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
    public partial class frmManageAppTypes : Form
    {
        public frmManageAppTypes()
        {
            InitializeComponent();
        }

        private void frmManageAppTypes_Load(object sender, EventArgs e)
        {
            dgvAllAppTypes.DataSource = clsApplicationType.GetAllApplicationTypes();
            dgvAllAppTypes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEditAppType frm = new frmEditAppType(clsApplicationType.Find((int)dgvAllAppTypes.CurrentRow.Cells[0].Value));
            frm.ShowDialog();
            frmManageAppTypes_Load(null,null);
        }
    }
}
