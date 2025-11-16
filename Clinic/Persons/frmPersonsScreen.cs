#region Using Directives
using Clinic.GlobalClasses;
using ClinicBusinessLayer;
using System;
using System.Data;
using System.Windows.Forms;
#endregion

namespace Clinic.Persons
{
    /// <summary>
    /// Represents the persons screen form in the clinic management system.
    /// </summary>
    /// <remarks>
    /// This form allows users to manage persons.
    /// </remarks>
    public partial class frmPersonsScreen : Form
    {
        //--------------------------------------------------
        #region Constructor(s)
        /// <summary>
        /// Initializes a new instance of the <see cref="frmPersonsScreen"/> class.
        /// </summary>
        public frmPersonsScreen()
        {
            InitializeComponent();
        }
        #endregion
        //--------------------------------------------------
        #region Data Loading Methods

        // Formats the DataGridView columns and layout
        private void _FormatPersonsGrid()
        {
            dGVPersons.Columns[0].HeaderText = "Person ID";
            dGVPersons.Columns[0].Width = 130;

            dGVPersons.Columns[1].HeaderText = "Full Name";
            dGVPersons.Columns[1].Width = 200;

            dGVPersons.Columns[2].HeaderText = "Date Of Birth";
            dGVPersons.Columns[2].Width = 100;

            dGVPersons.Columns[3].HeaderText = "Gender";
            dGVPersons.Columns[3].Width = 50;

            dGVPersons.Columns[4].HeaderText = "Country";
            dGVPersons.Columns[4].Width = 80;

            dGVPersons.Columns[5].HeaderText = "Phone Number";
            dGVPersons.Columns[5].Width = 80;

            dGVPersons.Columns[6].HeaderText = "Email";
            dGVPersons.Columns[6].Width = 150;

            dGVPersons.Columns[7].HeaderText = "Address";
            dGVPersons.Columns[7].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            dGVPersons.AllowUserToAddRows = false;
        }

        // Loads all available filter options into the combo box and sets the default selection.
        private void _LoadCbFilterItems()
        {
            cbFilter.Items.Clear();

            cbFilter.Items.Add("None");
            cbFilter.Items.Add("Person ID");
            cbFilter.Items.Add("Full Name");
            cbFilter.Items.Add("Gender");
            cbFilter.Items.Add("Country");
            cbFilter.Items.Add("Phone");
            cbFilter.Items.Add("Email");
            cbFilter.Items.Add("Address");

            // Default selection.
            cbFilter.SelectedItem = "None";
        }

        // Loads all persons from the database and formats the DataGridView columns.
        private void _LoadPersonsData()
        {
            dGVPersons.DataSource = clsPerson.GetAllPersons();
            _FormatPersonsGrid();
        }

        // Refreshes the persons list and updates the total count label.
        private void _RefreshPersonsScreen()
        {
            _LoadPersonsData();
            _UpdatePersonsCountLabel();
            _ApplyPersonsFilter();
        }

        #endregion
        //--------------------------------------------------
        #region Handle Methods

        // Opens the Add Person form and refreshes the list after closing.
        private void _AddNewPerson()
        {
            using (frmAddUpdatePersonInfo addUpdatePerson = new frmAddUpdatePersonInfo(null, frmAddUpdatePersonInfo.enMode.Add))
            {
                addUpdatePerson.ShowDialog();
            }

            _RefreshPersonsScreen();
        }

        // Opens the Update Person form for the selected record and refreshes the list.
        private void _UpdateSelectedPerson()
        {
            if (dGVPersons.CurrentRow == null)
                return;

            int personID = Convert.ToInt32(dGVPersons.CurrentRow.Cells[0].Value);
            clsPerson person = clsPerson.FindPerson(personID);

            using (frmAddUpdatePersonInfo addUpdatePersonInfo = new frmAddUpdatePersonInfo(person, frmAddUpdatePersonInfo.enMode.Update))
            {
                addUpdatePersonInfo.ShowDialog();
            }

            _RefreshPersonsScreen();
        }

