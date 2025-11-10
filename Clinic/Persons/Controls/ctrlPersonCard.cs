using Clinic.GlobalClasses;
using Clinic.Properties;
using ClinicBusinessLayer;
using System;
using System.Windows.Forms;
using System.IO;

namespace Clinic.Persons.Controls
{
    /// <summary>
    /// Represents a UserControl that displays a person's information in a card-like layout.
    /// </summary>
    /// <remarks>
    /// This control is used to show details such as name, date of birth, gender, country,
    /// email, address, and profile image of a person. It also allows editing the person's information.
    /// </remarks>
    public partial class ctrlPersonCard : UserControl
    {
        #region Fields

        // Holds the current person object displayed in the card.
        private clsPerson _CurrentPerson = null;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="ctrlPersonCard"/> class.
        /// </summary>
        public ctrlPersonCard()
        {
            InitializeComponent();
        }

        #endregion

        #region Private Methods

        // Updates the email label based on the current person's email.
        // Displays '????' if email is null or empty.
        private void _HandlePersonEmail()
        {
            lblEmail.Text = string.IsNullOrEmpty(_CurrentPerson.Email) ? "????" : _CurrentPerson.Email;
        }

        // Updates the address label based on the current person's address.
        // Displays '????' if address is null or empty.
        private void _HandlePersonAddress()
        {
            lblAddress.Text = string.IsNullOrEmpty(_CurrentPerson.Address) ? "????" : _CurrentPerson.Address;
        }

        // Sets the gender icon based on the current person's gender.
        private void _HandleGenderIcon()
        {
            pbGenderIcon.Image = _CurrentPerson.Gender == 'M' ? Resources.boy : Resources.woman;
        }

        // Sets the gender label text based on the current person's gender.
        private void _HandleGenderLabel()
        {
            lblGender.Text = _CurrentPerson.Gender == 'M' ? "Male" : "Female";
        }

        // Loads and sets the country name label. Logs errors if retrieval fails.
        private void _HandleCountryLabel()
        {
            try
            {
                lblCountry.Text = _CurrentPerson.GetCountryName();
            }
            catch (Exception ex)
            {
                clsLogger.LogSystemError(nameof(ctrlPersonCard), nameof(_HandleCountryLabel), ex);
            }
        }

        // Handles both gender icon and gender label updates.
        private void _HandlePersonGender()
        {
            _HandleGenderIcon();
            _HandleGenderLabel();
        }

        // Sets the default profile image based on the person's gender.
        private void _HandleDefaultImage()
        {
            pbPersonImage.Image = _CurrentPerson.Gender == 'M' ? Resources.boy : Resources.woman;
        }

        // Sets the profile image from the person's ImagePath, or uses default if file not found.
        private void _HandlePersonImage()
        {
            if (string.IsNullOrEmpty(_CurrentPerson.ImagePath) || !File.Exists(_CurrentPerson.ImagePath))
            {
                _HandleDefaultImage();
            }
            else
            {
                pbPersonImage.ImageLocation = _CurrentPerson.ImagePath;
            }
        }

        // Opens the Edit Person form and refreshes the person card after editing.
        private void _HandleEditPersonInfo()
        {
            frmAddUpdatePersonInfo addUpdatePersonInfo =
                new frmAddUpdatePersonInfo(_CurrentPerson, frmAddUpdatePersonInfo.enMode.Update);

            addUpdatePersonInfo.ShowDialog();
            _RefreshPersonInfo();
        }

        // Refreshes all displayed information in the person card.
        private void _RefreshPersonInfo()
        {
            lblPersonID.Text = _CurrentPerson.PersonID.ToString();
            lblName.Text = _CurrentPerson.GetFullName();
            lblDateOfBirth.Text = _CurrentPerson.DateOfBirth.ToShortDateString();
            lblPhoneNumber.Text = _CurrentPerson.PhoneNumber.ToString();
            _HandlePersonGender();
            _HandleCountryLabel();
            _HandlePersonEmail();
            _HandlePersonAddress();
            _HandlePersonImage();
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Loads the specified person's information into the card.
        /// </summary>
        /// <param name="person">The person object to load.</param>
        public void LoadPersonInfo(clsPerson person)
        {
            _CurrentPerson = clsPerson.FindPerson(person.PersonID);
            _RefreshPersonInfo();
        }

        #endregion

        #region Event Handlers

        /// <summary>
        /// Handles the link click event to edit the person's information.
        /// </summary>
        private void llEditPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            _HandleEditPersonInfo();
        }

        #endregion
    }
}
