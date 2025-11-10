using Clinic.GlobalClasses;
using ClinicBusinessLayer;
using System;
using System.Windows.Forms;

namespace Clinic.Doctors
{
    /// <summary>
    /// Represents the form used to add a new doctor to the system.
    /// </summary>
    /// <remarks>
    /// This form allows selecting an existing person and assigning a specialization 
    /// to register them as a doctor in the clinic management system.
    /// </remarks>
    public partial class frmAddNewDoctor : Form
    {
        #region Fields

        // Stores the ID of the currently selected person
        private int _currentPersonID = -1;

        #endregion

        /// <summary>
        /// Initializes a new instance of the <see cref="frmAddNewDoctor"/> class.
        /// </summary>
        public frmAddNewDoctor()
        {
            InitializeComponent();
        }

        #region Helper Methods

        // Initializes the form controls for adding a new Doctor
        private void _InitializesAddNewDoctorScreen()
        {
            txbSpecialization.Enabled = false;
            btnSave.Enabled = false;
        }

        // Enables input fields for entering Doctor data
        private void EnableDoctorInputFields()
        {
            txbSpecialization.Enabled = true;
            btnSave.Enabled = true;
        }

        // Handles the event when a person is selected
        private void _HandlePersonSelected(int personID)
        {
            EnableDoctorInputFields();
            _currentPersonID = personID;
        }

        // Validates Doctor inputs before adding a new Doctor
        private bool _ValidateDoctorInputs()
        {
            if (string.IsNullOrEmpty(txbSpecialization.Text.Trim()))
            {
                clsMessage.ShowError("Please Enter Specialization!!!");
                return false;
            }

            return true;
        }

        // Handles adding a new Doctor to the system
        private void _AddNewDoctor()
        {
            if (!_ValidateDoctorInputs())
                return;

            int personID = _currentPersonID;
            string specialization = txbSpecialization.Text.Trim();

            try
            {
                if (clsDoctor.FindDoctorByPersonID(personID) != null)
                {
                    clsMessage.ShowError($"Person with ID {personID} is already a Doctor!!!!");
                    return;
                }
                else
                {
                    int newDoctorID = clsDoctor.AddNewDoctor(new clsDoctor(personID, specialization));

                    if (newDoctorID != -1)
                    {
                        string logDetails = $"Added new Doctor with ID {newDoctorID} by user with user ID {clsGlobal.currentUser.UserID}.";
                        clsLogger.LogSystemActivity("Add new Doctor", logDetails);

                        clsMessage.ShowInfo("Added new Doctor Successfully.");
                        this.Close();
                    }
                    else
                    {
                        clsMessage.ShowError("Error while adding new Doctor, please contact support.");
                    }
                }
            }
            catch (Exception ex)
            {
                clsLogger.LogSystemError(nameof(frmAddNewDoctor), nameof(_AddNewDoctor), ex);
            }
        }

        #endregion

        #region Form Events

        // Initializes the form and subscribes to the SelectedPerson event
        private void frmAddNewDoctor_Load(object sender, EventArgs e)
        {
            _InitializesAddNewDoctorScreen();
            ctrlPersonCardWithFilter1.SelectedPerson += _HandlePersonSelected;
        }

        // Handles the Save button click event
        private void btnSave_Click(object sender, EventArgs e)
        {
            _AddNewDoctor();
        }

        // Closes the form when the Cancel button is clicked
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion
    }
}
