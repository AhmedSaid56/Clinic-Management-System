using Clinic_DataAccessLayer.Models;
using Clinic_DataAccessLayer.DataAccess;
using System;
using System.Data;

namespace ClinicBusinessLayer
{
    /// <summary>
    /// Represents a medical record in the system and provides business logic 
    /// for creating, updating, deleting, and retrieving medical record data.
    /// </summary>
    public class clsMedicalRecord
    {
        /// <summary>
        /// Gets the unique identifier of the medical record.
        /// </summary>
        public int MedicalRecordID { get; private set; }

        /// <summary>
        /// Gets or sets the identifier of the prescription associated with this medical record.
        /// </summary>
        public int PrescriptionID { get; set; }

        /// <summary>
        /// Gets or sets a description of the patient's visit.
        /// </summary>
        /// <remarks>This field can be null.</remarks>
        public string VisitDescription { get; set; }

        /// <summary>
        /// Gets or sets the diagnosis provided during the visit.
        /// </summary>
        /// <remarks>This field can be null.</remarks>
        public string Diagnosis { get; set; }

        /// <summary>
        /// Gets or sets any additional notes added to the medical record.
        /// </summary>
        /// <remarks>This field can be null.</remarks>
        public string AdditionalNotes { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="clsMedicalRecord"/> class
        /// with the specified prescription ID, visit description, diagnosis, and notes.
        /// </summary>
        /// <param name="prescriptionsID">The ID of the related prescription.</param>
        /// <param name="visitDescription">A description of the visit (can be null).</param>
        /// <param name="diagnosis">The diagnosis (can be null).</param>
        /// <param name="additionalNotes">Additional notes (can be null).</param>
        public clsMedicalRecord(int prescriptionsID, string visitDescription, string diagnosis, string additionalNotes)
        {
            PrescriptionID = prescriptionsID;
            VisitDescription = visitDescription;
            Diagnosis = diagnosis;
            AdditionalNotes = additionalNotes;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="clsMedicalRecord"/> class
        /// with a specified medical record ID, prescription ID, and visit details.
        /// </summary>
        /// <param name="medicalRecordID">The unique identifier of the medical record.</param>
        /// <param name="prescriptionsID">The ID of the related prescription.</param>
        /// <param name="visitDescription">A description of the visit (can be null).</param>
        /// <param name="diagnosis">The diagnosis (can be null).</param>
        /// <param name="additionalNotes">Additional notes (can be null).</param>
        private clsMedicalRecord(int medicalRecordID, int prescriptionsID, string visitDescription, string diagnosis, string additionalNotes)
        {
            MedicalRecordID = medicalRecordID;
            PrescriptionID = prescriptionsID;
            VisitDescription = visitDescription;
            Diagnosis = diagnosis;
            AdditionalNotes = additionalNotes;
        }

        /// <summary>
        /// Adds a new medical record to the database.
        /// </summary>
        /// <param name="medicalRecord">The <see cref="clsMedicalRecord"/> object containing the medical record details.</param>
        /// <returns>The ID of the newly created medical record.</returns>
        public static int AddNewMedicalRecord(clsMedicalRecord medicalRecord)
        {
            int newMedicalRecordID = -1;

            clsMedicalRecordModel medicalRecordModel = new clsMedicalRecordModel()
            {
                PrescriptionID = medicalRecord.PrescriptionID,
                VisitDescription = medicalRecord.VisitDescription,
                Diagnosis = medicalRecord.Diagnosis,
                AdditionalNotes = medicalRecord.AdditionalNotes
            };

            try
            {
                newMedicalRecordID = clsMedicalRecordDataAccess.AddNewMedicalRecord(medicalRecordModel);
                return newMedicalRecordID;
            }
            catch (Exception ex)
            {
                clsErrorSystemLog errorSystemLog = new clsErrorSystemLog(
                    -1,
                    "clsMedicalRecord",
                    "AddNewMedicalRecord",
                    ex.Message,
                    ex.GetType().ToString()
                );
                clsErrorSystemLog.AddNewErrorSystemLog(errorSystemLog);
                return newMedicalRecordID;
            }
        }

        /// <summary>
        /// Deletes an existing medical record from the database.
        /// </summary>
        /// <param name="medicalRecordID">The ID of the medical record to delete.</param>
        /// <returns><c>true</c> if the medical record was successfully deleted; otherwise, <c>false</c>.</returns>
        public static bool DeleteMedicalRecord(int medicalRecordID)
        {
            try
            {
                return clsMedicalRecordDataAccess.DeleteMedicalRecord(medicalRecordID);
            }
            catch (Exception ex)
            {
                clsErrorSystemLog errorSystemLog = new clsErrorSystemLog(
                    -1,
                    "clsMedicalRecord",
                    "DeleteMedicalRecord",
                    ex.Message,
                    ex.GetType().ToString()
                );
                clsErrorSystemLog.AddNewErrorSystemLog(errorSystemLog);
                return false;
            }
        }

        /// <summary>
        /// Updates an existing medical record in the database.
        /// </summary>
        /// <param name="medicalRecord">The <see cref="clsMedicalRecord"/> object containing updated information.</param>
        /// <returns><c>true</c> if the update was successful; otherwise, <c>false</c>.</returns>
        public static bool UpdateMedicalRecord(clsMedicalRecord medicalRecord)
        {
            clsMedicalRecordModel medicalRecordModel = new clsMedicalRecordModel()
            {
                MedicalRecordID = medicalRecord.MedicalRecordID,
                PrescriptionID = medicalRecord.PrescriptionID,
                VisitDescription = medicalRecord.VisitDescription,
                Diagnosis = medicalRecord.Diagnosis,
                AdditionalNotes = medicalRecord.AdditionalNotes
            };

            try
            {
                return clsMedicalRecordDataAccess.UpdateMedicalRecord(medicalRecordModel);
            }
            catch (Exception ex)
            {
                clsErrorSystemLog errorSystemLog = new clsErrorSystemLog(
                    -1,
                    "clsMedicalRecord",
                    "UpdateMedicalRecord",
                    ex.Message,
                    ex.GetType().ToString()
                );
                clsErrorSystemLog.AddNewErrorSystemLog(errorSystemLog);
                return false;
            }
        }

        /// <summary>
        /// Finds a medical record by its unique identifier.
        /// </summary>
        /// <param name="medicalRecordID">The ID of the medical record to find.</param>
        /// <returns>
        /// A <see cref="clsMedicalRecord"/> object if found; otherwise, <c>null</c>.
        /// </returns>
        public static clsMedicalRecord FindMedicalRecord(int medicalRecordID)
        {
            clsMedicalRecord medicalRecord = null;

            try
            {
                clsMedicalRecordModel medicalRecordModel = clsMedicalRecordDataAccess.FindMedicalRecord(medicalRecordID);

                if (medicalRecordModel != null)
                {
                    medicalRecord = new clsMedicalRecord(
                        medicalRecordModel.MedicalRecordID,
                        medicalRecordModel.PrescriptionID,
                        medicalRecordModel.VisitDescription,
                        medicalRecordModel.Diagnosis,
                        medicalRecordModel.AdditionalNotes
                    );
                }

                return medicalRecord;
            }
            catch (Exception ex)
            {
                clsErrorSystemLog errorSystemLog = new clsErrorSystemLog(
                    -1,
                    "clsMedicalRecord",
                    "FindMedicalRecord",
                    ex.Message,
                    ex.GetType().ToString()
                );
                clsErrorSystemLog.AddNewErrorSystemLog(errorSystemLog);
                return null;
            }
        }

        /// <summary>
        /// Retrieves all medical records from the database.
        /// </summary>
        /// <returns>
        /// A <see cref="DataTable"/> containing all medical record records.
        /// </returns>
        public static DataTable GetAllMedicalRecords()
        {
            try
            {
                return clsMedicalRecordDataAccess.GetAllMedicalRecords();
            }
            catch (Exception ex)
            {
                clsErrorSystemLog errorSystemLog = new clsErrorSystemLog(
                    -1,
                    "clsMedicalRecord",
                    "GetAllMedicalRecords",
                    ex.Message,
                    ex.GetType().ToString()
                );
                clsErrorSystemLog.AddNewErrorSystemLog(errorSystemLog);
                return new DataTable();
            }
        }
    }
}
