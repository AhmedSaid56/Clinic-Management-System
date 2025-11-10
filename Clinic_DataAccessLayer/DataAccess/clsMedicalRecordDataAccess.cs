using Clinic_DataAccessLayer.Models;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Clinic_DataAccessLayer.DataAccess
{
    /// <summary>
    /// Provides data access methods for managing medicalRecord in the database.
    /// </summary>
    public class clsMedicalRecordDataAccess
    {
        /// <summary>
        /// Adds a new medical record to the database.
        /// </summary>
        /// <param name="medicalRecordModel">The medical record model containing data to be added.</param>
        /// <returns>The ID of the newly created medical record; -1 if insertion fails.</returns>
        /// <exception cref="Exception">Thrown if a database error occurs while adding the record.</exception>
        public static int AddNewMedicalRecord(clsMedicalRecordModel medicalRecordModel)
        {
            int medicalRecordID = -1;

            string query = @"INSERT INTO MedicalRecords 
                            (PrescriptionID, VisitDescription, Diagnosis, AdditionalNotes)
                            VALUES (@PrescriptionID, @VisitDescription, @Diagnosis, @AdditionalNotes);
                            SELECT SCOPE_IDENTITY();";

            using (SqlConnection sqlconnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlcommand = new SqlCommand(query, sqlconnection))
            {
                sqlcommand.Parameters.Add("@PrescriptionID", SqlDbType.Int).Value = medicalRecordModel.PrescriptionID;
                sqlcommand.Parameters.Add("@VisitDescription", SqlDbType.NVarChar, 500).Value =
                    (object)medicalRecordModel.VisitDescription ?? DBNull.Value;
                sqlcommand.Parameters.Add("@Diagnosis", SqlDbType.NVarChar, 500).Value =
                    (object)medicalRecordModel.Diagnosis ?? DBNull.Value;
                sqlcommand.Parameters.Add("@AdditionalNotes", SqlDbType.NVarChar, 500).Value =
                    (object)medicalRecordModel.AdditionalNotes ?? DBNull.Value;

                try
                {
                    sqlconnection.Open();
                    object result = sqlcommand.ExecuteScalar();

                    if (result != null)
                        medicalRecordID = Convert.ToInt32(Convert.ToDecimal(result));

                    return medicalRecordID;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error adding a new MedicalRecord.", ex);
                }
            }
        }

        /// <summary>
        /// Deletes a medical record from the database by its ID.
        /// </summary>
        /// <param name="medicalRecordID">The unique identifier of the medical record to delete.</param>
        /// <returns><c>true</c> if the record was successfully deleted; otherwise, <c>false</c>.</returns>
        /// <exception cref="Exception">Thrown if a database error occurs while deleting the record.</exception>
        public static bool DeleteMedicalRecord(int medicalRecordID)
        {
            bool isAffected = false;

            string query = "DELETE FROM MedicalRecords WHERE MedicalRecordID = @MedicalRecordID";

            using (SqlConnection sqlconnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlcommand = new SqlCommand(query, sqlconnection))
            {
                sqlcommand.Parameters.Add("@MedicalRecordID", SqlDbType.Int).Value = medicalRecordID;

                try
                {
                    sqlconnection.Open();
                    isAffected = sqlcommand.ExecuteNonQuery() > 0;
                    return isAffected;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error deleting the MedicalRecord.", ex);
                }
            }
        }

        /// <summary>
        /// Updates an existing medical record in the database.
        /// </summary>
        /// <param name="medicalRecordModel">The updated medical record data to be saved.</param>
        /// <returns><c>true</c> if the update was successful; otherwise, <c>false</c>.</returns>
        /// <exception cref="Exception">Thrown if a database error occurs while updating the record.</exception>
        public static bool UpdateMedicalRecord(clsMedicalRecordModel medicalRecordModel)
        {
            bool isAffected = false;

            string query = @"UPDATE MedicalRecords 
                             SET PrescriptionID = @PrescriptionID,
                                 VisitDescription = @VisitDescription,
                                 Diagnosis = @Diagnosis,
                                 AdditionalNotes = @AdditionalNotes
                             WHERE MedicalRecordID = @MedicalRecordID";

            using (SqlConnection sqlconnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlcommand = new SqlCommand(query, sqlconnection))
            {
                sqlcommand.Parameters.Add("@MedicalRecordID", SqlDbType.Int).Value = medicalRecordModel.MedicalRecordID;
                sqlcommand.Parameters.Add("@PrescriptionID", SqlDbType.Int).Value = medicalRecordModel.PrescriptionID;
                sqlcommand.Parameters.Add("@VisitDescription", SqlDbType.NVarChar, 500).Value =
                    (object)medicalRecordModel.VisitDescription ?? DBNull.Value;
                sqlcommand.Parameters.Add("@Diagnosis", SqlDbType.NVarChar, 500).Value =
                    (object)medicalRecordModel.Diagnosis ?? DBNull.Value;
                sqlcommand.Parameters.Add("@AdditionalNotes", SqlDbType.NVarChar, 500).Value =
                    (object)medicalRecordModel.AdditionalNotes ?? DBNull.Value;

                try
                {
                    sqlconnection.Open();
                    isAffected = sqlcommand.ExecuteNonQuery() > 0;
                    return isAffected;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error updating the MedicalRecord.", ex);
                }
            }
        }

        /// <summary>
        /// Finds a specific medical record by its ID.
        /// </summary>
        /// <param name="medicalRecordID">The unique identifier of the medical record to find.</param>
        /// <returns>
        /// A <see cref="clsMedicalRecordModel"/> instance if found; otherwise, <c>null</c>.
        /// </returns>
        /// <exception cref="Exception">Thrown if a database error occurs while retrieving the record.</exception>
        public static clsMedicalRecordModel FindMedicalRecord(int medicalRecordID)
        {
            clsMedicalRecordModel medicalRecord = null;

            string query = @"SELECT MedicalRecordID, PrescriptionID, VisitDescription, Diagnosis, AdditionalNotes
                    FROM MedicalRecords WHERE MedicalRecordID = @MedicalRecordID";

            using (SqlConnection sqlconnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlcommand = new SqlCommand(query, sqlconnection))
            {
                sqlcommand.Parameters.Add("@MedicalRecordID", SqlDbType.Int).Value = medicalRecordID;

                try
                {
                    sqlconnection.Open();
                    using (SqlDataReader reader = sqlcommand.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            medicalRecord = new clsMedicalRecordModel
                            {
                                MedicalRecordID = medicalRecordID,
                                PrescriptionID = Convert.ToInt32(reader["PrescriptionID"]),
                                VisitDescription = reader["VisitDescription"] != DBNull.Value ? Convert.ToString(reader["VisitDescription"]) : null,
                                Diagnosis = reader["Diagnosis"] != DBNull.Value ? Convert.ToString(reader["Diagnosis"]) : null,
                                AdditionalNotes = reader["AdditionalNotes"] != DBNull.Value ? Convert.ToString(reader["AdditionalNotes"]) : null
                            };
                        }
                        return medicalRecord;
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error finding a MedicalRecord.", ex);
                }
            }
        }

        /// <summary>
        /// Retrieves all medical records from the database.
        /// </summary>
        /// <returns>
        /// A <see cref="DataTable"/> containing all medical records if any exist;
        /// otherwise, an empty <see cref="DataTable"/>.
        /// </returns>
        /// <exception cref="Exception">Thrown if a database error occurs while retrieving the records.</exception>
        public static DataTable GetAllMedicalRecords()
        {
            DataTable dtAllMedicalRecord = new DataTable();

            string query = "SELECT MedicalRecordID, PrescriptionID, VisitDescription, Diagnosis, AdditionalNotes FROM MedicalRecords";

            using (SqlConnection sqlconnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlcommand = new SqlCommand(query, sqlconnection))
            {
                try
                {
                    sqlconnection.Open();

                    using (SqlDataReader reader = sqlcommand.ExecuteReader())
                        dtAllMedicalRecord.Load(reader);

                    return dtAllMedicalRecord;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error getting all MedicalRecords.", ex);
                }
            }
        }

    }
}
