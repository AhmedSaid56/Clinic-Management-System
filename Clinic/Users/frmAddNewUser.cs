using Clinic.GlobalClasses;
using ClinicBusinessLayer;
using System;
using System.Windows.Forms;

namespace Clinic.Users
{
    /// <summary>
    /// Form to add a new user to the system.
    /// </summary>
    public partial class frmAddNewUser : Form
    {
        #region Fields

        private int _currentPersonID = -1;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="frmAddNewUser"/> class.
        /// </summary>
        public frmAddNewUser()
        {
            InitializeComponent();
        }

        #endregion

        #region Helper Methods

        // Initializes the form controls for adding a new user.
        private void _InitializesAddNewUserScreen()
        {
            txbUserName.Enabled = false;
            txbPassword.Enabled = false;
            txbConfirmPassword.Enabled = false;
            btnSave.Enabled = false;
        }

        // Enables input fields for entering user data.
        private void EnableUserInputFields()
        {
            txbUserName.Enabled = true;
            txbPassword.Enabled = true;
            txbConfirmPassword.Enabled = true;
            btnSave.Enabled = true;
        }

        // Handles the event when a person is selected.
        private void _HandlePersonSelected(int personID)
        {
            EnableUserInputFields();
            _currentPersonID = personID;
        }

        // Validates user inputs before adding a new user.
        private bool _ValidateUserInputs()
        {
            if (string.IsNullOrEmpty(txbUserName.Text.Trim()))
            {
                clsMessage.ShowError("Please Enter User Name!!!");
                return false;
            }

            if (string.IsNullOrEmpty(txbPassword.Text.Trim()))
            {
                clsMessage.ShowError("Please Enter Password!!!");
                return false;
            }

            if (string.IsNullOrEmpty(txbConfirmPassword.Text.Trim()))
            {
                clsMessage.ShowError("Please Confirm Password!!!");
                return false;
            }

            if (txbPassword.Text.Trim() != txbConfirmPassword.Text.Trim())
            {
                clsMessage.ShowError("The Confirm Password does not match with password!!!");
                return false;
            }

            return true;
        }

        // Handles adding a new user to the system.
        private void _AddNewUser()
        {
            if (!_ValidateUserInputs())
                return;

            int personID = _currentPersonID;
            string userName = txbUserName.Text.Trim();
            string password = txbPassword.Text.Trim();

            try
            {
                if (clsUser.FindUserByPersonID(personID) != null)
                {
                    clsMessage.ShowError($"Person with ID {personID} is already a user!!!!");
                }
                else
                {

                    if (clsUser.FindUser(userName) != null)
                    {
                        clsMessage.ShowError($"User Name '{userName}' is already taken. Please choose another.");
                        return;
                    }

                    int newUserID = clsUser.AddNewUser(new clsUser(personID, userName, password, -1));

                    if (newUserID != -1)
                    {
                        string logDetails = $"Added new user with ID {newUserID} by user with user ID {clsGlobal.currentUser.UserID}.";
                        clsLogger.LogSystemActivity("Add new User", logDetails);

                        clsMessage.ShowInfo("Added new User Successfully.");
                        this.Close();
                    }
                    else
                    {
                        clsMessage.ShowError("Error while adding new user, please contact support.");
                    }
                }
            }
            catch (Exception ex)
            {
                clsLogger.LogSystemError(nameof(frmAddNewUser), nameof(_AddNewUser), ex);
            }
        }

        #endregion

        #region Form Events

        /// <summary>
        /// Handles the Load event of the form.
        /// Initializes UI state and subscribes to person selection event.
        /// </summary>
        private void frmAddUser_Load(object sender, EventArgs e)
        {
            _InitializesAddNewUserScreen();
            ctrlPersonCardWithFilter1.SelectedPerson += _HandlePersonSelected;
        }

        /// <summary>
        /// Event: Click on Save button, adds new user.
        /// </summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            _AddNewUser();
        }

        /// <summary>
        /// Event: Click on Cancel button, closes the form.
        /// </summary>
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

    }
}
