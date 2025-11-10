using ClinicBusinessLayer;
using System;
using System.Windows.Forms;

namespace Clinic.Users.Controls
{
    /// <summary>
    /// User control to display a user card with user and person information.
    /// </summary>
    public partial class ctrlUserCard : UserControl
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ctrlUserCard"/> class.
        /// </summary>
        public ctrlUserCard()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Loads the user information into the control.
        /// </summary>
        /// <param name="user">The user object containing user and person details.</param>
        public void LoadUserInfo(clsUser user)
        {
            ctrlPersonCard1.LoadPersonInfo(user.Person);
            lblUserID.Text = user.UserID.ToString();
            lblUserName.Text = user.UserName.ToString();
        }

        // Note: All other methods/controls inside this UserControl are private by default,
        // so if you add private helper methods, add normal comments above them.
    }
}
