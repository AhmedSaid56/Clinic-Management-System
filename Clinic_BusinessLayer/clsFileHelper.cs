using System;
using System.IO;

namespace ClinicBusinessLayer
{
    /// <summary>
    /// Provides helper methods for handling file operations such as logging errors.
    /// </summary>
    public static class clsFileHelper
    {
        /// <summary>
        /// Gets the path of the directory where all log files are stored.
        /// </summary>
        private static readonly string LogsDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");

        /// <summary>
        /// Gets the full path of the main system error log file.
        /// </summary>
        private static readonly string ErrorLogFile = Path.Combine(LogsDirectory, "SystemErrors.txt");

        /// <summary>
        /// Writes the given exception details to a local log file.
        /// </summary>
        /// <param name="ex">The exception to log.</param>
        public static void SaveExceptionToFile(Exception ex)
        {
            try
            {
                // Ensure that the Logs directory exists
                if (!Directory.Exists(LogsDirectory))
                    Directory.CreateDirectory(LogsDirectory);

                string logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] " +
                    $"Type: {ex.GetType().Name} | Message: {ex.Message}" +
                    $"{Environment.NewLine}StackTrace: {ex.StackTrace}" +
                    $"{Environment.NewLine}------------------------------------{Environment.NewLine}";


                File.AppendAllText(ErrorLogFile, logMessage);
            }
            catch
            {
                // Last resort: ignore logging errors to prevent app crash
            }
        }

    }
}
