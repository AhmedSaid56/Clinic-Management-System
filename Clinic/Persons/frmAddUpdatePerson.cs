#region Using Directives
using Clinic.GlobalClasses;
using Clinic.Properties;
using ClinicBusinessLayer;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using System.Drawing;
#endregion

namespace Clinic.Persons
{
    /// <summary>
    /// Represents the Add/Update Person form in the clinic management system.
    /// </summary>
    /// <remarks>
    /// This form allows users to add new person records or update existing ones.
    /// It includes features such as input validation, image handling, and logging system activities.
    /// </remarks>
    public partial class frmAddUpdatePersonInfo : Form
    {
        //--------------------------------------------------
        #region Enums and Fields

        /// <summary>
        /// Represents the operation mode of the form (Add or Update).
        /// </summary>
        public enum enMode
        {
            /// <summary>
            /// Used for creating a new person record.
            /// </summary>
            Add = 0,

            /// <summary>
            /// Used for editing an existing person record.
            /// </summary>
            Update = 1
        }

        /// <summary>
        /// Indicates the current mode (Add/Update) of the form.
        /// </summary>
        private enMode _Mode;

        /// <summary>
        /// Holds the current person object being edited or created.
        /// </summary>
        private clsPerson _CurrentPerson = null;

        /// <summary>
        /// Stores the path of the image to delete after saving.
        /// </summary>
        private string _OldImagePathToDelete = null;

        /// <summary>
        /// Retrieves the unique identifier (PersonID) of the current person being edited or added.
        /// </summary>
        /// <returns>
        /// Returns the PersonID of the current person if available; otherwise, returns -1
        /// to indicate that no person is currently loaded in the form.
        /// </returns>
        public int GetPersonID()
        {
            if (_CurrentPerson != null)
                return _CurrentPerson.PersonID;
            else
                return -1;
        }

        #endregion
        //--------------------------------------------------
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="frmAddUpdatePersonInfo"/> class.
        /// </summary>
        /// <param name="currentPerson">The current person object to edit (if update mode).</param>
        /// <param name="mode">The form mode (Add or Update).</param>
        public frmAddUpdatePersonInfo(clsPerson currentPerson, enMode mode)
        {
            InitializeComponent();
            _Mode = mode;
            _CurrentPerson = currentPerson;
        }

        #endregion
        //--------------------------------------------------
        #region Data Loading Methods

        /// <summary>
        /// Loads all countries into the ComboBox.
        /// </summary>
        private void _LoadAllCountries()
        {
            cbCountries.Items.Clear();
            List<string> lstAllCountries = clsCountry.GetAllCountries();
            cbCountries.Items.AddRange(lstAllCountries.ToArray());
        }

        /// <summary>
        /// Sets the default image based on gender.
        /// </summary>
        private void _LoadDefaultImage()
        {
            pbPersonImage.Image = rbMale.Checked ? Resources.boy : Resources.woman;
        }

        /// <summary>
        /// Loads the form in Add mode.
        /// </summary>
        private void _LoadAddPerson()
        {
            lblfrmName.Text = "Add New Person";
            lblPersonID.Text = "???";
            txbFirstName.Text = txbSecondName.Text = txbThirdName.Text = txbLastName.Text = txbPhone.Text = txbEmail.Text = string.Empty;
            rtxbAddress.Text = string.Empty;

            dtpDateOfBirth.MaxDate = DateTime.Now;
            dtpDateOfBirth.Value = new DateTime(2000, 1, 1);

            rbMale.Checked = true;
            _LoadAllCountries();
            cbCountries.SelectedItem = "Egypt";
            _LoadDefaultImage();
        }

