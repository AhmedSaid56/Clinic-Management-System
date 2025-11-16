using System;

namespace Clinic_DataAccessLayer.Models
{
    /// <summary>
    /// Represents an appointment record that links a patient with a doctor at a specific date and time.
    /// </summary>
    public class clsAppointmentModel
    {
        /// <summary>
        /// Gets or sets the unique identifier for the appointment.
        /// </summary>
        public int AppointmentID { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the patient associated with the appointment.
        /// </summary>
        public int PatientID { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the doctor assigned to the appointment.
        /// </summary>
        public int DoctorID { get; set; }

        /// <summary>
        /// Gets or sets the exact date and time when the appointment is scheduled.
        /// </summary>
        public DateTime AppointmentDateTime { get; set; }

        /// <summary>
        /// Gets or sets the current status of the appointment (e.g., Pending, Completed, or Canceled).
        /// </summary>
        public DALAppointmentStatus Status { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the related medical record, if available.
        /// </summary>
        public int MedicalRecordID { get; set; } // can be null

        /// <summary>
        /// Gets or sets the identifier of the payment record associated with this appointment, if available.
        /// </summary>
        public int PaymentID { get; set; } // can be null

        /// <summary>
        /// Initializes a new instance of the <see cref="clsAppointmentModel"/> class
        /// </summary>
        public clsAppointmentModel() {}
    }
}
