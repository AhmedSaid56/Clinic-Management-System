using Clinic.GlobalClasses;
using ClinicBusinessLayer;
using System;
using System.Windows.Forms;

namespace Clinic.Appointment
{
    /// <summary>
    /// Form for confirming an appointment by recording payment and updating status.
    /// </summary>
    public partial class frmConfirmAppointment : Form
    {
        // Holds the appointment being confirmed.
        private clsAppointment currentAppointment = null;

        /// <summary>
        /// Initializes the form with the specified appointment.
        /// </summary>
        /// <param name="appointment">The appointment instance to confirm.</param>
        public frmConfirmAppointment(clsAppointment appointment)
        {
            InitializeComponent();
            currentAppointment = appointment;
        }

        // Confirms the appointment, creates payment, updates status, and logs activity
        private void _HandleConfirmAppointment()
        {
            if (!_ValidateInputs())
                return;

            string paymentMethod = txbPaymentMethod.Text.Trim();
            decimal amountPaid = Convert.ToDecimal(txbAmountPaid.Text.Trim());
            string additionalNots = rtxtbAdditionalNots.Text.Trim();

            clsPayment payment = new clsPayment(DateTime.Now, paymentMethod, amountPaid, additionalNots);

            try
            {
                int newAppointmentID = clsPayment.AddNewPayment(payment);

                if (newAppointmentID > 0)
                {
                    currentAppointment.PaymentID = newAppointmentID;
                    currentAppointment.Status = BLAppointmentStatus.Confirmed;

                    if (clsAppointment.UpdateAppointment(currentAppointment))
                    {
                        clsMessage.ShowInfo("Confirm Appointment Successfully.");

                        string logDetails = $"Confirm Appointment with ID {currentAppointment.AppointmentID}, by user with user ID {clsGlobal.currentUser.UserID}.";
                        clsLogger.LogSystemActivity("Confirm Appointment", logDetails);

                        this.Close();
                    }
                    else
                    {
                        Exception ex = new Exception("Error in frmConfirmAppointment._HandleConfirmAppointment");
                        clsMessage.ShowError("Error while confirming appointment, contact support.");
                        clsLogger.LogSystemError(nameof(frmConfirmAppointment), nameof(_HandleConfirmAppointment), ex);
                    }
                }
            }
            catch (Exception ex)
            {
                clsMessage.ShowError("Error while confirming appointment, contact support.");
                clsLogger.LogSystemError(nameof(frmConfirmAppointment), nameof(_HandleConfirmAppointment), ex);
            }
        }

        // Validates payment method and amount
        private bool _ValidateInputs()
        {
            if (string.IsNullOrEmpty(txbPaymentMethod.Text))
            {
                clsMessage.ShowError("Enter Payment method!");
                return false;
            }

            if (string.IsNullOrEmpty(txbAmountPaid.Text))
            {
                clsMessage.ShowError("Enter Amount Paid!");
                return false;
            }

            return true;
        }

        // Load appointment info on form load
        private void frmConfirmAppointment_Load(object sender, EventArgs e)
        {
            ctrlAppointmentCard1.LoadAppointmentInfo(currentAppointment);
        }

        // Confirm button click
        private void btnConfirm_Click(object sender, EventArgs e)
        {
            _HandleConfirmAppointment();
        }

        // Cancel button click
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Restrict Amount Paid input to digits
        private void txbAmountPaid_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

    }
}
