using Clinic.GlobalClasses;
using ClinicBusinessLayer;
using System;
using System.Windows.Forms;

namespace Clinic.Doctors
{
    /// <summary>
    /// Represents the form used to update an existing doctor's information.
    /// </summary>
    /// <remarks>
    /// This form allows editing the doctor's specialization and saving changes to the database.
    /// </remarks>
    public partial class frmUpdateDoctor : Form
    {
        // Holds the current doctor's data being updated
        private clsDoctor _currentDoctor;

        /// <summary>
        /// Initializes a new instance of the <see cref="frmUpdateDoctor"/> class 
        /// with the specified doctor information to be updated.
        /// </summary>
        /// <param name="doctor">The doctor object containing the data to be updated.</param>
        public frmUpdateDoctor(clsDoctor doctor)
        {
            InitializeComponent();
            _currentDoctor = doctor;
        }

        // Refreshes the doctor information displayed on the form
        private void _RefreshDoctorInfo()
        {
            ctrlDoctorCard1.LoadDoctorInfo(_currentDoctor);

            if (!string.IsNullOrEmpty(_currentDoctor.Specialization))
                txbSpecialization.Text = _currentDoctor.Specialization;
        }

        // Handles the process of updating the doctor's information
        private void _HandleUpdateDoctor()
        {
            if (!string.IsNullOrEmpty(txbSpecialization.Text.Trim()))
                _currentDoctor.Specialization = txbSpecialization.Text.Trim();
            else
                _currentDoctor.Specialization = null;

            try
            {
                if (clsDoctor.UpdateDoctor(_currentDoctor))
                {
                    clsMessage.ShowInfo("Updated Doctor Successfully.");

                    string logDetails = $"Update Doctor Specialization of the Doctor with ID {_currentDoctor.DoctorID} by user with user ID {clsGlobal.currentUser.UserID}.";
                    clsLogger.LogSystemActivity("Update Doctor", logDetails);

                    _RefreshDoctorInfo();
                }
                else
                {
                    // Defensive code: log unexpected failure.
                    Exception ex = new Exception("Error Update Doctor clsDoctor.UpdateDoctor(_currentDoctor): returned false");
                    clsLogger.LogSystemError(nameof(frmUpdateDoctor), nameof(_HandleUpdateDoctor), ex);
                }
            }
            catch (Exception ex)
            {
                clsLogger.LogSystemError(nameof(frmUpdateDoctor), nameof(_HandleUpdateDoctor), ex);
                clsMessage.ShowError("Error, while updating Doctor, please contact support.");
            }
        }

        // Closes the form when the Cancel button is clicked
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Loads doctor data when the form is first opened
        private void frmAddUpdateDoctor_Load(object sender, EventArgs e)
        {
            _RefreshDoctorInfo();
        }

        // Saves the updated doctor data when the Save button is clicked
        private void btnSave_Click(object sender, EventArgs e)
        {
            _HandleUpdateDoctor();
        }
    }
}
