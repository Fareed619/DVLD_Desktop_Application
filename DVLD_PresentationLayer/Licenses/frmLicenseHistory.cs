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

        private string _NationalNo = "";
        public frmLicenseHistory(string NationalNo) {

            InitializeComponent();

            _NationalNo = NationalNo;
        }

        private void frmLicenseHistory_Load(object sender, EventArgs e) {

            ctrlPersonCardWithFilter1.LoadPersonInfo(_NationalNo);
            ctrlLicensesHistory1.LoadLocalLicenses(_NationalNo);

            // TODO : Load International Licenses As Well

        }
    }
}
