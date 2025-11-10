using System.Text.RegularExpressions;

namespace Clinic.GlobalClasses
{
    /// <summary>
    /// Provides validation methods for verifying user input formats across the clinic system.
    /// </summary>
    /// <remarks>
    /// This class currently supports validation for email addresses using regular expressions.
    /// It can be extended in the future to include validation for phone numbers, passwords, and other input fields.
    /// </remarks>
    public static class clsValidation
    {
        /// <summary>
        /// Validates whether the specified string is in a proper email address format.
        /// </summary>
        /// <param name="emailAddress">The email address to validate.</param>
        /// <returns>
        /// <see langword="true"/> if the email address matches the expected format; 
        /// otherwise, <see langword="false"/>.
        /// </returns>
        /// <remarks>
        /// The method uses a regular expression pattern to ensure the email contains valid 
        /// characters, an '@' symbol, and a proper domain structure.
        /// <para>Example:</para>
        /// <code>
        /// bool isValid = clsValidation.ValidateEmail("user@example.com");
        /// // Returns true
        /// 
        /// bool invalid = clsValidation.ValidateEmail("user@@example..com");
        /// // Returns false
        /// </code>
        /// </remarks>
        public static bool ValidateEmail(string emailAddress)
        {
            var pattern = @"^[a-zA-Z0-9.!#$%&'*+\-/=?^_`{|}~]+@[a-zA-Z0-9-]+(?:\.[a-zA-Z0-9-]+)*$";
            var regex = new Regex(pattern);
            return regex.IsMatch(emailAddress);
        }
    }
}
