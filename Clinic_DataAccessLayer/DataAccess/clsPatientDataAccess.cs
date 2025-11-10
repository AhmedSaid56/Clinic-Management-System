using Clinic_DataAccessLayer.Models;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Clinic_DataAccessLayer.DataAccess
{
    /// <summary>
    /// Provides data access methods for managing patients in the database.
    /// </summary>
    public class clsPatientDataAccess
    {
        /// <summary>
        /// Adds a new patient to the database.
        /// </summary>
        /// <param name="patientModel">The patient model containing data to be added.</param>
        /// <returns>The ID of the newly created patient; -1 if insertion fails.</returns>
        /// <exception cref="Exception">Thrown if a database error occurs while adding the patient.</exception>
        public static int AddNewPatient(clsPatientModel patientModel)
        {
            int newPatientID = -1;

            string query = @"Insert into Patients (PersonID) 
                    Values (@PersonID) 
                    SELECT SCOPE_IDENTITY();";

            using (SqlConnection sqlConnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.Add("@PersonID", SqlDbType.Int).Value = patientModel.PersonID;

                try
                {
                    sqlConnection.Open();
                    object result = sqlCommand.ExecuteScalar();

                    if (result != null)
                        newPatientID = Convert.ToInt32(result);

                    return newPatientID;
                }
                catch (Exception ex)
                {
                    throw new clsDataAccessException($"Error in {nameof(clsPatientDataAccess)}.{nameof(AddNewPatient)}", ex);
                }
            }
        }

        /// <summary>
        /// Deletes a patient from the database by their ID.
        /// </summary>
        /// <param name="patientID">The unique identifier of the patient to delete.</param>
        /// <returns><c>true</c> if the patient was successfully deleted; otherwise, <c>false</c>.</returns>
        /// <exception cref="Exception">Thrown if a database error occurs while deleting the patient.</exception>
        public static bool DeletePatient(int patientID)
        {
            bool isAffected = false;

            string query = "Delete From Patients Where PatientID = @PatientID";

            using (SqlConnection sqlConnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.Add("@PatientID", SqlDbType.Int).Value = patientID;

                try
                {
                    sqlConnection.Open();
                    isAffected = sqlCommand.ExecuteNonQuery() > 0;
                    return isAffected;
                }
                catch (Exception ex)
                {
                    throw new clsDataAccessException($"Error in {nameof(clsPatientDataAccess)}.{nameof(DeletePatient)}", ex);
                }
            }
        }

        /// <summary>
        /// Finds a patient in the database by their ID.
        /// </summary>
        /// <param name="patientID">The unique identifier of the patient to find.</param>
        /// <returns>
        /// A <see cref="clsPatientModel"/> instance if found; otherwise, <c>null</c>.
        /// </returns>
        /// <exception cref="Exception">Thrown if a database error occurs while retrieving the patient.</exception>
        public static clsPatientModel FindPatient(int patientID)
        {
            clsPatientModel patientModel = null;

            string query = @"Select PatientID, PersonID From Patients Where PatientID = @PatientID";

            using (SqlConnection sqlConnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.Add("@PatientID", SqlDbType.Int).Value = patientID;

                try
                {
                    sqlConnection.Open();
                    using (SqlDataReader reader = sqlCommand.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            patientModel = new clsPatientModel()
                            {
                                PatientID = Convert.ToInt32(reader["PatientID"]),
                                PersonID = Convert.ToInt32(reader["PersonID"]),
                            };
                        }

                        return patientModel;
                    }
                }
                catch (Exception ex)
                {
                    throw new clsDataAccessException($"Error in {nameof(clsPatientDataAccess)}.{nameof(FindPatient)}", ex);
                }
            }
        }

        /// <summary>
        /// Finds a patient in the database by PersonID.
        /// </summary>
        /// <param name="personID">The unique identifier of the personID to find.</param>
        /// <returns>
        /// A <see cref="clsPatientModel"/> instance if found; otherwise, <c>null</c>.
        /// </returns>
        /// <exception cref="Exception">Thrown if a database error occurs while retrieving the patient.</exception>
        public static clsPatientModel FindPatientByPersonID(int personID)
        {
            clsPatientModel patientModel = null;

            string query = @"Select PatientID, PersonID From Patients Where PersonID = @PersonID";

            using (SqlConnection sqlConnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.Add("@PersonID", SqlDbType.Int).Value = personID;

                try
                {
                    sqlConnection.Open();
                    using (SqlDataReader reader = sqlCommand.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            patientModel = new clsPatientModel()
                            {
                                PatientID = Convert.ToInt32(reader["PatientID"]),
                                PersonID = Convert.ToInt32(reader["PersonID"]),
                            };
                        }

                        return patientModel;
                    }
                }
                catch (Exception ex)
                {
                    throw new clsDataAccessException($"Error in {nameof(clsPatientDataAccess)}.{nameof(FindPatient)}", ex);
                }
            }
        }

        /// <summary>
        /// Retrieves all patients from the database.
        /// </summary>
        /// <returns>
        /// A <see cref="DataTable"/> containing all patients if any exist;
        /// otherwise, an empty <see cref="DataTable"/>.
        /// </returns>
        /// <exception cref="Exception">Thrown if a database error occurs while retrieving patients.</exception>
        public static DataTable GetAllPatients()
        {
            DataTable dtAllPatients = new DataTable();

            string query = @"Select 
                            Patients.PatientID,
                            Patients.PersonID,
                            (Persons.FirstName + ' ' + Persons.SecondName + ' ' + 
                            ISNULL(Persons.ThirdName, '') + ' ' + Persons.LastName) AS FullName,
							Persons.DateOfBirth,
							Persons.Gender
                    FROM  Patients
                    INNER JOIN Persons ON Patients.PersonID = Persons.PersonID;";


            using (SqlConnection sqlConnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                try
                {
                    sqlConnection.Open();
                    using (SqlDataReader reader = sqlCommand.ExecuteReader())
                        dtAllPatients.Load(reader);

                    return dtAllPatients;
                }
                catch (Exception ex)
                {
                    throw new clsDataAccessException($"Error in {nameof(clsPatientDataAccess)}.{nameof(GetAllPatients)}", ex);
                }
            }
        }
    }
}
