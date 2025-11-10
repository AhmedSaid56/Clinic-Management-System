using Clinic.GlobalClasses;
using ClinicBusinessLayer;
using System;
using System.Data;
using System.Windows.Forms;

namespace Clinic.Patient
{
    public partial class frmPatientsScreen : Form
    {

        #region Constructor(s)

        /// <summary>
        /// Initializes a new instance of the <see cref="frmPatientsScreen"/> class.
        /// </summary>
        public frmPatientsScreen()
        {
            InitializeComponent();
        }
        #endregion

        //--------------------------------------------------
        #region Data Loading Methods

        // Formats the DataGridView columns and layout
        private void _FormatPatientsGrid()
        {
            dGVPatients.Columns[0].HeaderText = "Patient ID";
            dGVPatients.Columns[0].Width = 150;

            dGVPatients.Columns[1].HeaderText = "Person ID";
            dGVPatients.Columns[1].Width = 150;

            dGVPatients.Columns[2].HeaderText = "Full Name";
            dGVPatients.Columns[2].Width = 300;

            dGVPatients.Columns[3].HeaderText = "Date Of Birth";
            dGVPatients.Columns[3].Width = 100;

            dGVPatients.Columns[4].HeaderText = "Gender";
            dGVPatients.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            dGVPatients.AllowUserToAddRows = false;
        }

        // Loads all available filter options into the combo box and sets the default selection.
        private void _LoadCbFilterItems()
        {
            cbFilter.Items.Clear();

            cbFilter.Items.Add("None");
            cbFilter.Items.Add("Patient ID");
            cbFilter.Items.Add("Person ID");
            cbFilter.Items.Add("Full Name");
            cbFilter.Items.Add("Gender");

            // Default selection.
            cbFilter.SelectedItem = "None";
        }

        // Loads all patients from the database and formats the DataGridView columns.
        private void _LoadPatientsData()
        {
            dGVPatients.DataSource = clsPatient.GetAllPatients();
            _FormatPatientsGrid();
        }

        // Refreshes the patients list and updates the total count label.
        private void _RefreshPatientsScreen()
        {
            _LoadPatientsData();
            _UpdatePatientsCountLabel();
            _ApplyPatientsFilter();
        }
        #endregion

        //--------------------------------------------------
        #region Handle Methods

        // Opens the Add Patient form and refreshes the list after closing.
        private void _AddNewPatient()
        {
            frmAddNewPatient frmAddNew = new frmAddNewPatient();
            frmAddNew.ShowDialog();

            _RefreshPatientsScreen();
        }

        // Opens the Update Patient form for the selected record and refreshes the list.
        private void _UpdateSelectedPatient()
        {
            if (dGVPatients.CurrentRow == null)
                return;

            int patientID = Convert.ToInt32(dGVPatients.CurrentRow.Cells[0].Value);
            clsPatient patient = clsPatient.FindPatient(patientID);

            frmUpdatePatient updatePatient = new frmUpdatePatient(patient);
            updatePatient.ShowDialog();

            _RefreshPatientsScreen();
        }

        // Deletes the selected patient from the database with confirmation and logging.
        private void _DeleteSelectedPatient()
        {

            if (dGVPatients.CurrentRow == null)
            {
                clsMessage.ShowError("Please select a patient first.");
                return;
            }

            int patientID = Convert.ToInt32(dGVPatients.CurrentRow.Cells[0].Value);

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to delete the patient with ID {patientID}?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
                return;

            try
            {
                bool isDeleted = clsPatient.DeletePatient(patientID);

                // Defensive Code
                if (isDeleted == false)
                {
                    Exception ex = new Exception("Error clsPatient.DeletePatient returns: false");
                    clsMessage.ShowError($"Patient with ID {patientID} was not deleted because it has data linked to it.");
                    clsLogger.LogSystemError(nameof(frmPatientsScreen), nameof(_DeleteSelectedPatient), ex);
                    return;
                }

                clsMessage.ShowInfo($"Patient (ID: {patientID}) was deleted successfully.");
                string logDetails = $"Deleted patient with patient ID {patientID} by user with user ID {clsGlobal.currentUser.UserID}.";
                clsLogger.LogSystemActivity("Delete patient", logDetails);

            }
            catch (Exception ex)
            {
                clsMessage.ShowError($"Patient with ID {patientID} was not deleted because it has data linked to it.");
                clsLogger.LogSystemError(nameof(frmPatientsScreen), nameof(_DeleteSelectedPatient), ex);
            }

            _RefreshPatientsScreen();
        }

