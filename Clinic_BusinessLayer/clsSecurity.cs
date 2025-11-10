using System;
using System.Security.Cryptography;
using System.Text;

namespace ClinicBusinessLayer
{
    /// <summary>
    /// Provides security-related utilities such as password hashing and verification.
    /// </summary>
    /// <remarks>
    /// This class includes methods for hashing passwords using SHA256 
    /// and checking whether a password is already hashed (Base64-encoded).
    /// </remarks>
    public static class clsSecurity
    {
        /// <summary>
        /// Hashes a password using SHA256 if it's not already Base64-encoded (i.e., already hashed).
        /// </summary>
        /// <param name="password">The plain or hashed password.</param>
        /// <returns>Base64-encoded SHA256 hash string.</returns>
        /// <exception cref="ArgumentException">Thrown when the password is null or empty.</exception>
        public static string HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password cannot be null or empty.", nameof(password));

            // ✅ Check if password is already hashed (Base64 & 32 bytes)
            try
            {
                byte[] decoded = Convert.FromBase64String(password);
                if (decoded.Length == 32)
                {
                    // Already hashed with SHA256
                    return password;
                }
            }
            catch
            {
                // Not Base64 → proceed to hash
            }

            // ✅ Hash the password using SHA256
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                byte[] hash = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }

    }
}
