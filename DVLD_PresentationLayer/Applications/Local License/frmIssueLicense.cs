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

            // Check if he passed all tests
            if (!_LocalDrivingLicenseApplication.PassedAllTests()) {
                MessageBox.Show("Tests are not passed yet", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            //check if he has an active license with the same license class
            if (_LocalDrivingLicenseApplication.DoesPersonHaveActiveLicenseWithSameLicenseClass()) {
                MessageBox.Show($"{_LocalDrivingLicenseApplication.Applicant.FullName} has already an active license, choose another license class", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }
        }
 
        private void btnClose_Click(object sender, EventArgs e) {
            this.Close();
        }

        private void btnIssue_Click(object sender, EventArgs e) {

            int LicenseID = _LocalDrivingLicenseApplication.IssueLicenseForFirstTime(txtNotes.Text.Trim());

            if (LicenseID != -1) {

                OnLicenseIssued();

                MessageBox.Show($"License has been issued successfully with license ID = {LicenseID}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else { 
           
                MessageBox.Show("Issue Licesne has been failed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
