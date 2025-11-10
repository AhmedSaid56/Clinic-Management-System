using ClinicBusinessLayer;
using System;
using System.Windows.Forms;

namespace Clinic.Persons
{
    /// <summary>
    /// Represents a form that displays detailed information about a specific person.
    /// </summary>
    /// <remarks>
    /// This form is used in the clinic management system to show the information
    /// of a person in a read-only manner using the ctrlPersonCard1 control.
    /// </remarks>
    public partial class frmShowPersonInfo : Form
    {
        #region Fields

        private clsPerson _CurrentPerson = null;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="frmShowPersonInfo"/> class
        /// with the specified person object.
        /// </summary>
        /// <param name="person">The person whose information will be displayed.</param>
        public frmShowPersonInfo(clsPerson person)
        {
            InitializeComponent();
            _CurrentPerson = person;
        }

        #endregion

        #region Form Events

        private void frmShowPersonInfo_Load(object sender, EventArgs e)
        {
            ctrlPersonCard1.LoadPersonInfo(_CurrentPerson);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion
    }
}
