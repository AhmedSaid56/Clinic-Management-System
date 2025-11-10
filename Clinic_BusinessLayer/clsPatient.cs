using Clinic_DataAccessLayer.Models;
using Clinic_DataAccessLayer.DataAccess;
using System;
using System.Data;

namespace ClinicBusinessLayer
{
    /// <summary>
    /// Represents a patient entity and provides business logic 
    /// for managing patient-related operations such as adding, deleting, and retrieving patients.
    /// </summary>
    public class clsPatient
    {
        /// <summary>
        /// Gets the unique identifier of the patient.
        /// </summary>
        public int PatientID { get; private set; }

        /// <summary>
        /// Gets the identifier of the person associated with the patient.
        /// </summary>
        public int PersonID { get; private set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="clsPatient"/> class.
        /// </summary>
        public clsPatient() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="clsPatient"/> class 
        /// with the specified patient ID and person ID.
        /// </summary>
        /// <param name="patientID">The unique identifier of the patient.</param>
        /// <param name="personID">The identifier of the related person record.</param>
        private clsPatient(int patientID, int personID)
        {
            this.PatientID = patientID;
            this.PersonID = personID;
        }

        /// <summary>
        /// Adds a new patient record to the database.
        /// </summary>
        /// <param name="patientID">The ID of the patient to be added.</param>
        /// <returns>The ID of the newly added patient.</returns>
        public static int AddNewPatient(int patientID)
        {
            int newPatientID = -1;

            clsPatientModel patientModel = new clsPatientModel() { PatientID = patientID };

            try
            {
                newPatientID = clsPatientDataAccess.AddNewPatient(patientModel);
                return newPatientID;
            }
            catch (Exception ex)
            {
                clsErrorSystemLog errorSystemLog = new clsErrorSystemLog(
                    -1,
                    "clsPatient",
                    "AddNewPatient",
                    ex.Message,
                    ex.GetType().ToString()
                );
                clsErrorSystemLog.AddNewErrorSystemLog(errorSystemLog);
                return newPatientID;
            }
        }

        /// <summary>
        /// Deletes an existing patient from the database.
        /// </summary>
        /// <param name="patientID">The ID of the patient to delete.</param>
        /// <returns><c>true</c> if the patient was successfully deleted; otherwise, <c>false</c>.</returns>
        public static bool DeletePatient(int patientID)
        {
            try
            {
                return clsPatientDataAccess.DeletePatient(patientID);
            }
            catch (Exception ex)
            {
                clsErrorSystemLog errorSystemLog = new clsErrorSystemLog(
                    -1,
                    "clsPatient",
                    "DeletePatient",
                    ex.Message,
                    ex.GetType().ToString()
                );
                clsErrorSystemLog.AddNewErrorSystemLog(errorSystemLog);
                return false;
            }
        }

        /// <summary>
        /// Finds a patient by their unique identifier.
        /// </summary>
        /// <param name="patientID">The ID of the patient to find.</param>
        /// <returns>
        /// A <see cref="clsPatient"/> object if found; otherwise, <c>null</c>.
        /// </returns>
        public static clsPatient FindPatient(int patientID)
        {
            clsPatient patient = null;

            try
            {
                clsPatientModel patientModel = clsPatientDataAccess.FindPatient(patientID);

                if (patientModel != null)
                    patient = new clsPatient(patientModel.PatientID, patientModel.PersonID);

                return patient;
            }
            catch (Exception ex)
            {
                clsErrorSystemLog errorSystemLog = new clsErrorSystemLog(
                    -1,
                    "clsPatient",
                    "FindPatient",
                    ex.Message,
                    ex.GetType().ToString()
                );
                clsErrorSystemLog.AddNewErrorSystemLog(errorSystemLog);
                return null;
            }
        }

        /// <summary>
        /// Retrieves all patients from the database.
        /// </summary>
        /// <returns>
        /// A <see cref="DataTable"/> containing all patient records.
        /// </returns>
        public static DataTable GetAllPatients()
        {
            try
            {
                return clsPatientDataAccess.GetAllPatients();
            }
            catch (Exception ex)
            {
                clsErrorSystemLog errorSystemLog = new clsErrorSystemLog(
                    -1,
                    "clsPatient",
                    "GetAllPatients",
                    ex.Message,
                    ex.GetType().ToString()
                );
                clsErrorSystemLog.AddNewErrorSystemLog(errorSystemLog);
                return new DataTable();
            }
        }
    }
}
