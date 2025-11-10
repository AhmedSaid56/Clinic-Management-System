using Clinic_DataAccessLayer.Models;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Clinic_DataAccessLayer.DataAccess
{
    /// <summary>
    /// Provides data access methods for User in the database.
    /// </summary>
    public class clsUserDataAccess
    {
        /// <summary>
        /// Adds a new user record to the database.
        /// </summary>
        /// <param name="userModel">The user data model containing user details.</param>
        /// <returns>The newly created UserID, or -1 if the operation failed.</returns>
        /// <exception cref="Exception">Thrown when an error occurs during insertion.</exception>
        public static int AddNewUser(clsUserModel userModel)
        {
            int newUserID = -1;

            string query = @"INSERT INTO Users (PersonID, UserName, Password, Permissions)
                             VALUES (@PersonID, @UserName, @Password, @Permissions);
                             SELECT SCOPE_IDENTITY();";

            using (SqlConnection sqlConnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.Add("@PersonID", SqlDbType.Int).Value = userModel.PersonID;
                sqlCommand.Parameters.Add("@UserName", SqlDbType.NVarChar, 100).Value = userModel.UserName;
                sqlCommand.Parameters.Add("@Password", SqlDbType.NVarChar, 100).Value = userModel.Password;
                sqlCommand.Parameters.Add("@Permissions", SqlDbType.Int).Value = userModel.Permissions;

                try
                {
                    sqlConnection.Open();
                    object result = sqlCommand.ExecuteScalar();
                    if (result != null)
                        newUserID = Convert.ToInt32(result);

                    return newUserID;
                }
                catch (Exception ex)
                {
                    throw new clsDataAccessException($"Error in {nameof(clsUserDataAccess)}.{nameof(AddNewUser)}", ex);
                }
            }
        }

        /// <summary>
        /// Deletes a user record by its UserID.
        /// </summary>
        /// <param name="userID">The unique identifier of the user to delete.</param>
        /// <returns>True if a record was deleted; otherwise, false.</returns>
        /// <exception cref="Exception">Thrown when an error occurs during deletion.</exception>
        public static bool DeleteUser(int userID)
        {
            bool isAffected = false;
            string query = "DELETE FROM Users WHERE UserID = @UserID";

            using (SqlConnection sqlConnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;

                try
                {
                    sqlConnection.Open();
                    isAffected = sqlCommand.ExecuteNonQuery() > 0;
                    return isAffected;
                }
                catch (Exception ex)
                {
                    throw new clsDataAccessException($"Error in {nameof(clsUserDataAccess)}.{nameof(DeleteUser)}", ex);
                }
            }
        }

        /// <summary>
        /// Updates an existing user record in the database.
        /// </summary>
        /// <param name="userModel">The user data model containing updated details.</param>
        /// <returns>True if a record was updated; otherwise, false.</returns>
        /// <exception cref="Exception">Thrown when an error occurs during update.</exception>
        public static bool UpdateUser(clsUserModel userModel)
        {
            bool isAffected = false;

            string query = @"UPDATE Users 
                             SET UserName = @UserName,
                                 Password = @Password,
                                 Permissions = @Permissions
                             WHERE UserID = @UserID";

            using (SqlConnection sqlConnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.Add("@UserID", SqlDbType.Int).Value = userModel.UserID;
                sqlCommand.Parameters.Add("@UserName", SqlDbType.NVarChar, 100).Value = userModel.UserName;
                sqlCommand.Parameters.Add("@Password", SqlDbType.NVarChar, 100).Value = userModel.Password;
                sqlCommand.Parameters.Add("@Permissions", SqlDbType.Int).Value = userModel.Permissions;

                try
                {
                    sqlConnection.Open();
                    isAffected = sqlCommand.ExecuteNonQuery() > 0;
                    return isAffected;
                }
                catch (Exception ex)
                {
                    throw new clsDataAccessException($"Error in {nameof(clsUserDataAccess)}.{nameof(UpdateUser)}", ex);
                }
            }
        }

        /// <summary>
        /// Finds a user record by its unique UserID.
        /// </summary>
        /// <param name="userID">The UserID of the user to find.</param>
        /// <returns>A <see cref="clsUserModel"/> object if found; otherwise, null.</returns>
        /// <exception cref="Exception">Thrown when an error occurs during retrieval.</exception>
        public static clsUserModel FindUser(int userID)
        {
            clsUserModel userModel = null;

            string query = @"SELECT UserID, PersonID, UserName, Password, Permissions
                             FROM Users WHERE UserID = @UserID";

            using (SqlConnection sqlConnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;

                try
                {
                    sqlConnection.Open();
                    using (SqlDataReader reader = sqlCommand.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            userModel = new clsUserModel
                            {
                                UserID = userID,
                                PersonID = Convert.ToInt32(reader["PersonID"]),
                                UserName = Convert.ToString(reader["UserName"]),
                                Password = Convert.ToString(reader["Password"]),
                                Permissions = Convert.ToInt32(reader["Permissions"])
                            };
                        }

                        return userModel;
                    }
                }
                catch (Exception ex)
                {
                    throw new clsDataAccessException($"Error in {nameof(clsUserDataAccess)}.{nameof(FindUser)}", ex);
                }
            }
        }

        /// <summary>
        /// Finds a user record by User Name.
        /// </summary>
        /// <param name="userName">The user Name of the user to find.</param>
        /// <returns>A <see cref="clsUserModel"/> object if found; otherwise, null.</returns>
        /// <exception cref="Exception">Thrown when an error occurs during retrieval.</exception>
        public static clsUserModel FindUser(string userName)
        {
            clsUserModel userModel = null;

            string query = @"SELECT UserID, PersonID, UserName, Password, Permissions
                             FROM Users WHERE UserName = @UserName";

            using (SqlConnection sqlConnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.Add("@UserName", SqlDbType.NVarChar, 100).Value = userName;

                try
                {
                    sqlConnection.Open();
                    using (SqlDataReader reader = sqlCommand.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            userModel = new clsUserModel
                            {
                                UserID = Convert.ToInt32(reader["UserID"]),
                                PersonID = Convert.ToInt32(reader["PersonID"]),
                                UserName = Convert.ToString(reader["UserName"]),
                                Password = Convert.ToString(reader["Password"]),
                                Permissions = Convert.ToInt32(reader["Permissions"])
                            };
                        }

                        return userModel;
                    }
                }
                catch (Exception ex)
                {
                    throw new clsDataAccessException($"Error in {nameof(clsUserDataAccess)}.{nameof(FindUser)}", ex);
                }
            }
        }

        /// <summary>
        /// Finds a user record by username and password.
        /// </summary>
        /// <param name="userName">The username of the user.</param>
        /// <param name="password">The password of the user.</param>
        /// <returns>A <see cref="clsUserModel"/> object if credentials match; otherwise, null.</returns>
        /// <exception cref="Exception">Thrown when an error occurs during authentication.</exception>
        public static clsUserModel FindUser(string userName, string password)
        {
            clsUserModel userModel = null;

            string query = @"SELECT UserID, PersonID, UserName, Password, Permissions
                             FROM Users WHERE UserName = @UserName AND Password = @Password";

            using (SqlConnection sqlConnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.Add("@UserName", SqlDbType.NVarChar, 100).Value = userName;
                sqlCommand.Parameters.Add("@Password", SqlDbType.NVarChar, 100).Value = password;

                try
                {
                    sqlConnection.Open();
                    using (SqlDataReader reader = sqlCommand.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            userModel = new clsUserModel
                            {
                                UserID = Convert.ToInt32(reader["UserID"]),
                                PersonID = Convert.ToInt32(reader["PersonID"]),
                                UserName = userName,
                                Password = password,
                                Permissions = Convert.ToInt32(reader["Permissions"])
                            };
                        }

                        return userModel;
                    }
                }
                catch (Exception ex)
                {
                    throw new clsDataAccessException($"Error in {nameof(clsUserDataAccess)}.{nameof(FindUser)}", ex);
                }
            }
        }

        /// <summary>
        /// Finds a user record by PersonID.
        /// </summary>
        /// <param name="personID">The PersonID of the user to find.</param>
        /// <returns>A <see cref="clsUserModel"/> object if found; otherwise, null.</returns>
        /// <exception cref="Exception">Thrown when an error occurs during retrieval.</exception>
        public static clsUserModel FindUserByPersonID(int personID)
        {
            clsUserModel userModel = null;

            string query = @"SELECT UserID, PersonID, UserName, Password, Permissions
                             FROM Users WHERE PersonID = @PersonID";

            using (SqlConnection sqlConnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.Add("@PersonID", SqlDbType.Int).Value = personID;

                try
                {
                    sqlConnection.Open();
                    using (SqlDataReader reader = sqlCommand.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            userModel = new clsUserModel
                            {
                                UserID = Convert.ToInt32(reader["UserID"]),
                                PersonID = Convert.ToInt32(reader["PersonID"]),
                                UserName = Convert.ToString(reader["UserName"]),
                                Password = Convert.ToString(reader["Password"]),
                                Permissions = Convert.ToInt32(reader["Permissions"])
                            };
                        }

                        return userModel;
                    }
                }
                catch (Exception ex)
                {
                    throw new clsDataAccessException($"Error in {nameof(clsUserDataAccess)}.{nameof(FindUser)}", ex);
                }
            }
        }

        /// <summary>
        /// Retrieves all users from the database.
        /// </summary>
        /// <returns>A <see cref="DataTable"/> containing all user records.</returns>
        /// <exception cref="Exception">Thrown when an error occurs during retrieval.</exception>
        public static DataTable GetAllUsers()
        {
            DataTable dtAllUsers = new DataTable();

            string query = @"SELECT 
                        Users.UserID, 
                        Users.PersonID, 
                        Users.UserName,
                        (Persons.FirstName + ' ' + Persons.SecondName + ' ' + 
                         ISNULL(Persons.ThirdName, '') + ' ' + Persons.LastName) AS FullName
                    FROM Users 
                    INNER JOIN Persons ON Users.PersonID = Persons.PersonID;";

            using (SqlConnection sqlConnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                try
                {
                    sqlConnection.Open();
                    using (SqlDataReader reader = sqlCommand.ExecuteReader())
                        dtAllUsers.Load(reader);

                    return dtAllUsers;
                }
                catch (Exception ex)
                {
                    throw new clsDataAccessException($"Error in {nameof(clsUserDataAccess)}.{nameof(GetAllUsers)}", ex);
                }
            }
        }

    }
}
