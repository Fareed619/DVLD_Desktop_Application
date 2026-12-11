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

namespace DVLD_PresentationLayer.Applications.Detained_License {
    public partial class frmDetainLicense : Form {

        public event Action LicenseDetained;

        private void _OnLicenseDetained() {
            LicenseDetained?.Invoke();
        }


        private int _LicenseID = -1;
        private clsLicense _License;

        public frmDetainLicense() {
            InitializeComponent();
        }


        private void frmDetainLicense_Load(object sender, EventArgs e) {
            gbDetainInfo.Font = new Font("Microsoft Sans Serif", 12, FontStyle.Regular);
            _ResetDefaultValues();

        }

        private void btnClose_Click(object sender, EventArgs e) {
            this.Close();
        }

        private void ctrlLicenseInfoWithFilter1_LicenseSelected(int obj) {
            _LicenseID = obj;
            _License = clsLicense.Find(_LicenseID);

            if(_License == null) {
                MessageBox.Show("License is not Found", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _ResetDefaultValues();
                return;
            }

            // 1 - Active License
            if (!_License.IsActive) {
                MessageBox.Show("License is not Active", "Not Active", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _ResetDefaultValues();
                return;
            }

            // 2 - Not Detained License
            if (_License.IsDetained) {
                MessageBox.Show("License is already Detained", "Detained", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _ResetDefaultValues();
                return;
            }


            // Fill Existing Info
            lblDetentionDate.Text = DateTime.Now.ToShortDateString();
            lblLicenseID.Text = _LicenseID.ToString();
            lblCreatedByUserID.Text = clsGlobal.CurrentUser.User.UserID.ToString();


            btnDetain.Enabled = true;
            lblLinkShowLicenseHistory.Enabled = true;
            txtFineFees.Focus();

        }
            


        private void _ResetDefaultValues() {
            ctrlLicenseInfoWithFilter1.ResetDefaultValues();
            btnDetain.Enabled = false;
            lblLinkShowLicenseHistory.Enabled = false;
            lblLinkShowNewLicense.Enabled = false;


            lblDetentionDate.Text = "???";
            lblLicenseID.Text = "???";
            lblCreatedByUserID.Text = "???";
            lblDetentionID.Text = "???";
        }

        private void txtFineFees_KeyPress(object sender, KeyPressEventArgs e) {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) {
                e.Handled = true; // Block the character
            }
        }

        private void btnDetain_Click(object sender, EventArgs e) {
            // Check if fees field is not empty
            if (string.IsNullOrEmpty(txtFineFees.Text)) {
                errorProvider1.SetError(txtFineFees, "Fine Fees Is Required!");
                return;
            }
            else {
                errorProvider1.SetError(txtFineFees, "");
            }


            int DetentionID = _License.DetainLicense(clsGlobal.CurrentUser.User.UserID, Convert.ToSingle(txtFineFees.Text));

            if (DetentionID == -1) {
                MessageBox.Show("License Detention has been Failed", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _ResetDefaultValues();
                return;
            }

            lblDetentionID.Text = DetentionID.ToString();
            btnDetain.Enabled = false;
            ctrlLicenseInfoWithFilter1.EnabledFilter = false;
            lblLinkShowNewLicense.Enabled = true;
            txtFineFees.ReadOnly = true;
            _OnLicenseDetained();
            MessageBox.Show("License has been Detained Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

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
