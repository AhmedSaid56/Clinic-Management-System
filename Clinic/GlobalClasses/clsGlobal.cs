using Clinic.Main;
using ClinicBusinessLayer;

namespace Clinic.GlobalClasses
{
    /// <summary>
    /// Provides global variables and helper methods for managing 
    /// user credentials and the currently logged-in user in the clinic system.
    /// </summary>
    public static class clsGlobal
    {
        /// <summary>
        /// Gets or sets the currently logged-in user.
        /// This property can be accessed globally within the application.
        /// </summary>
        public static clsUser currentUser { get; set; } = null;

        /// <summary>
        /// Gets or sets the application's main form instance.
        /// </summary>
        public static frmMainScreen mainForm { get; set; } = null;

        /// <summary>
        /// Saves the user's login credentials to application settings.
        /// </summary>
        /// <param name="userName">The username of the user to save.</param>
        /// <param name="password">The user's password to save. It will be encrypted before saving.</param>
        /// <param name="rememberMe">Indicates whether to remember the user's credentials for future sessions.</param>
        /// <remarks>
        /// The password is encrypted using <see cref="clsEncryptionHelper"/> before being saved 
        /// to ensure credentials are not stored in plain text.
        /// </remarks>
        public static void SaveUserCredentials(string userName, string password, bool rememberMe)
        {
            if (rememberMe)
            {
                Properties.Settings.Default.SavedUserName = userName;
                Properties.Settings.Default.SavedPassword = clsEncryptionHelper.Encrypt(password);
                Properties.Settings.Default.RememberMe = true;
            }
            else
            {
                Properties.Settings.Default.SavedUserName = "";
                Properties.Settings.Default.SavedPassword = "";
                Properties.Settings.Default.RememberMe = false;
            }

            Properties.Settings.Default.Save();
        }

        /// <summary>
        /// Loads the user's login credentials from application settings.
        /// </summary>
        /// <param name="userName">Outputs the saved username.</param>
        /// <param name="password">Outputs the saved password after decrypting it.</param>
        /// <param name="rememberMe">Outputs whether the user opted to remember credentials.</param>
        public static void LoadUserCredentials(ref string userName, ref string password, ref bool rememberMe)
        {
            userName = Properties.Settings.Default.SavedUserName;
            password = clsEncryptionHelper.Decrypt(Properties.Settings.Default.SavedPassword);
            rememberMe = Properties.Settings.Default.RememberMe;
        }
    }
}
