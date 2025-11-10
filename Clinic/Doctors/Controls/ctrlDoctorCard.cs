using ClinicBusinessLayer;
using System.Windows.Forms;

namespace Clinic.Doctors.Controls
{
    /// <summary>
    /// Represents a UserControl that displays a Doctor's information in a card-like layout.
    /// </summary>
    public partial class ctrlDoctorCard : UserControl
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ctrlDoctorCard"/> class.
        /// </summary>
        public ctrlDoctorCard()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Loads the specified Doctor's information into the card.
        /// </summary>
        /// <param name="doctor">The Doctor object to load.</param>
        public void LoadDoctorInfo(clsDoctor doctor)
        {
            ctrlPersonCard1.LoadPersonInfo(doctor.Person);

            if (!string.IsNullOrEmpty(doctor.Specialization))
                lblSpecialization.Text = doctor.Specialization;
            else
                lblSpecialization.Text = "????";
        }

    }
}
