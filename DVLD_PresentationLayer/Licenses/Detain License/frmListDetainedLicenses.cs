using DVLD_BusinessLogicLayer;
using DVLD_PresentationLayer.Applications.Detained_License;
using DVLD_PresentationLayer.Applications.Release_Detained_License;
using DVLD_PresentationLayer.Forms;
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

namespace DVLD_PresentationLayer.Licenses.Detain_License {
    public partial class frmListDetainedLicenses : Form {

        private DataTable _dtDetainedLicenses;


        public int _RecordsCount {
            get {
                return dgvDetainedLicenses.Rows.Count;
            }
        }


        public frmListDetainedLicenses() {
            InitializeComponent();
        }

        private void frmListDetainedLicenses_Load(object sender, EventArgs e) {
            _LoadDetainedLicensesIntoDGV();
            _SetDGVSettings();

            _SetComboBoxFilterOptions();
            cbFilterBy.SelectedValue = "None";


            _AddItemsTocbIsActiveFilter();
            cbIsActiveFilter.SelectedItem = "All";


            txtFilterValue.Visible = false;
            cbIsActiveFilter.Visible = false;
        }

        private void _LoadDetainedLicensesIntoDGV() {
            _dtDetainedLicenses = clsDetainedLicense.ListDetainedLicenses();
            dgvDetainedLicenses.DataSource = _dtDetainedLicenses;
        }

