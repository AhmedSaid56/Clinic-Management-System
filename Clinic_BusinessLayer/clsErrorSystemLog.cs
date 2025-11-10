using Clinic_DataAccessLayer.DataAccess;
using Clinic_DataAccessLayer.Models;
using System;
using System.Data;

namespace ClinicBusinessLayer
{
    /// <summary>
    /// Represents a system error log that stores detailed information about exceptions 
    /// occurring within the application. 
    /// This class provides functionality to record error details in the database 
    /// and to handle logging fallback to the file system in case of database failures.
    /// </summary>
    public class clsErrorSystemLog
    {
        /// <summary>
        /// Gets the unique identifier of the error log entry.
        /// </summary>
        public int ErrorID { get; private set; }

        /// <summary>
        /// Gets the date and time when the exception occurred.
        /// </summary>
        public DateTime ErrorDate { get; private set; }

        /// <summary>
        /// Gets or sets the ID of the current system user associated with the error.
        /// </summary>
        public int UserID { get; set; } // Can be null.

        /// <summary>
        /// Gets or sets the name of the class where the exception occurred.
        /// </summary>
        public string ClassName { get; set; } // Can be null.

        /// <summary>
        /// Gets or sets the name of the method where the exception occurred.
        /// </summary>
        public string MethodName { get; set; } // Can be null.

        /// <summary>
        /// Gets or sets the message of the exception.
        /// </summary>
        public string ErrorMessage { get; set; }

        /// <summary>
        /// Gets or sets the type or category of the exception (for example, "SqlException" or "NullReferenceException").
        /// </summary>
        public string ErrorType { get; set; } // Can be null.

        /// <summary>
        /// Initializes a new instance of the <see cref="clsErrorSystemLog"/> class with the specified error details.
        /// </summary>
        /// <param name="userID">The ID of the system user who experienced the error.</param>
        /// <param name="className">The name of the class where the exception occurred.</param>
        /// <param name="methodName">The name of the method where the exception occurred.</param>
        /// <param name="errorMessage">The message of the exception.</param>
        /// <param name="errorType">The type or category of the exception.</param>
        public clsErrorSystemLog(int userID, string className, string methodName, string errorMessage, string errorType)
        {
            this.UserID = userID;
            this.ClassName = className;
            this.MethodName = methodName;
            this.ErrorMessage = errorMessage;
            this.ErrorType = errorType;
        }

        /// <summary>
        /// Saves a new error log entry to the database.
        /// If the database operation fails, the exception details are saved to a local file instead.
        /// </summary>
        /// <param name="errorSystemLog">The <see cref="clsErrorSystemLog"/> instance containing error details to be logged.</param>
        /// <returns>
        /// The ID of the newly created error log entry if successful; otherwise, -1.
        /// </returns>
        public static int AddNewErrorSystemLog(clsErrorSystemLog errorSystemLog)
        {
            int errorID = -1;

            clsErrorSystemLogModel errorSystemLogModel = new clsErrorSystemLogModel()
            {
                UserID = errorSystemLog.UserID,
                ClassName = errorSystemLog.ClassName,
                MethodName = errorSystemLog.MethodName,
                ErrorMessage = errorSystemLog.ErrorMessage,
                ErrorType = errorSystemLog.ErrorType
            };

            try
            {
                errorID = clsErrorSystemLogDataAccess.AddNewErrorLog(errorSystemLogModel);
                return errorID;
            }
            catch (Exception ex)
            {
                // Save the exception to a file as a fallback in case of database failure.
                clsFileHelper.SaveExceptionToFile(ex);
                return errorID;
            }
        }

        /// <summary>
        /// Retrieves all system error logs from the database.
        /// </summary>
        /// <returns>
        /// A <see cref="DataTable"/> containing all error log entries,
        /// including error ID, date, user ID, class name, method name, message, and type.
        /// </returns>
        /// <exception cref="Exception">
        /// Thrown if there is an error while retrieving the logs from the database.
        /// </exception>
        public static DataTable GetAllErrorSystemLogs()
        {
            try
            {
                return clsErrorSystemLogDataAccess.GetAllErrorSystemLogs();
            }
            catch
            {
                throw;
            }
        }


    }
}
