using Clinic.GlobalClasses;
using ClinicBusinessLayer;
using System;
using System.Windows.Forms;

namespace Clinic.Appointment
{
    /// <summary>
    /// Form responsible for completing an existing appointment by adding
    /// prescription details and a medical record.
    /// </summary>
    /// <remarks>
    /// The workflow is divided into two steps:
    /// 1. Adding a prescription.
    /// 2. Adding the medical record associated with the prescription.
    /// Once both are saved, the appointment is marked as Completed.
    /// </remarks>
    public partial class frmCompleteAppointment : Form
    {
        // Holds the appointment being completed.
        private clsAppointment currentAppointment = null;

        // Added flags
        private bool _isPrescriptionSaved = false;
        private bool _isMedicalRecordSaved = false;

        /// <summary>
        /// Creates the form with an existing appointment instance.
        /// </summary>
        public frmCompleteAppointment(clsAppointment appointment)
        {
            InitializeComponent();
            this.currentAppointment = appointment;
        }

        // Validates all required inputs for creating a prescription.
        private bool _ValidatePrescriptionInputs()
        {
            if (string.IsNullOrWhiteSpace(txtbMedicationName.Text))
            {
                clsMessage.ShowError("please enter medication name !!!");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtbDosage.Text))
            {
                clsMessage.ShowError("please enter Dosage!!!");
                return false;
            }

            if (dTPStartDate.Value > dTPEndDate.Value)
            {
                clsMessage.ShowError("Invalid Date, End Date Should be After the Start Date!!!");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtbFrequency.Text))
            {
                clsMessage.ShowError("please enter Frequency!!!");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSpeciallnstruction.Text))
                txtSpeciallnstruction.Text = string.Empty;

            return true;
        }

        // Validates all required inputs for creating a medical record.
        private bool _ValidateMedicalRecordInputs()
        {
            if (string.IsNullOrWhiteSpace(txtbVisitDescription.Text))
            {
                clsMessage.ShowError("Please enter Visit Description !!!");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtbDiagnosis.Text))
            {
                clsMessage.ShowError("Pleaes enter Diagnosis !!!");
                return false;
            }

            if (string.IsNullOrWhiteSpace(rtxtbAdditionalNotes.Text))
            {
                clsMessage.ShowError("Please enter Additional Notes !!!");
                return false;
            }

            return true;
        }

        // Handles creating a new prescription and updating the UI accordingly.
        private void _HandleAddNewPrescription()
        {

            if (!_ValidatePrescriptionInputs())
                return;

            string medicationName = txtbMedicationName.Text.Trim();
            string dosage = txtbDosage.Text.Trim();
            string frequency = txtbFrequency.Text.Trim();
            DateTime startDate = dTPStartDate.Value;
            DateTime endDate = dTPEndDate.Value;
            string speciallnstructions = txtSpeciallnstruction.Text.Trim();

            clsPrescription prescription =
                new clsPrescription(medicationName, dosage, frequency, startDate, endDate, speciallnstructions);

            try
            {
                int newPrescriptionID = clsPrescription.AddNewPrescription(prescription);

                if (newPrescriptionID > 0)
                    lblPrescriptionID.Text = newPrescriptionID.ToString();

                // Log activity
                string logDetails = $"Added Prescription with ID {newPrescriptionID} for Appointment ID {currentAppointment.AppointmentID} by User ID {clsGlobal.currentUser.UserID}.";
                clsLogger.LogSystemActivity("Add Prescription", logDetails);

                clsMessage.ShowInfo("Save Prescription Info Successfully.");

                // Enable next step
                gbMedicalRecordInfo.Enabled = true;
                lblMedicalRecordPrescriptionID.Text = newPrescriptionID.ToString();
                btnComplete.Enabled = true;
                gbPrescriptionInfo.Enabled = false;

                // Added flag
                _isPrescriptionSaved = true;
            }
            catch (Exception ex)
            {
                clsLogger.LogSystemError(nameof(frmCompleteAppointment), nameof(_HandleAddNewPrescription), ex);
            }
        }

        // Handles creating a new medical record and finalizing the appointment.
        private void _HandleAddNewMedicalRecord()
        {
            if (!_ValidateMedicalRecordInputs())
                return;

            int prescriptionID = Convert.ToInt32(lblPrescriptionID.Text);
            string visitDescription = txtbVisitDescription.Text.Trim();
            string diagnosis = txtbDiagnosis.Text.Trim();
            string additionalNotes = rtxtbAdditionalNotes.Text.Trim();

            clsMedicalRecord medicalRecord =
                new clsMedicalRecord(prescriptionID, visitDescription, diagnosis, additionalNotes);

            try
            {
                int newMedicalRecordID = clsMedicalRecord.AddNewMedicalRecord(medicalRecord);

                if (newMedicalRecordID > 0)
                {
                    currentAppointment.MedicalRecordID = newMedicalRecordID;
                    currentAppointment.Status = BLAppointmentStatus.Completed;

                    if (clsAppointment.UpdateAppointment(currentAppointment))
                    {
                        // Logs the completion of the medical record and marks the appointment as completed for auditing and tracking purposes.
                        string logDetails = $"Added Medical Record with ID {newMedicalRecordID} and Completed Appointment ID {currentAppointment.AppointmentID} by User ID {clsGlobal.currentUser.UserID}.";
                        clsLogger.LogSystemActivity("Complete Appointment Workflow", logDetails);

                        clsMessage.ShowInfo("Add new Medical Record Successfully.");

                    }

                }

                // Added flag
                _isMedicalRecordSaved = true;

                this.Close();
            }
            catch (Exception ex)
            {
                clsLogger.LogSystemError(nameof(frmCompleteAppointment), nameof(_HandleAddNewMedicalRecord), ex);
            }
        }

        // Event: Save prescription information.
        private void btnSavePrescriptionInfo_Click(object sender, EventArgs e)
        {
            _HandleAddNewPrescription();
        }

        // Event: Cancel and close form.
        private void btnCancel_Click(object sender, EventArgs e)
        {
            // Use the same logic as FormClosing
            FormClosingEventArgs args = new FormClosingEventArgs(CloseReason.UserClosing, false);
            _PreventClosingIfIncomplete(args);

            if (!args.Cancel)
                this.Close();
        }

        // Event: Complete medical record and finalize appointment.
        private void btnComplete_Click(object sender, EventArgs e)
        {
            _HandleAddNewMedicalRecord();
        }

        // Loads appointment info into the embedded card control.
        private void frmCompleteAppointment_Load(object sender, EventArgs e)
        {
            ctrlAppointmentCard1.LoadAppointmentInfo(currentAppointment);
            dTPEndDate.Value = dTPStartDate.Value.AddDays(7);
        }

        // Prevent closing the form if a prescription was saved but no medical record was added.
        private void _PreventClosingIfIncomplete(FormClosingEventArgs e)
        {
            if (_isPrescriptionSaved && !_isMedicalRecordSaved)
            {
                clsMessage.ShowError("You must add a Medical Record before closing this form.");
                e.Cancel = true;
            }
        }

        /// <summary>
        /// Overrides the default form closing behavior to enforce workflow integrity.
        /// Prevents the user from closing the form if a prescription has been saved
        /// but the corresponding medical record has not yet been added.
        /// This ensures that appointments are only marked complete after both steps
        /// of the workflow are successfully finished.
        /// </summary>
        /// <param name="e">Provides data for the FormClosing event.</param>
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _PreventClosingIfIncomplete(e);
            base.OnFormClosing(e);
        }

    }
}
