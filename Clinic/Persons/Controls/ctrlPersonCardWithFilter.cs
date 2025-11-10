using Clinic.GlobalClasses;
using ClinicBusinessLayer;
using System;
using System.Windows.Forms;

namespace Clinic.Persons.Controls
{
    /// <summary>
    /// Provides a control that allows searching, selecting, and displaying person information with filtering options.
    /// </summary>
    public partial class ctrlPersonCardWithFilter : UserControl
    {
        #region Events and Properties

        /// <summary>
        /// Occurs when a person is selected.
        /// </summary>
        public event Action<int> SelectedPerson;
        
        /// <summary>
        /// Gets the ID of the currently selected person.
        /// </summary>
        public int SelectedPersonID { get; private set; } = -1;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="ctrlPersonCardWithFilter"/> class.
        /// </summary>
        public ctrlPersonCardWithFilter()
        {
            InitializeComponent();
        }

        #endregion

        #region Helper Methods

        // Loads the control's initial state by disabling the person card.
        private void _LoadPersonCardWithFilter()
        {
            ctrlPersonCard1.Enabled = false;
        }

        // Finds a person by the entered ID and displays their information.
        private void _HandleFindPerson()
        {
            if (string.IsNullOrEmpty(txbPersonID.Text.Trim()))
            {
                clsMessage.ShowError("Invalid, please Enter Person ID.");
                return;
            }

            int personID = Convert.ToInt32(txbPersonID.Text.Trim());

            try
            {
                clsPerson person = clsPerson.FindPerson(personID);

                if (person != null)
                {
                    ctrlPersonCard1.Enabled = true;
                    ctrlPersonCard1.LoadPersonInfo(person);
                    SelectedPersonID = personID;
                    SelectedPerson?.Invoke(SelectedPersonID);
                }
                else
                {
                    clsMessage.ShowError($"Person ID {personID} is not found, please enter another Person ID !!!");
                }
            }
            catch (Exception ex)
            {
                clsLogger.LogSystemError(nameof(ctrlPersonCardWithFilter), nameof(_HandleFindPerson), ex);
            }
        }

        // Opens the add person form and updates the displayed person info if a new person is added.
        private void _HandleAddNewPerson()
        {
            frmAddUpdatePersonInfo addPerson = new frmAddUpdatePersonInfo(null, frmAddUpdatePersonInfo.enMode.Add);
            addPerson.ShowDialog();

            if (addPerson.GetPersonID() > 0)
            {
                SelectedPersonID = addPerson.GetPersonID();
                ctrlPersonCard1.Enabled = true;

                try
                {
                    clsPerson person = clsPerson.FindPerson(SelectedPersonID);

                    if (person != null)
                    {
                        ctrlPersonCard1.LoadPersonInfo(person);
                        txbPersonID.Text = person.PersonID.ToString();
                        SelectedPerson?.Invoke(SelectedPersonID);
                    }
                    else
                    {
                        clsMessage.ShowError($"Person ID {SelectedPersonID} is not found, please enter another Person ID !!!");
                    }
                }
                catch (Exception ex)
                {
                    clsLogger.LogSystemError(nameof(ctrlPersonCardWithFilter), nameof(_HandleAddNewPerson), ex);
                }
            }
        }

        #endregion

        #region Form Events

        /// <summary>
        /// Handles the Load event of the control and initializes its state.
        /// </summary>
        private void ctrlPersonCardWithFilter_Load(object sender, EventArgs e)
        {
            _LoadPersonCardWithFilter();
        }

        /// <summary>
        /// Handles the Click event of the "Find Person" button.
        /// </summary>
        private void btnFindPerson_Click(object sender, EventArgs e)
        {
            _HandleFindPerson();
        }

        /// <summary>
        /// Handles the Click event of the "Add Person" button.
        /// </summary>
        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            _HandleAddNewPerson();
        }

        /// <summary>
        /// Ensures only numeric input is allowed for the Person ID textbox.
        /// </summary>
        private void txbPersonID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        #endregion

    }
}
