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
    public partial class frmRenewDrivingLicense : Form {

        private int _OldLicenseID = -1;
        private clsLicense _OldLicenseInfo;

        public frmRenewDrivingLicense() {
            InitializeComponent();
        }

        private void frmRenewDrivingLicense_Load(object sender, EventArgs e) {
            _ResetDefaultValues();
            ctrlLicenseInfoWithFilter1.LicenseSelected += _OnLicenseSelected;


        }

        private void _ResetDefaultValues() {
           
            btnRenew.Enabled = false;
            lblLinkShowNewLicense.Enabled = false;
            lblLinkShowLicenseHistory.Enabled = false;
            _OldLicenseID = -1;

            lblRLAppID.Text = "???";
            lblApplicationDate.Text = "???";
            lblIssueDate.Text = "???";
            lblExpirationDate.Text = "???";
            lblApplicationFees.Text = "???";
            lblLicenseFees.Text = "???";
            lblRenewedLicenseID.Text = "???";
            lblOldLicenseID.Text = "???";
            lblCreatedByUserID.Text = "???";
            lblTotalFees.Text = "???";

            _OldLicenseInfo = null;

            ctrlLicenseInfoWithFilter1.ResetDefaultValues();

        }

        private void _OnLicenseSelected(int LicenseID) {
            _OldLicenseID = LicenseID;
            _OldLicenseInfo = ctrlLicenseInfoWithFilter1.LicenseInfo;

            // Check existiens
            if (_OldLicenseInfo == null) {

                MessageBox.Show("Old License Info is missing", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _ResetDefaultValues();
                return;
            }

            // Check expiration Date
            if (!_OldLicenseInfo.IsLicenseExpired()) {

                MessageBox.Show($"License is not expired yet, it will expire in {_OldLicenseInfo.ExpirationDate.ToShortDateString()}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _ResetDefaultValues();
                return;
            }

            // Check if License is not active
            if (!_OldLicenseInfo.IsActive) {

                int ActiveLicense = clsLicense.GetActiveLicenseIDByPersonID(_OldLicenseInfo.Application.ApplicantPersonID, _OldLicenseInfo.LicenseClassID);

                if(ActiveLicense == -1) {
                    MessageBox.Show($"License is not Active, There is no active license for this class", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else {
                    MessageBox.Show($"License is not Active, the active license id is : {ActiveLicense}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }

                _ResetDefaultValues();
                return;
            }

            btnRenew.Enabled = true;
            lblLinkShowLicenseHistory.Enabled = true;

            lblIssueDate.Text = DateTime.Now.ToShortDateString();
            lblExpirationDate.Text = DateTime.Now.AddYears(_OldLicenseInfo.LicenseClass.DefaultValidityLength).ToShortDateString();
            lblApplicationDate.Text = DateTime.Now.ToShortDateString();
            lblOldLicenseID.Text = _OldLicenseInfo.LicenseID.ToString();
            lblCreatedByUserID.Text = clsGlobal.CurrentUser.User.UserID.ToString();
            lblLicenseFees.Text = _OldLicenseInfo.LicenseClass.ClassFees.ToString();
            lblApplicationFees.Text = clsApplicationType.Find((int)clsApplication.enApplicationType.RenewDrivingLicense).ApplicationTypeFees.ToString();
            lblTotalFees.Text = (Convert.ToSingle(lblLicenseFees.Text) + Convert.ToSingle(lblApplicationFees.Text)).ToString();
            txtNotes.Text = _OldLicenseInfo.Notes;
        }




        private void btnRenew_Click(object sender, EventArgs e) {

            clsLicense NewLicenseInfo = _OldLicenseInfo.RenewLicense(txtNotes.Text.Trim(), clsGlobal.CurrentUser.User.UserID);

            if (NewLicenseInfo != null) {

                MessageBox.Show($"License Renewed Successfully with license ID = {NewLicenseInfo.LicenseID}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else {
                MessageBox.Show("Renew application has been failed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            lblLinkShowNewLicense.Enabled = true;
            btnRenew.Enabled = false;
            ctrlLicenseInfoWithFilter1.EnabledFilter = false;

            // 3 - Fill Controls Info

            lblRLAppID.Text = NewLicenseInfo.ApplicationID.ToString();
            lblRenewedLicenseID.Text = NewLicenseInfo.LicenseID.ToString();
            
        }

        private void btnClose_Click(object sender, EventArgs e) {
            this.Close();
        }

        private void lblLinkShowNewLicense_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {
            frmShowLicenseInfo frm = new frmShowLicenseInfo(Convert.ToInt32(lblRenewedLicenseID.Text));
            frm.ShowDialog();
        }

        private void lblLinkShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {
            frmLicenseHistory frm = new frmLicenseHistory(_OldLicenseInfo.Driver.Person.NationalNo);
            frm.ShowDialog();
        }
    }
}
