using System;

namespace Clinic_DataAccessLayer.Models
{
    /// <summary>
    /// Represents a patient entity in the clinic system.
    /// This model links a patient to their corresponding personal information record.
    /// </summary>
    public class clsPatientModel
    {
        /// <summary>
        /// Gets or sets the unique identifier of the patient.
        /// </summary>
        public int PatientID { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the related person record 
        /// that contains personal details of the patient.
        /// </summary>
        public int PersonID { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="clsPatientModel"/> class.
        /// </summary>
        public clsPatientModel() { }
    }
}
