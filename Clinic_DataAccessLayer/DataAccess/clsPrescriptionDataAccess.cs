using Clinic_DataAccessLayer.Models;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Clinic_DataAccessLayer.DataAccess
{
    /// <summary>
    /// Provides data access methods for managing prescription in the database.
    /// </summary>
    public class clsPrescriptionDataAccess
    {
        /// <summary>
        /// Adds a new prescription to the database.
        /// </summary>
        /// <param name="prescriptionModel">The prescription data to add.</param>
        /// <returns>The generated PrescriptionID.</returns>
        /// <exception cref="Exception">Thrown if a database error occurs.</exception>
        public static int AddNewPrescription(clsPrescriptionModel prescriptionModel)
        {
            int newPrescriptionID = -1;

            string query = @"
                INSERT INTO Prescriptions 
                (MedicationName, Dosage, Frequency, StartDate, EndDate, SpecialInstructions)
                VALUES (@MedicationName, @Dosage, @Frequency, @StartDate, @EndDate, @SpecialInstructions)
                SELECT SCOPE_IDENTITY();
            ";

            using (SqlConnection sqlConnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.Add("@MedicationName", SqlDbType.NVarChar).Value = prescriptionModel.MedicationName;
                sqlCommand.Parameters.Add("@Dosage", SqlDbType.NVarChar).Value = prescriptionModel.Dosage;
                sqlCommand.Parameters.Add("@Frequency", SqlDbType.NVarChar).Value = prescriptionModel.Frequency;
                sqlCommand.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = prescriptionModel.StartDate;
                sqlCommand.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = prescriptionModel.EndDate;
                sqlCommand.Parameters.Add("@SpecialInstructions", SqlDbType.NVarChar, -1).Value =
                    prescriptionModel.SpecialInstructions != string.Empty ? prescriptionModel.SpecialInstructions : (object)DBNull.Value;

                try
                {
                    sqlConnection.Open();
                    object result = sqlCommand.ExecuteScalar();

                    if (result != null)
                        newPrescriptionID = Convert.ToInt32(result);

                    return newPrescriptionID;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error adding a new Prescription: ", ex);
                }
            }
        }

        /// <summary>
        /// Deletes a prescription from the database using the specified PrescriptionID.
        /// </summary>
        /// <param name="prescriptionID">The ID of the prescription to delete.</param>
        /// <returns>true if deleted; otherwise, false.</returns>
        /// <exception cref="Exception">Thrown if a database error occurs.</exception>
        public static bool DeletePrescription(int prescriptionID)
        {
            bool isAffected = false;

            string query = @"DELETE FROM Prescriptions WHERE PrescriptionID = @PrescriptionID";

            using (SqlConnection sqlConnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.Add("@PrescriptionID", SqlDbType.Int).Value = prescriptionID;

                try
                {
                    sqlConnection.Open();
                    isAffected = sqlCommand.ExecuteNonQuery() > 0;
                    return isAffected;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error deleting a Prescription: ", ex);
                }
            }
        }

        /// <summary>
        /// Updates an existing prescription in the database.
        /// </summary>
        /// <param name="prescriptionModel">The updated prescription data.</param>
        /// <returns>true if updated successfully; otherwise, false.</returns>
        /// <exception cref="Exception">Thrown if a database error occurs.</exception>
        public static bool UpdatePrescription(clsPrescriptionModel prescriptionModel)
        {
            bool isAffected = false;

            string query = @"
                UPDATE Prescriptions
                SET MedicationName = @MedicationName,
                    Dosage = @Dosage,
                    Frequency = @Frequency,
                    StartDate = @StartDate,
                    EndDate = @EndDate,
                    SpecialInstructions = @SpecialInstructions
                WHERE PrescriptionID = @PrescriptionID
            ";

            using (SqlConnection sqlConnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.Add("@PrescriptionID", SqlDbType.Int).Value = prescriptionModel.PrescriptionID;
                sqlCommand.Parameters.Add("@MedicationName", SqlDbType.NVarChar).Value = prescriptionModel.MedicationName;
                sqlCommand.Parameters.Add("@Dosage", SqlDbType.NVarChar).Value = prescriptionModel.Dosage;
                sqlCommand.Parameters.Add("@Frequency", SqlDbType.NVarChar).Value = prescriptionModel.Frequency;
                sqlCommand.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = prescriptionModel.StartDate;
                sqlCommand.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = prescriptionModel.EndDate;
                sqlCommand.Parameters.Add("@SpecialInstructions", SqlDbType.NVarChar, -1).Value =
                    prescriptionModel.SpecialInstructions != string.Empty ? prescriptionModel.SpecialInstructions : (object)DBNull.Value;

                try
                {
                    sqlConnection.Open();
                    isAffected = sqlCommand.ExecuteNonQuery() > 0;
                    return isAffected;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error updating a Prescription: ", ex);
                }
            }
        }

        /// <summary>
        /// Finds a prescription in the database by its ID.
        /// </summary>
        /// <param name="prescriptionID">The ID of the prescription to find.</param>
        /// <returns>The prescription model if found; otherwise, null.</returns>
        /// <exception cref="Exception">Thrown if a database error occurs.</exception>
        public static clsPrescriptionModel FindPrescription(int prescriptionID)
        {
            clsPrescriptionModel prescriptionModel = null;

            string query = @"SELECT PrescriptionID, MedicationName, Dosage, Frequency, StartDate, EndDate, SpecialInstructions 
                 FROM Prescriptions WHERE PrescriptionID = @PrescriptionID";

            using (SqlConnection sqlConnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.Add("@PrescriptionID", SqlDbType.Int).Value = prescriptionID;

                try
                {
                    sqlConnection.Open();
                    using (SqlDataReader reader = sqlCommand.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            prescriptionModel = new clsPrescriptionModel()
                            {
                                PrescriptionID = Convert.ToInt32(reader["PrescriptionID"]),
                                MedicationName = Convert.ToString(reader["MedicationName"]),
                                Dosage = Convert.ToString(reader["Dosage"]),
                                Frequency = Convert.ToString(reader["Frequency"]),
                                StartDate = Convert.ToDateTime(reader["StartDate"]),
                                EndDate = Convert.ToDateTime(reader["EndDate"]),
                                SpecialInstructions = reader["SpecialInstructions"]
                                    != DBNull.Value ? Convert.ToString(reader["SpecialInstructions"]) : string.Empty
                            };
                        }

                        return prescriptionModel;
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error finding a Prescription: ", ex);
                }
            }
        }

        /// <summary>
        /// Gets all prescriptions from the database.
        /// </summary>
        /// <returns>All prescriptions in a DataTable if any exist; otherwise, an empty DataTable.</returns>
        /// <exception cref="Exception">Thrown if a database error occurs.</exception>
        public static DataTable GetAllPrescriptions()
        {
            DataTable dtAllPrescriptions = new DataTable();

            string query = @"SELECT PrescriptionID, MedicationName, Dosage, Frequency, StartDate, EndDate, SpecialInstructions 
                 FROM Prescriptions";

            using (SqlConnection sqlConnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                try
                {
                    sqlConnection.Open();
                    using (SqlDataReader reader = sqlCommand.ExecuteReader())
                        dtAllPrescriptions.Load(reader);

                    return dtAllPrescriptions;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error getting all Prescriptions: ", ex);
                }
            }
        }

    }
}
