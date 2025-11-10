using Clinic_DataAccessLayer.Models;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Clinic_DataAccessLayer.DataAccess
{
    /// <summary>
    /// Provides methods for performing CRUD operations on the ActivitySystemLogs table in the database.
    /// </summary>
    public class clsActivitySystemLogDataAccess
    {
        /// <summary>
        /// Inserts a new activity system log record into the database.
        /// </summary>
        /// <param name="systemLogModel">The <see cref="clsActivitySystemLogModel"/> object that contains the log details.</param>
        /// <returns>The newly generated LogID.</returns>
        /// <exception cref="Exception">Thrown when a database error occurs during insertion.</exception>
        public static int AddNewActivityLog(clsActivitySystemLogModel systemLogModel)
        {
            int newLogID = -1;

            string query = @"
                INSERT INTO ActivitySystemLogs (UserID, OperationType, DateTime, Details)
                VALUES (@UserID, @OperationType, @DateTime, @Details);
                SELECT SCOPE_IDENTITY();
            ";

            using (SqlConnection sqlConnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.Add("@UserID", SqlDbType.Int).Value = systemLogModel.UserID;
                sqlCommand.Parameters.Add("@OperationType", SqlDbType.NVarChar, 100).Value = systemLogModel.OperationType;
                sqlCommand.Parameters.Add("@DateTime", SqlDbType.DateTime).Value = systemLogModel.LogDateTime;
                sqlCommand.Parameters.Add("@Details", SqlDbType.NVarChar, -1).Value = systemLogModel.Details;

                try
                {
                    sqlConnection.Open();
                    object result = sqlCommand.ExecuteScalar();
                    if (result != null)
                        newLogID = Convert.ToInt32(result);

                    return newLogID;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error adding a new Activity System Log: ", ex);
                }
            }
        }

        /// <summary>
        /// Retrieves all activity system log records from the database.
        /// </summary>
        /// <returns>A <see cref="DataTable"/> containing all activity system logs; may be empty if no records exist.</returns>
        /// <exception cref="Exception">Thrown when a database error occurs during retrieval.</exception>
        public static DataTable GetAllActivityLogs()
        {
            DataTable dtAllLogs = new DataTable();

            string query = @"SELECT LogID, UserID, OperationType, DateTime, Details 
                 FROM ActivitySystemLogs 
                 ORDER BY DateTime DESC";

            using (SqlConnection sqlConnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                try
                {
                    sqlConnection.Open();
                    using (SqlDataReader reader = sqlCommand.ExecuteReader())
                        dtAllLogs.Load(reader);

                    return dtAllLogs;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error getting all Activity System Logs: ", ex);
                }
            }
        }

    }
}
