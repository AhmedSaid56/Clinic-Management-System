using Clinic_DataAccessLayer.Models;
using Clinic_DataAccessLayer.DataAccess;
using System;
using System.Data;

namespace ClinicBusinessLayer
{
    /// <summary>
    /// Represents a payment entity and provides business logic 
    /// for managing payment operations such as adding, updating, deleting, and retrieving payments.
    /// </summary>
    public class clsPayment
    {
        /// <summary>
        /// Gets the unique identifier of the payment.
        /// </summary>
        public int PaymentID { get; private set; }

        /// <summary>
        /// Gets or sets the date when the payment was made.
        /// </summary>
        public DateTime PaymentDate { get; set; }

        /// <summary>
        /// Gets or sets the method used to make the payment (e.g., Cash, Credit Card).
        /// </summary>
        public string PaymentMethod { get; set; }

        /// <summary>
        /// Gets or sets the amount of money paid.
        /// </summary>
        public decimal AmountPaid { get; set; }

        /// <summary>
        /// Gets or sets additional notes about the payment (optional).
        /// </summary>
        public string AdditionalNotes { get; set; } // can be null

        /// <summary>
        /// Initializes a new instance of the <see cref="clsPayment"/> class 
        /// with the specified details.
        /// </summary>
        /// <param name="paymentDate">The date of the payment.</param>
        /// <param name="paymentMethod">The payment method used.</param>
        /// <param name="amountPaid">The total amount paid.</param>
        /// <param name="additionalNotes">Any additional notes (optional).</param>
        public clsPayment(DateTime paymentDate, string paymentMethod, decimal amountPaid, string additionalNotes)
        {
            PaymentDate = paymentDate;
            PaymentMethod = paymentMethod;
            AmountPaid = amountPaid;
            AdditionalNotes = additionalNotes;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="clsPayment"/> class 
        /// with a specified payment ID and details.
        /// </summary>
        /// <param name="paymentID">The unique identifier of the payment.</param>
        /// <param name="paymentDate">The date of the payment.</param>
        /// <param name="paymentMethod">The payment method used.</param>
        /// <param name="amountPaid">The total amount paid.</param>
        /// <param name="additionalNotes">Any additional notes (optional).</param>
        private clsPayment(int paymentID, DateTime paymentDate, string paymentMethod, decimal amountPaid, string additionalNotes)
        {
            PaymentID = paymentID;
            PaymentDate = paymentDate;
            PaymentMethod = paymentMethod;
            AmountPaid = amountPaid;
            AdditionalNotes = additionalNotes;
        }

        /// <summary>
        /// Adds a new payment record to the database.
        /// </summary>
        /// <param name="payment">The payment object to add.</param>
        /// <returns>The ID of the newly created payment record.</returns>
        public static int AddNewPayment(clsPayment payment)
        {
            int newPaymentID = -1;

            clsPaymentModel paymentModel = new clsPaymentModel()
            {
                PaymentDate = payment.PaymentDate,
                PaymentMethod = payment.PaymentMethod,
                AmountPaid = payment.AmountPaid,
                AdditionalNotes = payment.AdditionalNotes,
            };

            try
            {
                newPaymentID = clsPaymentDataAccess.AddNewPayment(paymentModel);
                return newPaymentID;
            }
            catch (Exception ex)
            {
                clsErrorSystemLog errorSystemLog = new clsErrorSystemLog(
                    -1,
                    "clsPayment",
                    "AddNewPayment",
                    ex.Message,
                    ex.GetType().ToString()
                );
                clsErrorSystemLog.AddNewErrorSystemLog(errorSystemLog);
                return newPaymentID;
            }
        }

        /// <summary>
        /// Deletes a payment record from the database.
        /// </summary>
        /// <param name="paymentID">The ID of the payment to delete.</param>
        /// <returns><c>true</c> if the payment was deleted successfully; otherwise, <c>false</c>.</returns>
        public static bool DeletePayment(int paymentID)
        {
            try
            {
                return clsPaymentDataAccess.DeletePayment(paymentID);
            }
            catch (Exception ex)
            {
                clsErrorSystemLog errorSystemLog = new clsErrorSystemLog(
                    -1,
                    "clsPayment",
                    "DeletePayment",
                    ex.Message,
                    ex.GetType().ToString()
                );
                clsErrorSystemLog.AddNewErrorSystemLog(errorSystemLog);
                return false;
            }
        }

        /// <summary>
        /// Updates an existing payment record in the database.
        /// </summary>
        /// <param name="payment">The payment object containing updated information.</param>
        /// <returns><c>true</c> if the update was successful; otherwise, <c>false</c>.</returns>
        public static bool UpdatePayment(clsPayment payment)
        {
            clsPaymentModel paymentModel = new clsPaymentModel()
            {
                PaymentID = payment.PaymentID,
                PaymentDate = payment.PaymentDate,
                PaymentMethod = payment.PaymentMethod,
                AmountPaid = payment.AmountPaid,
                AdditionalNotes = payment.AdditionalNotes,
            };

            try
            {
                return clsPaymentDataAccess.UpdatePayment(paymentModel);
            }
            catch (Exception ex)
            {
                clsErrorSystemLog errorSystemLog = new clsErrorSystemLog(
                    -1,
                    "clsPayment",
                    "UpdatePayment",
                    ex.Message,
                    ex.GetType().ToString()
                );
                clsErrorSystemLog.AddNewErrorSystemLog(errorSystemLog);
                return false;
            }
        }

        /// <summary>
        /// Finds a payment by its unique identifier.
        /// </summary>
        /// <param name="paymentID">The ID of the payment to find.</param>
        /// <returns>A <see cref="clsPayment"/> object if found; otherwise, <c>null</c>.</returns>
        public static clsPayment FindPayment(int paymentID)
        {
            clsPayment payment = null;

            try
            {
                clsPaymentModel paymentModel = clsPaymentDataAccess.FindPayment(paymentID);

                if (paymentModel != null)
                {
                    payment = new clsPayment
                        (
                            paymentModel.PaymentID,
                            paymentModel.PaymentDate,
                            paymentModel.PaymentMethod,
                            paymentModel.AmountPaid,
                            paymentModel.AdditionalNotes
                        );
                }

                return payment;
            }
            catch (Exception ex)
            {
                clsErrorSystemLog errorSystemLog = new clsErrorSystemLog(
                    -1,
                    "clsPayment",
                    "FindPayment",
                    ex.Message,
                    ex.GetType().ToString()
                );
                clsErrorSystemLog.AddNewErrorSystemLog(errorSystemLog);
                return null;
            }
        }

        /// <summary>
        /// Retrieves all payment records from the database.
        /// </summary>
        /// <returns>A <see cref="DataTable"/> containing all payments.</returns>
        public static DataTable GetAllPayments()
        {
            try
            {
                return clsPaymentDataAccess.GetAllPayments();
            }
            catch (Exception ex)
            {
                clsErrorSystemLog errorSystemLog = new clsErrorSystemLog(
                    -1,
                    "clsPayment",
                    "GetAllPayments",
                    ex.Message,
                    ex.GetType().ToString()
                );
                clsErrorSystemLog.AddNewErrorSystemLog(errorSystemLog);
                return new DataTable();
            }
        }
    }
}
