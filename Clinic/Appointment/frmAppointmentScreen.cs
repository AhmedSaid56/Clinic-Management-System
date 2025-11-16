using Clinic.GlobalClasses;
using ClinicBusinessLayer;
using System;
using System.Data;
using System.Windows.Forms;

namespace Clinic.Appointment
{
    /// <summary>
    /// Represents the Appointments screen form in the clinic management system.
    /// </summary>
    /// <remarks>
    /// This form allows users to manage Appointments.
    /// </remarks>
    public partial class frmAppointmentScreen : Form
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="frmAppointmentScreen"/> class.
        /// </summary>
        public frmAppointmentScreen()
        {
            InitializeComponent();
        }

        //--------------------------------------------------
        #region Data Loading Methods

        // Formats the DataGridView columns and layout
        private void _FormatAppointmentsGrid()
        {
            dGVAppointments.Columns[0].HeaderText = "Appointment ID";
            dGVAppointments.Columns[0].Width = 105;
             
            dGVAppointments.Columns[1].HeaderText = "Patient ID";
            dGVAppointments.Columns[1].Width = 80;
             
            dGVAppointments.Columns[2].HeaderText = "Patient Name";
            dGVAppointments.Columns[2].Width = 170;
             
            dGVAppointments.Columns[3].HeaderText = "Doctor ID";
            dGVAppointments.Columns[3].Width = 80;
             
            dGVAppointments.Columns[4].HeaderText = "Doctor Name";
            dGVAppointments.Columns[4].Width = 170;
 
            dGVAppointments.Columns[5].HeaderText = "Appointment Date Time";
            dGVAppointments.Columns[5].Width = 145;
             
            dGVAppointments.Columns[6].HeaderText = "Appointment Status";
            dGVAppointments.Columns[6].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            dGVAppointments.AllowUserToAddRows = false;
        }

        // Loads all available filter options into the combo box and sets the default selection.
        private void _LoadCbFilterItems()
        {
            cbFilter.Items.Clear();

            cbFilter.Items.Add("None");
            cbFilter.Items.Add("Appointment ID");
            cbFilter.Items.Add("Patient ID");
            cbFilter.Items.Add("Patient Name");
            cbFilter.Items.Add("Doctor ID");
            cbFilter.Items.Add("Doctor Name");
            cbFilter.Items.Add("Appointment Status");

            // Default selection.
            cbFilter.SelectedItem = "None";
        }

        // Loads all Appointments from the database and formats the DataGridView columns.
        private void _LoadAppointmentsData()
        {
            try
            {
                dGVAppointments.DataSource = clsAppointment.GetAllAppointments();
                _FormatAppointmentsGrid();
            }
            catch (Exception ex)
            {
                clsLogger.LogSystemError(nameof(frmAppointmentScreen), nameof(_LoadAppointmentsData), ex);
            }

        }

        // Refreshes the Appointments list and updates the total count label.
        private void _RefreshPersonsScreen()
        {
            _LoadAppointmentsData();
            _UpdateAppointmentsCountLabel();
            _ApplyAppointmentsFilter();
        }

        #endregion

        #region Handle Methods

        // Updates the context menu options according to the selected appointment's status.
        // This ensures that only valid actions (Confirm, Complete, Reschedule, Cancel)
        // are enabled based on the current state of the appointment.
        private void _UpdateAppointmentContextMenuState()
        {
            string appointmentStatus = dGVAppointments.CurrentRow.Cells[6].Value.ToString();

            // Reset all items first (optional but preferred for clarity)
            ConfirmAppointmentToolStripMenuItem.Enabled = false;
            CompleteToolStripMenuItem.Enabled = false;
            RescheduledToolStripMenuItem.Enabled = false;
            CancelToolStripMenuItem.Enabled = false;

            switch (appointmentStatus)
            {
                case "Pending":
                    ConfirmAppointmentToolStripMenuItem.Enabled = true;
                    RescheduledToolStripMenuItem.Enabled = true;
                    CancelToolStripMenuItem.Enabled = true;
                    break;

                case "Confirmed":
                    CompleteToolStripMenuItem.Enabled = true;
                    RescheduledToolStripMenuItem.Enabled = true;
                    CancelToolStripMenuItem.Enabled = true;
                    break;

                case "Completed":
                    // All disabled (already by default)
                    break;

                case "Rescheduled":
                    RescheduledToolStripMenuItem.Enabled = true;
                    CancelToolStripMenuItem.Enabled = true;
                    break;

                case "Canceled":
                    RescheduledToolStripMenuItem.Enabled = true;
                    break;

                case "No Show":
                    RescheduledToolStripMenuItem.Enabled = true;
                    CancelToolStripMenuItem.Enabled = true;
                    break;

                default:
                    // Unknown status: disable everything
                    break;
            }
        }

        // Opens the Add Appointment form and refreshes the list after closing.
        private void _AddNewAppointment()
        {
             frmAddNewAppointment addNewAppointment = new frmAddNewAppointment();
             addNewAppointment.ShowDialog();

            _RefreshPersonsScreen();
        }

        private void _HandlConfirmAppointment()
        {
            int appointmentID = Convert.ToInt32(dGVAppointments.CurrentRow.Cells[0].Value);
            clsAppointment appointment = clsAppointment.FindAppointment(appointmentID);

            frmConfirmAppointment confirmAppointment = new frmConfirmAppointment(appointment);
            confirmAppointment.ShowDialog();

            _RefreshPersonsScreen();

        }

