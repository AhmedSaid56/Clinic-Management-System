using System;

namespace Clinic_DataAccessLayer.Models
{
    /// <summary>
    /// Represents a system error log entry that records exceptions that occur during system transactions.
    /// </summary>
    public class clsErrorSystemLogModel
    {
        /// <summary>
        /// Gets or sets the unique identifier for the log entry.
        /// </summary>
        public int ErrorID { get; set; }

        /// <summary>
        /// Gets or sets the date when the exption occurs.
        /// </summary>
        public DateTime ErrorDate { get; set; }

        /// <summary>
        /// Gets or sets the ID of the system current user.
        /// </summary>
        public int UserID { get; set; } // can be null.

        /// <summary>
        /// Gets or sets the class name that exption occurs in it.
        /// </summary>
        public string ClassName { get; set; } // can be null.

        /// <summary>
        /// Gets or sets the method name that exption occurs in it.
        /// </summary>
        public string MethodName { get; set; } // can be null.

        /// <summary>
        /// Gets or sets the exption.Message.
        /// </summary>
        public string ErrorMessage { get; set; }

        /// <summary>
        /// Gets or sets the error type of the exption.
        /// </summary>
        public string ErrorType { get; set; } // can be null.

        /// <summary>
        /// Initializes a new instance of the <see cref="clsErrorSystemLogModel"/> class.
        /// </summary>
        public clsErrorSystemLogModel() { }

    }
}
