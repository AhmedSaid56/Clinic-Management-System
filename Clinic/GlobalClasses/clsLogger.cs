using ClinicBusinessLayer;
using System;

namespace Clinic.GlobalClasses
{
    /// <summary>
    /// Provides centralized logging functionality for both system errors and user activities.
    /// </summary>
    /// <remarks>
    /// This class ensures that all system errors and user activities are logged consistently,
    /// with automatic fallback to file system logging in case of database failure.
    /// </remarks>
    public class clsLogger
    {
        /// <summary>
        /// Logs detailed information about a system error, including the class name, method name,
        /// and full exception details, into the system error log.
        /// </summary>
        /// <param name="className">The name of the class where the error occurred.</param>
        /// <param name="methodName">The name of the method where the error occurred.</param>
        /// <param name="ex">The exception object that contains error details.</param>
        /// <remarks>
        /// This method sends the error details to <see cref="clsErrorSystemLog.AddNewErrorSystemLog(clsErrorSystemLog)"/>,
        /// which attempts to record the error in the database.
        /// <para>
        /// If the database logging operation fails, 
        /// the <see cref="clsErrorSystemLog"/> class automatically writes the error details 
        /// to the file system (as a text log) to ensure no error is lost.
        /// </para>
        /// </remarks>
        public static void LogSystemError(string className, string methodName, Exception ex)
        {
            string mainMessage = ex.Message;

            if (ex.InnerException != null)
            {
                mainMessage += " | Inner Exception: " + ex.InnerException.Message;
            }

            string detailedError = mainMessage + Environment.NewLine + ex.StackTrace;

            clsErrorSystemLog errorLog = new clsErrorSystemLog(
                clsGlobal.currentUser.UserID,
                className,
                methodName,
                detailedError,
                ex.GetType().ToString()
            );

            clsErrorSystemLog.AddNewErrorSystemLog(errorLog);
        }

        /// <summary>
        /// Logs an application activity (such as Add, Update, Delete, or Login) 
        /// into the system activity log.
        /// </summary>
        /// <param name="actionName">The name of the performed action (e.g., "Add New Person").</param>
        /// <param name="details">A detailed description of the performed action.</param>
        /// <remarks>
        /// If the activity logging fails, this method automatically logs the failure 
        /// into the system error log to ensure no exception goes untracked.
        /// </remarks>
        public static void LogSystemActivity(string actionName, string details)
        {
            try
            {
                int logID = clsActivitySystemLog.Log(clsGlobal.currentUser.UserID, actionName, details);
            }
            catch (Exception ex)
            {
                // If logging activity fails, log the error in the error system log.
                clsLogger.LogSystemError(nameof(clsLogger), nameof(LogSystemActivity), ex);
            }
        }
    }
}
