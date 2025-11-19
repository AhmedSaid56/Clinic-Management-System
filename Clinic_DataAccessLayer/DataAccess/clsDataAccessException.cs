using System;

namespace Clinic_DataAccessLayer.DataAccess
{
    /// <summary>
    /// Represents exceptions that occur specifically within the data access layer of the clinic system.
    /// </summary>
    /// <remarks>
    /// This custom exception is used to encapsulate errors related to database operations,
    /// providing a clear distinction from general exceptions.
    /// </remarks>
    public class clsDataAccessException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="clsDataAccessException"/> class
        /// with a specified error message and a reference to the inner exception that caused this exception.
        /// </summary>
        /// <param name="message">A descriptive message explaining the reason for the exception.</param>
        /// <param name="innerException">The original exception that triggered this data access exception.</param>
        public clsDataAccessException(string message, Exception innerException)
            : base(message, innerException)
        { }
    }

}
