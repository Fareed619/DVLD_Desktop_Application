using DVLD_BusinessLogicLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_PresentationLayer.Licenses.Controls {
    public partial class ctrlShowInternationalLicenseInfo : UserControl {
       



        public clsInternationalLicense SelectedLicense = null;
        public int InternationalLicenseID = -1;



        public ctrlShowInternationalLicenseInfo() {
            InitializeComponent();
        }



        private void ctrlLicenseInfo_Load(object sender, EventArgs e) {
            groupBox2.Font = new Font("Microsoft Sans Serif", 12, FontStyle.Regular);
            ResetDefaultValues();
        }

        public bool LoadLicenseInfoByInternationalLicenseID(int InternatinoalLicenseID) {

            clsInternationalLicense LicenseInfo = clsInternationalLicense.Find(InternatinoalLicenseID);

            this.InternationalLicenseID = InternatinoalLicenseID;

            if (LicenseInfo == null) {
                ResetDefaultValues();
                MessageBox.Show("International License is not found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                SelectedLicense = null;
                return false;
            }

            SelectedLicense = LicenseInfo;

            lblInternationalLicenseID.Text = LicenseInfo.InternationalLicenseID.ToString();
            lblLocalLicenseID.Text = LicenseInfo.IssuedUsingLocalLicenseID.ToString();
            lblName.Text = LicenseInfo.Application.Applicant.FullName;
            lblNationalNo.Text = LicenseInfo.Application.Applicant.NationalNo;
            lblGender.Text = LicenseInfo.Application.Applicant.Gender == 0 ? "Male" : "Female";
            lblIssueDate.Text = LicenseInfo.IssueDate.ToShortDateString();
            lblApplicationID.Text = LicenseInfo.ApplicationID.ToString();

            lblIsActive.Text = LicenseInfo.IsActive ? "Yes" : "No";
            lblDateOfBirth.Text = LicenseInfo.Application.Applicant.DateOfBirth.ToShortDateString();
            lblDriverID.Text = LicenseInfo.DriverID.ToString();
            lblExpirationDate.Text = LicenseInfo.ExpirationDate.ToShortDateString();

            if (string.IsNullOrEmpty(LicenseInfo.Application.Applicant.ImagePath)) {
                if (LicenseInfo.Application.Applicant.Gender == 1) {
                    picBPersonPhoto.Image = Properties.Resources.Male_512;
                }
                else {
                    picBPersonPhoto.Image = Properties.Resources.Female_512;
                }
            }
            else {
                picBPersonPhoto.ImageLocation = LicenseInfo.Application.Applicant.ImagePath;
            }


            return true;
        }

        public void ResetDefaultValues() {
            lblInternationalLicenseID.Text = "???";
            lblLocalLicenseID.Text = "???";
            lblApplicationID.Text = "???";
            lblName.Text = "???";
            lblNationalNo.Text = "???";
            lblGender.Text = "???";
            lblIssueDate.Text = "???";

            lblIsActive.Text = "???";
            lblDateOfBirth.Text = "???";
            lblDriverID.Text = "???";
            lblExpirationDate.Text = "???";

            picBPersonPhoto.Image = Properties.Resources.Female_512;
            this.InternationalLicenseID = -1;

        }


    }
}
