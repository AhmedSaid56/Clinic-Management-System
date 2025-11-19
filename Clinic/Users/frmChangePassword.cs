using Clinic.GlobalClasses;
using ClinicBusinessLayer;
using System;
using System.Windows.Forms;

namespace Clinic.Users
{
    public partial class frmChangePassword : Form
    {

        private clsUser _currentUser = null; 


        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="frmChangePassword"/> form.
        /// </summary>
        /// <remarks>
        /// This constructor sets up the form components that allow the current user 
        /// to securely change their account password.
        /// </remarks>
        public frmChangePassword(clsUser user)
        {
            InitializeComponent();
            _currentUser = user;
        }

        #endregion

        #region Private Methods

        // Loads the current user data into the User card control.
        private void _LoadUserData()
        {
            ctrlUserCard1.LoadUserInfo(_currentUser);
        }

        // Validates that all required input fields are filled correctly.
        private bool _ValidateInputs()
        {
            if (string.IsNullOrEmpty(txbOldPassword.Text))
            {
                clsMessage.ShowError("Please enter your old password.");
                return false;
            }

            if (string.IsNullOrEmpty(txbNewPassword.Text))
            {
                clsMessage.ShowError("Please enter a new password.");
                return false;
            }

            if (string.IsNullOrEmpty(txbConfermPassword.Text))
            {
                clsMessage.ShowError("Please confirm your new password.");
                return false;
            }

            return true;
        }

        // Validates the old password and ensures the new one is different.
        private bool _ValidateOldPassword()
        {
            if (_currentUser.Password != clsSecurity.HashPassword(txbOldPassword.Text))
            {
                clsMessage.ShowError("Invalid password. Please check your old password.");
                return false;
            }

            if (_currentUser.Password == clsSecurity.HashPassword(txbNewPassword.Text))
            {
                clsMessage.ShowError("New password cannot be the same as the old password.");
                return false;
            }

            return true;
        }

        // Confirms that the new password matches its confirmation field.
        private bool _ConfirmNewPassword()
        {
            if (txbNewPassword.Text != txbConfermPassword.Text)
            {
                clsMessage.ShowError("Password confirmation does not match the new password.");
                return false;
            }

            return true;
        }

        // Handles the password change process after validating all conditions.
        private void _HandleChangePassword()
        {
            if (!_ValidateInputs())
                return;

            if (!_ValidateOldPassword())
                return;

            if (!_ConfirmNewPassword())
                return;

            try
            {
                _currentUser.Password = txbNewPassword.Text;

                if (!clsUser.UpdateUser(_currentUser))
                {
                    Exception ex = new Exception("Invalid UpdateUser returned false.");
                    clsMessage.ShowError("Error while changing password.");
                    clsLogger.LogSystemError(nameof(frmChangePassword), nameof(_HandleChangePassword), ex);
                    return;
                }

                _currentUser.Password = clsSecurity.HashPassword(txbNewPassword.Text);
                clsMessage.ShowInfo("Password changed successfully.");
                clsLogger.LogSystemActivity("Change Password", $"Change user password with ID {_currentUser.UserID} by user with user ID {clsGlobal.currentUser.UserID}.");
            }
            catch (Exception ex)
            {
                clsLogger.LogSystemError(nameof(frmChangePassword), nameof(_HandleChangePassword), ex);
            }

            this.Close();
        }

        #endregion

        #region Event Handlers

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _HandleChangePassword();
        }

        private void frmChangePassword_Load(object sender, EventArgs e)
        {
            _LoadUserData();
        }

        #endregion
    }
}