        // Deletes the selected person from the database with confirmation and logging.
        private void _DeleteSelectedPerson()
        {
            if (dGVPersons.CurrentRow == null)
            {
                clsMessage.ShowError("Please select a person first.");
                return;
            }

            int personID = Convert.ToInt32(dGVPersons.CurrentRow.Cells[0].Value);

            if (personID == clsGlobal.currentUser.Person.PersonID)
            {
                clsMessage.ShowError("You cannot delete your own account. Please contact the system administrator for assistance.");
                clsLogger.LogSystemActivity("Prevent self-deletion", $"User {clsGlobal.currentUser} attempted to delete their own account.");
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to delete the person with ID {personID}?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
                return;

            try
            {
                bool isDeleted = clsPerson.DeletePerson(personID);

                if (!isDeleted)
                {
                    clsMessage.ShowError($"Person with ID {personID} was not deleted because it has data linked to it.");
                    string activityLogDetails = $"User (ID: {clsGlobal.currentUser.UserID}) attempted to delete person (ID: {personID}), but deletion failed due to linked data.";
                    clsLogger.LogSystemActivity("Delete person - failed (linked data)", activityLogDetails);
                    return;
                }

                clsMessage.ShowInfo($"Person (ID: {personID}) was deleted successfully.");
                string logDetails = $"Deleted person (ID: {personID}) by user (ID: {clsGlobal.currentUser.UserID}).";
                clsLogger.LogSystemActivity("Delete person", logDetails);

                _RefreshPersonsScreen();
            }
            catch (Exception ex)
            {
                clsMessage.ShowError("An unexpected error occurred while attempting to delete the person.");
                clsLogger.LogSystemError(nameof(frmPersonsScreen), nameof(_DeleteSelectedPerson), ex);
            }
        }

        // Displays the selected person's detailed information in a separate form.
        private void _ShowSelectedPersonInfo()
        {
            int personID = Convert.ToInt32(dGVPersons.CurrentRow.Cells[0].Value);
            
            try
            {
                clsPerson person = clsPerson.FindPerson(personID);

                frmShowPersonInfo showPersonInfo = new frmShowPersonInfo(person);
                showPersonInfo.ShowDialog();

                _RefreshPersonsScreen();
            }
            catch (Exception ex)
            {
                clsMessage.ShowError("Error, while finding a person to show!!, please contact support.");
                clsLogger.LogSystemError(nameof(frmPersonsScreen), nameof(_ShowSelectedPersonInfo), ex);
            }

        }

        // Applies the active filter to the persons list based on user input.
        private void _ApplyPersonsFilter()
        {
            string FilterColumn = "";

            switch (cbFilter.Text)
            {
                case "Person ID":
                    FilterColumn = "PersonID";
                    break;

                case "Full Name":
                    FilterColumn = "FullName";
                    break;

                case "Gender":
                    FilterColumn = "Gender";
                    break;

                case "Country":
                    FilterColumn = "CountryName";
                    break;

                case "Phone":
                    FilterColumn = "PhoneNumber";
                    break;

                case "Email":
                    FilterColumn = "Email";
                    break;

                case "Address":
                    FilterColumn = "Address";
                    break;

                default:
                    FilterColumn = "None";
                    break;
            }

            if (txtFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                ((DataTable)dGVPersons.DataSource).DefaultView.RowFilter = "";
                _UpdatePersonsCountLabel();
                return;
            }

            if (!((DataTable)dGVPersons.DataSource).Columns.Contains(FilterColumn))
                return;

            if (FilterColumn == "PersonID")
            {
                ((DataTable)dGVPersons.DataSource).DefaultView.RowFilter =
                    string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            }
            else
            {
                ((DataTable)dGVPersons.DataSource).DefaultView.RowFilter =
                    string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());
            }

            _UpdatePersonsCountLabel();
        }

        // Configure the filter input field visibility and input validation logic.
        private void _ConfigureFilterInput()
        {
            if (cbFilter.Text == "None")
            {
                txtFilterValue.Visible = false;
                txtFilterValue.Text = "";
                return;
            }

            txtFilterValue.Visible = true;
            txtFilterValue.Text = "";

            txtFilterValue.KeyPress -= _TxtFilterValue_KeyPress;

            txtFilterValue.KeyPress += _TxtFilterValue_KeyPress;
        }

        // Updates the label displaying the total number of persons.
        private void _UpdatePersonsCountLabel()
        {
            lblCountPersons.Text = $"All Persons : # {((DataTable)dGVPersons.DataSource).DefaultView.Count}";
        }

        #endregion
        //--------------------------------------------------
        #region UI and Event Handlers

        // Handles right-click selection and displays the context menu.
        private void _ShowContextMenuOnRightClick(MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right)
                return;

            var hitTestInfo = dGVPersons.HitTest(e.X, e.Y);

            if (hitTestInfo.RowIndex < 0)
                return;

            dGVPersons.ClearSelection();
            dGVPersons.Rows[hitTestInfo.RowIndex].Selected = true;
            dGVPersons.CurrentCell = dGVPersons.Rows[hitTestInfo.RowIndex].Cells[hitTestInfo.ColumnIndex];

            contextMenuStrip1.Show(dGVPersons, e.Location);
        }

        // Validates the filter input to allow only characters relevant to the selected filter.
        private void _TxtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            string selectedFilter = cbFilter.Text;

            if (selectedFilter == "Person ID" || selectedFilter == "Phone")
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                    e.Handled = true;
            }

            else if (selectedFilter == "Gender")
            {
                if (txtFilterValue.Text.Length >= 1 && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                    return;
                }

                if (!char.IsControl(e.KeyChar) &&
                    !(e.KeyChar == 'M' || e.KeyChar == 'F' || e.KeyChar == 'm' || e.KeyChar == 'f'))
                {
                    e.Handled = true;
                }
            }

        }

        // Handles right-click events on the DataGridView.
        private void dGVPersons_MouseDown(object sender, MouseEventArgs e)
        {
            _ShowContextMenuOnRightClick(e);
        }

        // Initializes form data when the Persons screen loads.
        private void frmPersonsScreen_Load(object sender, EventArgs e)
        {
            _LoadCbFilterItems();
            _RefreshPersonsScreen();
        }

        // Handles Add New Person button click.
        private void btnAddNewPerson_Click(object sender, EventArgs e)
        {
            _AddNewPerson();
        }

        // Handles Update Person menu item click.
        private void updatePersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _UpdateSelectedPerson();
        }

        // Handles Delete Person menu item click.
        private void deletePersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _DeleteSelectedPerson();
        }

        // Handles Show Person Info menu item click.
        private void personIntpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _ShowSelectedPersonInfo();
        }

        // Applies the current filter whenever the text value changes.
        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            _ApplyPersonsFilter();
        }

        // Updates the filter UI when the selected filter changes.
        private void cbFilter_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            _ConfigureFilterInput();
        }

        #endregion
    }
}
