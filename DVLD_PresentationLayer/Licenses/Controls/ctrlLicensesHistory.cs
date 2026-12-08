using DVLD_BusinessLogicLayer;
using DVLD_PresentationLayer.Licenses.International_Licenses;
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
    public partial class ctrlLicensesHistory : UserControl {

        private int _DriverID = -1;
        private clsDriver _Driver;
            

        private int _LocalLicensesRecords {
            get {
                return dgvLocalLicenses.Rows.Count;
            }
        }
        private int _InternationalLicensesRecords {
            get {
                return dgvInternationalLicenses.Rows.Count;
            }
        }


        public ctrlLicensesHistory() {
            InitializeComponent();
        }


        private void ctrlLicensesHistory_Load(object sender, EventArgs e) {
            _SetTabControlFontSettings();

            groupBox1.Font = new Font("Microsoft Sans Serif", 11, FontStyle.Bold);
        }



        public bool LoadLicensesInfoByPersonID(int PersonID) {

            _Driver = clsDriver.FindByPersonID(PersonID);

            if (_Driver == null) {

                MessageBox.Show($"This Person has no licenses", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Clear();
                return false;
            }

            _DriverID = _Driver.DriverID;

            _LoadLocalLicenses();
            _LoadInternationalLicenses();
            return true;
        }

        public bool LoadLicensesInfoByDriverID(int DriverID) {
            _DriverID = DriverID;
            _Driver = clsDriver.FindByDriverID(DriverID);

            if(_Driver == null) {

                MessageBox.Show($"This Person has no licenses", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Clear();
                return false;
            }

            _LoadLocalLicenses();
            _LoadInternationalLicenses();
            return true;
        }

        public void Clear() {
            dgvLocalLicenses.DataSource = null;
            dgvInternationalLicenses.DataSource = null;
        }

        private bool _LoadLocalLicenses() {
            dgvLocalLicenses.DataSource = clsDriver.GetLocalLicensesByDriverID(_DriverID);

            _SetLocalDGVSettings();
            return true;
        }

        private bool _LoadInternationalLicenses() {
            dgvInternationalLicenses.DataSource = clsDriver.GetInternationalLicensesByDriverID(_DriverID);

            _SetInternationalDGVSettings();
            return true;
        }


 
        private void _SetTabControlFontSettings() {
            // Save the original default font
            Font defaultFont = this.Font;

            // Set the custom font for the tab headers
            tabControl1.Font = new Font("Segoe UI", 11, FontStyle.Bold);

            // Re-apply the default font to each TabPage so child controls inherit it
            foreach (TabPage page in tabControl1.TabPages) {
                page.Font = defaultFont;
            }
        }
        private void _SetLocalDGVSettings() {

            if (_LocalLicensesRecords > 0) {

                dgvLocalLicenses.Columns[0].Width = 120;
                dgvLocalLicenses.Columns[0].HeaderText = "Lic.ID";

                dgvLocalLicenses.Columns[1].Width = 120;
                dgvLocalLicenses.Columns[1].HeaderText = "App ID";

                dgvLocalLicenses.Columns[2].Width = 250;
                dgvLocalLicenses.Columns[2].HeaderText = "Class Name";

                dgvLocalLicenses.Columns[3].Width = 150;
                dgvLocalLicenses.Columns[3].HeaderText = "Issue Date";

                dgvLocalLicenses.Columns[4].Width = 170;
                dgvLocalLicenses.Columns[4].HeaderText = "Expiration Date";

                dgvLocalLicenses.Columns[5].Width = 120;
                dgvLocalLicenses.Columns[5].HeaderText = "Is Active";


                // Font 
                dgvLocalLicenses.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Bold);
                dgvLocalLicenses.RowsDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular);

            }
        }
        private void _SetInternationalDGVSettings() {


            if (_InternationalLicensesRecords > 0) {

                //dgvInternationalLicenses.Columns[0].Width = 150;
                dgvInternationalLicenses.Columns[0].HeaderText = "Int.License.ID";


                //dgvInternationalLicenses.Columns[1].Width = 120;
                dgvInternationalLicenses.Columns[1].HeaderText = "App ID";

                //dgvInternationalLicenses.Columns[2].Width = 250;
                dgvInternationalLicenses.Columns[2].HeaderText = "L.License ID";

                //dgvInternationalLicenses.Columns[3].Width = 150;
                dgvInternationalLicenses.Columns[3].HeaderText = "Issue Date";

                //dgvInternationalLicenses.Columns[4].Width = 170;
                dgvInternationalLicenses.Columns[4].HeaderText = "Expiration Date";

                //dgvInternationalLicenses.Columns[5].Width = 120;
                dgvInternationalLicenses.Columns[5].HeaderText = "Is Active";


                // Font 
                dgvInternationalLicenses.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Bold);
                dgvInternationalLicenses.RowsDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular);

            }

        }
       

        private void dgvLocalLicenses_DataSourceChanged(object sender, EventArgs e) {
            lblLocalLicenses.Text = $"#Records: {_LocalLicensesRecords}";
        }

        private void dgvInternationalLicenses_DataSourceChanged(object sender, EventArgs e) {
            lblInternationalRecords.Text = $"#Records: {_InternationalLicensesRecords}";

        }



        // International
        private void showLicenseInfoToolStripMenuItem_Click(object sender, EventArgs e) {
            frmShowInternatinoalLicenseInfo frm = new frmShowInternatinoalLicenseInfo((int)dgvInternationalLicenses.CurrentRow.Cells["InternationalLicenseID"].Value);
            frm.ShowDialog();

        }

        // Local
        private void showLicenseInfoToolStripMenuItem1_Click(object sender, EventArgs e) {

            frmShowLicenseInfo frm = new frmShowLicenseInfo((int)dgvLocalLicenses.CurrentRow.Cells["LicenseID"].Value);
            frm.ShowDialog();
        }

        private void dgvInternationalLicenses_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e) {
            //_SetInternationalDGVSettings();

        }
    }
}
