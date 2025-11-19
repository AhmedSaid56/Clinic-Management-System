using Clinic.GlobalClasses;
using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using Clinic.Persons;
using Clinic.Users;
using Clinic.SystemLogs;
using Clinic.Doctors;
using Clinic.Patient;
using Clinic.Appointment;

namespace Clinic.Main
{
    /// <summary>
    /// Represents the main application screen that provides navigation to all system modules.
    /// </summary>
    public partial class frmMainScreen : Form
    {
        /// <summary>
        /// Initializes a new instance of the main application screen.
        /// </summary>
        public frmMainScreen()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Checks whether the currently logged-in user has the required permission to open a specified form,
        /// and opens it as a modal dialog if authorized. Optionally reloads main screen user info after closing.
        /// </summary>
        /// <param name="form">The form instance to be displayed.</param>
        /// <param name="reloadMainUserInfo">
        /// If true, refreshes the main screen's user display (e.g., name and image) after the form is closed.
        /// Typically used for forms that may update the user's personal information, like the Persons screen.
        /// </param>
        private void _OpenFormWithPermission(Form form, bool reloadMainUserInfo = false)
        {
            int formPermission = Convert.ToInt32(form.Tag);

            if ((formPermission & clsGlobal.currentUser.Permissions) != 0)
            {
                form.ShowDialog();

                if (reloadMainUserInfo)
                    MainScreen_Load(null, null);
            }
            else
            {
                clsMessage.ShowError("Sorry, You Do not Have Permissions To Open This Screen!!!!");
            }
        }

        // Displays the settings menu at the position of the settings button.
        private void btnSettings_Click(object sender, EventArgs e)
        {
            cmsSettings.Show(btnSettings, new Point(0, btnSettings.Height));
        }

        // Loads current user information, including profile image and name, when the form starts.
        private void MainScreen_Load(object sender, EventArgs e)
        {
            try
            {
                if (clsGlobal.currentUser != null)
                {
                    lblUserFirstName.Text = $" Hi {clsGlobal.currentUser.Person.FirstName}";

                    if (clsGlobal.currentUser.Person.ImagePath != null)
                    {
                        if (File.Exists(clsGlobal.currentUser.Person.ImagePath))
                        {
                            using (var fs = new FileStream(clsGlobal.currentUser.Person.ImagePath, FileMode.Open, FileAccess.Read))
                            {
                                pbMainUserImage.Image = Image.FromStream(fs);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Opens the Persons management screen if the user has the required permission.
        private void btnPersons_Click(object sender, EventArgs e)
        {
            _OpenFormWithPermission(new frmPersonsScreen(), true);
        }

        // Logs out the current user and closes the application.
        private void logOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Displays information of the currently logged-in user.
        private void currentUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowUserInfo currentUserInfo = new frmShowUserInfo(clsGlobal.currentUser);
            currentUserInfo.ShowDialog();
        }

        // Opens the change password screen for the current user.
        private void changePasswordToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmChangePassword changePassword = new frmChangePassword(clsGlobal.currentUser);
            changePassword.ShowDialog();
        }

        // Opens the Users management screen if permissions allow.
        private void UsersCToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _OpenFormWithPermission(new frmUsersScreen());
        }

        // Opens activity logs screen based on user permissions.
        private void ActivitySystemLogsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _OpenFormWithPermission(new frmActivitySystemLogs());
        }

        // Opens error logs screen if permissions allow.
        private void errorSystemLogsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _OpenFormWithPermission(new frmErrorSystemLogs());
        }

        // Opens the doctors screen after validating access permissions.
        private void btnDoctors_Click(object sender, EventArgs e)
        {
            _OpenFormWithPermission(new frmDoctorsScreen());
        }

        // Opens the patients screen if the user has the required permissions.
        private void btnPatients_Click(object sender, EventArgs e)
        {
            _OpenFormWithPermission(new frmPatientsScreen());
        }

        // Opens appointments screen based on user permission validation.
        private void btAppointments_Click(object sender, EventArgs e)
        {
            _OpenFormWithPermission(new frmAppointmentScreen());
        }
    }
}
