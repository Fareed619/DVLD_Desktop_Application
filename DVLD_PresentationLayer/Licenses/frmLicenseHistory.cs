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
    public partial class frmLicenseHistory : Form {

        enum enMode { PersonID = 1, NoDataProvided = 2}

        private enMode _Mode = enMode.NoDataProvided;
        private int _PersonID = -1;


        public frmLicenseHistory() {

            InitializeComponent();
            this._Mode = enMode.NoDataProvided;
        }

        public frmLicenseHistory(int PersonID) {

            InitializeComponent();

            this._Mode = enMode.PersonID;
            _PersonID = PersonID;
        }


        private void frmLicenseHistory_Load(object sender, EventArgs e) {

            switch (this._Mode) {

                case enMode.NoDataProvided:
                    ctrlPersonCardWithFilter1.Enabled = true;
                    ctrlPersonCardWithFilter1.FilterFocus();
                    break;

                case enMode.PersonID:

                    ctrlPersonCardWithFilter1.LoadPersonInfo(_PersonID);
                    ctrlPersonCardWithFilter1.FilterEnabled = false;

                    if (!ctrlLicensesHistory1.LoadLicensesInfoByPersonID(_PersonID)) this.Close();

                    break;

            }

        
        
        }

        private void ctrlPersonCardWithFilter1_PersonSelected(int obj) {

            if(this._Mode == enMode.NoDataProvided) {

                _PersonID = obj;

                if (_PersonID == -1) {
                    ctrlLicensesHistory1.Clear();
                }
                else {
                    ctrlLicensesHistory1.LoadLicensesInfoByPersonID(_PersonID);
                }


            }

        }



    }
}
