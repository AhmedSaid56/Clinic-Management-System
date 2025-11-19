using Clinic.Doctors;
using Clinic.GlobalClasses;
using Clinic.Patient;
using ClinicBusinessLayer;
using System;
using System.Windows.Forms;

namespace Clinic.Appointment
{
    /// <summary>
    /// Represents the form responsible for adding a new appointment within the clinic system.
    /// </summary>
    /// <remarks>
    /// This form allows selecting a patient, selecting a doctor, choosing a date/time,
    /// and saving a new appointment into the system with full validation and proper logging.
    /// </remarks>
    public partial class frmAddNewAppointment : Form
    {

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="frmAddNewAppointment"/> form.
        /// </summary>
        public frmAddNewAppointment()
        {
            InitializeComponent();
        }

        #endregion


        #region Grid Formatting

        // General method to format a DataGridView column
        private void _SetColumn(DataGridView grid, int index, string header, int width = 100, DataGridViewAutoSizeColumnMode? autoSize = null)
        {
            grid.Columns[index].HeaderText = header;
            grid.Columns[index].Width = width;
            if (autoSize.HasValue)
                grid.Columns[index].AutoSizeMode = autoSize.Value;
        }

        // Formats the Patients DataGridView columns.
        private void _FormatPatientsGrid()
        {
            _SetColumn(dGVPatients, 0, "Patient ID", 150);
            _SetColumn(dGVPatients, 1, "Person ID", 150);
            _SetColumn(dGVPatients, 2, "Full Name", 300);
            _SetColumn(dGVPatients, 3, "Date Of Birth", 100);
            _SetColumn(dGVPatients, 4, "Gender", 100, DataGridViewAutoSizeColumnMode.Fill);

            dGVPatients.AllowUserToAddRows = false;
        }

        // Formats the Doctors DataGridView columns.
        private void _FormatDoctorsGrid()
        {
            _SetColumn(dGVDoctors, 0, "Doctor ID", 150);
            _SetColumn(dGVDoctors, 1, "Person ID", 150);
            _SetColumn(dGVDoctors, 2, "Full Name", 350);
            _SetColumn(dGVDoctors, 3, "Specialization", 100, DataGridViewAutoSizeColumnMode.Fill);

            dGVDoctors.AllowUserToAddRows = false;
        }

        #endregion


        #region Load Data

        // Loads all patients into the Patients DataGridView.
        private void _LoadPatientsData()
        {
            try
            {
                dGVPatients.DataSource = clsPatient.GetAllPatients();
            }
            catch (Exception ex)
            {
                clsLogger.LogSystemError(nameof(frmAddNewAppointment), nameof(_LoadPatientsData), ex);
            }
        }

        // Loads all doctors into the Doctors DataGridView.
        private void _LoadDoctorData()
        {
            try
            {
                dGVDoctors.DataSource = clsDoctor.GetAllDoctors();
            }
            catch (Exception ex)
            {
                clsLogger.LogSystemError(nameof(frmAddNewAppointment), nameof(_LoadDoctorData), ex);
            }
        }

        #endregion


        #region UI Helpers

        // Formats DateTime picker and sets initial values.
        private void _FormatDateTime()
        {
            dTPDateTime.MinDate = DateTime.Now;
            dTPDateTime.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Hour, 0, 0).AddHours(1);
            lblDateTime.Text = dTPDateTime.Value.ToString("yyyy-MM-dd hh:mm");
        }

        // Refreshes all data and UI for adding a new appointment.
        private void _RefreshAddNewAppointment()
        {
            _LoadPatientsData();
            _LoadDoctorData();

            _FormatPatientsGrid();
            _FormatDoctorsGrid();
            _FormatDateTime();

            _HandleSelectedPatient();
            _HandleSelectedDoctor();
        }

        // Updates the selected Patient ID label safely.
        private void _HandleSelectedPatient()
        {
            if (dGVPatients.CurrentRow == null) return;

            int patientID = Convert.ToInt32(dGVPatients.CurrentRow.Cells[0].Value);
            lblPatientID.Text = patientID.ToString();
        }

        // Updates the selected Doctor ID label safely.
        private void _HandleSelectedDoctor()
        {
            if (dGVDoctors.CurrentRow == null) return;

            int doctorID = Convert.ToInt32(dGVDoctors.CurrentRow.Cells[0].Value);
            lblDoctorID.Text = doctorID.ToString();
        }

