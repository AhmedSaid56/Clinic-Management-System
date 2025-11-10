using Clinic.GlobalClasses;
using ClinicBusinessLayer;
using System;
using System.Data;
using System.Windows.Forms;

namespace Clinic.Doctors
{

    /// <summary>
    /// Represents the Doctors screen form in the clinic management system.
    /// </summary>
    /// <remarks>
    /// This form allows users to manage Doctors.
    /// </remarks>
    public partial class frmDoctorsScreen : Form
    {
        //--------------------------------------------------
        #region Constractor

        /// <summary>
        /// Initializes a new instance of the <see cref="frmDoctorsScreen"/> class.
        /// </summary>
        public frmDoctorsScreen()
        {
            InitializeComponent();
        }

        #endregion

        //--------------------------------------------------
        #region Data Loading Methods 

        // Formats the DataGridView columns and layout
        private void _FormatDoctorsGrid()
        {
            dGVDoctors.Columns[0].HeaderText = "Doctor ID";
            dGVDoctors.Columns[0].Width = 150;
            
            dGVDoctors.Columns[1].HeaderText = "Person ID";
            dGVDoctors.Columns[1].Width = 150;
            
            dGVDoctors.Columns[2].HeaderText = "Full Name";
            dGVDoctors.Columns[2].Width = 350;
             
            dGVDoctors.Columns[3].HeaderText = "Specialization";
            dGVDoctors.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
             
            dGVDoctors.AllowUserToAddRows = false;
        }

        // Loads all available filter options into the combo box and sets the default selection.
        private void _LoadCbFilterItems()
        {
            cbFilter.Items.Clear();

            cbFilter.Items.Add("None");
            cbFilter.Items.Add("Doctor ID");
            cbFilter.Items.Add("Person ID");
            cbFilter.Items.Add("Full Name");
            cbFilter.Items.Add("Specialization");

            // Default selection.
            cbFilter.SelectedItem = "None";
        }

        // Loads all Doctors from the database.
        private void _LoadDoctorsData()
        {
            try
            {
                dGVDoctors.DataSource = clsDoctor.GetAllDoctors();
            }
            catch (Exception ex)
            {
                clsMessage.ShowError("Error, while load the Doctors, please contact Support.");
                clsLogger.LogSystemError(nameof(frmDoctorsScreen), nameof(_LoadDoctorsData), ex);
            }
        }

        // Refreshes the Doctors Screeen.
        private void _RefreshDoctorsScreen()
        {
            _LoadDoctorsData();
            _FormatDoctorsGrid();
            _UpdateDoctorsCountLabel();
            _ApplyDoctorsFilter();
        }

        #endregion

        //--------------------------------------------------
        #region Handle Methods

        //Handles Add New Doctor.
        private void _HandleAddNewDoctor()
        {
            frmAddNewDoctor frmAddNew = new frmAddNewDoctor();
            frmAddNew.ShowDialog();
        }

        // Updates the label displaying the total number of Doctors.
        private void _UpdateDoctorsCountLabel()
        {
            lblCountDoctors.Text = $"All Doctors : # {((DataTable)dGVDoctors.DataSource).DefaultView.Count}";
        }

        // Applies the active filter to the Doctors list based on user input.
        private void _ApplyDoctorsFilter()
        {
            string FilterColumn = "";

            switch (cbFilter.Text)
            {
                case "Doctor ID":
                    FilterColumn = "DoctorID";
                    break;

                case "Person ID":
                    FilterColumn = "PersonID";
                    break;

                case "Full Name":
                    FilterColumn = "FullName";
                    break;

                case "Specialization":
                    FilterColumn = "Specialization";
                    break;

                default:
                    FilterColumn = "None";
                    break;
            }

            if (txtFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                ((DataTable)dGVDoctors.DataSource).DefaultView.RowFilter = "";
                _UpdateDoctorsCountLabel();
                return;
            }

            if (!((DataTable)dGVDoctors.DataSource).Columns.Contains(FilterColumn))
                return;

            string filterValue = txtFilterValue.Text.Trim();

            if (FilterColumn == "DoctorID" || FilterColumn == "PersonID")
            {
                if (!int.TryParse(filterValue, out int numericValue))
                {
                    ((DataTable)dGVDoctors.DataSource).DefaultView.RowFilter = "";
                    _UpdateDoctorsCountLabel();
                    return;
                }

                ((DataTable)dGVDoctors.DataSource).DefaultView.RowFilter =
                    string.Format("[{0}] = {1}", FilterColumn, numericValue);
            }
            else
            {
                ((DataTable)dGVDoctors.DataSource).DefaultView.RowFilter =
                    string.Format("[{0}] LIKE '{1}%'", FilterColumn, filterValue.Replace("'", "''"));
            }

            _UpdateDoctorsCountLabel();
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

            txtFilterValue.KeyPress -= txtFilterValue_KeyPress;

            txtFilterValue.KeyPress += txtFilterValue_KeyPress;
        }

