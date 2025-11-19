using Clinic.GlobalClasses;
using ClinicBusinessLayer;
using System;
using System.Windows.Forms;

namespace Clinic.Appointment
{
    /// <summary>
    /// Form used to reschedule an existing appointment with a new date and time.
    /// </summary>
    public partial class frmRescheduledAppointment : Form
    {
        // Holds the appointment being rescheduled.
        private clsAppointment currentAppointment = null;

        /// <summary>
        /// Initializes the form with a specific appointment.
        /// </summary>
        /// <param name="appointment">The appointment instance to reschedule.</param>
        public frmRescheduledAppointment(clsAppointment appointment)
        {
            InitializeComponent();
            currentAppointment = appointment;
        }

        /// Loads the appointment information into controls and sets default date/time.
        private void _LoadFormData()
        {
            ctrlAppointmentCard1.LoadAppointmentInfo(currentAppointment);
            dTPDateTime.Value = DateTime.Now.AddHours(1);
            dTPDateTime.MinDate = DateTime.Now;
            lblNewDateTime.Text = dTPDateTime.Value.ToString();
        }

        // Updates the appointment date/time and status.
        private void _HandleRescheduledAppointment()
        {
            currentAppointment.AppointmentDateTime = dTPDateTime.Value;
            currentAppointment.Status = BLAppointmentStatus.Rescheduled;

            try
            {
                if (clsAppointment.UpdateAppointment(currentAppointment))
                {
                    clsMessage.ShowInfo("Rescheduled Appointment Successfully...");

                    // Activity log: Rescheduled appointment
                    string logDetails = $"Rescheduled Appointment with ID {currentAppointment.AppointmentID} to {currentAppointment.AppointmentDateTime} by User ID {clsGlobal.currentUser.UserID}.";
                    clsLogger.LogSystemActivity("Reschedule Appointment", logDetails);

                    this.Close();
                }
            }
            catch (Exception ex)
            {
                clsMessage.ShowError("Error while rescheduling appointment.");
                // Error log
                clsLogger.LogSystemError(nameof(frmRescheduledAppointment), nameof(_HandleRescheduledAppointment), ex);
            }
        }

        // Closes the form without saving changes.
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Updates the label when the new date/time changes.
        private void dTPDateTime_ValueChanged(object sender, EventArgs e)
        {
            lblNewDateTime.Text = dTPDateTime.Value.ToString();
        }

        /// Handles form load and initializes controls with appointment data.
        private void frmRescheduled_Load(object sender, EventArgs e)
        {
            _LoadFormData();
        }

        // Saves the rescheduled appointment.
        private void btnSave_Click(object sender, EventArgs e)
        {
            _HandleRescheduledAppointment();
        }

    }
}