        // Selects the last row of a given DataGridView
        private void _SelectLastRow(DataGridView grid)
        {
            if (grid.Rows.Count == 0) return;

            int lastIndex = grid.Rows.Count - 1;
            grid.ClearSelection();
            grid.Rows[lastIndex].Selected = true;
            grid.CurrentCell = grid.Rows[lastIndex].Cells[0];
        }

        #endregion


        #region Add New Appointment

        // Handles the logic for saving a new appointment.
        private void _SaveAppointment()
        {
            if (dGVPatients.CurrentRow == null || dGVDoctors.CurrentRow == null) return;

            int patientID = Convert.ToInt32(dGVPatients.CurrentRow.Cells[0].Value);
            int doctorID = Convert.ToInt32(dGVDoctors.CurrentRow.Cells[0].Value);
            DateTime dateTime = dTPDateTime.Value;

            // Validate appointment date/time
            if (dateTime < DateTime.Now)
            {
                clsMessage.ShowError("Appointment date must be in the future.");
                return;
            }

            try
            {
                clsPatient patient = clsPatient.FindPatient(patientID);
                clsDoctor doctor = clsDoctor.FindDoctor(doctorID);

                if (patient == null)
                {
                    clsMessage.ShowError("Selected patient not found!");
                    return;
                }

                if (doctor == null)
                {
                    clsMessage.ShowError("Selected doctor not found!");
                    return;
                }

                // Validate patient vs doctor
                if (patient.PersonID == doctor.PersonID)
                {
                    clsMessage.ShowError("Invalid, the patient and the doctor are the same person!");
                    return;
                }

                int newAppointmentID =
                    clsAppointment.AddNewAppointment(new clsAppointment(patientID, doctorID, dateTime, -1, -1));

                if (newAppointmentID > 0)
                {
                    clsMessage.ShowInfo("Added New Appointment Successfully.");

                    string logDetails =
                        $"Added new Appointment with ID {newAppointmentID} by user with user ID {clsGlobal.currentUser.UserID}.";
                    clsLogger.LogSystemActivity("Add New Appointment", logDetails);

                    this.Close();
                }
                else
                {
                    clsMessage.ShowError("Error while adding new Appointment, please contact support.");
                }
            }
            catch (Exception ex)
            {
                clsLogger.LogSystemError(nameof(frmAddNewAppointment), nameof(_SaveAppointment), ex);
            }
        }

        #endregion


        #region Add New Person (Patient / Doctor)

        // Opens Add New Patient form and selects the newly added patient.
        private void _HandleAddNewPatient()
        {
            frmAddNewPatient addNewPatient = new frmAddNewPatient();
            addNewPatient.ShowDialog();

            dGVPatients.DataSource = clsPatient.GetAllPatients();
            _SelectLastRow(dGVPatients);
            _HandleSelectedPatient();
        }

        // Opens Add New Doctor form and selects the newly added doctor.
        private void _HandleAddNewDoctor()
        {
            frmAddNewDoctor addNewDoctor = new frmAddNewDoctor();
            addNewDoctor.ShowDialog();

            dGVDoctors.DataSource = clsDoctor.GetAllDoctors();
            _SelectLastRow(dGVDoctors);
            _HandleSelectedDoctor();
        }

        #endregion


        #region Events

        private void frmAddNewAppointment_Load(object sender, EventArgs e)
        {
            _RefreshAddNewAppointment();
        }

        private void dTPDateTime_ValueChanged(object sender, EventArgs e)
        {
            lblDateTime.Text = dTPDateTime.Value.ToString("yyyy-MM-dd hh:mm tt");
        }

        private void dGVPatients_KeyUp(object sender, KeyEventArgs e)
        {
            _HandleSelectedPatient();
        }

        private void dGVPatients_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            _HandleSelectedPatient();
        }

        private void dGVDoctors_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            _HandleSelectedDoctor();
        }

        private void dGVDoctors_KeyUp(object sender, KeyEventArgs e)
        {
            _HandleSelectedDoctor();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _SaveAppointment();
        }

        private void btnAddNewPatient_Click(object sender, EventArgs e)
        {
            _HandleAddNewPatient();
        }

        private void btnAddNewDoctor_Click(object sender, EventArgs e)
        {
            _HandleAddNewDoctor();
        }

        #endregion

    }
}
