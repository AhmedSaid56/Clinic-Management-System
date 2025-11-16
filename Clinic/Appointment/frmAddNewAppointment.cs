using Clinic.Doctors;
using Clinic.GlobalClasses;
using Clinic.Patient;
using ClinicBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Clinic.Appointment
{
    public partial class frmAddNewAppointment : Form
    {
        public frmAddNewAppointment()
        {
            InitializeComponent();
        }

        // Formats the DataGridView columns and layout
        private void _FormatPatientsGrid()
        {
            dGVPatients.Columns[0].HeaderText = "Patient ID";
            dGVPatients.Columns[0].Width = 150;

            dGVPatients.Columns[1].HeaderText = "Person ID";
            dGVPatients.Columns[1].Width = 150;

            dGVPatients.Columns[2].HeaderText = "Full Name";
            dGVPatients.Columns[2].Width = 300;

            dGVPatients.Columns[3].HeaderText = "Date Of Birth";
            dGVPatients.Columns[3].Width = 100;

            dGVPatients.Columns[4].HeaderText = "Gender";
            dGVPatients.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            dGVPatients.AllowUserToAddRows = false;
        }

        // Formats the DataGridView columns and layout
        private void _FormatDoctorsGrid()
        {
            dGVDoctors.Columns[0].HeaderText = "Doctor ID";
            dGVDoctors.Columns[0].Width = 150;

            dGVDoctors.Columns[1].HeaderText = "Person ID";
            dGVDoctors.Columns[1].Width = 150;

            dGVDoctors.Columns[2].HeaderText = "Full Name";
            dGVDoctors.Columns[2].Width = 350;

            dGVDoctors.Columns[3].HeaderText = "Specialization";
            dGVDoctors.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            dGVDoctors.AllowUserToAddRows = false;
        }

        private void _LoadPatientsData()
        {
            try
            {
                dGVPatients.DataSource = clsPatient.GetAllPatients();
            }
            catch (Exception ex)
            {
                clsLogger.LogSystemError(nameof(frmAddNewAppointment), nameof(_LoadPatientsData), ex);
            }
        }

        private void _LoadDoctorData()
        {
            try
            {
                dGVDoctors.DataSource = clsDoctor.GetAllDoctors();
            }
            catch (Exception ex)
            {
                clsLogger.LogSystemError(nameof(frmAddNewAppointment), nameof(_LoadDoctorData), ex);
            }
        }

        private void _FormatDateTime()
        {
            dTPDateTime.MinDate = DateTime.Now;
            dTPDateTime.Value = DateTime.Now.AddHours(1);
            lblDateTime.Text = dTPDateTime.Value.ToShortDateString() + "  " + dTPDateTime.Value.ToShortTimeString();
        }

        private void _RefreshAddNewAppointment()
        {
            _LoadPatientsData();
            _LoadDoctorData();
            
            _FormatPatientsGrid();
            _FormatDoctorsGrid();
            _FormatDateTime();
            _HandleSelectedPatient();
            _HandleSelectedDoctor();
        }

        private void _HandleSelectedPatient()
        {
            int patientID = Convert.ToInt32(dGVPatients.CurrentRow.Cells[0].Value);
            lblPatientID.Text = patientID.ToString();
        }

        private void _HandleSelectedDoctor()
        {
            int doctorID = Convert.ToInt32(dGVDoctors.CurrentRow.Cells[0].Value);
            lblDoctorID.Text = doctorID.ToString();
        }

        private void _HandleAddNewAppointment()
        {
            int patientID = Convert.ToInt32(dGVPatients.CurrentRow.Cells[0].Value);
            int doctorID = Convert.ToInt32(dGVDoctors.CurrentRow.Cells[0].Value);
            DateTime dateTime =Convert.ToDateTime(lblDateTime.Text);

            try
            {
                clsPatient patient = clsPatient.FindPatient(patientID);
                clsDoctor doctor = clsDoctor.FindDoctor(doctorID);

                if (patient.PersonID == doctor.PersonID)
                {
                    clsMessage.ShowError("Invalid, the patient and the doctor are the same person!!!!");
                    return;
                }

                int newAppointmentID = clsAppointment.AddNewAppointment(new clsAppointment(patientID, doctorID, dateTime, -1, -1));

                if (newAppointmentID > 0)
                {
                    clsMessage.ShowInfo("Added New Appointment Successfully.");
                    string logDetails = $"Added new Appointment with ID {newAppointmentID} by user with user ID {clsGlobal.currentUser.UserID}.";

                    clsLogger.LogSystemActivity("Add New Appointment", logDetails);

                    this.Close();
                }
                else
                {
                    clsMessage.ShowError("Error while adding new Appointment, please contact support.");
                }

            }
            catch (Exception ex)
            {
                clsLogger.LogSystemError(nameof(frmAddNewAppointment), nameof(_HandleAddNewAppointment), ex);
            }

        }

        private void _HandleAddNewPatient()
        {
            frmAddNewPatient addNewPatient = new frmAddNewPatient();
            addNewPatient.ShowDialog();

            dGVPatients.DataSource = clsPatient.GetAllPatients();

            // Select The new Patient after Added..
            if (dGVPatients.Rows.Count > 0)
            {
                int lastRowIndex = dGVPatients.Rows.Count - 1;

                dGVPatients.ClearSelection();
                dGVPatients.Rows[lastRowIndex].Selected = true;
                dGVPatients.CurrentCell = dGVPatients.Rows[lastRowIndex].Cells[0];
                _HandleSelectedPatient();
            }

        }

        private void _HandleAddNewDoctor()
        {
            frmAddNewDoctor addNewDoctor = new frmAddNewDoctor();
            addNewDoctor.ShowDialog();

            dGVDoctors.DataSource = clsDoctor.GetAllDoctors();

            // Select The new Doctor after Added..
            if (dGVDoctors.Rows.Count > 0)
            {
                int lastRowIndex = dGVDoctors.Rows.Count - 1;

                dGVDoctors.ClearSelection();
                dGVDoctors.Rows[lastRowIndex].Selected = true;
                dGVDoctors.CurrentCell = dGVDoctors.Rows[lastRowIndex].Cells[0];
                _HandleSelectedDoctor();
            }
        }
            
        private void frmAddNewAppointment_Load(object sender, EventArgs e)
        {
            _RefreshAddNewAppointment();
        }

        private void dTPDateTime_ValueChanged(object sender, EventArgs e)
        {
            lblDateTime.Text = dTPDateTime.Value.ToString();
        }

        private void dGVPatients_KeyUp(object sender, KeyEventArgs e)
        {
            _HandleSelectedPatient();
        }

        private void dGVPatients_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            _HandleSelectedPatient();
        }

        private void dGVDoctors_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            _HandleSelectedDoctor();
        }

        private void dGVDoctors_KeyUp(object sender, KeyEventArgs e)
        {
            _HandleSelectedDoctor();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _HandleAddNewAppointment();
        }

        private void btnAddNewPatient_Click(object sender, EventArgs e)
        {
            _HandleAddNewPatient();
        }

        private void btnAddNewDoctor_Click(object sender, EventArgs e)
        {
            _HandleAddNewDoctor();
        }
    }
}
