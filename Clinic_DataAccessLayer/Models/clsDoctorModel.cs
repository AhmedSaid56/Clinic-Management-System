using System;

namespace Clinic_DataAccessLayer.Models
{
    /// <summary>
    /// Represents a doctor entity containing identification and specialization details.
    /// </summary>
    public class clsDoctorModel
    {
        /// <summary>
        /// Gets or sets the unique identifier for the doctor.
        /// </summary>
        public int DoctorID { get; set; }

        /// <summary>
        /// Gets or sets the associated person ID linked to this doctor record.
        /// </summary>
        public int PersonID { get; set; }

        /// <summary>
        /// Gets or sets the medical specialization of the doctor.
        /// Can be <c>null</c> if not specified.
        /// </summary>
        public string Specialization { get; set; } // can be null

        /// <summary>
        /// Initializes a new instance of the <see cref="clsDoctorModel"/> class.
        /// </summary>
        public clsDoctorModel() { }
    }

}
