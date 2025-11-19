using Clinic.GlobalClasses;
using ClinicBusinessLayer;
using System;
using System.Windows.Forms;

namespace Clinic.Users
{
    /// <summary>
    /// Represents the form responsible for viewing and managing user permissions within the clinic system.
    /// </summary>
    public partial class frmUserPermissions : Form
    {
        /// <summary>
        /// Initializes a new instance of the user permissions form.
        /// </summary>
        public frmUserPermissions(clsUser user)
        {
            InitializeComponent();
            _currentUser = user;
        }

        // Holds the reference to the currently active user.
        private clsUser _currentUser;

        // Loads the user's existing permissions into the checkboxes.
        private void _LoadCheckUserPermissions()
        {
            if ((_currentUser.Permissions & 1) != 0)
                chbAppointments.Checked = true;

            if ((_currentUser.Permissions & 2) != 0)
                chbPatients.Checked = true;

            if ((_currentUser.Permissions & 4) != 0)
                chbDoctors.Checked = true;

            if ((_currentUser.Permissions & 8) != 0)
                chbPersons.Checked = true;

            if ((_currentUser.Permissions & 16) != 0)
                chbUsers.Checked = true;

            if ((_currentUser.Permissions & 32) != 0)
                chbActivitySystemLogs.Checked = true;

            if ((_currentUser.Permissions & 64) != 0)
                chbErrorSystemLogs.Checked = true;
        }

        // Loads user information and initializes permission check states.
        private void _LoadUserInfo()
        {
            ctrlUserCard1.LoadUserInfo(_currentUser);
            _LoadCheckUserPermissions();
        }

        // Collects selected permissions and updates the Permission value.
        private void _UpdateUserPermissions()
        {
            int Permissions = 0;

            if (chbAppointments.Checked)
                Permissions += 1;

            if (chbPatients.Checked)
                Permissions += 2;

            if (chbDoctors.Checked)
                Permissions += 4;

            if (chbPersons.Checked)
                Permissions += 8;

            if (chbUsers.Checked)
                Permissions += 16;

            if (chbActivitySystemLogs.Checked)
                Permissions += 32;

            if (chbErrorSystemLogs.Checked)
                Permissions += 64;

            _currentUser.Permissions = Permissions;
        }

        // Handles updating user permissions, saving changes, and logging activity.
        private void _HandleUserPermissions()
        {
            _UpdateUserPermissions();

            try
            {
                if (clsUser.UpdateUser(_currentUser))
                {
                    clsMessage.ShowInfo("Update User Permissions Successfully.");

                    string logDetails =
                        $"Update User Permissions of the User with ID {_currentUser.UserID} by user with user ID {clsGlobal.currentUser.UserID}.";

                    clsLogger.LogSystemActivity("Update User Permissions", logDetails);

                    this.Close();
                }
                else
                {
                    // Defensive logging for unexpected failure.
                    Exception ex = new Exception("Error Update user Permissions clsUser.UpdateUser(_currentUser): returned false");
                    clsLogger.LogSystemError(nameof(frmUserPermissions), nameof(_HandleUserPermissions), ex);
                }
            }
            catch (Exception ex)
            {
                clsLogger.LogSystemError(nameof(frmUserPermissions), nameof(_HandleUserPermissions), ex);
                clsMessage.ShowError("Error, while updating user, please contact support.");
            }
        }

        /// Loads user data and permissions when the form starts.
        private void frmUserPermissions_Load(object sender, EventArgs e)
        {
            _LoadUserInfo();
        }

        /// Cancels the operation and closes the form.
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// Saves the updated permissions for the current user.
        private void btnSave_Click(object sender, EventArgs e)
        {
            _HandleUserPermissions();
        }
    }
}
