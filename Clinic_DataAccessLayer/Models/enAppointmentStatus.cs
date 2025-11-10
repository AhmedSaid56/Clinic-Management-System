using System;

namespace Clinic_DataAccessLayer.Models
{
    /// <summary>
    /// Defines the possible statuses of an appointment throughout its lifecycle.
    /// </summary>
    public enum AppointmentStatus
    {
        /// <summary>
        /// The appointment is created but still waiting for confirmation.
        /// </summary>
        Pending = 1,        // Waiting for confirmation

        /// <summary>
        /// The appointment has been confirmed by the clinic.
        /// </summary>
        Confirmed = 2,      // Confirmed by clinic

        /// <summary>
        /// The appointment has been completed successfully.
        /// </summary>
        Completed = 3,      // Appointment done

        /// <summary>
        /// The appointment has been canceled either by the patient or the clinic.
        /// </summary>
        Canceled = 4,       // Canceled by patient or clinic

        /// <summary>
        /// The appointment has been rescheduled to another date or time.
        /// </summary>
        Rescheduled = 5,    // Rescheduled to another date

        /// <summary>
        /// The patient did not attend the appointment.
        /// </summary>
        NoShow = 6          // Patient did not show up
    }
}
