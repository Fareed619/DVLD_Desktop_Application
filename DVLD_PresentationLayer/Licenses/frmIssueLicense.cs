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
    public partial class frmIssueLicense : Form {

        public event Action LicenseIssued;
        private void OnLicenseIssued() {
            LicenseIssued?.Invoke();
        }


        private int _LocalDrivingLicenseApplicationID = -1;
        private clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;


        private clsLicense _License;
        private clsDriver _Driver;



        public frmIssueLicense(int localDrivingLicenseApplicationID) {
            InitializeComponent();
            _LocalDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
        }

        private void frmIssueLicense_Load(object sender, EventArgs e) {

            if(!ctrlShowApplicationInfo1.LoadApplicationInfoByLocalDrivingLicenseApplicaton(_LocalDrivingLicenseApplicationID)) {
                MessageBox.Show("No Application Found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseID(_LocalDrivingLicenseApplicationID);

            _License = new clsLicense();

        }


        private void _PraperLicenseInfo() {

            _License.ApplicationID = _LocalDrivingLicenseApplication.ApplicationID;
            _License.LicenseClassID = _LocalDrivingLicenseApplication.LicenseClassID;
            _License.DriverID = _Driver.DriverID;
            _License.CreatedByUserID = clsGlobal.CurrentUser.User.UserID;
            _License.IssueDate = DateTime.Now;
            _License.ExpirationDate = _License.IssueDate.AddYears(_LocalDrivingLicenseApplication.LicenseClass.DefaultValidityLength);
            _License.IssueReason = clsLicense.enIssueReason.FirstTime;
            _License.Notes = txtNotes.Text;
            _License.IsActive = true;
            _License.PaidFees = _LocalDrivingLicenseApplication.LicenseClass.ClassFees;


        }

        private bool _HandelPersonAsADriverInSystem() {
            // Check if the person is already a driver in the system

            clsDriver ExistingDriver = clsDriver.FindByPersonID(_LocalDrivingLicenseApplication.ApplicantPersonID);

            if(ExistingDriver != null) {
                _Driver = ExistingDriver;
                return true;
            }


            _Driver = new clsDriver();

            _Driver.PersonID = _LocalDrivingLicenseApplication.ApplicantPersonID;
            _Driver.CreatedByUserID = clsGlobal.CurrentUser.User.UserID;
            _Driver.CreatedDate = DateTime.Now;

            if (_Driver.Save()) {
                return true;
            }
            else {
                MessageBox.Show("Adding Driver has been Failed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }



        private void btnClose_Click(object sender, EventArgs e) {
            this.Close();
        }

        private void btnIssue_Click(object sender, EventArgs e) {

            if (!_HandelPersonAsADriverInSystem()) return;
            _PraperLicenseInfo();

            if (_License.Save()) {

                _LocalDrivingLicenseApplication.ApplicationStatus = clsApplication.enAppStatus.Completed;
                _LocalDrivingLicenseApplication.LastStatusDate = DateTime.Now;

                if (!_LocalDrivingLicenseApplication.SaveApplication()) {
                    MessageBox.Show("Updating Application status has been failed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                OnLicenseIssued();

                MessageBox.Show($"License has been issued successfully with license ID = {_License.LicenseID}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else {

                MessageBox.Show("Issue Licesne has been failed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
