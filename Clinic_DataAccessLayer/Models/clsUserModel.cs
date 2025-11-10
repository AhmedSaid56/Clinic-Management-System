using System;

namespace Clinic_DataAccessLayer.Models
{
    /// <summary>
    /// Represents a user entity in the clinic system. 
    /// This model contains authentication and authorization details for system users.
    /// </summary>
    public class clsUserModel
    {
        /// <summary>
        /// Gets or sets the unique identifier of the user.
        /// </summary>
        public int UserID { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the person associated with this user account.
        /// </summary>
        public int PersonID { get; set; }

        /// <summary>
        /// Gets or sets the username used for logging into the system.
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets the user's password for authentication.
        /// </summary>
        public string Password { get; set; }

        /// <summary>
        /// Gets or sets the user's permission level, defining their access rights within the system.
        /// </summary>
        public int Permissions { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="clsUserModel"/> class.
        /// </summary>
        public clsUserModel() { }

    }

}