        /// <summary>
        /// Loads the form in Update mode with current person data.
        /// </summary>
        private void _LoadUpdatePerson()
        {
            if (pbPersonImage.Image != null)
            {
                pbPersonImage.Image.Dispose();
                pbPersonImage.Image = null;
            }

            lblfrmName.Text = "Update Person";
            lblPersonID.Text = _CurrentPerson.PersonID.ToString();
            txbFirstName.Text = _CurrentPerson.FirstName;
            txbSecondName.Text = _CurrentPerson.SecondName;
            txbThirdName.Text = _CurrentPerson.ThirdName;
            txbLastName.Text = _CurrentPerson.LastName;
            dtpDateOfBirth.Value = _CurrentPerson.DateOfBirth;
            dtpDateOfBirth.MaxDate = DateTime.Now;
            txbPhone.Text = _CurrentPerson.PhoneNumber;
            txbEmail.Text = _CurrentPerson.Email;
            rtxbAddress.Text = _CurrentPerson.Address;

            _LoadAllCountries();
            cbCountries.SelectedIndex = _CurrentPerson.CountryID - 1;
            rbFemale.Checked = _CurrentPerson.Gender == 'F';
            rbMale.Checked = _CurrentPerson.Gender == 'M';

            if (File.Exists(_CurrentPerson.ImagePath))
            {
                using (var fs = new FileStream(_CurrentPerson.ImagePath, FileMode.Open, FileAccess.Read))
                {
                    pbPersonImage.Image = Image.FromStream(fs);
                }
                pbPersonImage.ImageLocation = _CurrentPerson.ImagePath;
            }
            else
                _UpdateDefaultImageIfNeeded();
        }

        /// <summary>
        /// Ensures a default image is loaded if no valid image exists.
        /// </summary>
        private void _UpdateDefaultImageIfNeeded()
        {
            if (!File.Exists(pbPersonImage.ImageLocation))
                _LoadDefaultImage();
        }

        #endregion
        //--------------------------------------------------
        #region Validation Methods