        // Displays the selected patient's detailed information in a separate form.
        private void _ShowSelectedPatientInfo()
        {
            int patientID = Convert.ToInt32(dGVPatients.CurrentRow.Cells[0].Value);

            try
            {
                clsPatient patient = clsPatient.FindPatient(patientID);

                frmShowPatientInfo showPatientInfo = new frmShowPatientInfo(patient);
                showPatientInfo.ShowDialog();

                _RefreshPatientsScreen();
            }
            catch (Exception ex)
            {
                clsMessage.ShowError("Error, while finding a patient to show!!, please contact support.");
                clsLogger.LogSystemError(nameof(frmPatientsScreen), nameof(_ShowSelectedPatientInfo), ex);
            }

        }

        // Applies the active filter to the patients list based on user input.
        private void _ApplyPatientsFilter()
        {
            string FilterColumn = "";

            switch (cbFilter.Text)
            {
                case "Patient ID":
                    FilterColumn = "PatientID";
                    break;

                case "Person ID":
                    FilterColumn = "PersonID";
                    break;

                case "Full Name":
                    FilterColumn = "FullName";
                    break;

                case "Gender":
                    FilterColumn = "Gender";
                    break;

                default:
                    FilterColumn = "None";
                    break;
            }

            if (txtFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                ((DataTable)dGVPatients.DataSource).DefaultView.RowFilter = "";
                _UpdatePatientsCountLabel();
                return;
            }

            if (!((DataTable)dGVPatients.DataSource).Columns.Contains(FilterColumn))
                return;

            if (FilterColumn == "PatientID" || FilterColumn == "PersonID")
            {
                ((DataTable)dGVPatients.DataSource).DefaultView.RowFilter =
                    string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            }
            else
            {
                ((DataTable)dGVPatients.DataSource).DefaultView.RowFilter =
                    string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());
            }

            _UpdatePatientsCountLabel();
        }

        // Configure the filter input field visibility and input validation logic.
        private void _ConfigureFilterInput()
        {
            if (cbFilter.Text == "None")
            {
                txtFilterValue.Visible = false;
                txtFilterValue.Text = "";
                return;
            }

            txtFilterValue.Visible = true;
            txtFilterValue.Text = "";

            txtFilterValue.KeyPress -= _TxtFilterValue_KeyPress;

            txtFilterValue.KeyPress += _TxtFilterValue_KeyPress;
        }

        // Updates the label displaying the total number of patients.
        private void _UpdatePatientsCountLabel()
        {
            lblCountPatients.Text = $"All Patients : # {((DataTable)dGVPatients.DataSource).DefaultView.Count}";
        }

        #endregion

        //--------------------------------------------------
        #region UI and Event Handlers

        // Handles right-click selection and displays the context menu.
        private void _ShowContextMenuOnRightClick(MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right)
                return;

            var hitTestInfo = dGVPatients.HitTest(e.X, e.Y);

            if (hitTestInfo.RowIndex < 0)
                return;

            dGVPatients.ClearSelection();
            dGVPatients.Rows[hitTestInfo.RowIndex].Selected = true;
            dGVPatients.CurrentCell = dGVPatients.Rows[hitTestInfo.RowIndex].Cells[hitTestInfo.ColumnIndex];

            contextMenuStrip1.Show(dGVPatients, e.Location);
        }

        // Validates the filter input to allow only characters relevant to the selected filter.
        private void _TxtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            string selectedFilter = cbFilter.Text;

            if (selectedFilter == "Patient ID" || selectedFilter == "Person ID")
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                    e.Handled = true;
            }

            else if (selectedFilter == "Gender")
            {
                if (txtFilterValue.Text.Length >= 1 && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                    return;
                }

                if (!char.IsControl(e.KeyChar) &&
                    !(e.KeyChar == 'M' || e.KeyChar == 'F' || e.KeyChar == 'm' || e.KeyChar == 'f'))
                {
                    e.Handled = true;
                }
            }

        }

        // Handles right-click events on the DataGridView.
        private void dGVPatients_MouseDown(object sender, MouseEventArgs e)
        {
            _ShowContextMenuOnRightClick(e);
        }

        // Initializes form data when the Patients screen loads.
        private void frmPatientsScreen_Load(object sender, EventArgs e)
        {
            _LoadCbFilterItems();
            _RefreshPatientsScreen();
        }

        // Handles Add New Patient button click.
        private void btnAddNewPatient_Click(object sender, EventArgs e)
        {
            _AddNewPatient();
        }

        // Handles Update Patient menu item click.
        private void updatePersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _UpdateSelectedPatient();
        }

        // Handles Delete Patient menu item click.
        private void deletePersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _DeleteSelectedPatient();
        }

        // Handles Show Patient Info menu item click.
        private void personIntpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _ShowSelectedPatientInfo();
        }

        // Applies the current filter whenever the text value changes.
        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            _ApplyPatientsFilter();
        }

        // Updates the filter UI when the selected filter changes.
        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            _ConfigureFilterInput();
        }

        #endregion
    }
}
