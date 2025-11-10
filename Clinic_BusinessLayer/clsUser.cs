using Clinic_DataAccessLayer.Models;
using Clinic_DataAccessLayer.DataAccess;
using System;
using System.Data;

namespace ClinicBusinessLayer
{
    /// <summary>
    /// Represents the business logic for managing users in the clinic system.
    /// </summary>
    /// <remarks>
    /// This class provides methods for adding, updating, deleting, and retrieving user data.
    /// It also handles password hashing and connections between users and their associated persons.
    /// </remarks>
    public class clsUser
    {
        /// <summary>
        /// Gets the unique identifier of the user.
        /// </summary>
        public int UserID { get; private set; }

        /// <summary>
        /// Gets the ID of the associated person record.
        /// </summary>
        public int PersonID { get; private set; }

        /// <summary>
        /// Gets or sets the username used for login.
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets the user's password (stored as a hash in the database).
        /// </summary>
        public string Password { get; set; }

        /// <summary>
        /// Gets or sets the user's permission level in the system.
        /// </summary>
        public int Permissions { get; set; }

        /// <summary>
        /// Gets the associated <see cref="clsPerson"/> object for this user.
        /// </summary>
        public clsPerson Person
        {
            get
            {
                try
                {
                    return clsPerson.FindPerson(this.PersonID);
                }
                catch(Exception)
                {
                    throw;
                }
            }

        }

        /// <summary>
        /// Initializes a new instance of the <see cref="clsUser"/> class for creating a new user.
        /// </summary>
        /// <param name="personID">The associated person's ID.</param>
        /// <param name="userName">The username for the new user.</param>
        /// <param name="password">The plain-text password (will be hashed before saving).</param>
        /// <param name="permissions">The user's permission level.</param>
        public clsUser(int personID, string userName, string password, int permissions)
        {
            PersonID = personID;
            UserName = userName;
            Password = password;
            Permissions = permissions;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="clsUser"/> class with full data (used internally when fetching from database).
        /// </summary>
        private clsUser(int userID, int personID, string userName, string password, int permissions)
        {
            UserID = userID;
            PersonID = personID;
            UserName = userName;
            Password = password;
            Permissions = permissions;
        }

        /// <summary>
        /// Adds a new user to the database.
        /// </summary>
        /// <param name="user">The user object to be added.</param>
        /// <returns>The newly created user's ID. Returns -1 if an error occurs.</returns>
        public static int AddNewUser(clsUser user)
        {
            int newUserID = -1;

            clsUserModel userModel = new clsUserModel()
            {
                PersonID = user.PersonID,
                UserName = user.UserName,
                Password = clsSecurity.HashPassword(user.Password),
                Permissions = user.Permissions,
            };

            try
            {
                newUserID = clsUserDataAccess.AddNewUser(userModel);
                return newUserID;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Deletes a user from the database by their ID.
        /// </summary>
        /// <param name="userID">The ID of the user to delete.</param>
        /// <returns><c>true</c> if the deletion was successful; otherwise, <c>false</c>.</returns>
        public static bool DeleteUser(int userID)
        {
            try
            {
                return clsUserDataAccess.DeleteUser(userID);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Updates the information of an existing user in the database.
        /// </summary>
        /// <param name="user">The user object containing updated data.</param>
        /// <returns><c>true</c> if the update was successful; otherwise, <c>false</c>.</returns>
        public static bool UpdateUser(clsUser user)
        {
            clsUserModel userModel = new clsUserModel()
            {
                UserID = user.UserID,
                PersonID = user.PersonID,
                UserName = user.UserName,
                Password = clsSecurity.HashPassword(user.Password),
                Permissions = user.Permissions,
            };

            try
            {
                return clsUserDataAccess.UpdateUser(userModel);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Finds a user in the database by their unique UserID.
        /// </summary>
        /// <param name="userID">The ID of the user to find.</param>
        /// <returns>A <see cref="clsUser"/> object if found; otherwise, <c>null</c>.</returns>
        public static clsUser FindUser(int userID)
        {
            clsUser user = null;

            try
            {
                clsUserModel userModel = clsUserDataAccess.FindUser(userID);

                if (userModel != null)
                {
                    user = new clsUser
                        (
                            userModel.UserID,
                            userModel.PersonID,
                            userModel.UserName,
                            userModel.Password,
                            userModel.Permissions
                        );
                }

                return user;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Finds a user in the database by their User Name.
        /// </summary>
        /// <param name="userName">The User Name of the user to find.</param>
        /// <returns>A <see cref="clsUser"/> object if found; otherwise, <c>null</c>.</returns>
        public static clsUser FindUser(string userName)
        {
            clsUser user = null;

            try
            {
                clsUserModel userModel = clsUserDataAccess.FindUser(userName);

                if (userModel != null)
                {
                    user = new clsUser
                        (
                            userModel.UserID,
                            userModel.PersonID,
                            userModel.UserName,
                            userModel.Password,
                            userModel.Permissions
                        );
                }

                return user;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Finds a user in the database using their username and password.
        /// </summary>
        /// <param name="userName">The username of the user.</param>
        /// <param name="password">The plain-text password (will be hashed before comparison).</param>
        /// <returns>A <see cref="clsUser"/> object if found; otherwise, <c>null</c>.</returns>
        public static clsUser FindUser(string userName, string password)
        {
            clsUser user = null;

            try
            {
                clsUserModel userModel = clsUserDataAccess.FindUser(userName, clsSecurity.HashPassword(password));

                if (userModel != null)
                {
                    user = new clsUser
                        (
                            userModel.UserID,
                            userModel.PersonID,
                            userModel.UserName,
                            userModel.Password,
                            userModel.Permissions
                        );
                }

                return user;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Finds a user in the database by PersonID.
        /// </summary>
        /// <param name="personID">The personID of the user to find.</param>
        /// <returns>A <see cref="clsUser"/> object if found; otherwise, <c>null</c>.</returns>
        public static clsUser FindUserByPersonID(int personID)
        {
            clsUser user = null;

            try
            {
                clsUserModel userModel = clsUserDataAccess.FindUserByPersonID(personID);

                if (userModel != null)
                {
                    user = new clsUser
                        (
                            userModel.UserID,
                            userModel.PersonID,
                            userModel.UserName,
                            userModel.Password,
                            userModel.Permissions
                        );
                }

                return user;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Retrieves all users from the database.
        /// </summary>
        /// <returns>A <see cref="DataTable"/> containing all users. Returns an empty DataTable if an error occurs.</returns>
        public static DataTable GetAllUsers()
        {
            try
            {
                return clsUserDataAccess.GetAllUsers();
            }
            catch (Exception)
            {
                throw;
            }
        }

    }
}
