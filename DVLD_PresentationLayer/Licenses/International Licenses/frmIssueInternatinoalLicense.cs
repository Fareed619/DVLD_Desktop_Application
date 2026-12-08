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

namespace DVLD_PresentationLayer.Licenses.International_Licenses {
    public partial class frmIssueInternatinoalLicense : Form {

        public event Action InternationalLicenseIssued;

        private void OnInternationalLicenseIssued() {
            InternationalLicenseIssued?.Invoke();
        }

        private int _LocalLicenseID = -1;
        private clsLicense _LocalLicense;

        private clsInternationalLicense _InternationalLicense;


        public frmIssueInternatinoalLicense() {
            InitializeComponent();
        }

        private void frmIssueInternatinoalLicense_Load(object sender, EventArgs e) {
            gbApplicationInfo.Font = new Font("Microsoft Sans Serif", 12, FontStyle.Regular);
            _ResetDefaultValues();
        }

        private void _ResetDefaultValues() {

            btnIssue.Enabled = false;
            lblLinkShowNewLicense.Enabled = false;
            lblLinkShowLicenseHistory.Enabled = false;
            _LocalLicenseID = -1;
            _LocalLicense = null;
            _InternationalLicense = null;


            lblInternationalLicenseAppID.Text = "???";
            lblInternationalLicenseID.Text = "???";

            lblApplicationDate.Text = "???";
            lblIssueDate.Text = "???";
            lblExpirationDate.Text = "???";
            lblApplicationFees.Text = "???";
            lblLocalLicenseID.Text = "???";
            lblCreatedByUserID.Text = "???";


            ctrlLicenseInfoWithFilter1.ResetDefaultValues();

        }

        private void ctrlLicenseInfoWithFilter1_LicenseSelected(int obj) {
            _LocalLicenseID = obj;
            _LocalLicense = clsLicense.Find(_LocalLicenseID);

            if(_LocalLicense == null) {
                MessageBox.Show("Local License is not found", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _ResetDefaultValues();
                return;
            }

            // Check license's Activeness
            if (!_LocalLicense.IsActive) {
                MessageBox.Show("Local License is not Active, choose an active license", "Not Active", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _ResetDefaultValues();
                return;
            }

            // Check License's License Class (Ordinary License Class)
            if (_LocalLicense.LicenseClassID != 3) {
                MessageBox.Show("Local License Class is not Ordinary Class, You must have a local license with ordinary license class", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _ResetDefaultValues();
                return;
            }

            // Check License's Expiration Date
            if (_LocalLicense.IsLicenseExpired()) {
                MessageBox.Show("Local License is Expired", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _ResetDefaultValues();
                return;
            }


            lblLinkShowLicenseHistory.Enabled = true;
            btnIssue.Enabled = true;

            // Fill Controls with available information
            lblApplicationDate.Text = DateTime.Now.ToShortDateString();
            lblIssueDate.Text = DateTime.Now.ToShortDateString();
            lblExpirationDate.Text = DateTime.Now.AddYears(clsLicenseClass.Find(3).DefaultValidityLength).ToShortDateString();
            lblApplicationFees.Text = clsApplicationType.Find((int)clsApplication.enApplicationType.NewInternationalLicense).ApplicationTypeFees.ToString();
            lblLocalLicenseID.Text = _LocalLicenseID.ToString();
            lblCreatedByUserID.Text = clsGlobal.CurrentUser.User.UserID.ToString();
        }

        private void lblLinkShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {
            frmLicenseHistory frm = new frmLicenseHistory(_LocalLicense.Driver.PersonID);
            frm.ShowDialog();
        }
 
        private void lblLinkShowNewLicense_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {
            frmShowInternatinoalLicenseInfo frm = new frmShowInternatinoalLicenseInfo(_InternationalLicense.InternationalLicenseID);
            frm.ShowDialog();
        }


        private void btnClose_Click(object sender, EventArgs e) {
            this.Close();
        }

        private void btnIssue_Click(object sender, EventArgs e) {
            // check if he has an active internatinoal license
            int ActiveLicense = clsInternationalLicense.GetActiveLicenseIDByPersonID(_LocalLicense.Driver.PersonID);

            if (ActiveLicense != -1) {
                MessageBox.Show($"This person has already an active interntaional license with license ID = {ActiveLicense}", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _ResetDefaultValues();

                return;
            }


            _InternationalLicense = clsInternationalLicense.IssueLicense(_LocalLicense, clsGlobal.CurrentUser.User.UserID);


            if(_InternationalLicense == null) {
                MessageBox.Show("Issue New International License Failed", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }   

            lblInternationalLicenseAppID.Text = _InternationalLicense.ApplicationID.ToString();
            lblInternationalLicenseID.Text = _InternationalLicense.InternationalLicenseID.ToString();

            btnIssue.Enabled = false;
            ctrlLicenseInfoWithFilter1.EnabledFilter = false;
            lblLinkShowNewLicense.Enabled = true;

            OnInternationalLicenseIssued();

            MessageBox.Show($"New Internatinoal License has been issued successfully with\ninternational license ID = {_InternationalLicense.InternationalLicenseID}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;

        }
    }
}
