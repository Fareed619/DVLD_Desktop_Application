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

namespace DVLD_PresentationLayer.Licenses {
    public partial class ctrlLicenseInfo : UserControl {


        public clsLicense SelectedLicense = null;

        public int LicenseID = -1;

        public ctrlLicenseInfo() {
            InitializeComponent();
        }

        private void ctrlLicenseInfo_Load(object sender, EventArgs e) {
            groupBox2.Font = new Font("Microsoft Sans Serif", 12, FontStyle.Regular);
            ResetDefaultValues();
        }

        public bool LoadLicenseInfoByLicenseID(int LicenseID) {

            clsLicense LicenseInfo = clsLicense.Find(LicenseID);
            this.LicenseID = LicenseID;

            if(LicenseInfo == null) {
                ResetDefaultValues();
                MessageBox.Show("License is not found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                SelectedLicense = null;
                return false;
            }

            SelectedLicense = LicenseInfo;

            lblClass.Text = LicenseInfo.LicenseClass.ClassName;
            lblName.Text = LicenseInfo.Application.Applicant.FullName;
            lblLicenseID.Text = LicenseInfo.LicenseID.ToString();
            lblNationalNo.Text = LicenseInfo.Application.Applicant.NationalNo;
            lblGender.Text = LicenseInfo.Application.Applicant.Gender == 0 ? "Male" : "Female";
            lblIssueDate.Text = LicenseInfo.IssueDate.ToShortDateString();
            lblIssueReason.Text = LicenseInfo.IssueReasonText;
            lblNotes.Text = string.IsNullOrEmpty(LicenseInfo.Notes) ? "No Notes" : LicenseInfo.Notes;

            lblIsActive.Text = LicenseInfo.IsActive ? "Yes" : "No";
            lblDateOfBirth.Text = LicenseInfo.Application.Applicant.DateOfBirth.ToShortDateString();
            lblDriverID.Text = LicenseInfo.DriverID.ToString();
            lblExpirationDate.Text = LicenseInfo.ExpirationDate.ToShortDateString();
            lblIsDetained.Text = LicenseInfo.IsDetained ? "Yes" : "No";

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
            lblClass.Text = "???";
            lblName.Text = "???";
            lblLicenseID.Text = "???";
            lblNationalNo.Text = "???";
            lblGender.Text = "???";
            lblIssueDate.Text = "???";
            lblIssueReason.Text = "???";
            lblNotes.Text = "???";

            lblIsActive.Text = "???";
            lblDateOfBirth.Text = "???";
            lblDriverID.Text = "???";
            lblExpirationDate.Text = "???";
            lblIsDetained.Text = "[???]";

            picBPersonPhoto.Image = Properties.Resources.Female_512;
            this.LicenseID = -1;

        }

      
    }
}
