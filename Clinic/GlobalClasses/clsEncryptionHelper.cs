using System;
using System.Security.Cryptography;
using System.Text;

namespace Clinic.GlobalClasses
{
    /// <summary>
    /// Provides helper methods for encrypting and decrypting strings
    /// </summary>
    /// <remarks>
    /// This class allows secure storage of sensitive information such as passwords or keys
    /// by encrypting the data specific to the current user.
    /// </remarks>
    public static class clsEncryptionHelper
    {
        /// <summary>
        /// Encrypts the specified plain text using the Windows Data Protection API (DPAPI).
        /// </summary>
        /// <param name="textToEncrypt">The plain text string to be encrypted.</param>
        /// <returns>
        /// A base64-encoded string representing the encrypted data.
        /// Returns an empty string if the input is null or empty.
        /// </returns>
        public static string Encrypt(string textToEncrypt)
        {
            if (string.IsNullOrEmpty(textToEncrypt))
                return string.Empty;

            var data = Encoding.UTF8.GetBytes(textToEncrypt);
            var encrypted = ProtectedData.Protect(data, null, DataProtectionScope.CurrentUser);
            return Convert.ToBase64String(encrypted);
        }

        /// <summary>
        /// Decrypts a previously encrypted string using the Windows Data Protection API (DPAPI).
        /// </summary>
        /// <param name="encryptedText">The base64-encoded string to decrypt.</param>
        /// <returns>
        /// The original plain text string.
        /// Returns an empty string if the input is null, empty, or invalid.
        /// </returns>
        public static string Decrypt(string encryptedText)
        {
            if (string.IsNullOrEmpty(encryptedText))
                return string.Empty;

            var data = Convert.FromBase64String(encryptedText);
            var decrypted = ProtectedData.Unprotect(data, null, DataProtectionScope.CurrentUser);
            return Encoding.UTF8.GetString(decrypted);
        }
    }
}
