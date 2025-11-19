using Clinic.GlobalClasses;
using ClinicBusinessLayer;
using System;
using System.Windows.Forms;

namespace Clinic.Users
{
    /// <summary>
    /// Form to update user information and change password.
    /// </summary>
    public partial class frmUpdateUser : Form
    {
        // Holds the user being updated.
        private clsUser _currentUser;

        /// <summary>
        /// Initializes a new instance of the <see cref="frmUpdateUser"/> class.
        /// </summary>
        /// <param name="user">The user object to be updated.</param>
        public frmUpdateUser(clsUser user)
        {
            InitializeComponent();
            _currentUser = user;
        }

        #region Data Loading Methods

        // Loads the user information into the user card control.
        private void _LoadUserData()
        {
            ctrlUserCard1.LoadUserInfo(_currentUser);
        }

        // Refreshes the user information displayed on the form.
        private void _RefreshUserInfo()
        {
            _LoadUserData();
        }

        #endregion

        #region Handling Methods

        // Validates the new username input before updating.
        private bool _ValidateUserNameInput()
        {
            if (string.IsNullOrEmpty(txbNewUserName.Text.Trim()))
            {
                clsMessage.ShowError("Please enter new User Name.");
                return false;
            }

            if (txbNewUserName.Text.Trim() == _currentUser.UserName)
            {
                clsMessage.ShowError("Invalid, you entered old username please enter another one.");
                return false;
            }

            try
            {
                string newUserName = txbNewUserName.Text.Trim();

                if (clsUser.FindUser(newUserName) != null)
                {
                    clsMessage.ShowError("Invalid, this UserName is used, please enter another one.");
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                clsLogger.LogSystemError(nameof(frmUpdateUser), nameof(_ValidateUserNameInput), ex);
                clsMessage.ShowError("Error, while finding user, please contact support.");
                return false;
            }
        }

        // Handles updating the user's information.
        private void _HandleUpdateUser()
        {
            if (_ValidateUserNameInput())
            {
                try
                {
                    _currentUser.UserName = txbNewUserName.Text.Trim();

                    if (clsUser.UpdateUser(_currentUser))
                    {
                        clsMessage.ShowInfo("Updated User Successfully.");

                        string logDetails = $"Update User Name of the User with ID {_currentUser.UserID} by user with user ID {clsGlobal.currentUser.UserID}.";
                        clsLogger.LogSystemActivity("Update User", logDetails);

                        _RefreshUserInfo();
                    }
                    else
                    {
                        // Defensive code: log unexpected failure.
                        Exception ex = new Exception("Error Update user clsUser.UpdateUser(_currentUser): returned false");
                        clsLogger.LogSystemError(nameof(frmUpdateUser), nameof(_HandleUpdateUser), ex);
                    }
                }
                catch (Exception ex)
                {
                    clsLogger.LogSystemError(nameof(frmUpdateUser), nameof(_HandleUpdateUser), ex);
                    clsMessage.ShowError("Error, while updating user, please contact support.");
                }
            }
        }

        // Opens the change password form for the current user.
        private void _HandleChangePassword()
        {
            frmChangePassword changePassword = new frmChangePassword(_currentUser);
            changePassword.ShowDialog();
        }

        // Opens the change Permissions form for the current user.
        private void _HandleChangePermissions()
        {
            if (_currentUser.UserID == clsGlobal.currentUser.UserID)
            {
                clsMessage.ShowError("Sorry! You Can't Change Current User Permissions");
                clsLogger.LogSystemActivity("Change User Permissions" ,"Current User Tried to change his Permissions.");
                return;
            }

            frmUserPermissions userPermissions = new frmUserPermissions(_currentUser);
            userPermissions.ShowDialog();
        }

        #endregion

        // Event: Click on Cancel button, closes the form.
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Event: Form load, refreshes the user information.
        private void frmUpdateUser_Load(object sender, EventArgs e)
        {
            _RefreshUserInfo();
        }

        // Event: Click on Save button, updates the user information.
        private void btnSave_Click(object sender, EventArgs e)
        {
            _HandleUpdateUser();
        }

        // Event: Click on Change Password link, opens change password form and refreshes info.
        private void llChangePassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            _HandleChangePassword();
            _RefreshUserInfo();
        }

        // Event: Click on Change Permissions link, opens change Permissions form and refreshes info.
        private void llChangePermissions_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            _HandleChangePermissions();
            _RefreshUserInfo();
        }
    }
}
