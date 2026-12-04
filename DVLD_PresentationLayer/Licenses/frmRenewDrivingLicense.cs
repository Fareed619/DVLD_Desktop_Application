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
        private clsLicense _NewLicenseInfo;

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

            _NewLicenseInfo = null;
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
            if (DateTime.Compare(_OldLicenseInfo.ExpirationDate, DateTime.Now) > 0) {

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

        }

        private void _LoadNewLicenseInfo() {

            lblRLAppID.Text = _NewLicenseInfo.ApplicationID.ToString();
            lblApplicationDate.Text = _NewLicenseInfo.Application.ApplicationDate.ToShortDateString();
            lblIssueDate.Text = _NewLicenseInfo.IssueDate.ToShortDateString();
            lblExpirationDate.Text = _NewLicenseInfo.ExpirationDate.ToShortDateString();
            lblApplicationFees.Text = _NewLicenseInfo.Application.PaidFees.ToString();
            lblLicenseFees.Text = _NewLicenseInfo.PaidFees.ToString();
            lblRenewedLicenseID.Text = _NewLicenseInfo.LicenseID.ToString();
            lblOldLicenseID.Text = _OldLicenseInfo.LicenseID.ToString();
            lblCreatedByUserID.Text = _NewLicenseInfo.CreatedByUserID.ToString();
            lblTotalFees.Text =(_NewLicenseInfo.PaidFees + _NewLicenseInfo.Application.PaidFees).ToString();
            txtNotes.Text = _OldLicenseInfo.Notes;

            lblLinkShowNewLicense.Enabled = true;
            btnRenew.Enabled = false;
        }

        private void btnRenew_Click(object sender, EventArgs e) {

            _NewLicenseInfo = new clsLicense();

            if(_NewLicenseInfo.RenewLicense(_OldLicenseID, txtNotes.Text.Trim())) {

                MessageBox.Show($"License Renewed Successfully with license ID = {_NewLicenseInfo.LicenseID}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else {
                MessageBox.Show("Renew application has been failed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 3 - Fill Controls Info
            _LoadNewLicenseInfo();
        }

        private void btnClose_Click(object sender, EventArgs e) {
            this.Close();
        }
    }
}
