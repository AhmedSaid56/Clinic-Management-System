using Clinic_DataAccessLayer.Models;
using Clinic_DataAccessLayer.DataAccess;
using System;
using System.Data;

namespace ClinicBusinessLayer
{
    /// <summary>
    /// Represents a doctor in the system and provides business logic 
    /// for managing doctor-related operations such as adding, updating, 
    /// deleting, and retrieving doctor information.
    /// </summary>
    public class clsDoctor
    {
        /// <summary>
        /// Gets the unique identifier of the doctor.
        /// </summary>
        public int DoctorID { get; private set; }

        /// <summary>
        /// Gets the identifier of the person associated with this doctor.
        /// </summary>
        public int PersonID { get; private set; }

        /// <summary>
        /// Gets or sets the doctor's specialization.
        /// </summary>
        /// <remarks>This field can be null.</remarks>
        public string Specialization { get; set; }

        /// <summary>
        /// Gets the associated <see cref="clsPerson"/> object for this user.
        /// </summary>
        public clsPerson Person
        {
            get
            {
                try
                {
                    return clsPerson.FindPerson(this.PersonID);
                }
                catch (Exception)
                {
                    throw;
                }
            }

        }

        /// <summary>
        /// Initializes a new instance of the <see cref="clsDoctor"/> class 
        /// with the specified person ID and specialization.
        /// </summary>
        /// <param name="personID">The ID of the associated person.</param>
        /// <param name="specialization">The doctor's specialization (can be null).</param>
        public clsDoctor(int personID, string specialization)
        {
            PersonID = personID;
            Specialization = specialization;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="clsDoctor"/> class 
        /// with a specified doctor ID, person ID, and specialization.
        /// </summary>
        /// <param name="doctorID">The unique identifier of the doctor.</param>
        /// <param name="personID">The ID of the associated person.</param>
        /// <param name="specialization">The doctor's specialization (can be null).</param>
        private clsDoctor(int doctorID, int personID, string specialization)
        {
            DoctorID = doctorID;
            PersonID = personID;
            Specialization = specialization;
        }

        /// <summary>
        /// Adds a new doctor to the database.
        /// </summary>
        /// <param name="doctor">The <see cref="clsDoctor"/> object containing doctor details.</param>
        /// <returns>The ID of the newly created doctor record.</returns>
        public static int AddNewDoctor(clsDoctor doctor)
        {
            int newDoctorID = -1;

            clsDoctorModel doctorModel = new clsDoctorModel()
            {
                PersonID = doctor.PersonID,
                Specialization = doctor.Specialization,
            };

            try
            {
                newDoctorID = clsDoctorDataAccess.AddNewDoctor(doctorModel);
                return newDoctorID;
            }
            catch 
            {
                throw;
            }
        }

        /// <summary>
        /// Deletes an existing doctor record from the database.
        /// </summary>
        /// <param name="doctorID">The ID of the doctor to delete.</param>
        /// <returns><c>true</c> if the doctor was successfully deleted; otherwise, <c>false</c>.</returns>
        public static bool DeleteDoctor(int doctorID)
        {
            try
            {
                return clsDoctorDataAccess.DeleteDoctor(doctorID);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Updates an existing doctor's information in the database.
        /// </summary>
        /// <param name="doctor">The <see cref="clsDoctor"/> object containing updated information.</param>
        /// <returns><c>true</c> if the update was successful; otherwise, <c>false</c>.</returns>
        public static bool UpdateDoctor(clsDoctor doctor)
        {
            clsDoctorModel doctorModel = new clsDoctorModel()
            {
                DoctorID = doctor.DoctorID,
                PersonID = doctor.PersonID,
                Specialization = doctor.Specialization,
            };

            try
            {
                return clsDoctorDataAccess.UpdateDoctor(doctorModel);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Finds a doctor by their unique identifier.
        /// </summary>
        /// <param name="doctorID">The ID of the doctor to find.</param>
        /// <returns>
        /// A <see cref="clsDoctor"/> object if found; otherwise, <c>null</c>.
        /// </returns>
        public static clsDoctor FindDoctor(int doctorID)
        {
            clsDoctor doctor = null;

            try
            {
                clsDoctorModel doctorModel = clsDoctorDataAccess.FindDoctor(doctorID);

                if (doctorModel != null)
                    doctor = new clsDoctor(doctorID, doctorModel.PersonID, doctorModel.Specialization);

                return doctor;
            }
            catch
            {
                throw;
            }
        }


        /// <summary>
        /// Finds a doctor by the personID.
        /// </summary>
        /// <param name="personID">The ID of the doctor_Person to find.</param>
        /// <returns>
        /// A <see cref="clsDoctor"/> object if found; otherwise, <c>null</c>.
        /// </returns>
        public static clsDoctor FindDoctorByPersonID(int personID)
        {
            clsDoctor doctor = null;

            try
            {
                clsDoctorModel doctorModel = clsDoctorDataAccess.FindDoctorByPersonID(personID);

                if (doctorModel != null)
                    doctor = new clsDoctor(personID, doctorModel.PersonID, doctorModel.Specialization);

                return doctor;
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Retrieves all doctors from the database.
        /// </summary>
        /// <returns>
        /// A <see cref="DataTable"/> containing all doctor records.
        /// </returns>
        public static DataTable GetAllDoctors()
        {
            try
            {
                return clsDoctorDataAccess.GetAllDoctors();
            }
            catch
            {
                throw;
            }
        }
    }
}
