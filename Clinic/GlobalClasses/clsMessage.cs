using System.Windows.Forms;

namespace Clinic.GlobalClasses
{
    /// <summary>
    /// Provides helper methods for displaying standardized message boxes across the application.
    /// </summary>
    /// <remarks>
    /// This class centralizes message box handling to ensure consistent appearance and behavior 
    /// for user notifications, such as errors and information messages.
    /// </remarks>
    public static class clsMessage
    {
        /// <summary>
        /// Displays an error message to the user in a message box with an error icon.
        /// </summary>
        /// <param name="message">The error message text to display.</param>
        /// <remarks>
        /// Use this method to inform the user about critical issues, exceptions, or invalid operations.
        /// <para>Example usage:</para>
        /// <code>
        /// clsMessage.ShowError("An unexpected error occurred while saving data.");
        /// </code>
        /// </remarks>
        public static void ShowError(string message) =>
            MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        /// <summary>
        /// Displays an informational message to the user in a message box with an information icon.
        /// </summary>
        /// <param name="message">The informational message text to display.</param>
        /// <remarks>
        /// Use this method to notify the user about successful operations or general information.
        /// <para>Example usage:</para>
        /// <code>
        /// clsMessage.ShowInfo("The record was saved successfully.");
        /// </code>
        /// </remarks>
        public static void ShowInfo(string message) =>
            MessageBox.Show(message, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