        // Displays the selected Doctor's detailed information in a separate form.
        private void _ShowSelectedDoctorInfo()
        {
            int doctorID = Convert.ToInt32(dGVDoctors.CurrentRow.Cells[0].Value);

            try
            {
                clsDoctor doctor = clsDoctor.FindDoctor(doctorID);

                frmShowDoctorInfo showDoctorInfo = new frmShowDoctorInfo(doctor);
                showDoctorInfo.ShowDialog();

                _RefreshDoctorsScreen();
            }
            catch (Exception ex)
            {
                clsMessage.ShowError("Error, while finding Doctor to show, please contact support.");
                clsLogger.LogSystemError(nameof(frmDoctorsScreen), nameof(_ShowSelectedDoctorInfo), ex);
            }

        }

        // Deletes the selected Doctor from the database with confirmation and logging.
        private void _DeleteSelectedDoctor()
        {

            if (dGVDoctors.CurrentRow == null)
            {
                clsMessage.ShowError("Please select a Doctor first.");
                return;
            }

            int DoctorID = Convert.ToInt32(dGVDoctors.CurrentRow.Cells[0].Value);

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to delete the Doctor with ID {DoctorID}?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
                return;

            try
            {

                bool isDeleted = clsDoctor.DeleteDoctor(DoctorID);

                // Defensive Code
                if (isDeleted == false)
                {
                    Exception ex = new Exception("Error clsDoctor.DeleteDoctor returns: false");
                    clsMessage.ShowError($"Doctor with ID {DoctorID} was not deleted because it has data linked to it.");
                    clsLogger.LogSystemError(nameof(frmDoctorsScreen), nameof(_DeleteSelectedDoctor), ex);
                    return;
                }

                clsMessage.ShowInfo($"Doctor (ID: {DoctorID}) was deleted successfully.");
                string logDetails = $"Deleted Doctor with Doctor ID {DoctorID}, by user with user ID {clsGlobal.currentUser.UserID}.";
                clsLogger.LogSystemActivity("Delete Doctor", logDetails);

            }
            catch (Exception ex)
            {
                clsMessage.ShowError($"Doctor with ID {DoctorID} was not deleted because it has data linked to it.");
                clsLogger.LogSystemError(nameof(frmDoctorsScreen), nameof(_DeleteSelectedDoctor), ex);
            }

            _RefreshDoctorsScreen();
        }

        //Handles Update Doctor.
        private void _HandleUpdateDoctor()
        {
            try
            {
                clsDoctor doctor = clsDoctor.FindDoctor((int)dGVDoctors.CurrentRow.Cells[0].Value);

                frmUpdateDoctor addUpdateDoctor = new frmUpdateDoctor(doctor);
                addUpdateDoctor.ShowDialog();

                _RefreshDoctorsScreen();

            }
            catch (Exception ex)
            {
                clsLogger.LogSystemError(nameof(frmDoctorsScreen), nameof(_HandleUpdateDoctor), ex);
                clsMessage.ShowError("Error, while finding Doctor, please contact support");
            }
        }

        #endregion

        //--------------------------------------------------
        #region UI and Event Handlers

        private void btnAddNewDoctor_Click(object sender, EventArgs e)
        {
            _HandleAddNewDoctor();
            _RefreshDoctorsScreen();
        }

        //Handles right-click selection and displays the context menu.
        private void _ShowContextMenuOnRightClick(MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right)
                return;

            var hitTestInfo = dGVDoctors.HitTest(e.X, e.Y);

            if (hitTestInfo.RowIndex < 0)
                return;

            dGVDoctors.ClearSelection();
            dGVDoctors.Rows[hitTestInfo.RowIndex].Selected = true;
            dGVDoctors.CurrentCell = dGVDoctors.Rows[hitTestInfo.RowIndex].Cells[hitTestInfo.ColumnIndex];

            contextMenuStrip1.Show(dGVDoctors, e.Location);
        }

        //Initializes form data when the Doctors screen loads.
        private void frmDoctorsScreen_Load(object sender, EventArgs e)
        {
            _LoadCbFilterItems();
            _RefreshDoctorsScreen();
        }

        //Validates the filter input to allow only intger relevant to the selected filter.
        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            string selectedFilter = cbFilter.Text;

            if (selectedFilter == "Doctor ID" || selectedFilter == "Person ID")
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
            else
            {
                e.Handled = false;
            }
        }

        //Applies the current filter whenever the text value changes.
        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            _ApplyDoctorsFilter();
        }

        //Updates the filter UI when the selected filter changes.
        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            _ConfigureFilterInput();
        }

        //Handles Show User Info menu item click.
        private void DoctorInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _ShowSelectedDoctorInfo();
        }

        //Handles Update Doctor menu item click.
        private void updateDoctorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _HandleUpdateDoctor();
        }

        //Handles Delete Doctor menu item click.
        private void deleteDoctorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _DeleteSelectedDoctor();
        }

        //Handles right-click events on the DataGridView.
        private void dGVDoctors_MouseDown(object sender, MouseEventArgs e)
        {
            _ShowContextMenuOnRightClick(e);
        }

        #endregion

    }
}
