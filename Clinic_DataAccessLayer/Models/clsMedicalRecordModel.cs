using System;

namespace Clinic_DataAccessLayer.Models
{
    /// <summary>
    /// Represents a patient's medical record that stores visit details, diagnosis, and notes.
    /// </summary>
    public class clsMedicalRecordModel
    {
        /// <summary>
        /// Gets or sets the unique identifier of the medical record.
        /// </summary>
        public int MedicalRecordID { get; set; }

        /// <summary>
        /// Gets or sets the ID of the associated prescription record.
        /// </summary>
        public int PrescriptionID { get; set; }

        /// <summary>
        /// Gets or sets a description of the patient’s visit.
        /// Can be <c>null</c> if not provided.
        /// </summary>
        public string VisitDescription { get; set; } // can be null

        /// <summary>
        /// Gets or sets the diagnosis made during the visit.
        /// Can be <c>null</c> if not specified.
        /// </summary>
        public string Diagnosis { get; set; } // can be null

        /// <summary>
        /// Gets or sets any additional notes added by the doctor or medical staff.
        /// Can be <c>null</c> if no notes are provided.
        /// </summary>
        public string AdditionalNotes { get; set; } // can be null

        /// <summary>
        /// Initializes a new instance of the <see cref="clsMedicalRecordModel"/> class.
        /// </summary>
        public clsMedicalRecordModel() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="clsMedicalRecordModel"/> class with the specified details.
        /// </summary>
        /// <param name="medicalRecordID">The unique identifier of the medical record.</param>
        /// <param name="prescriptionsID">The ID of the related prescription.</param>
        /// <param name="visitDescription">A description of the patient’s visit. Can be <c>null</c>.</param>
        /// <param name="diagnosis">The diagnosis made during the visit. Can be <c>null</c>.</param>
        /// <param name="additionalNotes">Any additional notes for the record. Can be <c>null</c>.</param>
        public clsMedicalRecordModel(int medicalRecordID, int prescriptionsID, string visitDescription, string diagnosis, string additionalNotes)
        {
            this.MedicalRecordID = medicalRecordID;
            this.PrescriptionID = prescriptionsID;
            this.VisitDescription = visitDescription; // can be null
            this.Diagnosis = diagnosis;  // can be null
            this.AdditionalNotes = additionalNotes;  // can be null
        }

    }

}
