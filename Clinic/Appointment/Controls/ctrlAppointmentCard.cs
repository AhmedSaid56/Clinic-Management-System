using Clinic.GlobalClasses;
using Clinic.Persons;
using ClinicBusinessLayer;
using System;
using System.Windows.Forms;

namespace Clinic.Appointment
{
    public partial class ctrlAppointmentCard : UserControl
    {

        clsPatient currentPatient = null;
        clsDoctor currentDoctor = null;

        public ctrlAppointmentCard()
        {
            InitializeComponent();
        }

        public void LoadAppointmentInfo(clsAppointment appointment)
        {
            try
            {
                currentPatient = clsPatient.FindPatient(appointment.PatientID);
                currentDoctor = clsDoctor.FindDoctor(appointment.DoctorID);
            }
            catch (Exception ex)
            {
                clsLogger.LogSystemError(nameof(ctrlAppointmentCard), nameof(LoadAppointmentInfo), ex);
            }

            lblAppointmentID.Text = appointment.AppointmentID.ToString(); 
            lblPatientID.Text = appointment.PatientID.ToString();
            lblPatientName.Text = currentPatient.Person.GetFullName();
            lblDoctorID.Text = appointment.DoctorID.ToString();
            lblDoctorName.Text = currentDoctor.Person.GetFullName();
            lblDateTime.Text = appointment.AppointmentDateTime.ToString();
            
            // here handle Appointment Status !!!!
            lblStatus.Text = appointment.Status.ToString();

            if (appointment.MedicalRecordID != -1)
                lblMedicalRecordID.Text = appointment.MedicalRecordID.ToString();

            if (appointment.PaymentID != -1)
                lblPaymentID.Text = appointment.PaymentID.ToString();
        }

        private void lnkPatientMoreInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPersonInfo patient_PersonInfo = new frmShowPersonInfo(currentPatient.Person);
            patient_PersonInfo.ShowDialog();
        }

        private void lnkDoctorMoreInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPersonInfo doctor_PersonInfo = new frmShowPersonInfo(currentDoctor.Person);
            doctor_PersonInfo.ShowDialog();
        }

    }

}
