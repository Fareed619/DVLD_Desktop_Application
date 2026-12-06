using DVLD_BusinessLogicLayer;
using DVLD_PresentationLayer.Forms;
using DVLD_PresentationLayer.Licenses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_PresentationLayer
{
    public partial class frmDrivers : Form
    {
        private DataTable _dtDrivers;
        private DataView _dvDrivers;

        private int _RecordsCount {
            get {
                return dgvDrivers.Rows.Count;
            }
        }



        public frmDrivers() {
            InitializeComponent();
        }

        private void frmDrivers_Load(object sender, EventArgs e) {
            _LoadDriversIntoDGV();
            _SetDGVSettings();
            _FillcomboBoxFilter();

            comboBoxFilter.SelectedIndex = 0;
        }


        private void _LoadDriversIntoDGV() {
            _dtDrivers = clsDriver.ListDrivers();
            _dvDrivers = _dtDrivers.DefaultView;

            dgvDrivers.DataSource = _dvDrivers;

            if(_dtDrivers == null) {
                MessageBox.Show("Drivers Table is missing", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }
        }
        private void _SetDGVSettings() {

            if (_RecordsCount > 0) {
                dgvDrivers.Columns[0].Width = 140;
                dgvDrivers.Columns[0].HeaderText = "Driver ID";

                dgvDrivers.Columns[1].Width = 140;
                dgvDrivers.Columns[1].HeaderText = "Person ID";

                dgvDrivers.Columns[2].Width = 170;
                dgvDrivers.Columns[2].HeaderText = "National No.";

                dgvDrivers.Columns[3].Width = 220;
                dgvDrivers.Columns[3].HeaderText = "Full Name";

                dgvDrivers.Columns[4].Width = 200;
                dgvDrivers.Columns[4].HeaderText = "Date";

                dgvDrivers.Columns[5].Width = 160;
                dgvDrivers.Columns[5].HeaderText = "Active Licenses";


                // Font 
                dgvDrivers.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Bold);
                dgvDrivers.RowsDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular);

            }

        }
        private void _FillcomboBoxFilter() {

            comboBoxFilter.Items.Add("None");
            comboBoxFilter.Items.Add("Driver ID");
            comboBoxFilter.Items.Add("Person ID");
            comboBoxFilter.Items.Add("National No.");
            comboBoxFilter.Items.Add("Full Name");
            comboBoxFilter.Items.Add("Active Licenses");

        }

        private void _FilterUser(string FilterColumn, string FilterValue) {

            switch (FilterColumn) {

                case "Person ID":
                    _FilterNubmer("PersonID", textBoxFilter.Text.Trim());
                    break;

                case "Driver ID":
                    _FilterNubmer("DriverID", textBoxFilter.Text.Trim());
                    break;

                case "Full Name":
                    _FilterString("FullName", textBoxFilter.Text.Trim());
                    break;

                case "National No.":
                    _FilterString("NationalNo", textBoxFilter.Text.Trim());
                    break;

                case "Active Licenses":
                    _FilterNubmer("ActiveLicenses", textBoxFilter.Text.Trim());
                    break;

                default:
                    _ResetFilter();
                    break;
            }

        }

        private void _FilterNubmer(String Column, string FilterText) {

            if (string.IsNullOrEmpty(FilterText)) {
                // Clear the filter if the text box is empty
                _dvDrivers.RowFilter = string.Empty;
            }
            else {
                // Escape single quotes to prevent syntax errors
                string safeFilter = FilterText.Replace("'", "''");

                // Convert the numeric UserID column to a String and match partial digits
                _dvDrivers.RowFilter = $"CONVERT({Column}, 'System.String') LIKE '{safeFilter}%'";
            }

        }

        private void _FilterString(string Column, string FilterText) {

            _dvDrivers.RowFilter = $"{Column} LIKE '%{FilterText}%'";

        }

        private void _ResetFilter() {

            _dvDrivers.RowFilter = string.Empty;
            textBoxFilter.Text = "";
        }

        private void textBoxFilter_TextChanged(object sender, EventArgs e) {
            _FilterUser(comboBoxFilter.SelectedItem.ToString(), textBoxFilter.Text.Trim());

        }

        private void textBoxFilter_KeyPress(object sender, KeyPressEventArgs e) {
            if ((comboBoxFilter.SelectedIndex == 1 || comboBoxFilter.SelectedIndex == 2 || comboBoxFilter.SelectedIndex == 5) && !char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) {
                e.Handled = true;//Block the character
            }
        }

        private void dgvDrivers_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e) {
            lblRecords.Text = $"# {_RecordsCount.ToString()} Records ";
        }

        private void comboBoxFilter_SelectedIndexChanged(object sender, EventArgs e) {

            if (comboBoxFilter.SelectedIndex != 0) {

                textBoxFilter.Visible = true;
                textBoxFilter.Focus();
            }
            else {
                textBoxFilter.Visible = false;
                _ResetFilter();
            }
           
        }

        private void btnClose_Click(object sender, EventArgs e) {
            this.Close();
        }



        // ContextMenuStrip
        private void showPersonInfoToolStripMenuItem_Click(object sender, EventArgs e) {
            int PersonID = (int)dgvDrivers.CurrentRow.Cells["PersonID"].Value;

            frmPersonDetails frm = new frmPersonDetails(PersonID);
            frm.ShowDialog();

        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e) {
            string NationalNo = (string)dgvDrivers.CurrentRow.Cells["NationalNo"].Value;

            frmLicenseHistory frm = new frmLicenseHistory(NationalNo);
            frm.ShowDialog();
            
        }
    }
}
