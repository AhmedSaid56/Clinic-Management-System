using Clinic_DataAccessLayer.Models;
using Clinic_DataAccessLayer.DataAccess;
using System;
using System.Data;

namespace ClinicBusinessLayer
{
    /// <summary>
    /// Provides business logic for managing system activity logs, including creation,
    /// retrieval, update, and deletion of log records.
    /// </summary>
    public class clsActivitySystemLog
    {
        /// <summary>
        /// Gets the unique identifier for the system log record.
        /// </summary>
        public int LogID { get; private set; }

        /// <summary>
        /// Gets or sets the ID of the user who performed the operation.
        /// </summary>
        public int UserID { get; set; }

        /// <summary>
        /// Gets or sets the type of operation performed (e.g., "Login", "AddPatient", "DeleteAppointment").
        /// </summary>
        public string OperationType { get; set; }

        /// <summary>
        /// Gets or sets the date and time of the logged activity.
        /// </summary>
        public DateTime DateTime { get; set; }

        /// <summary>
        /// Gets or sets detailed information describing the logged operation.
        /// </summary>
        public string Details { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="clsActivitySystemLog"/> class
        /// with required parameters for creating a new log entry.
        /// </summary>
        /// <param name="userID">The ID of the user performing the operation.</param>
        /// <param name="operationType">The type of the performed operation.</param>
        /// <param name="dateTime">The date and time when the operation occurred.</param>
        /// <param name="details">Detailed description of the operation.</param>
        public clsActivitySystemLog(int userID, string operationType, DateTime dateTime, string details)
        {
            UserID = userID;
            OperationType = operationType;
            DateTime = dateTime;
            Details = details;
        }

        /// <summary>
        /// Adds a new system log entry to the database.
        /// </summary>
        /// <param name="systemLog">An instance of <see cref="clsActivitySystemLog"/> containing log details.</param>
        /// <returns>The ID of the newly created log entry.</returns>
        /// <exception cref="Exception">Thrown if an error occurs while inserting the log record.</exception>
        public static int AddNewActivitySystemLog(clsActivitySystemLog systemLog)
        {
            int newLogID = -1;

            clsActivitySystemLogModel systemLogModel = new clsActivitySystemLogModel()
            {
                UserID = systemLog.UserID,
                OperationType = systemLog.OperationType,
                LogDateTime = systemLog.DateTime,
                Details = systemLog.Details
            };

            try
            {
                newLogID = clsActivitySystemLogDataAccess.AddNewActivityLog(systemLogModel);
                return newLogID;
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Retrieves all system log entries from the database.
        /// </summary>
        /// <returns>
        /// A <see cref="DataTable"/> containing all system logs; may be empty if no logs are found.
        /// </returns>
        /// <exception cref="Exception">Thrown if an error occurs while retrieving the records.</exception>
        public static DataTable GetAllActivitySystemLogs()
        {
            try
            {
                return clsActivitySystemLogDataAccess.GetAllActivityLogs();
            }
            catch 
            {
                throw;
            }
        }

        /// <summary>
        /// Creates and inserts a new system log entry for the specified user and operation.
        /// </summary>
        /// <param name="userID">The ID of the user performing the operation.</param>
        /// <param name="operationType">The type of the operation being logged.</param>
        /// <param name="details">Additional information about the operation.</param>
        /// <returns>The ID of the newly inserted log entry.</returns>
        /// <exception cref="Exception">Thrown if an error occurs while logging the operation.</exception>
        public static int Log(int userID, string operationType, string details)
        {
            try
            {
                return AddNewActivitySystemLog(new clsActivitySystemLog(userID, operationType, DateTime.Now, details));
            }
            catch
            {
                throw;
            }

        }
    }
}
