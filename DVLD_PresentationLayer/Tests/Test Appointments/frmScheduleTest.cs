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

namespace DVLD_PresentationLayer.Tests.Test_Appointments {
    public partial class frmScheduleTest : Form {

        public event Action TestAppointmentSaved;

        private void OnTestSaved() {
            TestAppointmentSaved?.Invoke();
           
        }



        clsTestType.enTestType _TestTypeID;
        private int _LocalDrivingLicenseApplicationID = -1;
        private int _TestAppointmentID = -1;



        public frmScheduleTest(clsTestType.enTestType testTypeID, int localDrivingLicenseApplicationID, int testAppointmentID = -1) {
            InitializeComponent();
            _TestTypeID = testTypeID;
            _LocalDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
            _TestAppointmentID = testAppointmentID;
        }

        private void frmScheduleTest_Load(object sender, EventArgs e) {

            ctrlScheduleTest1.TestTypeID = _TestTypeID;
            ctrlScheduleTest1.LoadInfo(_LocalDrivingLicenseApplicationID, _TestAppointmentID);
            ctrlScheduleTest1.TestAppointmentSaved += OnTestAppointmentSaved;
                
        }


        public void OnTestAppointmentSaved() {
            // Saved
            OnTestSaved();
        }

        private void btnClose_Click(object sender, EventArgs e) {
            this.Close();
        }


    }
}
