using Clinic.GlobalClasses;
using Clinic.Main;
using ClinicBusinessLayer;
using System;
using System.Windows.Forms;

namespace Clinic
{
    /// <summary>
    /// Represents the login screen of the clinic management system.
    /// Provides user authentication and access to the main application.
    /// </summary>
    public partial class frmLoginScreen : Form
    {
        /// <summary>
        /// Initializes the login screen and its UI components.
        /// </summary>
        public frmLoginScreen()
        {
            InitializeComponent();
        }

        #region Helper Methods

        // Handles the complete login process: validation, authentication, saving preferences, and opening the main screen.
        private void _HandleLoginProcess(string userName, string password, bool rememberMe)
        {
            if (!_ValidateInput(userName, password))
                return;

            if (!_TryAuthenticate(userName, password))
            {
                _ShowInvalidLoginMessage();
                return;
            }

            _SaveUserPreferences(userName, password, rememberMe);
            _LogSuccessfulLogin();
            _OpenMainScreen();
        }

        /// Displays an error message when login credentials are invalid.
        private void _ShowInvalidLoginMessage()
        {
            MessageBox.Show("Invalid username or password!", "Login Failed",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        /// Logs successful login activity for the current user.
        private void _LogSuccessfulLogin()
        {
            clsLogger.LogSystemActivity("Login", $"Login successful by user with User ID {clsGlobal.currentUser.UserID}");
        }

        // Loads the saved username, password, and "Remember Me" state into the form controls.
        private void _LoadRememberedCredentials()
        {
            string userName = string.Empty;
            string password = string.Empty;
            bool rememberMe = false;

            clsGlobal.LoadUserCredentials(ref userName, ref password, ref rememberMe);

            txtUserName.Text = userName;
            txtPassword.Text = password;
            chkRememberMe.Checked = rememberMe;
        }

        // Validate username and password fields
        private bool _ValidateInput(string userName, string password)
        {
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
            {
                clsMessage.ShowError("Please enter both username and password.");
                return false;
            }
            return true;
        }

        // Try to authenticate user credentials
        private bool _TryAuthenticate(string userName, string password)
        {
            try
            {
                clsGlobal.currentUser = clsUser.FindUser(userName, password);
                return clsGlobal.currentUser != null;
            }
            catch (Exception ex)
            {
                clsLogger.LogSystemError(nameof(frmLoginScreen), nameof(_TryAuthenticate), ex);
                clsMessage.ShowError("An error occurred during authentication. Please contact support.");
                return false;
            }
        }

        // Save username, password, and "Remember Me" preference
        private void _SaveUserPreferences(string userName, string password, bool rememberMe)
        {
            try
            {
                clsGlobal.SaveUserCredentials(userName, password, rememberMe);
            }
            catch (Exception ex)
            {
                clsLogger.LogSystemError(nameof(frmLoginScreen), nameof(_SaveUserPreferences), ex);
                clsMessage.ShowError("An error occurred while saving preferences. Please contact support.");
            }
        }

        // Open the main screen and close the login form
        private void _OpenMainScreen()
        {
            try
            {
                clsGlobal.mainForm = new frmMainScreen();
                this.Hide();
                clsGlobal.mainForm.ShowDialog();
                this.Close();
                Application.Exit();
            }
            catch (Exception ex)
            {
                clsLogger.LogSystemError(nameof(frmLoginScreen), nameof(_OpenMainScreen), ex);
                clsMessage.ShowError("An error occurred while opening the main screen. Please contact support.");
            }
        }

        #endregion

        #region Form Events

        // Load saved user credentials if "Remember Me" was previously checked
        private void LoginScreen_Load(object sender, EventArgs e)
        {
            _LoadRememberedCredentials();
        }

        // Handle login button click: validate input, authenticate, log, and open main screen
        private void btLogin_Click(object sender, EventArgs e)
        {
            string userName = txtUserName.Text;
            string password = txtPassword.Text;
            bool rememberMe = chkRememberMe.Checked;

            _HandleLoginProcess(userName, password, rememberMe);
        }

        // Toggle password visibility when checkbox state changes
        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = chkShowPassword.Checked;
        }

        #endregion

    }
}
