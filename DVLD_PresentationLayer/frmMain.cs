using DVLD_PresentationLayer.Applications;
using DVLD_PresentationLayer.Applications.Detained_License;
using DVLD_PresentationLayer.Applications.International_License;
using DVLD_PresentationLayer.Applications.Local_License;
using DVLD_PresentationLayer.Applications.Release_Detained_License;
using DVLD_PresentationLayer.Applications.Replacement_For_Lost_or_Damaged;
using DVLD_PresentationLayer.Licenses;
using DVLD_PresentationLayer.Licenses.Detain_License;
using DVLD_PresentationLayer.Licenses.International_Licenses;
using DVLD_PresentationLayer.Login;
using DVLD_PresentationLayer.Tests;
using DVLD_PresentationLayer.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_PresentationLayer
{
    public partial class frmMain : Form {

        private frmLogin _FrmLogin;

        public frmMain(frmLogin LoginForm) {

            InitializeComponent();

            _FrmLogin = LoginForm;
        }


        private void peopleToolStripMenuItem_Click(object sender, EventArgs e) {
            frmPeople frm = new frmPeople();
            frm.ShowDialog();

        }

        private void driversToolStripMenuItem_Click(object sender, EventArgs e) {
            frmDrivers frm = new frmDrivers();
            frm.ShowDialog();
        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e) {
            frmUsers frm = new frmUsers();
            frm.ShowDialog();
        }

        private void signOutToolStripMenuItem_Click(object sender, EventArgs e) {

            clsGlobal.CurrentUser = null;
            _FrmLogin.Show();
            //this.Close();
            this.DialogResult = DialogResult.OK;
           
        }

        private void currentUserInfoToolStripMenuItem_Click(object sender, EventArgs e) {
            int UserID = clsGlobal.CurrentUser.User.UserID;

            frmShowUserDetails UserDetails = new frmShowUserDetails(UserID);
            UserDetails.ShowDialog();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e) {
            int UserID = clsGlobal.CurrentUser.User.UserID;

            frmChangePassword ChangePassword = new frmChangePassword(UserID);
            ChangePassword.ShowDialog();
        }


        // Applications
        private void manageApplicationTypesToolStripMenuItem_Click(object sender, EventArgs e) {
            frmApplicationTypes applicationTypes = new frmApplicationTypes();
            applicationTypes.ShowDialog();
        }

        private void manageTestTypesToolStripMenuItem_Click(object sender, EventArgs e) {
            frmTestTypes testTypes = new frmTestTypes();
            testTypes.ShowDialog();
        }

        private void localDrivingLicenseApplicationsToolStripMenuItem_Click(object sender, EventArgs e) {
            frmLocalDrivingLicenseApplications applications = new frmLocalDrivingLicenseApplications();
            applications.ShowDialog();
        }

        private void localLicenseToolStripMenuItem_Click(object sender, EventArgs e) {
            frmAddUpdateLocalDrivingLicense newLocalLicense = new frmAddUpdateLocalDrivingLicense();
            newLocalLicense.ShowDialog();
        }

        private void renewDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e) {
            frmRenewDrivingLicense frm = new frmRenewDrivingLicense();
            frm.ShowDialog();
        }

        private void lostOrDamagedDrivingLicenseStripMenuItem1_Click(object sender, EventArgs e) {
            frmReplacementForLostOrDamagedLicenseApplication frm = new frmReplacementForLostOrDamagedLicenseApplication();
            frm.ShowDialog();
        }

        private void internationalLicenseToolStripMenuItem_Click(object sender, EventArgs e) {
            frmIssueInternatinoalLicense frm = new frmIssueInternatinoalLicense();
            frm.ShowDialog();
        }

        private void internationalLicenseApplicationsToolStripMenuItem_Click(object sender, EventArgs e) {
            frmInternationalDrivingLicenseApplications frm = new frmInternationalDrivingLicenseApplications();
            frm.ShowDialog();
        }

        private void detainLicenseToolStripMenuItem1_Click(object sender, EventArgs e) {
            frmDetainLicense frm = new frmDetainLicense();
            frm.ShowDialog();
        }

        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e) {
            frmReleaseDetainedLicense frm = new frmReleaseDetainedLicense();
            frm.ShowDialog();
        }

        private void detainLicenseToolStripMenuItem_Click(object sender, EventArgs e) {
            frmListDetainedLicenses frm = new frmListDetainedLicenses();
            frm.ShowDialog();
        }

        private void releaseDetainedDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e) {
            frmReleaseDetainedLicense frm = new frmReleaseDetainedLicense();
            frm.ShowDialog();
        }

        private void retakeTestToolStripMenuItem_Click(object sender, EventArgs e) {
            frmLocalDrivingLicenseApplications frm = new frmLocalDrivingLicenseApplications();
            frm.ShowDialog();
        }
    }
}
