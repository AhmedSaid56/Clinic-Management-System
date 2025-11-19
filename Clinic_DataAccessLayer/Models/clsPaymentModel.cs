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
    }
}
