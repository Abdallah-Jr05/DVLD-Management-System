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
    public partial class frmPeople : Form
    {
        
        public frmPeople()
        {
            InitializeComponent();
        }
        private void _RefreshContactsList()
        {
            dgvAllPeople.DataSource = clsPerson.GetAllPeople();
            lblRecord.Text = dgvAllPeople.Rows.Count.ToString();
            dgvAllPeople.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void frmPeople_Load(object sender, EventArgs e)
        {
            textBox1.Visible = false;
            rbFemale.Visible = false;
            rbMale.Visible = false;
            _RefreshContactsList();
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            frmEditPerson frm = new frmEditPerson(new clsPerson());
            frm.ShowDialog();
            _RefreshContactsList();
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cbFilter.Text == "Gender")
            {
                textBox1.Visible = false;
                rbFemale.Visible = true;
                rbMale.Visible = true;
            }
            else if(cbFilter.Text == "[None]")
            {
                textBox1.Visible = false;
                rbFemale.Visible = false;
                rbMale.Visible = false;
                _RefreshContactsList();
            }
            else
            {
                textBox1.Visible = true;
                rbFemale.Visible = false;
                rbMale.Visible = false;
            }

            if(textBox1.Visible)
            {
                textBox1.Text = "";
                textBox1.Focus();
            }
        }
        
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || String.IsNullOrWhiteSpace(textBox1.Text))
                _RefreshContactsList();

            if (cbFilter.Text == "Person ID")
            {

                if (Int32.TryParse(textBox1.Text, out int result))
                    dgvAllPeople.DataSource = clsPerson.GetAllPeopleWithPersonID(result);
                else
                {
                    textBox1.Clear();
                }
                return;
            }
            else if (cbFilter.Text == "National No")
            {
                dgvAllPeople.DataSource = clsPerson.GetAllPeopleWithNationalNo(textBox1.Text);
            }
            else if (cbFilter.Text == "First Name")
            {
                dgvAllPeople.DataSource = clsPerson.GetAllPeopleWithFirstName(textBox1.Text);
            }
            else if (cbFilter.Text == "Second Name")
            {
                dgvAllPeople.DataSource = clsPerson.GetAllPeopleWithSecondName(textBox1.Text);
            }
            else if (cbFilter.Text == "Third Name")
            {
                dgvAllPeople.DataSource = clsPerson.GetAllPeopleWithThirdName(textBox1.Text);
            }
            else if (cbFilter.Text == "Last Name")
            {
                dgvAllPeople.DataSource = clsPerson.GetAllPeopleWithLastName(textBox1.Text);
            }
            else if (cbFilter.Text == "Nationality")
            {
                dgvAllPeople.DataSource = clsPerson.GetAllPeopleWithNationality(textBox1.Text);
            }
            else if (cbFilter.Text == "Phone")
            {
                dgvAllPeople.DataSource = clsPerson.GetAllPeopleWithPhone(textBox1.Text);
            }
            else if (cbFilter.Text == "Email")
            {
                dgvAllPeople.DataSource = clsPerson.GetAllPeopleWithEmail(textBox1.Text);
            }
            else
                _RefreshContactsList();

            if (textBox1.Text == "" || String.IsNullOrWhiteSpace(textBox1.Text))
                _RefreshContactsList();

            lblRecord.Text = dgvAllPeople.Rows.Count.ToString();
        }

        private void rbFemale_CheckedChanged(object sender, EventArgs e)
        {
            if (rbFemale.Checked)
                dgvAllPeople.DataSource = clsPerson.GetAllPeopleWithGender("Female");
            else
                dgvAllPeople.DataSource = clsPerson.GetAllPeopleWithGender("Male");
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPersonInfo frm = new frmPersonInfo(clsPerson.Find((int)dgvAllPeople.CurrentRow.Cells[0].Value));
            frm.ShowDialog();
        }

        private void addNewPersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEditPerson frm = new frmEditPerson(new clsPerson());
            frm.ShowDialog();
            _RefreshContactsList();
        }

        private void dToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEditPerson frm = new frmEditPerson(clsPerson.Find((int)dgvAllPeople.CurrentRow.Cells[0].Value));
            frm.ShowDialog();
            _RefreshContactsList();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = (int)dgvAllPeople.CurrentRow.Cells[0].Value;
            if (MessageBox.Show($"Are you sure you want to delete person [{PersonID}]", "Confirm Delete", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (clsPerson.DeletePerson(PersonID))
                {
                    MessageBox.Show("Person Deleted Successfully.", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _RefreshContactsList();
                }
                else
                    MessageBox.Show("Person was not deleted because it has data linked to it.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void sendEmailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This Feature Is Not Implemented Yet!", "Not Ready!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }

        private void phoneCallToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This Feature Is Not Implemented Yet!", "Not Ready!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            //we allow number incase person id is selected.
            if (cbFilter.Text == "Person ID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void dgvAllPeople_DoubleClick(object sender, EventArgs e)
        {
            frmPersonInfo frm = new frmPersonInfo(clsPerson.Find((int)dgvAllPeople.CurrentRow.Cells[0].Value));
            frm.ShowDialog();
        }
    }
    }
