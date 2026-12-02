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
using static DVLD_BusinessLogicLayer.clsTestType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace DVLD_PresentationLayer.Applications.Controls {
    public partial class ctrlScheduleTest : UserControl {

        public event Action TestAppointmentSaved;
        private void OnTestAppointmentSaved() {
            TestAppointmentSaved?.Invoke();
        }

        enum enMode { AddNew = 1, Update = 2 }
        enMode _Mode = enMode.AddNew;


        enum enCreationMode { FirstTime = 1, Retake = 2}
        enCreationMode _CreationMode = enCreationMode.FirstTime;




        private int _TestAppointmentID = -1;
        private clsTestAppointment _TestAppointment;


        private int _LocalDrivingLicenseApplicationID = -1;
        private clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;



        private clsTestType.enTestType _TestTypeID = clsTestType.enTestType.VisionTest;

        public clsTestType.enTestType TestTypeID {
            get {
                return _TestTypeID;
            }
            set {
                _TestTypeID = value;

                switch (_TestTypeID) {
                    case clsTestType.enTestType.VisionTest:
                        picBMain.Image = Properties.Resources.Vision_512;
                        gbSechduleTest.Text = "Vision Test";
                        break;

                    case clsTestType.enTestType.WrittenTest:
                        picBMain.Image = Properties.Resources.Written_Test_512;
                        gbSechduleTest.Text = "Written Test";
                        break;

                    case clsTestType.enTestType.StreetTest:
                        picBMain.Image = Properties.Resources.Street_Test_32;
                        gbSechduleTest.Text = "Street Test";
                        break;

                    default:
                        picBMain.Image = Properties.Resources.Vision_512;
                        gbSechduleTest.Text = "Vision Test";
                        break;
                }

            }
        }


        public ctrlScheduleTest() {

            InitializeComponent();
        }

        private void ctrlScheduleTest_Load(object sender, EventArgs e) {
            _SetDefaultValues();
        }


        public void LoadInfo(int LocalDrivingLicenseApplicationID, int TestAppointmentID = -1) {

            // Decide The Mode
            this._Mode = (TestAppointmentID == -1 ? this._Mode = enMode.AddNew : this._Mode = enMode.Update);

            _TestAppointmentID = TestAppointmentID;
            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseID(LocalDrivingLicenseApplicationID);


            if (_LocalDrivingLicenseApplication == null) {
                MessageBox.Show("Local Driving Licesnse is missing", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _SetDefaultValues();
                btnSave.Enabled = false;
                return;
            }


            // Decide the creation Mode
            if (_LocalDrivingLicenseApplication.DoesLocalApplicationAttendTestType(_TestTypeID)) {
                _CreationMode = enCreationMode.Retake;
            }
            else {
                _CreationMode = enCreationMode.FirstTime;
            }



            if (this._Mode == enMode.AddNew) {

                _TestAppointment = new clsTestAppointment();
                _SetNewTestAppointmentValues();
                _FillControlsFromTestAppointmentInfo();

                if(_CreationMode == enCreationMode.Retake) {
                    _HandleRetakeApplication();
                }
                else {
                    gbRetakeTestInfo.Enabled = false;
                }



                if (!_HandleActiveTestAppointmentConstraint())
                    return;

            }
            else {

                _TestAppointment = clsTestAppointment.Find(_TestAppointmentID);

                if (_TestAppointment == null) {
                    MessageBox.Show("Test Appointment is missing", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    _SetDefaultValues();
                    return;
                }
                _FillControlsFromTestAppointmentInfo();

                if(DateTime.Compare(DateTime.Now, _TestAppointment.AppointmentDate)  < 0) {
                    dateTimePicker1.MinDate = DateTime.Now;
                }
                else {
                    dateTimePicker1.MinDate = _TestAppointment.AppointmentDate;
                }


                if (_TestAppointment.RetakeTestApplicationID != -1) { // There is an application linked with it

                    gbRetakeTestInfo.Enabled = true;

                    lblRAppFees.Text = _TestAppointment.RetakeTestApplication.PaidFees.ToString();
                    lblRTotalFees.Text = (_TestAppointment.RetakeTestApplication.PaidFees + _TestAppointment.PaidFees).ToString();
                    lblRAppID.Text = _TestAppointment.RetakeTestApplication.ApplicationID.ToString();

                }
                else {
                    gbRetakeTestInfo.Enabled = false;
                }
            }



           
            if (!_HandleAppointmentLockedConstraint())
                return;

            if (!_HandlePrviousTestConstraint())
                return;

        }


        private bool _HandleActiveTestAppointmentConstraint() {

            // Check if this user has already an active appointment
            if (clsTestAppointment.DoesLocalApplicationHaveActiveAppointment(_LocalDrivingLicenseApplicationID, _TestTypeID) != null) {

                lblUserMessage.Text = "Person Already have an active appointment for this test";
                btnSave.Enabled = false;
                dateTimePicker1.Enabled = false;
                return false;
            }
   
            return true;
            
        }

        private bool _HandleAppointmentLockedConstraint() {

            if (_TestAppointment.IsLocked) {
                lblUserMessage.Visible = true;
                lblUserMessage.Text = "Person already sat for the test, appointment loacked.";
                dateTimePicker1.Enabled = false;
                btnSave.Enabled = false;
                return false;

            }
            else
                lblUserMessage.Visible = false;

            return true;
        }

        private bool _HandlePrviousTestConstraint() {
            switch (TestTypeID) {
                case clsTestType.enTestType.VisionTest:
                    //in this case no required prvious test to pass.
                    lblUserMessage.Visible = false;

                    return true;

                case clsTestType.enTestType.WrittenTest:
                    //Written Test, you cannot sechdule it before person passes the vision test.
                    //we check if pass visiontest 1.
                    if (!clsTestAppointment.IsTestCompleted(_LocalDrivingLicenseApplicationID, clsTestType.enTestType.VisionTest)) {
                        lblUserMessage.Text = "Cannot Sechule, Vision Test should be passed first";
                        lblUserMessage.Visible = true;
                        btnSave.Enabled = false;
                        dateTimePicker1.Enabled = false;
                        return false;
                    }
                    else {
                        lblUserMessage.Visible = false;
                        btnSave.Enabled = true;
                        dateTimePicker1.Enabled = true;
                    }


                    return true;

                case clsTestType.enTestType.StreetTest:

                    //Street Test, you cannot sechdule it before person passes the written test.
                    //we check if pass Written 2.
                    if (!clsTestAppointment.IsTestCompleted( _LocalDrivingLicenseApplicationID, clsTestType.enTestType.WrittenTest)) {
                        lblUserMessage.Text = "Cannot Sechule, Written Test should be passed first";
                        lblUserMessage.Visible = true;
                        btnSave.Enabled = false;
                        dateTimePicker1.Enabled = false;
                        return false;
                    }
                    else {
                        lblUserMessage.Visible = false;
                        btnSave.Enabled = true;
                        dateTimePicker1.Enabled = true;
                    }


                    return true;

            }
            return true;

        }


        private void _FillControlsFromTestAppointmentInfo() {

            lblMain.Text = _TestAppointment.TestTypeID.ToString();
            lblLDLAppID.Text = _TestAppointment.LocalDrivingLicenseApplicationID.ToString();
            lblLClass.Text = _TestAppointment.LocalDrivingLicenseApplication.LicenseClass.ClassName;
            lblName.Text = _TestAppointment.LocalDrivingLicenseApplication.Applicant.FullName;
            lblFees.Text = _TestAppointment.TestType.TestTypeFees.ToString();
            dateTimePicker1.Value = _TestAppointment.AppointmentDate;


        }
      
        private void _SetDefaultValues() {
            lblMain.Text = "???";
            lblLDLAppID.Text = "???";
            lblLClass.Text = "???";
            lblName.Text = "???";
            lblFees.Text = "???";
            dateTimePicker1.Value = DateTime.Now;
            gbRetakeTestInfo.Enabled = false;
            lblUserMessage.Visible = false;

        }

        private void _SetNewTestAppointmentValues() {

            _TestAppointment.LocalDrivingLicenseApplication = _LocalDrivingLicenseApplication;
            _TestAppointment.LocalDrivingLicenseApplicationID = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID;
            _TestAppointment.TestTypeID = _TestTypeID;
            _TestAppointment.TestType = clsTestType.Find((clsTestType.enTestType)_TestTypeID);
            _TestAppointment.PaidFees = _TestAppointment.TestType.TestTypeFees;
            _TestAppointment.CreatedByUserID = clsGlobal.CurrentUser.User.UserID;
            _TestAppointment.AppointmentDate = DateTime.Now;
            _TestAppointment.IsLocked = false;

            byte Trials = clsTest.TrialsCount(_TestAppointment.LocalDrivingLicenseApplicationID, (int)_TestAppointment.TestTypeID);
            lblTrial.Text = Trials.ToString();

        }

        private void _SetAppropriateImageAndTitle(clsTestType.enTestType TestTypeID) {

            switch (TestTypeID) {
                case clsTestType.enTestType.VisionTest:
                    picBMain.Image = Properties.Resources.Vision_512;
                    gbSechduleTest.Text = "Vision Test";
                    break;

                case clsTestType.enTestType.WrittenTest:
                    picBMain.Image = Properties.Resources.Written_Test_512;
                    gbSechduleTest.Text = "Written Test";
                    break;

                case clsTestType.enTestType.StreetTest:
                    picBMain.Image = Properties.Resources.Street_Test_32;
                    gbSechduleTest.Text = "Street Test";
                    break;
            }
        }

        private void _HandleRetakeApplication() {

            gbRetakeTestInfo.Enabled = true;

            clsApplication _RetakeApplication = new clsApplication();

            _RetakeApplication.ApplicationTypeID = clsApplication.enApplicationType.RetakeTest;
            _RetakeApplication.ApplicationDate = DateTime.Now;
            _RetakeApplication.ApplicationStatus = clsApplication.enAppStatus.Completed;
            _RetakeApplication.ApplicantPersonID = _LocalDrivingLicenseApplication.ApplicantPersonID;

            _RetakeApplication.LastStatusDate = DateTime.Now;
            _RetakeApplication.CreatedByUserID = _TestAppointment.CreatedByUserID;
            _RetakeApplication.PaidFees = clsApplicationType.Find((int)_RetakeApplication.ApplicationTypeID).ApplicationTypeFees;


          


            if (!_RetakeApplication.SaveApplication()) {
                MessageBox.Show("Retake Application Failed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblRAppFees.Text = _RetakeApplication.PaidFees.ToString();
            lblRTotalFees.Text = (_RetakeApplication.PaidFees + _TestAppointment.PaidFees).ToString();
            lblRAppID.Text = _RetakeApplication.ApplicationID.ToString();

            _TestAppointment.RetakeTestApplicationID = _RetakeApplication.ApplicationID;
            lblMain.Text = "Schedule Retake Test";
            lblMain.Location = new Point(40, lblMain.Location.Y);

        }

        private void btnSave_Click(object sender, EventArgs e) {

            _TestAppointment.AppointmentDate = dateTimePicker1.Value;
          
            if (_TestAppointment.Save()) {
                OnTestAppointmentSaved();
                MessageBox.Show("Test Appointment Saved Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else {
                MessageBox.Show("Test Appointment Failed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }

      
    }
}
