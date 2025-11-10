using Clinic_DataAccessLayer.Models;
using Clinic_DataAccessLayer.DataAccess;
using System;
using System.Data;

namespace ClinicBusinessLayer
{
    /// <summary>
    /// Represents a prescription in the clinic system and provides methods
    /// for creating, updating, deleting, and retrieving prescription data.
    /// </summary>
    public class clsPrescription
    {
        /// <summary>
        /// Gets the unique identifier of the prescription.
        /// </summary>
        public int PrescriptionID { get; private set; }

        /// <summary>
        /// Gets or sets the name of the prescribed medication.
        /// </summary>
        public string MedicationName { get; set; }

        /// <summary>
        /// Gets or sets the dosage information for the prescription.
        /// </summary>
        public string Dosage { get; set; }

        /// <summary>
        /// Gets or sets the frequency at which the medication should be taken.
        /// </summary>
        public string Frequency { get; set; }

        /// <summary>
        /// Gets or sets the date when the prescription starts.
        /// </summary>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// Gets or sets the date when the prescription ends.
        /// </summary>
        public DateTime EndDate { get; set; }

        /// <summary>
        /// Gets or sets any additional or special instructions for the medication.
        /// Can be null.
        /// </summary>
        public string SpecialInstructions { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="clsPrescription"/> class for adding a new prescription.
        /// </summary>
        /// <param name="medicationName">The name of the medication.</param>
        /// <param name="dosage">The dosage of the medication.</param>
        /// <param name="frequency">The frequency at which the medication should be taken.</param>
        /// <param name="startDate">The start date of the prescription.</param>
        /// <param name="endDate">The end date of the prescription.</param>
        /// <param name="specialInstructions">Any special instructions (can be null).</param>
        public clsPrescription(string medicationName, string dosage, string frequency, DateTime startDate, DateTime endDate, string specialInstructions)
        {
            MedicationName = medicationName;
            Dosage = dosage;
            Frequency = frequency;
            StartDate = startDate;
            EndDate = endDate;
            SpecialInstructions = specialInstructions;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="clsPrescription"/> class with an existing PrescriptionID.
        /// Used internally for retrieving prescriptions from the database.
        /// </summary>
        private clsPrescription(int prescriptionID, string medicationName, string dosage, string frequency, DateTime startDate, DateTime endDate, string specialInstructions)
        {
            PrescriptionID = prescriptionID;
            MedicationName = medicationName;
            Dosage = dosage;
            Frequency = frequency;
            StartDate = startDate;
            EndDate = endDate;
            SpecialInstructions = specialInstructions;
        }

        /// <summary>
        /// Adds a new prescription record to the database.
        /// </summary>
        /// <param name="prescription">The prescription object containing the details to add.</param>
        /// <returns>The newly created PrescriptionID. Returns -1 if an error occurs.</returns>
        public static int AddNewPrescription(clsPrescription prescription)
        {
            int newPrescriptionID = -1;

            clsPrescriptionModel prescriptionModel = new clsPrescriptionModel()
            {
                MedicationName = prescription.MedicationName,
                Dosage = prescription.Dosage,
                Frequency = prescription.Frequency,
                StartDate = prescription.StartDate,
                EndDate = prescription.EndDate,
                SpecialInstructions = prescription.SpecialInstructions
            };

            try
            {
                newPrescriptionID = clsPrescriptionDataAccess.AddNewPrescription(prescriptionModel);
                return newPrescriptionID;
            }
            catch (Exception ex)
            {
                clsErrorSystemLog errorSystemLog = new clsErrorSystemLog(
                    -1,
                    "clsPrescription",
                    "AddNewPrescription",
                    ex.Message,
                    ex.GetType().ToString()
                );
                clsErrorSystemLog.AddNewErrorSystemLog(errorSystemLog);
                return newPrescriptionID;
            }
        }

        /// <summary>
        /// Deletes a prescription record from the database.
        /// </summary>
        /// <param name="prescriptionID">The ID of the prescription to delete.</param>
        /// <returns>True if the deletion was successful, otherwise false.</returns>
        public static bool DeletePrescription(int prescriptionID)
        {
            try
            {
                return clsPrescriptionDataAccess.DeletePrescription(prescriptionID);
            }
            catch (Exception ex)
            {
                clsErrorSystemLog errorSystemLog = new clsErrorSystemLog(
                    -1,
                    "clsPrescription",
                    "DeletePrescription",
                    ex.Message,
                    ex.GetType().ToString()
                );
                clsErrorSystemLog.AddNewErrorSystemLog(errorSystemLog);
                return false;
            }
        }

        /// <summary>
        /// Updates an existing prescription record in the database.
        /// </summary>
        /// <param name="prescription">The prescription object containing updated data.</param>
        /// <returns>True if the update was successful, otherwise false.</returns>
        public static bool UpdatePrescription(clsPrescription prescription)
        {
            clsPrescriptionModel prescriptionModel = new clsPrescriptionModel()
            {
                PrescriptionID = prescription.PrescriptionID,
                MedicationName = prescription.MedicationName,
                Dosage = prescription.Dosage,
                Frequency = prescription.Frequency,
                StartDate = prescription.StartDate,
                EndDate = prescription.EndDate,
                SpecialInstructions = prescription.SpecialInstructions
            };

            try
            {
                return clsPrescriptionDataAccess.UpdatePrescription(prescriptionModel);
            }
            catch (Exception ex)
            {
                clsErrorSystemLog errorSystemLog = new clsErrorSystemLog(
                    -1,
                    "clsPrescription",
                    "UpdatePrescription",
                    ex.Message,
                    ex.GetType().ToString()
                );
                clsErrorSystemLog.AddNewErrorSystemLog(errorSystemLog);
                return false;
            }
        }

        /// <summary>
        /// Finds a prescription record by its ID.
        /// </summary>
        /// <param name="prescriptionID">The ID of the prescription to find.</param>
        /// <returns>A <see cref="clsPrescription"/> object if found, otherwise null.</returns>
        public static clsPrescription FindPrescription(int prescriptionID)
        {
            clsPrescription prescription = null;

            try
            {
                clsPrescriptionModel prescriptionModel = clsPrescriptionDataAccess.FindPrescription(prescriptionID);

                if (prescriptionModel != null)
                {
                    prescription = new clsPrescription
                    (
                        prescriptionModel.PrescriptionID,
                        prescriptionModel.MedicationName,
                        prescriptionModel.Dosage,
                        prescriptionModel.Frequency,
                        prescriptionModel.StartDate,
                        prescriptionModel.EndDate,
                        prescriptionModel.SpecialInstructions
                    );
                }

                return prescription;
            }
            catch (Exception ex)
            {
                clsErrorSystemLog errorSystemLog = new clsErrorSystemLog(
                    -1,
                    "clsPrescription",
                    "FindPrescription",
                    ex.Message,
                    ex.GetType().ToString()
                );
                clsErrorSystemLog.AddNewErrorSystemLog(errorSystemLog);
                return null;
            }
        }

        /// <summary>
        /// Retrieves all prescriptions from the database.
        /// </summary>
        /// <returns>A <see cref="DataTable"/> containing all prescription records. Returns an empty DataTable if an error occurs.</returns>
        public static DataTable GetAllPrescriptions()
        {
            try
            {
                return clsPrescriptionDataAccess.GetAllPrescriptions();
            }
            catch (Exception ex)
            {
                clsErrorSystemLog errorSystemLog = new clsErrorSystemLog(
                    -1,
                    "clsPrescription",
                    "GetAllPrescriptions",
                    ex.Message,
                    ex.GetType().ToString()
                );
                clsErrorSystemLog.AddNewErrorSystemLog(errorSystemLog);
                return new DataTable();
            }
        }
    }
}
