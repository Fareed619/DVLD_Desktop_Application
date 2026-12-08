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
    public partial class frmShowInternatinoalLicenseInfo : Form {

        private int _InternatinoalLicenseID = -1;
        public frmShowInternatinoalLicenseInfo(int InternationalLicenseID) {
            InitializeComponent();
            _InternatinoalLicenseID = InternationalLicenseID;
        }

        private void frmShowInternatinoalLicenseInfo_Load(object sender, EventArgs e) {

            if (!ctrlShowInternationalLicenseInfo1.LoadLicenseInfoByInternationalLicenseID(_InternatinoalLicenseID)) {
                this.Close();
                return;
            }
        }

        private void btnClose_Click(object sender, EventArgs e) {
            this.Close();
        }

       
       
    }
}
