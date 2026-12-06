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

        private int _DamagedLicenseID = -1;
        private clsLicense _DamagedLicense;


        private int _GetApplicationType {
            get {
                if (rbDamagedLicense.Checked) {
                    return (int)clsApplication.enApplicationType.ReplaceDamagedDrivingLicense;
                }
                else {
                    return (int)clsApplication.enApplicationType.ReplaceLostDrivingLicense;
                }
            }
        }



        public frmReplacementForLostOrDamagedLicenseApplication() {
            InitializeComponent();
        }

        private void frmReplacementForLostOrDamagedLicenseApplication_Load(object sender, EventArgs e) {
            gbReplacementFor.Font = new Font("Microsoft Sans Serif", 12, FontStyle.Regular);
            gbApplicationInfoForNewLicense.Font = new Font("Microsoft Sans Serif", 12, FontStyle.Regular);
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


            _SetDataInControls();

            gbReplacementFor.Enabled = true;
            btnReplace.Enabled = true;
            lblLinkShowLicenseHistory.Enabled = true;

        }

        private void _ResetDefaultValues() {
            rbDamagedLicense.Checked = true;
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

        private void _SetDataInControls() {

            lblApplicationFees.Text = clsApplicationType.Find(this._GetApplicationType).ApplicationTypeFees.ToString();

            lblApplicationDate.Text = DateTime.Now.ToShortDateString();
            lblOldLicenseID.Text = _DamagedLicenseID.ToString();
            lblCreatedByUserID.Text = clsGlobal.CurrentUser.User.UserID.ToString();
        }


        private void rbDamagedLicense_CheckedChanged(object sender, EventArgs e) {

            if (rbDamagedLicense.Checked) {
                lblMain.Text = "Replacement For Damage License";
            }
            else {
                lblMain.Text = "Replacement For Lost License";
            }

            lblApplicationFees.Text = clsApplicationType.Find(this._GetApplicationType).ApplicationTypeFees.ToString();

        }

        private void btnClose_Click(object sender, EventArgs e) {
            this.Close();
        }

        private void lblLinkShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {
            frmLicenseHistory frm = new frmLicenseHistory(_DamagedLicense.Driver.Person.NationalNo);
            frm.ShowDialog();
        }

        private void btnReplace_Click(object sender, EventArgs e) {

            clsLicense ReplacedLicense = _DamagedLicense.ReplaceLicense(clsGlobal.CurrentUser.User.UserID, (clsApplication.enApplicationType)_GetApplicationType);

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
