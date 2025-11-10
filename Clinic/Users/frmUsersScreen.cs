using Clinic.GlobalClasses;
using ClinicBusinessLayer;
using System;
using System.Data;
using System.Windows.Forms;

namespace Clinic.Users
{
    /// <summary>
    /// Represents the Users screen form in the clinic management system.
    /// </summary>
    /// <remarks>
    /// This form allows users to manage Users.
    /// </remarks>
    public partial class frmUsersScreen : Form
    {
        //--------------------------------------------------
        #region Constractor

        /// <summary>
        /// Initializes a new instance of the <see cref="frmUsersScreen"/> class.
        /// </summary>
        public frmUsersScreen()
        {
            InitializeComponent();
        }
        #endregion

        //--------------------------------------------------
        #region Data Loading Methods 

        // Formats the DataGridView columns and layout
        private void _FormatUsersGrid()
        {
            dGVUsers.Columns[0].HeaderText = "User ID";
            dGVUsers.Columns[0].Width = 150;
              
            dGVUsers.Columns[1].HeaderText = "Person ID";
            dGVUsers.Columns[1].Width = 150;
               
            dGVUsers.Columns[2].HeaderText = "User Name";
            dGVUsers.Columns[2].Width = 250;
               
            dGVUsers.Columns[3].HeaderText = "Full Name";
            dGVUsers.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            dGVUsers.AllowUserToAddRows = false;
        }

        // Loads all available filter options into the combo box and sets the default selection.
        private void _LoadCbFilterItems()
        {
            cbFilter.Items.Clear();

            cbFilter.Items.Add("None");
            cbFilter.Items.Add("User ID");
            cbFilter.Items.Add("Person ID");
            cbFilter.Items.Add("User Name");
            cbFilter.Items.Add("Full Name");

            // Default selection.
            cbFilter.SelectedItem = "None";
        }

        // Loads all Users from the database.
        private void _LoadUsersData()
        {
            try
            {
                dGVUsers.DataSource = clsUser.GetAllUsers();
            }
            catch (Exception ex)
            {
                clsMessage.ShowError("Error, while load the Users, please contact Support.");
                clsLogger.LogSystemError(nameof(frmUsersScreen), nameof(_LoadUsersData), ex);
            }
        }

        // Refreshes the Users Screeen.
        private void _RefreshUsersScreen()
        {
            _LoadUsersData();
            _FormatUsersGrid();
            _UpdateUsersCountLabel();
            _ApplyUsersFilter();
        }

        #endregion

        //--------------------------------------------------
        #region Handle Methods

        private void _HandleAddNewUser()
        {
            frmAddNewUser addUser = new frmAddNewUser();
            addUser.ShowDialog();
        }

        // Updates the label displaying the total number of Users.
        private void _UpdateUsersCountLabel()
        {
            lblCountUsers.Text = $"All Users : # {((DataTable)dGVUsers.DataSource).DefaultView.Count}";
        }

        // Applies the active filter to the Users list based on user input.
        private void _ApplyUsersFilter()
        {
            string FilterColumn = "";

            switch (cbFilter.Text)
            {
                case "User ID":
                    FilterColumn = "UserID";
                    break;

                case "Person ID":
                    FilterColumn = "PersonID";
                    break;

                case "User Name":
                    FilterColumn = "UserName";
                    break;

                case "Full Name":
                    FilterColumn = "FullName";
                    break;

                default:
                    FilterColumn = "None";
                    break;
            }

            if (txtFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                ((DataTable)dGVUsers.DataSource).DefaultView.RowFilter = "";
                _UpdateUsersCountLabel();
                return;
            }

            if (!((DataTable)dGVUsers.DataSource).Columns.Contains(FilterColumn))
                return;

            if (FilterColumn == "PersonID")
            {
                ((DataTable)dGVUsers.DataSource).DefaultView.RowFilter =
                    string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            }
            else if (FilterColumn == "UserID")
            {
                ((DataTable)dGVUsers.DataSource).DefaultView.RowFilter =
                    string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            }
            else
            {
                ((DataTable)dGVUsers.DataSource).DefaultView.RowFilter =
                    string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());
            }

            _UpdateUsersCountLabel();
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

        // Displays the selected User's detailed information in a separate form.
        private void _ShowSelectedUserInfo()
        {
            int UserID = Convert.ToInt32(dGVUsers.CurrentRow.Cells[0].Value);

            try
            {
                clsUser user = clsUser.FindUser(UserID);

                frmShowUserInfo frmShowUserInfo = new frmShowUserInfo(user);
                frmShowUserInfo.ShowDialog();

                _RefreshUsersScreen();
            }
            catch(Exception ex)
            {
                clsMessage.ShowError("Error, while finding user to show, please contact support.");
                clsLogger.LogSystemError(nameof(frmUsersScreen), nameof(_ShowSelectedUserInfo), ex);
            }
   
        }

