using Clinic_DataAccessLayer.Models;
using Clinic_DataAccessLayer.DataAccess;
using System;
using System.Data;

namespace ClinicBusinessLayer
{
    /// <summary>
    /// Represents the business logic layer for managing appointments within the clinic system.
    /// Provides methods for creating, updating, deleting, and retrieving appointment records.
    /// </summary>
    public class clsAppointment
    {
        /// <summary>
        /// Gets the unique identifier for the appointment.
        /// </summary>
        public int AppointmentID { get; private set; }

        /// <summary>
        /// Gets or sets the unique identifier of the patient associated with the appointment.
        /// </summary>
        public int PatientID { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the doctor assigned to the appointment.
        /// </summary>
        public int DoctorID { get; set; }

        /// <summary>
        /// Gets or sets the date and time of the appointment.
        /// </summary>
        public DateTime AppointmentDateTime { get; set; }

        /// <summary>
        /// Gets or sets the current status of the appointment.
        /// </summary>
        public AppointmentStatus Status { get; set; }

        /// <summary>
        /// Gets or sets the ID of the related medical record, if available.
        /// </summary>
        public int MedicalRecordID { get; set; }

        /// <summary>
        /// Gets or sets the ID of the related payment record, if available.
        /// </summary>
        public int PaymentID { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="clsAppointment"/> class for creating a new appointment.
        /// </summary>
        public clsAppointment(int patientID, int doctorID,
           DateTime appointmentDateTime, AppointmentStatus appointmentStatus, int medicalRecordID, int paymentID)
        {
            PatientID = patientID;
            DoctorID = doctorID;
            AppointmentDateTime = appointmentDateTime;
            Status = appointmentStatus;
            MedicalRecordID = medicalRecordID;
            PaymentID = paymentID;
        }

        /// <summary>
        /// Private constructor used internally for initializing an appointment object from a data source.
        /// </summary>
        private clsAppointment(int appointmentID, int patientID, int doctorID,
           DateTime appointmentDateTime, AppointmentStatus appointmentStatus, int medicalRecordID, int paymentID)
        {
            AppointmentID = appointmentID;
            PatientID = patientID;
            DoctorID = doctorID;
            AppointmentDateTime = appointmentDateTime;
            Status = appointmentStatus;
            MedicalRecordID = medicalRecordID;
            PaymentID = paymentID;
        }

        /// <summary>
        /// Adds a new appointment record to the database.
        /// </summary>
        /// <param name="appointment">The appointment object to be added.</param>
        /// <returns>The ID of the newly created appointment.</returns>
        public static int AddNewAppointment(clsAppointment appointment)
        {
            int newAppointmentID = -1;

            clsAppointmentModel appointmentModel = new clsAppointmentModel()
            {
                PatientID = appointment.PatientID,
                DoctorID = appointment.DoctorID,
                AppointmentDateTime = appointment.AppointmentDateTime,
                Status = appointment.Status,
                MedicalRecordID = appointment.MedicalRecordID,
                PaymentID = appointment.PaymentID,
            };

            try
            {
                newAppointmentID = clsAppointmentDataAccess.AddNewAppointment(appointmentModel);
                return newAppointmentID;
            }
            catch (Exception ex)
            {
                clsErrorSystemLog errorSystemLog = new clsErrorSystemLog(
                    -1,
                    "clsAppointment",
                    "AddNewAppointment",
                    ex.Message,
                    ex.GetType().ToString()
                );
                clsErrorSystemLog.AddNewErrorSystemLog(errorSystemLog);
                return newAppointmentID;
            }
        }

        /// <summary>
        /// Deletes an appointment record from the database based on the specified ID.
        /// </summary>
        /// <param name="appointmentID">The unique identifier of the appointment to delete.</param>
        /// <returns>True if the operation succeeded; otherwise, false.</returns>
        public static bool DeleteAppointment(int appointmentID)
        {
            try
            {
                return clsAppointmentDataAccess.DeleteAppointment(appointmentID);
            }
            catch (Exception ex)
            {
                clsErrorSystemLog errorSystemLog = new clsErrorSystemLog(
                    -1,
                    "clsAppointment",
                    "DeleteAppointment",
                    ex.Message,
                    ex.GetType().ToString()
                );
                clsErrorSystemLog.AddNewErrorSystemLog(errorSystemLog);
                return false;
            }
        }

        /// <summary>
        /// Updates an existing appointment record in the database.
        /// </summary>
        /// <param name="appointment">The appointment object containing updated information.</param>
        /// <returns>True if the update succeeded; otherwise, false.</returns>
        public static bool UpdateAppointment(clsAppointment appointment)
        {
            clsAppointmentModel appointmentModel = new clsAppointmentModel()
            {
                AppointmentID = appointment.AppointmentID,
                PatientID = appointment.PatientID,
                DoctorID = appointment.DoctorID,
                AppointmentDateTime = appointment.AppointmentDateTime,
                Status = appointment.Status,
                MedicalRecordID = appointment.MedicalRecordID,
                PaymentID = appointment.PaymentID,
            };

            try
            {
                return clsAppointmentDataAccess.UpdateAppointment(appointmentModel);
            }
            catch (Exception ex)
            {
                clsErrorSystemLog errorSystemLog = new clsErrorSystemLog(
                    -1,
                    "clsAppointment",
                    "UpdateAppointment",
                    ex.Message,
                    ex.GetType().ToString()
                );
                clsErrorSystemLog.AddNewErrorSystemLog(errorSystemLog);
                return false;
            }
        }

        /// <summary>
        /// Finds an appointment by its unique identifier.
        /// </summary>
        /// <param name="appointmentID">The unique identifier of the appointment to find.</param>
        /// <returns>A <see cref="clsAppointment"/> object if found; otherwise, null.</returns>
        public static clsAppointment FindAppointment(int appointmentID)
        {
            clsAppointment appointment = null;

            try
            {
                clsAppointmentModel appointmentModel = clsAppointmentDataAccess.FindAppointment(appointmentID);

                if (appointmentModel != null)
                {
                    appointment = new clsAppointment(
                        appointmentID,
                        appointmentModel.PatientID,
                        appointmentModel.DoctorID,
                        appointmentModel.AppointmentDateTime,
                        appointmentModel.Status,
                        appointmentModel.MedicalRecordID,
                        appointmentModel.PaymentID
                    );
                }

                return appointment;
            }
            catch (Exception ex)
            {
                clsErrorSystemLog errorSystemLog = new clsErrorSystemLog(
                    -1,
                    "clsAppointment",
                    "FindAppointment",
                    ex.Message,
                    ex.GetType().ToString()
                );
                clsErrorSystemLog.AddNewErrorSystemLog(errorSystemLog);
                return null;
            }
        }

        /// <summary>
        /// Retrieves all appointments stored in the database.
        /// </summary>
        /// <returns>A <see cref="DataTable"/> containing all appointment records.</returns>
        public static DataTable GetAllAppointments()
        {
            try
            {
                return clsAppointmentDataAccess.GetAllAppointments();
            }
            catch (Exception ex)
            {
                clsErrorSystemLog errorSystemLog = new clsErrorSystemLog(
                    -1,
                    "clsAppointment",
                    "GetAllAppointments",
                    ex.Message,
                    ex.GetType().ToString()
                );
                clsErrorSystemLog.AddNewErrorSystemLog(errorSystemLog);
                return new DataTable();
            }
        }

        /// <summary>
        /// Retrieves appointments filtered by their status.
        /// </summary>
        /// <param name="Status">The status value to filter appointments by.</param>
        /// <returns>A <see cref="DataTable"/> containing the filtered appointment records.</returns>
        public static DataTable GetAppointmentsByStatus(int Status)
        {
            try
            {
                return clsAppointmentDataAccess.GetAppointmentsByStatus((AppointmentStatus)Status);
            }
            catch (Exception ex)
            {
                clsErrorSystemLog errorSystemLog = new clsErrorSystemLog(
                    -1,
                    "clsAppointment",
                    "GetAppointmentsByStatus",
                    ex.Message,
                    ex.GetType().ToString()
                );
                clsErrorSystemLog.AddNewErrorSystemLog(errorSystemLog);
                return new DataTable();
            }
        }

        /// <summary>
        /// Updates the status of appointments marked as "No Show".
        /// </summary>
        /// <returns>True if the operation succeeded; otherwise, false.</returns>
        public static bool UpdateNoShowAppointments()
        {
            try
            {
                return clsAppointmentDataAccess.UpdateNoShowAppointments();
            }
            catch (Exception ex)
            {
                clsErrorSystemLog errorSystemLog = new clsErrorSystemLog(
                    -1,
                    "clsAppointment",
                    "UpdateNoShowAppointments",
                    ex.Message,
                    ex.GetType().ToString()
                );
                clsErrorSystemLog.AddNewErrorSystemLog(errorSystemLog);
                return false;
            }
        }
    }
}
