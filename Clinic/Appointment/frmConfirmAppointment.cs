using Clinic.GlobalClasses;
using ClinicBusinessLayer;
using System;
using System.Windows.Forms;

namespace Clinic.Appointment
{
    public partial class frmConfirmAppointment : Form
    {
        clsAppointment currentAppointment = null ;

        public frmConfirmAppointment(clsAppointment appointment)
        {
            InitializeComponent();
            currentAppointment = appointment ;
        }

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

                if ( newAppointmentID > 0)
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
                        clsMessage.ShowError("Error, while Confirmation an appointment, please contact support.");
                        clsLogger.LogSystemError(nameof(frmConfirmAppointment), nameof(_HandleConfirmAppointment), ex);
                    }
                }
            }
            catch (Exception ex)
            {
                clsMessage.ShowError("Error, while Confirmation an appointment, please contact support.");
                clsLogger.LogSystemError(nameof(frmConfirmAppointment), nameof(_HandleConfirmAppointment), ex);
            }

        }

        private bool _ValidateInputs()
        {
            if (string.IsNullOrEmpty(txbPaymentMethod.Text))
            {
                clsMessage.ShowError("Invaild, please enter Payment method!!!");
                return false;
            }

            if (string.IsNullOrEmpty(txbAmountPaid.Text))
            {
                clsMessage.ShowError("Invaild, please enter AmountPaid!!!");
                return false;
            }

            return true;
        }

        private void frmConfirmAppointment_Load(object sender, EventArgs e)
        {
            ctrlAppointmentCard1.LoadAppointmentInfo(currentAppointment);
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            _HandleConfirmAppointment();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txbAmountPaid_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }
    }
}
