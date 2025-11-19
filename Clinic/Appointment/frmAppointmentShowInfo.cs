using ClinicBusinessLayer;
using System;
using System.Windows.Forms;

namespace Clinic.Appointment
{
    /// <summary>
    /// Represents the form responsible for displaying full appointment details.
    /// </summary>
    /// <remarks>
    /// This form is used to show all information related to a specific appointment.
    /// The data is loaded into a dedicated user control for a clean and modular UI.
    /// </remarks>
    public partial class frmAppointmentShowInfo : Form
    {
        // Holds the appointment instance to be displayed.
        private readonly clsAppointment currentAppointment = null;

        /// <summary>
        /// Initializes a new instance of the <see cref="frmAppointmentShowInfo"/> form
        /// with the provided appointment data.
        /// </summary>
        /// <param name="appointment">
        /// The appointment object whose information will be displayed.
        /// </param>
        public frmAppointmentShowInfo(clsAppointment appointment)
        {
            InitializeComponent();
            currentAppointment = appointment;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmAppointmentShowInfo_Load(object sender, EventArgs e)
        {
            // Load appointment details into the embedded user control.
            ctrlAppointmentCard1.LoadAppointmentInfo(currentAppointment);
        }

    }
}
