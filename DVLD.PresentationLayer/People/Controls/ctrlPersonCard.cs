using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD.BusinessLayer;
using DVLD.PresentationLayer.Properties;

namespace DVLD.PresentationLayer.Controls
{
    public partial class ctrlPersonCard : UserControl
    {
        private clsPerson _Person = null;
        private int _PersonID = -1  ;

        public int PersonID
        {
            get { return _PersonID; }
        }

        public clsPerson SelectedPersonInfo
        {
            get { return _Person; }
        }

        public void SetPersonImage(string path)
        {
            if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
                pbPersonPhoto.ImageLocation = path;
            else
                pbPersonPhoto.Image = Resources.person;
        }

        public void LoadPersonInfo(clsPerson person)
        {
            _Person = person;
            if (person != null)
            {
                _PersonID = person.PersonID;
                (lblPersonID.Text) = ((person.PersonID.ToString()));
                lblName.Text = person.FullName();
                lblNationalNo.Text = person.NationalNo.ToString();
                if (person.Gender == 0)
                    lblGender.Text = "Male";
                else
                    lblGender.Text = "Female";
                lblEmail.Text = person.Email.ToString();
                lblPhone.Text = person.Phone.ToString();
                lblDateOfBirth.Text = person.DateOfBirth.ToString("MM/dd/yyyy");
                lblCountry.Text = clsCountry.Find(person.NationalityCountryID).CountryName;
                lblAddress.Text = person.Address.ToString();
                SetPersonImage(person.ImagePath);
            }
            else
                MessageBox.Show("There is no person");
            
        }
        public ctrlPersonCard()
        {
            InitializeComponent();
            if (DesignMode)
                return;
        }
        private void llblEditPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmEditPerson frm = new frmEditPerson(_Person);
            frm.ShowDialog();
            this.LoadPersonInfo(clsPerson.Find(_PersonID));
        }
    }
}
