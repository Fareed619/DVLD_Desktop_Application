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

namespace DVLD_PresentationLayer.Applications.Release_Detained_License {

    public partial class frmReleaseDetainedLicense : Form {

        public event Action LiceenseReleased;

        private void _OnLicenseReleased() {
            LiceenseReleased?.Invoke();
        }


        private int _LicenseID = -1;
        private clsLicense _License;


        public frmReleaseDetainedLicense() {
            InitializeComponent();
        }
        public frmReleaseDetainedLicense(int LicenseID) {
            InitializeComponent();
            _LicenseID = LicenseID;

        }

        private void frmReleaseDetainedLicense_Load(object sender, EventArgs e) {
            gbDetainInfo.Font = new Font("Microsoft Sans Serif", 12, FontStyle.Regular);
            _ResetDefaultValues();

            if(_LicenseID != -1) {
                ctrlLicenseInfoWithFilter1.LoadLicenseInfo(this._LicenseID);
            }
        }

        private void ctrlLicenseInfoWithFilter1_LicenseSelected(int obj) {
            _LicenseID = obj;
            _License = clsLicense.Find(_LicenseID);

            if (_License == null) {
                MessageBox.Show("License is not Found", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _ResetDefaultValues();
                return;
            }

            // 1 - The license is Detained
            if (!_License.IsDetained) {
                MessageBox.Show("License is not Detained", "Not Detained", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _ResetDefaultValues();
                return;
            }

            //clsDetainedLicense DetainedLicense = _License.GetDetainedLicenseInfo();
            float ApplicationFees = clsApplicationType.Find((int)clsApplication.enApplicationType.ReleaseDetainedDrivingLicsense).ApplicationTypeFees;

            //if(DetainedLicense == null) {
            //    MessageBox.Show("Detained License is not Found", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    _ResetDefaultValues();
            //    return;
            //}


            // Fill Existing Info
            lblDetentionID.Text = _License.DetainedInfo.DetentionID.ToString();
            lblDetentionDate.Text = _License.DetainedInfo.DetentionDate.ToShortDateString();
            lblFineFees.Text = _License.DetainedInfo.FineFees.ToString();

            lblLicenseID.Text = _LicenseID.ToString();
            lblCreatedByUserID.Text = clsGlobal.CurrentUser.User.UserID.ToString();
            lblApplicationFees.Text = ApplicationFees.ToString();
            lblTotalFees.Text = (_License.DetainedInfo.FineFees + ApplicationFees).ToString();

            btnRelease.Enabled = true;
            lblLinkShowLicenseHistory.Enabled = true;


        }


        private void _ResetDefaultValues() {
            ctrlLicenseInfoWithFilter1.ResetDefaultValues();
            btnRelease.Enabled = false;
            lblLinkShowLicenseHistory.Enabled = false;
            lblLinkShowNewLicense.Enabled = false;


            lblDetentionDate.Text = "???";
            lblLicenseID.Text = "???";
            lblCreatedByUserID.Text = "???";
            lblDetentionID.Text = "???";
            lblApplicationFees.Text = "???";
            lblApplicationID.Text = "???";
            lblTotalFees.Text = "???";
            lblFineFees.Text = "???";

        }

        private void btnRelease_Click(object sender, EventArgs e) {

           clsDetainedLicense ReleasedLicense = _License.ReleaseDetainedLicense(clsGlobal.CurrentUser.User.UserID);

            if(ReleasedLicense == null) {
                MessageBox.Show("Release License has been Failed", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _ResetDefaultValues();
                return;
            }

            lblApplicationID.Text = ReleasedLicense.ReleaseApplicationID.ToString();
            btnRelease.Enabled = false;
            ctrlLicenseInfoWithFilter1.EnabledFilter = false;
            lblLinkShowNewLicense.Enabled = true;

            _OnLicenseReleased();
            MessageBox.Show("License has been released successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }



        private void btnClose_Click(object sender, EventArgs e) {
            this.Close();
        }

        private void lblLinkShowNewLicense_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {
            frmShowLicenseInfo frm = new frmShowLicenseInfo(_LicenseID);
            frm.ShowDialog();
        }

        private void lblLinkShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {
            frmLicenseHistory frm = new frmLicenseHistory(_License.Driver.PersonID);
            frm.ShowDialog();
        }

     
    }
}
