using ClinicBusinessLayer;
using System;
using System.Windows.Forms;

namespace Clinic.Patient
{
    /// <summary>
    /// Represents the form used to display detailed information about a specific patient.
    /// </summary>
    public partial class frmShowPatientInfo : Form
    {
        // Holds the currently selected patient's data
        private clsPatient _currentPatient = null;

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="frmShowPatientInfo"/> class
        /// with the specified patient object.
        /// </summary>
        /// <param name="patient">The patient whose information will be displayed.</param>
        public frmShowPatientInfo(clsPatient patient)
        {
            InitializeComponent();
            _currentPatient = patient;
        }

        #endregion

        // Closes the form when the Cancel button is clicked
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Loads the patient information into the control when the form is loaded
        private void frmShowPatientInfo_Load(object sender, EventArgs e)
        {
            ctrlPersonCard1.LoadPersonInfo(_currentPatient.Person);
        }
    }
}