        /// <summary>
        /// Validates that all required form fields are properly filled.
        /// </summary>
        private bool _ValidateRequiredValues()
        {
            if (string.IsNullOrWhiteSpace(txbFirstName.Text))
            {
                clsMessage.ShowError("Please enter First Name!");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txbSecondName.Text))
            {
                clsMessage.ShowError("Please enter Second Name!");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txbLastName.Text))
            {
                clsMessage.ShowError("Please enter Last Name!");
                return false;
            }
            if (dtpDateOfBirth.Value > DateTime.Now)
            {
                clsMessage.ShowError("Date of Birth cannot be in the future!");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txbPhone.Text))
            {
                clsMessage.ShowError("Please enter Phone Number!");
                return false;
            }
            if (!string.IsNullOrWhiteSpace(txbEmail.Text) && !clsValidation.ValidateEmail(txbEmail.Text))
            {
                clsMessage.ShowError("Please enter a valid Email address!");
                return false;
            }

            return true;
        }

        #endregion
        //--------------------------------------------------
        #region Person Object Handling

        private clsPerson _GetPersonFromForm()
        {
            string firstName = txbFirstName.Text.Trim();
            string secondName = txbSecondName.Text.Trim();
            string thirdName = string.IsNullOrWhiteSpace(txbThirdName.Text) ? null : txbThirdName.Text.Trim();
            string lastName = txbLastName.Text.Trim();
            DateTime dateOfBirth = dtpDateOfBirth.Value;
            int countryID = cbCountries.SelectedIndex + 1;
            string phoneNumber = txbPhone.Text.Trim();
            string email = string.IsNullOrWhiteSpace(txbEmail.Text) ? null : txbEmail.Text.Trim();
            string address = string.IsNullOrWhiteSpace(rtxbAddress.Text) ? null : rtxbAddress.Text.Trim();
            char gender = rbFemale.Checked ? 'F' : 'M';

            string imagePath = File.Exists(pbPersonImage.ImageLocation) ? pbPersonImage.ImageLocation : null;

            return new clsPerson(firstName, secondName, thirdName, lastName, dateOfBirth, gender, countryID, email, phoneNumber, address, imagePath);
        }

        private void _CreateNewPersonFromForm() => _CurrentPerson = _GetPersonFromForm();

        private void _UpdateExistingPersonFromForm()
        {
            if (_CurrentPerson == null)
                return;

            _CurrentPerson.FirstName = txbFirstName.Text.Trim();
            _CurrentPerson.SecondName = txbSecondName.Text.Trim();
            _CurrentPerson.ThirdName = string.IsNullOrWhiteSpace(txbThirdName.Text) ? null : txbThirdName.Text.Trim();
            _CurrentPerson.LastName = txbLastName.Text.Trim();
            _CurrentPerson.DateOfBirth = dtpDateOfBirth.Value;
            _CurrentPerson.CountryID = cbCountries.SelectedIndex + 1;
            _CurrentPerson.PhoneNumber = txbPhone.Text.Trim();
            _CurrentPerson.Email = string.IsNullOrWhiteSpace(txbEmail.Text) ? null : txbEmail.Text.Trim();
            _CurrentPerson.Address = string.IsNullOrWhiteSpace(rtxbAddress.Text) ? null : rtxbAddress.Text.Trim();
            _CurrentPerson.Gender = rbFemale.Checked ? 'F' : 'M';
            _CurrentPerson.ImagePath = pbPersonImage.ImageLocation;
        }

        private void _LoadCurrentPersonFromForm()
        {
            if (_Mode == enMode.Add)
                _CreateNewPersonFromForm();
            else if (_Mode == enMode.Update)
                _UpdateExistingPersonFromForm();
        }

        #endregion
        //--------------------------------------------------
        #region Image Handling

        private void _DeleteOldPersonImageSafely(string imagePath, bool isCurrentUser)
        {
            if (string.IsNullOrWhiteSpace(imagePath) || !File.Exists(imagePath))
                return;

            try
            {
                if (isCurrentUser && clsGlobal.mainForm.pbMainUserImage.Image != null)
                {
                    clsGlobal.mainForm.pbMainUserImage.Image.Dispose();
                    clsGlobal.mainForm.pbMainUserImage.Image = null;
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                }

                try
                {
                    File.Delete(imagePath);
                }
                catch (FileNotFoundException)
                {
                    return;
                }
                catch (IOException)
                {
                    System.Threading.Thread.Sleep(100);
                }
            }
            catch (Exception ex)
            {
                clsLogger.LogSystemError(nameof(frmAddUpdatePersonInfo), nameof(_DeleteOldPersonImageSafely), ex);
            }
        }

        private bool _HandlePersonImage()
        {
            if (_CurrentPerson == null)
                return true;

            if (!string.Equals(_CurrentPerson.ImagePath, pbPersonImage.ImageLocation, StringComparison.OrdinalIgnoreCase))
            {
                _DeleteOldPersonImageSafely(_CurrentPerson.ImagePath, _CurrentPerson.PersonID == clsGlobal.currentUser.PersonID);

                if (pbPersonImage.ImageLocation != null)
                {
                    string SourceImageFile = pbPersonImage.ImageLocation;
                    if (clsUtil.CopyImageToProjetcImagesFolder(ref SourceImageFile))
                    {
                        pbPersonImage.ImageLocation = SourceImageFile;
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Error Copying Image File", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        pbPersonImage.ImageLocation = null;
                        return false;
                    }
                }
            }
            return true;
        }

        private void _HandleImageRemoveFromForm()
        {
            if (string.IsNullOrWhiteSpace(pbPersonImage.ImageLocation))
            {
                clsMessage.ShowInfo("No image to remove.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to remove this image?",
                "Confirm Remove",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
                return;

            _OldImagePathToDelete = pbPersonImage.ImageLocation;
            pbPersonImage.ImageLocation = null;
            _LoadDefaultImage();

            clsMessage.ShowInfo("Image removed from form. It will be deleted after saving.");
        }

        private void _DeletePendingOldImageAfterSave()
        {
            if (string.IsNullOrWhiteSpace(_OldImagePathToDelete))
                return;

            try
            {
                if (!File.Exists(_OldImagePathToDelete))
                {
                    _OldImagePathToDelete = null;
                    return;
                }

                _DeleteOldPersonImageSafely(
                    _OldImagePathToDelete,
                    _CurrentPerson != null && _CurrentPerson.PersonID == clsGlobal.currentUser.PersonID);

                _OldImagePathToDelete = null;
            }
            catch (Exception ex)
            {
                clsLogger.LogSystemError(nameof(frmAddUpdatePersonInfo), nameof(_DeletePendingOldImageAfterSave), ex);
                clsMessage.ShowError("Error deleting old image after saving.");
            }
        }

        #endregion
        //--------------------------------------------------
        #region Database Operations

        private void _HandleAddPerson()
        {
            try
            {
                int newPersonID = clsPerson.AddNewPerson(_CurrentPerson);
                if (newPersonID <= 0)
                {
                    Exception ex = new Exception($"Invalid newPersonID returned: {newPersonID}");
                    clsMessage.ShowError("Error adding new person.");
                    clsLogger.LogSystemError(nameof(frmAddUpdatePersonInfo), nameof(_HandleAddPerson), ex);
                    return;
                }

                clsMessage.ShowInfo($"Added new person successfully (ID: {newPersonID}).");

                _Mode = enMode.Update;
                _CurrentPerson = clsPerson.FindPerson(newPersonID);

                clsLogger.LogSystemActivity("Add New Person", $"Added new person With Person ID {newPersonID} by user with User ID {clsGlobal.currentUser.UserID}.");
            }
            catch (Exception ex)
            {
                clsMessage.ShowError("Error adding new person!");
                clsLogger.LogSystemError(nameof(frmAddUpdatePersonInfo), nameof(_HandleAddPerson), ex);
            }
        }

        private void _HandleUpdatePerson()
        {
            try
            {
                if (clsPerson.UpdatePerson(_CurrentPerson))
                {
                    clsMessage.ShowInfo($"Updated person with ID {_CurrentPerson.PersonID} successfully.");
                    _CurrentPerson = clsPerson.FindPerson(_CurrentPerson.PersonID);

                    clsLogger.LogSystemActivity("Update Person", $"Updated person with person ID {_CurrentPerson.PersonID} by user with user ID {clsGlobal.currentUser.UserID}.");
                }
                else
                {
                    Exception ex = new Exception("clsPerson.UpdatePerson returned false.");
                    clsMessage.ShowError($"Error updating person {_CurrentPerson.PersonID}.");
                    clsLogger.LogSystemError(nameof(frmAddUpdatePersonInfo), nameof(_HandleUpdatePerson), ex);
                }
            }
            catch (Exception ex)
            {
                clsMessage.ShowError($"Error updating person {_CurrentPerson.PersonID}!");
                clsLogger.LogSystemError(nameof(frmAddUpdatePersonInfo), nameof(_HandleUpdatePerson), ex);
            }
        }

        #endregion
        //--------------------------------------------------
        #region UI and Event Handlers

        private void _RefreshFormAfterSave()
        {
            if (_Mode == enMode.Add)
                _LoadAddPerson();
            else
                _LoadUpdatePerson();
        }

        private void tbPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void frmAddUpdatePersonInfo_Load(object sender, EventArgs e)
        {
            if (_Mode == enMode.Add)
                _LoadAddPerson();
            else
                _LoadUpdatePerson();
        }

        private void rbFemale_CheckedChanged(object sender, EventArgs e) => _UpdateDefaultImageIfNeeded();

        private void rbMale_CheckedChanged(object sender, EventArgs e) => _UpdateDefaultImageIfNeeded();

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_ValidateRequiredValues())
                return;

            if (!_HandlePersonImage())
                return;

            _LoadCurrentPersonFromForm();

            if (_Mode == enMode.Add)
                _HandleAddPerson();
            else if (_Mode == enMode.Update)
                _HandleUpdatePerson();

            _DeletePendingOldImageAfterSave();
            _RefreshFormAfterSave();
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();

        private void txbPhone_TextChanged(object sender, EventArgs e)
        {
            txbPhone.MaxLength = (cbCountries.SelectedItem?.ToString() == "Egypt") ? 11 : 15;
        }

        private void lnkSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pbPersonImage.Load(openFileDialog1.FileName);
                pbPersonImage.Visible = true;
            }
        }

        private void lnkRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            _HandleImageRemoveFromForm();
        }

        #endregion
    }
}
