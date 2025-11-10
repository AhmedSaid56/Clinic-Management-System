using ClinicBusinessLayer;
using System;
using System.Windows.Forms;

namespace Clinic.Doctors
{
    /// <summary>
    /// Represents the form used to display detailed information about a specific doctor.
    /// </summary>
    public partial class frmShowDoctorInfo : Form
    {
        // Holds the currently selected doctor's data
        private clsDoctor _currentDoctor;

        /// <summary>
        /// Initializes a new instance of the <see cref="frmShowDoctorInfo"/> class 
        /// with the specified doctor information.
        /// </summary>
        /// <param name="doctor">The doctor whose information will be displayed.</param>
        public frmShowDoctorInfo(clsDoctor doctor)
        {
            InitializeComponent();
            _currentDoctor = doctor;
        }

        // Loads the doctor information into the control when the form is loaded
        private void frmShowDoctorInfo_Load(object sender, EventArgs e)
        {
            ctrlDoctorCard1.LoadDoctorInfo(_currentDoctor);
        }

        // Closes the form when the close button is clicked
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