        // Deletes the selected User from the database with confirmation and logging.
        private void _DeleteSelectedUser()
        {

            if (dGVUsers.CurrentRow == null)
            {
                clsMessage.ShowError("Please select a User first.");
                return;
            }

            int UserID = Convert.ToInt32(dGVUsers.CurrentRow.Cells[0].Value);

            if (UserID == clsGlobal.currentUser.UserID)
            {
                clsMessage.ShowError("You cannot delete your own account. Please contact the system administrator for assistance.");
                clsLogger.LogSystemActivity("Prevent self-deletion", $"User {clsGlobal.currentUser} attempted to delete their own account.");
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to delete the User with ID {UserID}?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
                return;

            try
            {

                bool isDeleted = clsUser.DeleteUser(UserID);

                // Defensive Code
                if (isDeleted == false)
                {
                    Exception ex = new Exception("Error clsUser.DeleteUser returns: false");
                    clsMessage.ShowError($"User with ID {UserID} was not deleted because it has data linked to it.");
                    clsLogger.LogSystemError(nameof(frmUsersScreen), nameof(_DeleteSelectedUser), ex);
                    return;
                }

                clsMessage.ShowInfo($"User (ID: {UserID}) was deleted successfully.");
                string logDetails = $"Deleted User with User ID {UserID}, by user with user ID {clsGlobal.currentUser.UserID}.";
                clsLogger.LogSystemActivity("Delete User", logDetails);

            }
            catch (Exception ex)
            {
                clsMessage.ShowError($"User with ID {UserID} was not deleted because it has data linked to it.");
                clsLogger.LogSystemError(nameof(frmUsersScreen), nameof(_DeleteSelectedUser), ex);
            }

            _RefreshUsersScreen();
        }

        private void _HandleUpdateUser()
        {
            try
            {
                clsUser user = clsUser.FindUser((int)dGVUsers.CurrentRow.Cells[0].Value);
                frmUpdateUser updateUser = new frmUpdateUser(user);
                updateUser.ShowDialog();
            }
            catch (Exception ex)
            {
                clsLogger.LogSystemError(nameof(frmUsersScreen), nameof(_HandleUpdateUser), ex);
                clsMessage.ShowError("Error, while finding user, please contact support"); 
            }
        }

        #endregion

        //--------------------------------------------------
        #region UI and Event Handlers

        private void btnAddNewUser_Click(object sender, EventArgs e)
        {
            _HandleAddNewUser();
            _RefreshUsersScreen();
        }

        private void updateUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _HandleUpdateUser();
        }

        // Handles right-click selection and displays the context menu.
        private void _ShowContextMenuOnRightClick(MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right)
                return;

            var hitTestInfo = dGVUsers.HitTest(e.X, e.Y);

            if (hitTestInfo.RowIndex < 0)
                return;

            dGVUsers.ClearSelection();
            dGVUsers.Rows[hitTestInfo.RowIndex].Selected = true;
            dGVUsers.CurrentCell = dGVUsers.Rows[hitTestInfo.RowIndex].Cells[hitTestInfo.ColumnIndex];

            contextMenuStrip1.Show(dGVUsers, e.Location);
        }

        // Initializes form data when the Persons screen loads.
        private void frmUsersScreen_Load(object sender, EventArgs e)
        {
            _LoadCbFilterItems();
            _RefreshUsersScreen();
        }

        // Validates the filter input to allow only intger relevant to the selected filter.
        private void _TxtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            string selectedFilter = cbFilter.Text;

            if (selectedFilter == "Person ID" || selectedFilter == "User ID")
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                    e.Handled = true;
            }

        }

        // Applies the current filter whenever the text value changes.
        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            _ApplyUsersFilter();
        }

        // Updates the filter UI when the selected filter changes.
        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            _ConfigureFilterInput();
        }

        // Handles Show User Info menu item click.
        private void UserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _ShowSelectedUserInfo();
        }

        // Handles Delete User menu item click.
        private void deleteUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _DeleteSelectedUser();
        }

        // Handles right-click events on the DataGridView.
        private void dGVUsers_MouseDown(object sender, MouseEventArgs e)
        {
            _ShowContextMenuOnRightClick(e);
        }

        #endregion


    }
}
