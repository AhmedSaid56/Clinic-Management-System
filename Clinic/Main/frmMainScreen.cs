using Clinic.GlobalClasses;
using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using ClinicBusinessLayer;
using Clinic.Persons;
using Clinic.Users;
using System.Net.Sockets;
using Clinic.SystemLogs;
using Clinic.Doctors;
using Clinic.Patient;
using Clinic.Appointment;

namespace Clinic.Main
{
    public partial class frmMainScreen : Form
    {
        public frmMainScreen()
        {
            InitializeComponent();
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            cmsSettings.Show(btnSettings, new Point(0, btnSettings.Height));
        }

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

        private void btnPersons_Click(object sender, EventArgs e)
        {
            frmPersonsScreen personsScreen = new frmPersonsScreen();
            personsScreen.ShowDialog();
            MainScreen_Load(null, null);
        }

        private void logOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void currentUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowUserInfo currentUserInfo = new frmShowUserInfo(clsGlobal.currentUser);
            currentUserInfo.ShowDialog();
        }

        private void changePasswordToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmChangePassword changePassword = new frmChangePassword(clsGlobal.currentUser);
            changePassword.ShowDialog();
        }

        private void updateCToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUsersScreen usersScreen = new frmUsersScreen();
            usersScreen.ShowDialog();
        }

        private void ActivitySystemLogsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmActivitySystemLogs activitySystemLogs = new frmActivitySystemLogs();
            activitySystemLogs.ShowDialog();
        }

        private void errorSystemLogsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmErrorSystemLogs errorSystemLogs = new frmErrorSystemLogs();  
            errorSystemLogs.ShowDialog();
        }

        private void btnDoctors_Click(object sender, EventArgs e)
        {
            frmDoctorsScreen frmDoctors = new frmDoctorsScreen();
            frmDoctors.ShowDialog();
        }

        private void btnPatients_Click(object sender, EventArgs e)
        {
            frmPatientsScreen patientsScreen = new frmPatientsScreen();
            patientsScreen.ShowDialog();
        }

        private void btAppointments_Click(object sender, EventArgs e)
        {
            frmAppointmentScreen frmAppointment = new frmAppointmentScreen();
            frmAppointment.ShowDialog();
        }
    }
}
