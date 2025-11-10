using Clinic.GlobalClasses;
using ClinicBusinessLayer;
using System;
using System.Windows.Forms;

namespace Clinic.Patient
{
    /// <summary>
    /// Represents the form used to add a new patient to the system.
    /// </summary>
    /// <remarks>
    /// This form allows selecting an existing person and registering them as a patient.
    /// </remarks>
    public partial class frmAddNewPatient : Form
    {
        // Stores the ID of the currently selected person
        private int _currentPersonID = -1;

        /// <summary>
        /// Initializes a new instance of the <see cref="frmAddNewPatient"/> class.
        /// </summary>
        public frmAddNewPatient()
        {
            InitializeComponent();
        }

        // Handles the event when a person is selected
        private void HandlePersonSelected(int personID)
        {
            _currentPersonID = personID;
        }

        // Handles adding a new patient to the system
        private void AddNewPatient()
        {
            if (_currentPersonID == -1)
            {
                clsMessage.ShowError("Please Find or add person to make a patient");
                return;
            }

            int personID = _currentPersonID;

            try
            {
                if (clsPatient.FindPatientByPersonID(personID) != null)
                {
                    clsMessage.ShowError($"Person with ID {personID} is already a Patient!!!!");
                    return;
                }
                else
                {
                    int newPatientID = clsPatient.AddNewPatient(personID);

                    if (newPatientID != -1)
                    {
                        string logDetails = $"Added new Patient with ID {newPatientID} by user with user ID {clsGlobal.currentUser.UserID}.";
                        clsLogger.LogSystemActivity("Add new Patient", logDetails);

                        clsMessage.ShowInfo("Added new Patient Successfully.");
                        this.Close();
                    }
                    else
                    {
                        clsMessage.ShowError("Error while adding new Patient, please contact support.");
                    }
                }
            }
            catch (Exception ex)
            {
                clsLogger.LogSystemError(nameof(frmAddNewPatient), nameof(AddNewPatient), ex);
            }
        }

        // Closes the form when the Cancel button is clicked
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Saves the new patient when the Save button is clicked
        private void btnSave_Click(object sender, EventArgs e)
        {
            AddNewPatient();
        }

        // Initializes the form and subscribes to the SelectedPerson event
        private void frmAddNewPatient_Load(object sender, EventArgs e)
        {
            ctrlPersonCardWithFilter1.SelectedPerson += HandlePersonSelected;
        }
    }
}
