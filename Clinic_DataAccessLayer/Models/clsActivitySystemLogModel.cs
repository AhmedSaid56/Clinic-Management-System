using System;

namespace Clinic_DataAccessLayer.Models
{
    /// <summary>
    /// Represents a system activity log entry that records user actions and operations in the system.
    /// </summary>
    public class clsActivitySystemLogModel
    {
        /// <summary>
        /// Gets or sets the unique identifier for the log entry.
        /// </summary>
        public int LogID { get; set; }

        /// <summary>
        /// Gets or sets the ID of the user who performed the operation.
        /// </summary>
        public int UserID { get; set; }

        /// <summary>
        /// Gets or sets the type of operation performed (e.g., "Add", "Update", "Delete", "Login").
        /// </summary>
        public string OperationType { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the operation was executed.
        /// </summary>
        public DateTime LogDateTime { get; set; }

        /// <summary>
        /// Gets or sets detailed information about the operation or activity.
        /// </summary>
        public string Details { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="clsActivitySystemLogModel"/> class.
        /// </summary>
        public clsActivitySystemLogModel() { }
    }
}
