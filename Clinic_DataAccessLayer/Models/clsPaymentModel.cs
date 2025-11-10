using System;

namespace Clinic_DataAccessLayer.Models
{
    /// <summary>
    /// Represents a payment transaction made within the clinic system.
    /// Stores details such as payment date, method, and amount.
    /// </summary>
    public class clsPaymentModel
    {
        /// <summary>
        /// Gets or sets the unique identifier of the payment transaction.
        /// </summary>
        public int PaymentID { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the payment was made.
        /// </summary>
        public DateTime PaymentDate { get; set; }

        /// <summary>
        /// Gets or sets the method used for the payment (e.g., Cash, Credit Card, or Insurance).
        /// </summary>
        public string PaymentMethod { get; set; }

        /// <summary>
        /// Gets or sets the total amount paid during the transaction.
        /// </summary>
        public decimal AmountPaid { get; set; }

        /// <summary>
        /// Gets or sets any additional notes related to the payment.
        /// This field can be null.
        /// </summary>
        public string AdditionalNotes { get; set; } // can be null

        /// <summary>
        /// Initializes a new instance of the <see cref="clsPaymentModel"/> class.
        /// </summary>
        public clsPaymentModel() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="clsPaymentModel"/> class with the specified payment details.
        /// </summary>
        /// <param name="paymentID">The unique identifier of the payment transaction.</param>
        /// <param name="paymentDate">The date and time when the payment was made.</param>
        /// <param name="paymentMethod">The method used for the payment.</param>
        /// <param name="amountPaid">The total amount paid.</param>
        /// <param name="additionalNotes">Any additional notes related to the payment (optional).</param>
        public clsPaymentModel(int paymentID, DateTime paymentDate, string paymentMethod, decimal amountPaid, string additionalNotes)
        {
            this.PaymentID = paymentID;
            this.PaymentDate = paymentDate;
            this.PaymentMethod = paymentMethod;
            this.AmountPaid = amountPaid;
            this.AdditionalNotes = additionalNotes; // can be null
        }
    }
}
