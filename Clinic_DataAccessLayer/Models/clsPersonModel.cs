using System;

namespace Clinic_DataAccessLayer.Models
{
    /// <summary>
    /// Represents a person entity within the clinic system.
    /// Contains personal details such as name, contact information, and demographic data.
    /// </summary>
    public class clsPersonModel
    {
        /// <summary>
        /// Gets or sets the unique identifier of the person.
        /// </summary>
        public int PersonID { get; set; }

        /// <summary>
        /// Gets or sets the first name of the person.
        /// </summary>
        public string FirstName { get; set; }

        /// <summary>
        /// Gets or sets the second name of the person.
        /// </summary>
        public string SecondName { get; set; }

        /// <summary>
        /// Gets or sets the third name of the person.
        /// This field can be null.
        /// </summary>
        public string ThirdName { get; set; } // can be null.

        /// <summary>
        /// Gets or sets the last name (family name) of the person.
        /// </summary>
        public string LastName { get; set; }

        /// <summary>
        /// Gets or sets the date of birth of the person.
        /// </summary>
        public DateTime DateOfBirth { get; set; }

        /// <summary>
        /// Gets or sets the gender of the person (e.g., 'M' or 'F').
        /// </summary>
        public char Gender { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the country associated with the person.
        /// </summary>
        public int CountryID { get; set; }

        /// <summary>
        /// Gets or sets the phone number of the person.
        /// </summary>
        public string PhoneNumber { get; set; }

        /// <summary>
        /// Gets or sets the email address of the person.
        /// This field can be null.
        /// </summary>
        public string Email { get; set; }     // can be null.

        /// <summary>
        /// Gets or sets the residential address of the person.
        /// This field can be null.
        /// </summary>
        public string Address { get; set; }   // can be null.

        /// <summary>
        /// Gets or sets the file path of the person's profile image.
        /// This field can be null.
        /// </summary>
        public string ImagePath { get; set; } // can be null.

        /// <summary>
        /// Initializes a new instance of the <see cref="clsPersonModel"/> class.
        /// </summary>
        public clsPersonModel() { }

    }
}
