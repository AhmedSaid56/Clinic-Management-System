using Clinic_DataAccessLayer.Models;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Clinic_DataAccessLayer.DataAccess
{
    /// <summary>
    /// Provides data access methods for managing payments in the database.
    /// </summary>
    public class clsPaymentDataAccess
    {
        /// <summary>
        /// Adds a new payment record to the database.
        /// </summary>
        /// <param name="paymentModel">The payment data to be added.</param>
        /// <returns>The ID of the newly created payment; -1 if insertion fails.</returns>
        /// <exception cref="Exception">Thrown if a database error occurs while adding the payment.</exception>
        public static int AddNewPayment(clsPaymentModel paymentModel)
        {
            int newPaymentID = -1;

            string query = @"Insert Into Payments (PaymentDate, PaymentMethod, AmountPaid, AdditionalNotes )
                    values (@PaymentDate, @PaymentMethod, @AmountPaid, @AdditionalNotes)
                    SELECT SCOPE_IDENTITY();";

            using (SqlConnection sqlConnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.Add("@PaymentDate", SqlDbType.DateTime).Value = paymentModel.PaymentDate;
                sqlCommand.Parameters.Add("@PaymentMethod", SqlDbType.NVarChar, 50).Value = paymentModel.PaymentMethod;
                sqlCommand.Parameters.Add("@AmountPaid", SqlDbType.Decimal).Value = paymentModel.AmountPaid;
                sqlCommand.Parameters.Add("@AdditionalNotes", SqlDbType.NVarChar, 200).Value
                    = paymentModel.AdditionalNotes != string.Empty ? paymentModel.AdditionalNotes : (object)DBNull.Value;

                try
                {
                    sqlConnection.Open();
                    object result = sqlCommand.ExecuteScalar();

                    if (result != null)
                        newPaymentID = Convert.ToInt32(result);

                    return newPaymentID;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error adding a new Payment: ", ex);
                }
            }
        }

        /// <summary>
        /// Deletes a payment record from the database by its ID.
        /// </summary>
        /// <param name="paymentID">The ID of the payment to delete.</param>
        /// <returns><c>true</c> if deleted successfully; otherwise, <c>false</c>.</returns>
        /// <exception cref="Exception">Thrown if a database error occurs while deleting the payment.</exception>
        public static bool DeletePayment(int paymentID)
        {
            bool isAffected = false;

            string query = "Delete From Payments Where PaymentID = @PaymentID";

            using (SqlConnection sqlConnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.Add("@PaymentID", SqlDbType.Int).Value = paymentID;

                try
                {
                    sqlConnection.Open();
                    isAffected = sqlCommand.ExecuteNonQuery() > 0;
                    return isAffected;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error Deleting a payment: ", ex);
                }
            }
        }

        /// <summary>
        /// Updates an existing payment record in the database.
        /// </summary>
        /// <param name="paymentModel">The updated payment data to save.</param>
        /// <returns><c>true</c> if updated successfully; otherwise, <c>false</c>.</returns>
        /// <exception cref="Exception">Thrown if a database error occurs while updating the payment.</exception>
        public static bool UpdatePayment(clsPaymentModel paymentModel)
        {
            bool isAffected = false;

            string query = @"Update Payments 
                            Set PaymentDate = @PaymentDate,
                                PaymentMethod = @PaymentMethod, 
                                AmountPaid = @AmountPaid,
                                AdditionalNotes = @AdditionalNotes
                            where PaymentID = @PaymentID";

            using (SqlConnection sqlConnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.Add("@PaymentID", SqlDbType.Int).Value = paymentModel.PaymentID;
                sqlCommand.Parameters.Add("@PaymentDate", SqlDbType.DateTime).Value = paymentModel.PaymentDate;
                sqlCommand.Parameters.Add("@PaymentMethod", SqlDbType.NVarChar, 50).Value = paymentModel.PaymentMethod;
                sqlCommand.Parameters.Add("@AmountPaid", SqlDbType.Decimal).Value = paymentModel.AmountPaid;
                sqlCommand.Parameters.Add("@AdditionalNotes", SqlDbType.NVarChar, 200).Value
                    = paymentModel.AdditionalNotes != null ? paymentModel.AdditionalNotes : (object)DBNull.Value;

                try
                {
                    sqlConnection.Open();
                    isAffected = sqlCommand.ExecuteNonQuery() > 0;
                    return isAffected;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error Update a Payment: ", ex);
                }
            }
        }

        /// <summary>
        /// Finds a payment in the database by its ID.
        /// </summary>
        /// <param name="paymentID">The ID of the payment to find.</param>
        /// <returns>
        /// A <see cref="clsPaymentModel"/> instance containing the payment data if found; otherwise, <c>null</c>.
        /// </returns>
        /// <exception cref="Exception">Thrown if a database error occurs while retrieving the payment.</exception>
        public static clsPaymentModel FindPayment(int paymentID)
        {
            clsPaymentModel paymentModel = null;

            string query = @"SELECT PaymentID, PaymentDate, PaymentMethod, AmountPaid, AdditionalNotes 
                             FROM Payments 
                             WHERE PaymentID = @PaymentID";

            using (SqlConnection sqlConnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.Add("@PaymentID", SqlDbType.Int).Value = paymentID;

                try
                {
                    sqlConnection.Open();
                    using (SqlDataReader reader = sqlCommand.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            paymentModel = new clsPaymentModel()
                            {
                                PaymentID = paymentID,
                                PaymentDate = Convert.ToDateTime(reader["PaymentDate"]),
                                PaymentMethod = Convert.ToString(reader["PaymentMethod"]),
                                AmountPaid = Convert.ToDecimal(reader["AmountPaid"]),
                                AdditionalNotes = reader["AdditionalNotes"] != DBNull.Value ?
                                        Convert.ToString(reader["AdditionalNotes"]) : null,
                            };
                        }

                        return paymentModel;
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error Finding a payment: ", ex);
                }
            }
        }

        /// <summary>
        /// Retrieves all payments from the database.
        /// </summary>
        /// <returns>
        /// A <see cref="DataTable"/> containing all payments if any exist; 
        /// otherwise, an empty <see cref="DataTable"/>.
        /// </returns>
        /// <exception cref="Exception">Thrown if a database error occurs while retrieving payments.</exception>
        public static DataTable GetAllPayments()
        {
            DataTable dtAllPayments = new DataTable();

            string query = @"SELECT PaymentID, PaymentDate, PaymentMethod, AmountPaid, AdditionalNotes FROM Payments";

            using (SqlConnection sqlConnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                try
                {
                    sqlConnection.Open();
                    using (SqlDataReader Reader = sqlCommand.ExecuteReader())
                        dtAllPayments.Load(Reader);

                    return dtAllPayments;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error Getting All Payments ", ex);
                }
            }
        }
    }
}
