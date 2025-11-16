using Clinic_DataAccessLayer.DataAccess;
using Clinic_DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace ClinicBusinessLayer
{
    /// <summary>
    /// Represents a person in the clinic system and provides operations
    /// to add, delete, update, and retrieve person data from the database.
    /// </summary>
    public class clsPerson
    {
        /// <summary>
        /// Gets the unique identifier of the person.
        /// </summary>
        public int PersonID { get; private set; }

        /// <summary>
        /// Gets or sets the first name of the person.
        /// </summary>
        public string FirstName { get; set; }

        /// <summary>
        /// Gets or sets the second name of the person.
        /// </summary>
        public string SecondName { get; set; }

        /// <summary>
        /// Gets or sets the third name of the person. Can be null.
        /// </summary>
        public string ThirdName { get; set; }

        /// <summary>
        /// Gets or sets the last name of the person.
        /// </summary>
        public string LastName { get; set; }

        /// <summary>
        /// Gets or sets the date of birth of the person.
        /// </summary>
        public DateTime DateOfBirth { get; set; }

        /// <summary>
        /// Gets or sets the gender of the person. (e.g., 'M' or 'F')
        /// </summary>
        public char Gender { get; set; }

        /// <summary>
        /// Gets or sets the country ID associated with the person.
        /// </summary>
        public int CountryID { get; set; }

        /// <summary>
        /// Gets or sets the phone number of the person.
        /// </summary>
        public string PhoneNumber { get; set; }

        /// <summary>
        /// Gets or sets the email address of the person. Can be null.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the address of the person. Can be null.
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// Gets or sets the image path of the person. Can be null.
        /// </summary>
        public string ImagePath { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="clsPerson"/> class with all required details.
        /// </summary>
        public clsPerson(string firstName, string secondName, string thirdName, string lastName, DateTime dateOfBirth, char gender, int countryID, string email, string phoneNumber, string address, string imagePath)
        {
            FirstName = firstName;
            SecondName = secondName;
            ThirdName = thirdName;
            LastName = lastName;
            DateOfBirth = dateOfBirth;
            Gender = gender;
            CountryID = countryID;
            PhoneNumber = phoneNumber;
            Email = email;
            Address = address;
            ImagePath = imagePath;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="clsPerson"/> class with an existing PersonID (used internally for retrieval).
        /// </summary>
        private clsPerson(int personID, string firstName, string secondName, string thirdName, string lastName, DateTime dateOfBirth, char gender, int countryID, string phoneNumber, string email, string address, string imagePath)
        {
            PersonID = personID;
            FirstName = firstName;
            SecondName = secondName;
            ThirdName = thirdName;
            LastName = lastName;
            DateOfBirth = dateOfBirth;
            Gender = gender;
            CountryID = countryID;
            PhoneNumber = phoneNumber;
            Email = email;
            Address = address;
            ImagePath = imagePath;
        }

        /// <summary>
        /// Returns person Full Name.
        /// </summary>
        public string GetFullName()
        {
            if (ThirdName != null)
                return FirstName + " " + SecondName + " " + ThirdName + " " + LastName;
            else
                return FirstName + " " + SecondName + " " + LastName;
        }

        /// <summary>
        /// Returns person Country Name.
        /// </summary>
        public string GetCountryName()
        {
            try
            {
                List<string> allCountries = clsCountry.GetAllCountries();
                return allCountries[CountryID - 1];
            }
            catch(Exception)
            {
                throw;
            }

        }

        /// <summary>
        /// Adds a new person record to the database.
        /// </summary>
        /// <param name="person">The person object containing the details to add.</param>
        /// <returns>The newly created PersonID. Returns -1 if an error occurs.</returns>
        public static int AddNewPerson(clsPerson person)
        {
            int newPersonID = -1;

            clsPersonModel personModel = new clsPersonModel()
            {
                FirstName = person.FirstName,
                SecondName = person.SecondName,
                ThirdName = person.ThirdName,
                LastName = person.LastName,
                DateOfBirth = person.DateOfBirth,
                Gender = person.Gender,
                CountryID = person.CountryID,
                PhoneNumber = person.PhoneNumber,
                Email = person.Email,
                Address = person.Address,
                ImagePath = person.ImagePath
            };

            try
            {
                newPersonID = clsPersonDataAccess.AddNewPerson(personModel);
                return newPersonID;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Deletes a person record from the database by their ID.
        /// </summary>
        /// <param name="personID">The unique identifier of the person to delete.</param>
        /// <returns>
        /// True if the person was deleted successfully; 
        /// False if the person cannot be deleted due to linked data.
        /// </returns>
        /// <exception cref="Exception">
        /// Thrown when an unexpected error occurs during the deletion process.
        /// </exception>
        public static bool DeletePerson(int personID)
        {
            try
            {
                return clsPersonDataAccess.DeletePerson(personID);
            }
            catch (SqlException ex)
            {
                // SQL error code 547 indicates a foreign key constraint violation.
                // This means the person has related data and cannot be deleted.
                if (ex.Number == 547)
                    return false;

                // Re-throw any other unexpected SQL exceptions.
                throw;
            }
        }

        /// <summary>
        /// Updates an existing person's information in the database.
        /// </summary>
        /// <param name="person">The person object containing updated data.</param>
        /// <returns>True if the update was successful, otherwise false.</returns>
        public static bool UpdatePerson(clsPerson person)
        {
            clsPersonModel personModel = new clsPersonModel()
            {
                PersonID = person.PersonID,
                FirstName = person.FirstName,
                SecondName = person.SecondName,
                ThirdName = person.ThirdName,
                LastName = person.LastName,
                DateOfBirth = person.DateOfBirth,
                Gender = person.Gender,
                CountryID = person.CountryID,
                PhoneNumber = person.PhoneNumber,
                Email = person.Email,
                Address = person.Address,
                ImagePath = person.ImagePath
            };

            try
            {
                return clsPersonDataAccess.UpdatePerson(personModel);
            }
            catch (Exception)
            {
                throw;   
            }
        }

        /// <summary>
        /// Finds a person in the database by their ID.
        /// </summary>
        /// <param name="personID">The unique ID of the person to find.</param>
        /// <returns>A <see cref="clsPerson"/> object if found, otherwise null.</returns>
        public static clsPerson FindPerson(int personID)
        {
            clsPerson person = null;

            try
            {
                clsPersonModel personModel = clsPersonDataAccess.FindPerson(personID);

                if (personModel != null)
                {
                    person = new clsPerson
                    (
                        personModel.PersonID,
                        personModel.FirstName,
                        personModel.SecondName,
                        personModel.ThirdName,
                        personModel.LastName,
                        personModel.DateOfBirth,
                        personModel.Gender,
                        personModel.CountryID,
                        personModel.PhoneNumber,
                        personModel.Email,
                        personModel.Address,
                        personModel.ImagePath
                    );
                }

                return person;
            }
            catch (Exception )
            {
                throw;
            }
        }

        /// <summary>
        /// Retrieves all persons from the database.
        /// </summary>
        /// <returns>A <see cref="DataTable"/> containing all person records. Returns an empty DataTable if an error occurs.</returns>
        public static DataTable GetAllPersons()
        {
            try
            {
                return clsPersonDataAccess.GetAllPersons();
            }
            catch (Exception)
            {
                throw;
            }
        }

    }
}
