using ClinicBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Clinic.Appointment
{
    public partial class frmAppointmentShowInfo : Form
    {

        clsAppointment currentAppointment = null;

        public frmAppointmentShowInfo(clsAppointment appointment)
        {
            InitializeComponent();
            currentAppointment = appointment;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmAppointmentShowInfo_Load(object sender, EventArgs e)
        {
            ctrlAppointmentCard1.LoadAppointmentInfo(currentAppointment);
        }
    }
}
