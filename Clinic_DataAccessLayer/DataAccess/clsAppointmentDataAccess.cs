using Clinic_DataAccessLayer.Models;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Clinic_DataAccessLayer.DataAccess
{
    /// <summary>
    /// Provides data access methods for managing appointment in the database.
    /// </summary>
    public class clsAppointmentDataAccess
    {
        /// <summary>
        /// Inserts a new appointment into the database and returns the newly generated AppointmentID.
        /// </summary>
        /// <param name="appointmentModel">The appointment data to insert.</param>
        /// <returns>
        /// The newly created appointment's ID (as an integer) if insertion succeeds; otherwise, -1.
        /// </returns>
        /// <exception cref="Exception">Thrown if a database error occurs while inserting the appointment.</exception>
        public static int AddNewAppointment(clsAppointmentModel appointmentModel)
        {
            int newAppointmentID = -1;

            string query = @"
                INSERT INTO Appointments
                (PatientID, DoctorID, AppointmentDateTime, StatusID, MedicalRecordID, PaymentID)
                VALUES (@PatientID, @DoctorID, @AppointmentDateTime, @StatusID, @MedicalRecordID, @PaymentID);
                SELECT SCOPE_IDENTITY();";

            using (SqlConnection sqlConnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.Add("@PatientID", SqlDbType.Int).Value = appointmentModel.PatientID;
                sqlCommand.Parameters.Add("@DoctorID", SqlDbType.Int).Value = appointmentModel.DoctorID;
                sqlCommand.Parameters.Add("@AppointmentDateTime", SqlDbType.DateTime).Value = appointmentModel.AppointmentDateTime;
                sqlCommand.Parameters.Add("@StatusID", SqlDbType.Int).Value = (int)appointmentModel.Status;
                sqlCommand.Parameters.Add("@MedicalRecordID", SqlDbType.Int).Value =
                    appointmentModel.MedicalRecordID != -1 ? appointmentModel.MedicalRecordID : (object)DBNull.Value;
                sqlCommand.Parameters.Add("@PaymentID", SqlDbType.Int).Value =
                    appointmentModel.PaymentID != -1 ? appointmentModel.PaymentID : (object)DBNull.Value;

                try
                {
                    sqlConnection.Open();
                    object result = sqlCommand.ExecuteScalar();

                    if (result != null)
                        newAppointmentID = Convert.ToInt32(Convert.ToDecimal(result));

                    return newAppointmentID;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error adding new appointment.", ex);
                }
            }
        }

        /// <summary>
        /// Deletes an appointment record from the database using the specified AppointmentID.
        /// </summary>
        /// <param name="appointmentID">The ID of the appointment to delete.</param>
        /// <returns>true if the record was deleted successfully; otherwise, false.</returns>
        /// <exception cref="Exception">Thrown if a database error occurs while deleting the appointment.</exception>
        public static bool DeleteAppointment(int appointmentID)
        {
            bool isAffected = false;

            string query = "DELETE FROM Appointments WHERE AppointmentID = @AppointmentID";

            using (SqlConnection sqlConnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.Add("@AppointmentID", SqlDbType.Int).Value = appointmentID;

                try
                {
                    sqlConnection.Open();
                    isAffected = sqlCommand.ExecuteNonQuery() > 0;
                    return isAffected;
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error deleting appointment with ID {appointmentID}.", ex);
                }
            }
        }

        /// <summary>
        /// Updates an existing appointment record in the database.
        /// </summary>
        /// <param name="appointmentModel">The updated appointment data to save.</param>
        /// <returns>true if the record was updated successfully; otherwise, false.</returns>
        /// <exception cref="Exception">Thrown if a database error occurs while updating the appointment.</exception>
        public static bool UpdateAppointment(clsAppointmentModel appointmentModel)
        {
            bool isAffected = false;

            string query = @"
                UPDATE Appointments 
                SET
                    PatientID = @PatientID,
                    DoctorID = @DoctorID,
                    AppointmentDateTime = @AppointmentDateTime,
                    StatusID = @StatusID,
                    MedicalRecordID = @MedicalRecordID,
                    PaymentID = @PaymentID
                WHERE AppointmentID = @AppointmentID";

            using (SqlConnection sqlConnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.Add("@PatientID", SqlDbType.Int).Value = appointmentModel.PatientID;
                sqlCommand.Parameters.Add("@DoctorID", SqlDbType.Int).Value = appointmentModel.DoctorID;
                sqlCommand.Parameters.Add("@AppointmentDateTime", SqlDbType.DateTime).Value = appointmentModel.AppointmentDateTime;
                sqlCommand.Parameters.Add("@StatusID", SqlDbType.Int).Value = (int)appointmentModel.Status;
                sqlCommand.Parameters.Add("@MedicalRecordID", SqlDbType.Int).Value =
                    appointmentModel.MedicalRecordID != -1 ? appointmentModel.MedicalRecordID : (object)DBNull.Value;
                sqlCommand.Parameters.Add("@PaymentID", SqlDbType.Int).Value =
                    appointmentModel.PaymentID != -1 ? appointmentModel.PaymentID : (object)DBNull.Value;
                sqlCommand.Parameters.Add("@AppointmentID", SqlDbType.Int).Value = appointmentModel.AppointmentID;

                try
                {
                    sqlConnection.Open();
                    isAffected = sqlCommand.ExecuteNonQuery() > 0;
                    return isAffected;
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error updating appointment with ID {appointmentModel.AppointmentID}.", ex);
                }
            }
        }

        /// <summary>
        /// Retrieves an appointment record from the database using the specified AppointmentID.
        /// </summary>
        /// <param name="appointmentID">The ID of the appointment to find.</param>
        /// <returns>The appointment's data (as an AppointmentModel) if found successfully; otherwise, null.</returns>
        /// <exception cref="Exception">Thrown if a database error occurs while retrieving the appointment.</exception>
        public static clsAppointmentModel FindAppointment(int appointmentID)
        {
            clsAppointmentModel appointmentModel = null;

            string query = @"
                SELECT AppointmentID, PatientID, DoctorID,
                       AppointmentDateTime, StatusID, MedicalRecordID, PaymentID
                FROM Appointments
                WHERE AppointmentID = @AppointmentID;";

            using (SqlConnection sqlConnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.Add("@AppointmentID", SqlDbType.Int).Value = appointmentID;

                try
                {
                    sqlConnection.Open();
                    using (SqlDataReader reader = sqlCommand.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            appointmentModel = new clsAppointmentModel
                            {
                                AppointmentID = appointmentID,
                                PatientID = Convert.ToInt32(reader["PatientID"]),
                                DoctorID = Convert.ToInt32(reader["DoctorID"]),
                                AppointmentDateTime = Convert.ToDateTime(reader["AppointmentDateTime"]),
                                Status = (AppointmentStatus)Convert.ToInt32(reader["StatusID"]),
                                MedicalRecordID = reader["MedicalRecordID"] != DBNull.Value ? Convert.ToInt32(reader["MedicalRecordID"]) : -1,
                                PaymentID = reader["PaymentID"] != DBNull.Value ? Convert.ToInt32(reader["PaymentID"]) : -1
                            };
                        }

                        return appointmentModel;
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error finding appointment with ID {appointmentID}.", ex);
                }
            }
        }

        /// <summary>
        /// Retrieves all appointment records from the database.
        /// </summary>
        /// <returns>
        /// A DataTable containing all appointment records if any exist in the database; otherwise, an empty DataTable.
        /// </returns>
        /// <exception cref="Exception">Thrown if a database error occurs while retrieving appointments.</exception>
        public static DataTable GetAllAppointments()
        {
            DataTable dtAllAppointments = new DataTable();

            string query = @"
                SELECT 
                    A.AppointmentID,
                    A.PatientID,
                    P_Person.FirstName + ' ' + P_Person.LastName AS PatientName,
                    A.DoctorID,
                    D_Person.FirstName + ' ' + D_Person.LastName AS DoctorName,
                    A.AppointmentDateTime,
                    S.StatusName AS AppointmentStatus,
                    A.MedicalRecordID,
                    A.PaymentID
                FROM Appointments A
                INNER JOIN Patients P ON A.PatientID = P.PatientID
                INNER JOIN Persons P_Person ON P.PersonID = P_Person.PersonID
                INNER JOIN Doctors D ON A.DoctorID = D.DoctorID
                INNER JOIN Persons D_Person ON D.PersonID = D_Person.PersonID
                INNER JOIN AppointmentStatuses S ON A.StatusID = S.StatusID;";

            using (SqlConnection sqlConnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                try
                {
                    sqlConnection.Open();
                    using (SqlDataReader reader = sqlCommand.ExecuteReader())
                        dtAllAppointments.Load(reader);

                    return dtAllAppointments;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error retrieving all appointments.", ex);
                }
            }
        }

        /// <summary>
        /// Retrieves all appointments from the database that match the specified status.
        /// </summary>
        /// <param name="status">The appointment status to filter by.</param>
        /// <returns>
        /// A DataTable containing appointments with the specified status if found; otherwise, an empty DataTable.
        /// </returns>
        /// <exception cref="Exception">Thrown if a database error occurs while retrieving appointments by status.</exception>
        public static DataTable GetAppointmentsByStatus(AppointmentStatus status)
        {
            DataTable dtAllAppointments = new DataTable();

            string query = @"
                SELECT 
                    A.AppointmentID,
                    A.PatientID,
                    P_Person.FirstName + ' ' + P_Person.LastName AS PatientName,
                    A.DoctorID,
                    D_Person.FirstName + ' ' + D_Person.LastName AS DoctorName,
                    A.AppointmentDateTime,
                    S.StatusName AS AppointmentStatus,
                    A.MedicalRecordID,
                    A.PaymentID
                FROM Appointments A
                INNER JOIN Patients P ON A.PatientID = P.PatientID
                INNER JOIN Persons P_Person ON P.PersonID = P_Person.PersonID
                INNER JOIN Doctors D ON A.DoctorID = D.DoctorID
                INNER JOIN Persons D_Person ON D.PersonID = D_Person.PersonID
                INNER JOIN AppointmentStatuses S ON A.StatusID = S.StatusID
                WHERE A.StatusID = @StatusID;";

            using (SqlConnection sqlConnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.Add("@StatusID", SqlDbType.Int).Value = (int)status;

                try
                {
                    sqlConnection.Open();

                    using (SqlDataReader reader = sqlCommand.ExecuteReader())
                        dtAllAppointments.Load(reader);

                    return dtAllAppointments;
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error retrieving appointments by status ({status}).", ex);
                }
            }
        }

        /// <summary>
        /// Updates the status of appointments that are past their scheduled time and not marked as 'No Show'.
        /// </summary>
        /// <returns>true if any appointments were updated; otherwise, false.</returns>
        /// <exception cref="Exception">Thrown if a database error occurs while updating no-show appointments.</exception>
        public static bool UpdateNoShowAppointments()
        {
            bool isAffected = false;

            string query = @"
                UPDATE Appointments
                SET StatusID = @NoShowStatus
                WHERE StatusID IN (@Pending, @Confirmed, @Rescheduled)
                AND AppointmentDateTime < GETDATE() AND StatusID != @NoShowStatus;";

            using (SqlConnection sqlConnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.Add("@NoShowStatus", SqlDbType.Int).Value = (int)AppointmentStatus.NoShow;
                sqlCommand.Parameters.Add("@Pending", SqlDbType.Int).Value = (int)AppointmentStatus.Pending;
                sqlCommand.Parameters.Add("@Confirmed", SqlDbType.Int).Value = (int)AppointmentStatus.Confirmed;
                sqlCommand.Parameters.Add("@Rescheduled", SqlDbType.Int).Value = (int)AppointmentStatus.Rescheduled;

                try
                {
                    sqlConnection.Open();
                    isAffected = sqlCommand.ExecuteNonQuery() > 0;
                    return isAffected;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error updating no-show appointments.", ex);
                }
            }
        }
    }
}