        private void _SetDGVSettings() {
            if (_RecordsCount > 0) {

                dgvDetainedLicenses.Columns[0].Width = 90;
                dgvDetainedLicenses.Columns[0].HeaderText = "D.ID";

                dgvDetainedLicenses.Columns[1].Width = 90;
                dgvDetainedLicenses.Columns[1].HeaderText = "L.ID";

                dgvDetainedLicenses.Columns[2].Width = 130;
                dgvDetainedLicenses.Columns[2].HeaderText = "D Date";

                dgvDetainedLicenses.Columns[3].Width = 130;
                dgvDetainedLicenses.Columns[3].HeaderText = "Is Released";

                dgvDetainedLicenses.Columns[4].Width = 130;
                dgvDetainedLicenses.Columns[4].HeaderText = "Fine Fees";

                dgvDetainedLicenses.Columns[5].Width = 170;
                dgvDetainedLicenses.Columns[5].HeaderText = "Released Date";

                dgvDetainedLicenses.Columns[6].Width = 150;
                dgvDetainedLicenses.Columns[6].HeaderText = "National No";

                dgvDetainedLicenses.Columns[7].Width = 200;
                dgvDetainedLicenses.Columns[7].HeaderText = "Full Name";

                dgvDetainedLicenses.Columns[8].Width = 150;
                dgvDetainedLicenses.Columns[8].HeaderText = "Release App ID";


                // Font 
                dgvDetainedLicenses.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Bold);
                dgvDetainedLicenses.RowsDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular);

            }
        }

        private void _SetComboBoxFilterOptions() {

            DataTable table = new DataTable("Filters");

            table.Columns.Add("FilterColumn", typeof(string));
            table.Columns.Add("FilterValue", typeof(string));


            table.Rows.Add("None", "None");
            table.Rows.Add("Detention ID", "DetainID");
            table.Rows.Add("Full Name", "FullName");
            table.Rows.Add("National No", "NationalNo");
            table.Rows.Add("License ID", "LicenseID");
            table.Rows.Add("Fine Fees", "FineFees");
            table.Rows.Add("Is Released", "IsReleased");

            cbFilterBy.DisplayMember = "FilterColumn";
            cbFilterBy.ValueMember = "FilterValue";
            cbFilterBy.DataSource = table;

        }

        private void _AddItemsTocbIsActiveFilter() {
            cbIsActiveFilter.Items.Add("All");
            cbIsActiveFilter.Items.Add("Yes");
            cbIsActiveFilter.Items.Add("No");

        }

        private void _ResetFilter() {
            txtFilterValue.Text = string.Empty;
            cbIsActiveFilter.SelectedItem = "All";
            _dtDetainedLicenses.DefaultView.RowFilter = string.Empty;

        }


        private void _FilterBoolean(String Column, byte FilterBool) {

            _dtDetainedLicenses.DefaultView.RowFilter = $"{Column} = {FilterBool}";
        }
        private void _FilterNumber(String Column, int Value) {

            _dtDetainedLicenses.DefaultView.RowFilter = $"CONVERT({Column}, 'System.String') LIKE '%{Value}%'";
        }
        private void _FilterFloat(String Column, float Value) {

            _dtDetainedLicenses.DefaultView.RowFilter = $"CONVERT({Column}, 'System.String') LIKE '%{Value}%'";
        }
        private void _FilterString(String Column, string Value) {

            _dtDetainedLicenses.DefaultView.RowFilter = $"{Column} LIKE '%{Value}%' ";
        }




        private void btnClose_Click(object sender, EventArgs e) {
            this.Close();
        }

        private void btnReleaseLicense_Click(object sender, EventArgs e) {
            frmReleaseDetainedLicense frm = new frmReleaseDetainedLicense();
            frm.LiceenseReleased += _LoadDetainedLicensesIntoDGV;
            frm.ShowDialog();
        }

        private void btnDetainLicense_Click(object sender, EventArgs e) {
            frmDetainLicense frm = new frmDetainLicense();
            frm.LicenseDetained += _LoadDetainedLicensesIntoDGV;
            frm.ShowDialog();
        }

        private void cbIsActiveFilter_SelectedIndexChanged(object sender, EventArgs e) {
            string ColumnName = cbFilterBy.SelectedValue.ToString();
            string Value = cbIsActiveFilter.SelectedItem.ToString();

            if (Value == "Yes") {
                _FilterBoolean(ColumnName, 1);
            }
            else if(Value == "No") {
                _FilterBoolean(ColumnName, 0);
            }
            else {
                _ResetFilter();
            }

        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e) {
            string SelectedValue = cbFilterBy.SelectedValue.ToString();

            switch (SelectedValue) {
                case "None":
                    txtFilterValue.Visible = false;
                    cbIsActiveFilter.Visible = false;
                    _ResetFilter();
                    break;

                case "IsReleased":
                    txtFilterValue.Visible = false;
                    cbIsActiveFilter.Visible = true;
                    break;

                default:
                    txtFilterValue.Visible = true;
                    cbIsActiveFilter.Visible = false;
                    txtFilterValue.Focus();
                    break;

            }
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e) {
            string ColumnName = cbFilterBy.SelectedValue.ToString();
            string TextValue = txtFilterValue.Text.Trim();

            if (string.IsNullOrEmpty(TextValue.Trim())){
                _ResetFilter();
                return;
            }


            switch (ColumnName) {
                case "FullName":
                case "NationalNo":
                    _FilterString(ColumnName, TextValue);
                    break; 

                case "FineFees":
                    _FilterFloat(ColumnName, Convert.ToSingle(TextValue));
                    break;

                default:
                    _FilterNumber(ColumnName, Convert.ToInt32(TextValue));
                    break;


            }
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e) {
            string SelectedValue = cbFilterBy.SelectedValue.ToString();

            if ((SelectedValue == "DetainID" || SelectedValue == "LicenseID") && !char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) {
                e.Handled = true;
            }
        }

        private void dgvDetainedLicenses_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e) {
            lblRecords.Text = $"#Records: {_RecordsCount}";

        }

        private void showPerosnDetailsToolStripMenuItem_Click(object sender, EventArgs e) {
            clsPerson Person = clsPerson.Find((string)dgvDetainedLicenses.CurrentRow.Cells["NationalNo"].Value);
            if (Person == null) return;

            frmPersonDetails frm = new frmPersonDetails(Person.PersonID);
            frm.ShowDialog();
        }

        private void showLicenseInfoToolStripMenuItem_Click(object sender, EventArgs e) {
            frmShowLicenseInfo frm = new frmShowLicenseInfo((int)dgvDetainedLicenses.CurrentRow.Cells["LicenseID"].Value);
            frm.ShowDialog();
        }

        private void showDriverLicensesHistoryToolStripMenuItem_Click(object sender, EventArgs e) {
            clsPerson Person = clsPerson.Find((string)dgvDetainedLicenses.CurrentRow.Cells["NationalNo"].Value);
            if (Person == null) return;

            frmLicenseHistory frm = new frmLicenseHistory(Person.PersonID);
            frm.ShowDialog();
        }

        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e) {
            frmReleaseDetainedLicense frm = new frmReleaseDetainedLicense((int)dgvDetainedLicenses.CurrentRow.Cells["LicenseID"].Value);
            frm.LiceenseReleased += _LoadDetainedLicensesIntoDGV;
            frm.ShowDialog();
        }

        private void dgvDetainedLicenses_SelectionChanged(object sender, EventArgs e) {
            if (dgvDetainedLicenses.SelectedRows.Count > 0) {
                bool IsReleased = (bool)dgvDetainedLicenses.CurrentRow.Cells["IsReleased"].Value;

                if (IsReleased) {
                    releaseDetainedLicenseToolStripMenuItem.Enabled = false;
                }
                else {
                    releaseDetainedLicenseToolStripMenuItem.Enabled = true;

                }

            }
        }
    }
}
