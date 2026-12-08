using DVLD_BusinessLogicLayer;
using DVLD_PresentationLayer.Forms;
using DVLD_PresentationLayer.Licenses;
using DVLD_PresentationLayer.Licenses.International_Licenses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_PresentationLayer.Applications.International_License {
    public partial class frmInternationalDrivingLicenseApplications : Form {

        private DataTable _dtInternationalLicenses = new DataTable();

        public int _RecordsCount {
            get {
                return dgvInternationalApplications.Rows.Count;
            }
        }

        public frmInternationalDrivingLicenseApplications() {
            InitializeComponent();
        }

        private void frmInternationalDrivingLicenseApplications_Load(object sender, EventArgs e) {
            _LoadInternationalDrivingLicesneListIntoDGV();
            _SetDGVSettings();

            _SetComboBoxFilterOptions();
            cbFilterBy.SelectedValue = "None";


            _AddItemsTocbIsActiveFilter();
            cbIsActiveFilter.SelectedItem = "All";
 

            txtFilterValue.Visible = false;
            cbIsActiveFilter.Visible = false;
        }


        private void _LoadInternationalDrivingLicesneListIntoDGV() {
            _dtInternationalLicenses = clsInternationalLicense.ListLicenses();
            dgvInternationalApplications.DataSource = _dtInternationalLicenses;
        }

        private void _SetDGVSettings() {

            if (_RecordsCount > 0) {

                dgvInternationalApplications.Columns[0].Width = 150;
                dgvInternationalApplications.Columns[0].HeaderText = "Int.License ID";

                dgvInternationalApplications.Columns[1].Width = 130;
                dgvInternationalApplications.Columns[1].HeaderText = "Application ID";

                dgvInternationalApplications.Columns[2].Width = 130;
                dgvInternationalApplications.Columns[2].HeaderText = "Driver ID";

                dgvInternationalApplications.Columns[3].Width = 150;
                dgvInternationalApplications.Columns[3].HeaderText = "L.License ID";

                dgvInternationalApplications.Columns[4].Width = 150;
                dgvInternationalApplications.Columns[4].HeaderText = "Issue Date";

                dgvInternationalApplications.Columns[5].Width = 200;
                dgvInternationalApplications.Columns[5].HeaderText = "Expiration Date";

                dgvInternationalApplications.Columns[6].Width = 100;
                dgvInternationalApplications.Columns[6].HeaderText = "Is Active";


                // Font 
                dgvInternationalApplications.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Bold);
                dgvInternationalApplications.RowsDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular);

            }

        }

        private void _SetComboBoxFilterOptions() {

            DataTable table = new DataTable("Filters");

            table.Columns.Add("FilterColumn", typeof(string));
            table.Columns.Add("FilterValue", typeof(string));

            table.Rows.Add("None", "None");
            table.Rows.Add("Int. License ID", "InternationalLicenseID");
            table.Rows.Add("Applicatino ID", "ApplicationID");
            table.Rows.Add("Driver ID", "DriverID");
            table.Rows.Add("L. License ID", "IssuedUsingLocalLicenseID");
            table.Rows.Add("Is Active", "IsActive");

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
            cbFilterBy.SelectedValue = "None";
            txtFilterValue.Text = string.Empty;
            _dtInternationalLicenses.DefaultView.RowFilter = string.Empty;

        }

        private void _FilterBoolean(String Column, byte FilterBool) {

            _dtInternationalLicenses.DefaultView.RowFilter = $"{Column} = {FilterBool}";
        }

        private void _OnNewInternatinoalLicenseIssued() {
            _LoadInternationalDrivingLicesneListIntoDGV();
        }

        private void btnAddInternationalApplication_Click(object sender, EventArgs e) {
            frmIssueInternatinoalLicense frm = new frmIssueInternatinoalLicense();
            frm.InternationalLicenseIssued += _OnNewInternatinoalLicenseIssued;
            frm.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e) {
            this.Close();
        }

        private void dgvInternationalApplications_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e) {
            lblRecords.Text = $"#Records: {_RecordsCount}";
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e) {

            string ColumnName = cbFilterBy.SelectedValue.ToString().Trim();
            string Value = txtFilterValue.Text.Trim();

            if (ColumnName == "None") {
                txtFilterValue.Visible = false;
                cbIsActiveFilter.Visible = false;
                _ResetFilter();
                return;
            }

            if(ColumnName == "IsActive") {
                cbIsActiveFilter.Visible = true;
                txtFilterValue.Visible = false;

                return;
            }

            cbIsActiveFilter.Visible = false;
            txtFilterValue.Visible = true;
            txtFilterValue.Focus();

        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e) {
            string Value = txtFilterValue.Text.Trim();
            string ColumnName = cbFilterBy.SelectedValue.ToString();

            _dtInternationalLicenses.DefaultView.RowFilter = $"CONVERT({ColumnName}, 'System.String') LIKE '%{Value}%'";

        }

        private void cbIsActiveFilter_SelectedIndexChanged(object sender, EventArgs e) {

            switch (cbIsActiveFilter.SelectedIndex) {
                case 1:
                    _FilterBoolean("IsActive", 1);
                    break;

                case 2:
                    _FilterBoolean("IsActive", 0);
                    break;

                default:
                    _ResetFilter();
                    break;
            }
        }

        private void showPerosnDetailsToolStripMenuItem_Click(object sender, EventArgs e) {
            clsDriver Driver = clsDriver.FindByDriverID((int)dgvInternationalApplications.CurrentRow.Cells["DriverID"].Value);
            if (Driver == null) return;

            frmPersonDetails frm = new frmPersonDetails(Driver.PersonID);
            frm.ShowDialog();
        }

        private void showDriverLicensesHistoryToolStripMenuItem_Click(object sender, EventArgs e) {
            clsDriver Driver = clsDriver.FindByDriverID((int)dgvInternationalApplications.CurrentRow.Cells["DriverID"].Value);
            if (Driver == null) return;

            frmLicenseHistory frm = new frmLicenseHistory(Driver.PersonID);
            frm.ShowDialog();
        }

        private void showLicenseInfoToolStripMenuItem_Click(object sender, EventArgs e) {
            frmShowInternatinoalLicenseInfo frm = new frmShowInternatinoalLicenseInfo((int)dgvInternationalApplications.CurrentRow.Cells["InternationalLicenseID"].Value);
            frm.ShowDialog();
        }
    }
}
