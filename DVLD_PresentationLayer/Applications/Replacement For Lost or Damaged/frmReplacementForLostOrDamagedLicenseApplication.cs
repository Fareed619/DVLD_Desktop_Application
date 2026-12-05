using DVLD_BusinessLogicLayer;
using DVLD_PresentationLayer.Licenses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_PresentationLayer.Applications.Replacement_For_Lost_or_Damaged {
    public partial class frmReplacementForLostOrDamagedLicenseApplication : Form {

        enum enMode { Damaged = 0, Lost = 1};
        private enMode _Mode = enMode.Damaged;


        private int _DamagedLicenseID = -1;
        private clsLicense _DamagedLicense;


        public frmReplacementForLostOrDamagedLicenseApplication() {
            InitializeComponent();
        }

        private void frmReplacementForLostOrDamagedLicenseApplication_Load(object sender, EventArgs e) {

            _ResetDefaultValues();
        }

        private void ctrlLicenseInfoWithFilter1_LicenseSelected(int obj) {

            _DamagedLicenseID = obj;
            _DamagedLicense = ctrlLicenseInfoWithFilter1.LicenseInfo;

            // Check existiens
            if (_DamagedLicense == null) {

                MessageBox.Show("Damaged/Lost License Info is missing", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _ResetDefaultValues();
                return;
            }

            // Check if License is not active
            if (!_DamagedLicense.IsActive) {

                int ActiveLicense = clsLicense.GetActiveLicenseIDByPersonID(_DamagedLicense.Application.ApplicantPersonID, _DamagedLicense.LicenseClassID);

                if (ActiveLicense == -1) {
                    MessageBox.Show($"License is not Active, There is no active license for this class", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else {
                    MessageBox.Show($"License is not Active, the active license id is : {ActiveLicense}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }

                _ResetDefaultValues();
                return;
            }

            // Check expiration Date
            if (_DamagedLicense.IsLicenseExpired()) {

                MessageBox.Show($"License is expired, You should renew it", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _ResetDefaultValues();
                return;
            }


            if(this._Mode == enMode.Damaged) {
                _SetDataForDamagedLicense();
            }
            else {
                _SetDataForLostLicense();
            }

            gbReplacementFor.Enabled = true;
            btnReplace.Enabled = true;
            lblLinkShowLicenseHistory.Enabled = true;

        }

        private void _ResetDefaultValues() {
            rbDamagedLicense.Checked = true;
            this._Mode = enMode.Damaged;
            this._DamagedLicenseID = -1;
            this._DamagedLicense = null;

            ctrlLicenseInfoWithFilter1.ResetDefaultValues();

            lblRLAppID.Text = "???";
            lblApplicationDate.Text = "???";
            lblApplicationFees.Text = "???";
            lblRenewedLicenseID.Text = "???";
            lblOldLicenseID.Text = "???";
            lblCreatedByUserID.Text = "???";

            btnReplace.Enabled = false;
            lblLinkShowLicenseHistory.Enabled = false;
            lblLinkShowNewLicense.Enabled = false;
            rbDamagedLicense.Checked = true;

            gbReplacementFor.Enabled = false;
        }

        private void _SetDataForDamagedLicense() {
            lblApplicationFees.Text = clsApplicationType.Find((int)clsApplication.enApplicationType.ReplaceDamagedDrivingLicense).ApplicationTypeFees.ToString();
            lblApplicationDate.Text = DateTime.Now.ToShortDateString();
            lblOldLicenseID.Text = _DamagedLicenseID.ToString();
            lblCreatedByUserID.Text = clsGlobal.CurrentUser.User.UserID.ToString();
        }

        private void _SetDataForLostLicense() {
            lblApplicationFees.Text = clsApplicationType.Find((int)clsApplication.enApplicationType.ReplaceLostDrivingLicense).ApplicationTypeFees.ToString();
            lblApplicationDate.Text = DateTime.Now.ToShortDateString();
            lblOldLicenseID.Text = _DamagedLicenseID.ToString();
            lblCreatedByUserID.Text = clsGlobal.CurrentUser.User.UserID.ToString();
        }


        private void rbDamagedLicense_CheckedChanged(object sender, EventArgs e) {

            if (rbDamagedLicense.Checked) {
                this._Mode = enMode.Damaged;
                lblMain.Text = "Replacement For Damage License";
                _SetDataForDamagedLicense();
            }
            else {
                this._Mode = enMode.Lost;
                lblMain.Text = "Replacement For Lost License";
                _SetDataForLostLicense();
            }
        }

        private void btnClose_Click(object sender, EventArgs e) {
            this.Close();
        }

        private void lblLinkShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {
            frmLicenseHistory frm = new frmLicenseHistory(_DamagedLicense.Driver.Person.NationalNo);
            frm.ShowDialog();
        }

        private void btnReplace_Click(object sender, EventArgs e) {

            clsApplication.enApplicationType ApplicationTypeID = (this._Mode == enMode.Damaged ? clsApplication.enApplicationType.ReplaceDamagedDrivingLicense : clsApplication.enApplicationType.ReplaceLostDrivingLicense);
            clsLicense ReplacedLicense = _DamagedLicense.ReplaceLicense(clsGlobal.CurrentUser.User.UserID, ApplicationTypeID);

            if (ReplacedLicense != null) {

                MessageBox.Show($"License Replaced Successfully with license ID = {ReplacedLicense.LicenseID}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else {
                MessageBox.Show("Replace License has been failed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            btnReplace.Enabled = false;
            ctrlLicenseInfoWithFilter1.EnabledFilter = false;
            gbReplacementFor.Enabled = false;
            lblLinkShowNewLicense.Enabled = true;

            lblRLAppID.Text = ReplacedLicense.ApplicationID.ToString();
            lblRenewedLicenseID.Text = ReplacedLicense.LicenseID.ToString();
        }

        private void lblLinkShowNewLicense_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {
            frmShowLicenseInfo frm = new frmShowLicenseInfo(Convert.ToInt32(lblRenewedLicenseID.Text));
            frm.ShowDialog();
        }
    }
}
