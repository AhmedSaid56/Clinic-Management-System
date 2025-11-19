using System;

namespace Clinic_DataAccessLayer.Models
{
    /// <summary>
    /// Represents a prescription record that defines the medication details prescribed to a patient.
    /// </summary>
    public class clsPrescriptionModel
    {
        /// <summary>
        /// Gets or sets the unique identifier for the prescription.
        /// </summary>
        public int PrescriptionID { get; set; }

        /// <summary>
        /// Gets or sets the name of the prescribed medication.
        /// </summary>
        public string MedicationName { get; set; }

        /// <summary>
        /// Gets or sets the dosage information for the prescribed medication.
        /// </summary>
        public string Dosage { get; set; }

        /// <summary>
        /// Gets or sets how often the medication should be taken.
        /// </summary>
        public string Frequency { get; set; }

        /// <summary>
        /// Gets or sets the date when the medication course begins.
        /// </summary>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// Gets or sets the date when the medication course ends.
        /// </summary>
        public DateTime EndDate { get; set; }

        /// <summary>
        /// Gets or sets any additional or special instructions related to the prescription.  
        /// Can be <c>null</c>.
        /// </summary>
        public string SpecialInstructions { get; set; } // can be null

        /// <summary>
        /// Initializes a new instance of the <see cref="clsPrescriptionModel"/> class.
        /// </summary>
        public clsPrescriptionModel() { }
    }
}
