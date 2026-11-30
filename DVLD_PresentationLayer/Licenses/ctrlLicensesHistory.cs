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
    public partial class ctrlLicensesHistory : UserControl {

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


        public bool LoadLocalLicenses(int PersonID) {

            dgvInternationalLicenses.DataSource = clsLicense.GetAllLocalLicensesForPerson(PersonID);

            _SetLocalDGVSettings();
            return true;
        }

        public bool LoadLocalLicenses(string NatinoalNo) {

            dgvLocalLicenses.DataSource = clsLicense.GetAllLocalLicensesForPerson(NatinoalNo);

            _SetLocalDGVSettings();
            return true;
        }

        // TODO: 
        public bool LoadInternationalLicenses(int PersonID) {
            return false;
        }
        public bool LoadInternationalLicenses(string NatinoalNo) {
            return false;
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

                dgvInternationalLicenses.Columns[0].Width = 120;
                dgvInternationalLicenses.Columns[0].HeaderText = "Lic.ID";

                dgvInternationalLicenses.Columns[1].Width = 120;
                dgvInternationalLicenses.Columns[1].HeaderText = "App ID";

                dgvInternationalLicenses.Columns[2].Width = 250;
                dgvInternationalLicenses.Columns[2].HeaderText = "Class Name";

                dgvInternationalLicenses.Columns[3].Width = 150;
                dgvInternationalLicenses.Columns[3].HeaderText = "Issue Date";

                dgvInternationalLicenses.Columns[4].Width = 170;
                dgvInternationalLicenses.Columns[4].HeaderText = "Expiration Date";

                dgvInternationalLicenses.Columns[5].Width = 120;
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
    }
}
