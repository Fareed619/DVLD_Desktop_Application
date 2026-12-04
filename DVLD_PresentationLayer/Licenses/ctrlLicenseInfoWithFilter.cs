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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace DVLD_PresentationLayer.Licenses {
    public partial class ctrlLicenseInfoWithFilter : UserControl {

        public event Action<int> LicenseSelected;

        private void OnLicenseSelected(int LicenseID) {
            LicenseSelected?.Invoke(LicenseID);
        }

        private int _LicenseID = -1;

        public int LicenseID {
            get {
                return ctrlLicenseInfo1.LicenseID;
            }
        }
        public clsLicense LicenseInfo {
            get {
                return ctrlLicenseInfo1.SelectedLicense;
            }
        }

        public bool EnabledFilter {
            get {
                return txtFilterValue.Enabled;
            }
            set {
                txtFilterValue.Enabled = value;
            }
        }


        public ctrlLicenseInfoWithFilter() {
            InitializeComponent();
        }

        private void ctrlLicenseInfoWithFilter_Load(object sender, EventArgs e) {
            gbFilter.Font = new Font("Microsoft Sans Serif", 12, FontStyle.Regular);
            txtFilterValue.Focus();

        }

        public void LoadLicenseInfo(int LicenseID) {

            txtFilterValue.Text = LicenseID.ToString();
            btnSearchLicense.PerformClick();
            

            gbFilter.Enabled = false;
        }

        public void ResetDefaultValues() {
            txtFilterValue.Text = "";
            txtFilterValue.Focus();
            ctrlLicenseInfo1.ResetDefaultValues();
        }

        private bool _HandleLicenseIdFromTextBox() {

            string FilterText = txtFilterValue.Text.Trim();

            if (string.IsNullOrEmpty(FilterText)) {
                _LicenseID = 1;
                MessageBox.Show("Provide Liense ID First", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            _LicenseID = Convert.ToInt32(FilterText);
            return true;
        }

        private void btnSearchLicense_Click(object sender, EventArgs e) {

            if (!_HandleLicenseIdFromTextBox()) return;
            if (ctrlLicenseInfo1.LoadLicenseInfoByLicenseID(_LicenseID)) {
                OnLicenseSelected(ctrlLicenseInfo1.LicenseID);
                return;
            }
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e) {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar)) {
                e.Handled = true; // Block the character
            }

            if(e.KeyChar == (char)13) {
                btnSearchLicense.PerformClick();
            }
        }

    }
}
