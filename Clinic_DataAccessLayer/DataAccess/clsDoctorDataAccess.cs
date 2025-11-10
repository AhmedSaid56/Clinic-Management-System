using Clinic_DataAccessLayer.Models;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Clinic_DataAccessLayer.DataAccess
{
    /// <summary>
    /// Provides data access methods for managing doctor in the database.
    /// </summary>
    public class clsDoctorDataAccess
    {
        /// <summary>
        /// Inserts a new doctor into the database and returns the generated DoctorID.
        /// </summary>
        /// <param name="doctorModel">The doctor data to insert.</param>
        /// <returns>The newly created doctor's ID if insertion succeeds; otherwise, -1.</returns>
        /// <exception cref="Exception">Thrown if a database error occurs.</exception>
        public static int AddNewDoctor(clsDoctorModel doctorModel)
        {
            int newdoctorID = -1;

            string query = @"INSERT INTO Doctors (PersonID, Specialization) 
                             VALUES (@PersonID, @Specialization);
                             SELECT SCOPE_IDENTITY();";

            using (SqlConnection sqlConnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.Add("@PersonID", SqlDbType.Int).Value = doctorModel.PersonID;
                sqlCommand.Parameters.Add("@Specialization", SqlDbType.NVarChar, 100).Value =
                    doctorModel.Specialization != null ? doctorModel.Specialization : (object)DBNull.Value;

                try
                {
                    sqlConnection.Open();

                    object result = sqlCommand.ExecuteScalar();

                    if (result != null)
                        newdoctorID = Convert.ToInt32(result);

                    return newdoctorID;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error adding a new doctor.", ex);
                }
            }
        }

        /// <summary>
        /// Deletes a doctor from the database using the specified DoctorID.
        /// </summary>
        /// <param name="doctorID">The ID of the doctor to delete.</param>
        /// <returns>true if deleted successfully; otherwise, false.</returns>
        /// <exception cref="Exception">Thrown if a database error occurs.</exception>
        public static bool DeleteDoctor(int doctorID)
        {
            bool isAffected = false;

            string query = @"DELETE FROM Doctors WHERE DoctorID = @DoctorID";

            using (SqlConnection sqlConnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.Add("@DoctorID", SqlDbType.Int).Value = doctorID;

                try
                {
                    sqlConnection.Open();
                    isAffected = sqlCommand.ExecuteNonQuery() > 0;
                    return isAffected;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error deleting a doctor.", ex);
                }
            }
        }

        /// <summary>
        /// Updates an existing doctor's data in the database.
        /// </summary>
        /// <param name="doctorModel">The updated doctor data to save.</param>
        /// <returns>true if updated successfully; otherwise, false.</returns>
        /// <exception cref="Exception">Thrown if a database error occurs.</exception>
        public static bool UpdateDoctor(clsDoctorModel doctorModel)
        {
            bool isAffected = false;

            string query = @"UPDATE Doctors 
                             SET Specialization = @Specialization
                             WHERE DoctorID = @DoctorID";

            using (SqlConnection sqlConnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.Add("@DoctorID", SqlDbType.Int).Value = doctorModel.DoctorID;
                sqlCommand.Parameters.Add("@Specialization", SqlDbType.NVarChar, 100).Value =
                    doctorModel.Specialization != null ? doctorModel.Specialization : (object)DBNull.Value;

                try
                {
                    sqlConnection.Open();
                    isAffected = sqlCommand.ExecuteNonQuery() > 0;
                    return isAffected;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error updating a doctor.", ex);
                }
            }
        }

        /// <summary>
        /// Finds a doctor in the database using the specified DoctorID.
        /// </summary>
        /// <param name="doctorID">The ID of the doctor to find.</param>
        /// <returns>
        /// The doctor's data as a <see cref="clsDoctorModel"/> if found successfully; otherwise, null.
        /// </returns>
        /// <exception cref="Exception">Thrown if a database error occurs.</exception>
        public static clsDoctorModel FindDoctor(int doctorID)
        {
            clsDoctorModel doctorModel = null;

            string query = @"SELECT DoctorID, PersonID, Specialization 
                             FROM Doctors 
                             WHERE DoctorID = @DoctorID";

            using (SqlConnection sqlConnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.Add("@DoctorID", SqlDbType.Int).Value = doctorID;

                try
                {
                    sqlConnection.Open();

                    using (SqlDataReader reader = sqlCommand.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            doctorModel = new clsDoctorModel()
                            {
                                DoctorID = doctorID,
                                PersonID = Convert.ToInt32(reader["PersonID"]),
                                Specialization = Convert.ToString(reader["Specialization"])
                            };
                        }

                        return doctorModel;
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error finding a doctor.", ex);
                }
            }
        }

        /// <summary>
        /// Finds a doctor in the database using the personID.
        /// </summary>
        /// <param name="personID">The ID of the person to find.</param>
        /// <returns>
        /// The doctor's data as a <see cref="clsDoctorModel"/> if found successfully; otherwise, null.
        /// </returns>
        /// <exception cref="Exception">Thrown if a database error occurs.</exception>
        public static clsDoctorModel FindDoctorByPersonID(int personID)
        {
            clsDoctorModel doctorModel = null;

            string query = @"SELECT DoctorID, PersonID, Specialization 
                             FROM Doctors 
                             WHERE PersonID = @PersonID";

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
                            doctorModel = new clsDoctorModel()
                            {
                                DoctorID = Convert.ToInt32(reader["DoctorID"]),
                                PersonID = Convert.ToInt32(reader["PersonID"]),
                                Specialization = Convert.ToString(reader["Specialization"])
                            };
                        }

                        return doctorModel;
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error finding a doctor.", ex);
                }
            }
        }

        /// <summary>
        /// Retrieves all doctors from the database.
        /// </summary>
        /// <returns>
        /// A <see cref="DataTable"/> containing all doctors if found; otherwise, an empty table.
        /// </returns>
        /// <exception cref="Exception">Thrown if a database error occurs.</exception>
        public static DataTable GetAllDoctors()
        {
            DataTable dtAllDoctors = new DataTable();

            string query = @"SELECT
                            Doctors.DoctorID,
                            Doctors.PersonID,
                            (Persons.FirstName + ' ' + Persons.SecondName + ' ' + 
                         ISNULL(Persons.ThirdName, '') + ' ' + Persons.LastName) AS FullName,
                         Doctors.Specialization
                         FROM Doctors
                         INNER JOIN Persons ON Doctors.PersonID = Persons.PersonID;";

            using (SqlConnection sqlConnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                try
                {
                    sqlConnection.Open();

                    using (SqlDataReader reader = sqlCommand.ExecuteReader())
                        dtAllDoctors.Load(reader);

                    return dtAllDoctors;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error getting all doctors.", ex);
                }
            }
        }
    }
}
