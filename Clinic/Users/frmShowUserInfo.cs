using Clinic.GlobalClasses;
using ClinicBusinessLayer;
using System;
using System.Windows.Forms;

namespace Clinic.Users
{
    /// <summary>
    /// Form to display information about the currently logged-in user.
    /// </summary>
    public partial class frmShowUserInfo : Form
    {
        // Holds the currently logged-in user.
        private clsUser _currentUser = null;

        /// <summary>
        /// Initializes a new instance of the <see cref="frmShowUserInfo"/> form.
        /// </summary>
        /// <param name="user">The currently logged-in user to display.</param>
        /// <remarks>
        /// This constructor sets up the form components that display information 
        /// about the currently logged-in user.
        /// </remarks>
        public frmShowUserInfo(clsUser user)
        {
            InitializeComponent();
            _currentUser = user;
        }

        // Loads and displays data of the currently logged-in user.
        private void _LoadUserData()
        {
            ctrlUserCard1.LoadUserInfo(_currentUser);
        }

        // Event: Form load, initializes user data display.
        private void frmCurrentUserInfo_Load(object sender, EventArgs e)
        {
            _LoadUserData();
        }

        // Event: Click on Close button, closes the form.
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
