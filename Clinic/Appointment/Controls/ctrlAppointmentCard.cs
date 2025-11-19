using Clinic.GlobalClasses;
using Clinic.Persons;
using ClinicBusinessLayer;
using System;
using System.Windows.Forms;

namespace Clinic.Appointment
{

    /// <summary>
    /// Represents a visual card component used to display detailed information 
    /// about a specific appointment within the clinic management system.
    /// </summary>
    /// <remarks>
    /// This control loads and presents appointment-related data such as patient details,
    /// doctor details, appointment timing, status, medical record reference, and payment reference.
    /// It also provides quick access to extended person information through dedicated links.
    /// </remarks>
    public partial class ctrlAppointmentCard : UserControl
    {
     
        // Holds the currently loaded patient for this appointment card.
        private clsPatient _currentPatient;

        // Holds the currently loaded doctor for this appointment card.
        private clsDoctor _currentDoctor;

        /// <summary>
        /// Initializes a new instance of the <see cref="ctrlAppointmentCard"/> user control.
        /// </summary>
        public ctrlAppointmentCard()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Loads the appointment details into the card and fills all related UI fields.
        /// </summary>
        /// <param name="appointment">The appointment object containing all required details.</param>
        public void LoadAppointmentInfo(clsAppointment appointment)
        {

            if (appointment == null)
                return;

            try
            {
                // Load the patient assigned to the appointment.
                _currentPatient = clsPatient.FindPatient(appointment.PatientID);

                // Load the doctor assigned to the appointment.
                _currentDoctor = clsDoctor.FindDoctor(appointment.DoctorID);
            }
            catch (Exception ex)
            {
                // Log any unexpected errors during data retrieval.
                clsLogger.LogSystemError(nameof(ctrlAppointmentCard), nameof(LoadAppointmentInfo), ex);
            }

            // Validate loaded data before accessing it
            if (_currentPatient == null || _currentDoctor == null)
                return;

            // Fill UI fields with appointment data.
            lblAppointmentID.Text = appointment.AppointmentID.ToString();
            lblPatientID.Text = appointment.PatientID.ToString();
            lblPatientName.Text = _currentPatient.Person.GetFullName();
            lblDoctorID.Text = appointment.DoctorID.ToString();
            lblDoctorName.Text = _currentDoctor.Person.GetFullName();
            lblDateTime.Text = appointment.AppointmentDateTime.ToString("yyyy-MM-dd hh:mm tt");

            // Display appointment status.
            lblStatus.Text = appointment.Status.ToString();

            // Display MedicalRecordID if available.
            if (appointment.MedicalRecordID != -1)
                lblMedicalRecordID.Text = appointment.MedicalRecordID.ToString();

            // Display PaymentID if available.
            if (appointment.PaymentID != -1)
                lblPaymentID.Text = appointment.PaymentID.ToString();
        }

        // Opens a form showing more information about the patient.
        private void lnkPatientMoreInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            if (_currentPatient?.Person == null)
                return;

            frmShowPersonInfo patient_PersonInfo = new frmShowPersonInfo(_currentPatient.Person);
            patient_PersonInfo.ShowDialog();
        }

        // Opens a form showing more information about the doctor.
        private void lnkDoctorMoreInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            if (_currentDoctor?.Person == null)
                return;

            frmShowPersonInfo doctor_PersonInfo = new frmShowPersonInfo(_currentDoctor.Person);
            doctor_PersonInfo.ShowDialog();
        }

    }

}
