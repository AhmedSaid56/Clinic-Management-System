using ClinicBusinessLayer;
using System;
using System.Windows.Forms;

namespace Clinic.Patient
{
    /// <summary>
    /// Represents the form used to update an existing patient's information.
    /// </summary>
    /// <remarks>
    /// This form allows viewing and updating patient information such as personal details.
    /// </remarks>
    public partial class frmUpdatePatient : Form
    {
        // Holds the currently selected patient's data
        private clsPatient _currentPatient = null;

        /// <summary>
        /// Initializes a new instance of the <see cref="frmUpdatePatient"/> class
        /// with the specified patient object.
        /// </summary>
        /// <param name="patient">The patient whose information will be updated.</param>
        public frmUpdatePatient(clsPatient patient)
        {
            InitializeComponent();
            _currentPatient = patient;
        }

        // Closes the form when the Cancel button is clicked
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Loads patient data into the form when it is first opened
        private void frmUpdatePatient_Load(object sender, EventArgs e)
        {
            lblPatientID.Text = _currentPatient.PatientID.ToString();
            ctrlPersonCard1.LoadPersonInfo(_currentPatient.Person);
        }
    }
}