        // Deletes the selected Appointment from the database with confirmation and logging.
        private void _DeleteSelectedAppointment()
        {
            if (dGVAppointments.CurrentRow == null)
            {
                clsMessage.ShowError("Please select an Appointment first.");
                return;
            }

            int appointmentID = Convert.ToInt32(dGVAppointments.CurrentRow.Cells[0].Value);

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to delete the Appointment with ID {appointmentID}?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
                return;

            try
            {
                bool isDeleted = clsAppointment.DeleteAppointment(appointmentID);

                if (!isDeleted)
                {
                    clsMessage.ShowError($"Appointment with ID {appointmentID} was not deleted because it has data linked to it.");
                    string activityLogDetails = $"User (ID: {clsGlobal.currentUser.UserID}) attempted to delete Appointment (ID: {appointmentID}), but deletion failed due to linked data.";
                    clsLogger.LogSystemActivity("Delete Appointment - failed (linked data)", activityLogDetails);
                    return;
                }

                clsMessage.ShowInfo($"Appointment (ID: {appointmentID}) was deleted successfully.");
                string logDetails = $"Deleted Appointment (ID: {appointmentID}) by user (ID: {clsGlobal.currentUser.UserID}).";
                clsLogger.LogSystemActivity("Delete Appointment", logDetails);

                _RefreshPersonsScreen();
            }
            catch (Exception ex)
            {
                clsMessage.ShowError("An unexpected error occurred while attempting to delete the Appointment.");
                clsLogger.LogSystemError(nameof(frmAppointmentScreen), nameof(_DeleteSelectedAppointment), ex);
            }
        }

        // Displays the selected Appointment's detailed information in a separate form.
        private void _ShowSelectedAppointmentInfo()
        {
            int appointmentID = Convert.ToInt32(dGVAppointments.CurrentRow.Cells[0].Value);

            try
            {
                clsAppointment appointment = clsAppointment.FindAppointment(appointmentID);

                frmAppointmentShowInfo appointmentShowInfo = new frmAppointmentShowInfo(appointment);
                appointmentShowInfo.ShowDialog();

                _RefreshPersonsScreen();
            }
            catch (Exception ex)
            {
                clsMessage.ShowError("Error, while finding a Appointment to show!!, please contact support.");
                clsLogger.LogSystemError(nameof(frmAppointmentScreen), nameof(_ShowSelectedAppointmentInfo), ex);
            }

        }

        // Applies the active filter to the Appointments list based on user input.
        private void _ApplyAppointmentsFilter()
        {
            string FilterColumn = "";

            switch (cbFilter.Text)
            {
                case "Appointment ID":
                    FilterColumn = "AppointmentID";
                    break;

                case "Patient ID":
                    FilterColumn = "PatientID";
                    break;

                case "Patient Name":
                    FilterColumn = "PatientName";
                    break;

                case "Doctor ID":
                    FilterColumn = "DoctorID";
                    break;

                case "Doctor Name":
                    FilterColumn = "DoctorName";
                    break;

                case "Appointment Status":
                    FilterColumn = "AppointmentStatus";
                    break;

                default:
                    FilterColumn = "None";
                    break;
            }

            if (txtFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                ((DataTable)dGVAppointments.DataSource).DefaultView.RowFilter = "";
                _UpdateAppointmentsCountLabel();
                return;
            }

            if (!((DataTable)dGVAppointments.DataSource).Columns.Contains(FilterColumn))
                return;

            if (FilterColumn == "AppointmentID" || FilterColumn == "PatientID" || FilterColumn == "DoctorID")
            {
                ((DataTable)dGVAppointments.DataSource).DefaultView.RowFilter =
                    string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            }
            else
            {
                ((DataTable)dGVAppointments.DataSource).DefaultView.RowFilter =
                    string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());
            }

            _UpdateAppointmentsCountLabel();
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

        // Updates the label displaying the total number of Appointment.
        private void _UpdateAppointmentsCountLabel()
        {
            lblCountAppointments.Text = $"All Appointments : # {((DataTable)dGVAppointments.DataSource).DefaultView.Count}";
        }

        #endregion

        // Handles right-click selection and displays the context menu.
        private void _ShowContextMenuOnRightClick(MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right)
                return;

            var hitTestInfo = dGVAppointments.HitTest(e.X, e.Y);

            if (hitTestInfo.RowIndex < 0)
                return;

            dGVAppointments.ClearSelection();
            dGVAppointments.Rows[hitTestInfo.RowIndex].Selected = true;
            dGVAppointments.CurrentCell = dGVAppointments.Rows[hitTestInfo.RowIndex].Cells[hitTestInfo.ColumnIndex];

            contextMenuStrip1.Show(dGVAppointments, e.Location);

            _UpdateAppointmentContextMenuState();

        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            string selectedFilter = cbFilter.Text;

            if (selectedFilter == "Appointment ID" || selectedFilter == "Patient ID" || selectedFilter == "Doctor ID")
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                    e.Handled = true;
            }
        }

        private void dGVAppointments_MouseDown(object sender, MouseEventArgs e)
        {
            _ShowContextMenuOnRightClick(e);
        }

        private void frmAppointmentScreen_Load(object sender, EventArgs e)
        {
            _LoadCbFilterItems();
            _RefreshPersonsScreen();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            _ApplyAppointmentsFilter();
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            _ConfigureFilterInput();
        }

        private void deleteAppointmentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _DeleteSelectedAppointment();
        }

        private void btnAddNewAppointment_Click(object sender, EventArgs e)
        {
            _AddNewAppointment();
        }

        private void AppointmentShowInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _ShowSelectedAppointmentInfo();
        }

        private void ConfirmAppointmentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _HandlConfirmAppointment();
        }

    }

}
