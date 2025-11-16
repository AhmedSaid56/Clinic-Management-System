using Clinic_DataAccessLayer.Models;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Clinic_DataAccessLayer.DataAccess
{
    /// <summary>
    /// Provides data access methods for managing person in the database.
    /// </summary>
    public class clsPersonDataAccess
    {

        /// <summary>
        /// Inserts a new person record into the database and returns the newly generated PersonID.
        /// </summary>
        /// <param name="personModel">The person data to save.</param>
        /// <returns>The generated person's ID (as an integer) if added; otherwise, -1.</returns>
        /// <exception cref="Exception">Thrown if a database error occurs.</exception>
        public static int AddNewPerson(clsPersonModel personModel)
        {
            int newPersonID = -1;

            string query = @"INSERT INTO Persons 
            (FirstName,SecondName,ThirdName,LastName,DateOfBirth,Gender,CountryID,PhoneNumber,Email,Address,ImagePath)
            VALUES 
            (@FirstName,@SecondName,@ThirdName,@LastName, @DateOfBirth, @Gender,@CountryID,@PhoneNumber,@Email,@Address,@ImagePath)
            SELECT SCOPE_IDENTITY();";

            using (SqlConnection sqlConnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {

                sqlCommand.Parameters.Add("@FirstName", SqlDbType.NVarChar, 50).Value = personModel.FirstName;
                sqlCommand.Parameters.Add("@SecondName", SqlDbType.NVarChar, 50).Value = personModel.SecondName;
                sqlCommand.Parameters.Add("@ThirdName", SqlDbType.NVarChar, 50).Value = (object)personModel.ThirdName ?? DBNull.Value;
                sqlCommand.Parameters.Add("@LastName", SqlDbType.NVarChar, 50).Value = personModel.LastName;
                sqlCommand.Parameters.Add("@DateOfBirth", SqlDbType.Date).Value = personModel.DateOfBirth;
                sqlCommand.Parameters.Add("@Gender", SqlDbType.Char, 1).Value = personModel.Gender;
                sqlCommand.Parameters.Add("@CountryID", SqlDbType.Int).Value = personModel.CountryID;
                sqlCommand.Parameters.Add("@PhoneNumber", SqlDbType.NVarChar, 20).Value = personModel.PhoneNumber;
                sqlCommand.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = (object)personModel.Email ?? DBNull.Value;
                sqlCommand.Parameters.Add("@Address", SqlDbType.NVarChar, 200).Value = (object)personModel.Address ?? DBNull.Value;
                sqlCommand.Parameters.Add("@ImagePath", SqlDbType.NVarChar, 300).Value = (object)personModel.ImagePath ?? DBNull.Value;

                try
                {
                    sqlConnection.Open();

                    object result = sqlCommand.ExecuteScalar();

                    if (result != null)
                        newPersonID = Convert.ToInt32(result);
                    else
                        newPersonID = -1;

                    return newPersonID;
                }
                catch (Exception ex)
                {
                    throw new clsDataAccessException($"Error in {nameof(clsPersonDataAccess)}.{nameof(AddNewPerson)}", ex);
                }

            }

        }

        /// <summary>
        /// Deletes a person from the database using the specified PersonID.
        /// </summary>
        /// <param name="personID">The ID of the person to delete.</param>
        /// <returns>true if the record was deleted successfully; otherwise, false.</returns>
        /// <exception cref="Exception">Thrown if a database error occurs.</exception>
        public static bool DeletePerson(int personID)
        {
            bool isAffected = false;

            string query = "DELETE FROM Persons WHERE PersonID = @PersonID";

            using (SqlConnection sqlConnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.Add("@PersonID", SqlDbType.Int).Value = personID;

                try
                {
                    sqlConnection.Open();
                    isAffected = (sqlCommand.ExecuteNonQuery() > 0);
                    return isAffected;
                }
                catch (SqlException)
                {
                    // Re-throw SQL exceptions directly to be handled by the business layer.
                    throw;
                }
                catch (Exception ex)
                {
                    // For any other unexpected errors, wrap them for logging or debugging purposes.
                    throw new clsDataAccessException($"Error in {nameof(clsPersonDataAccess)}.{nameof(DeletePerson)}", ex);
                }

            }

        }

        /// <summary>
        /// Updates an existing person record in the database.
        /// </summary>
        /// <param name="personModel">The updated person data to save.</param>
        /// <returns>true if the record was updated successfully; otherwise, false</returns>
        /// <exception cref="Exception">Thrown if a database error occurs.</exception>
        public static bool UpdatePerson(clsPersonModel personModel)
        {
            bool isAffected = false;

            string query = @"UPDATE Persons 
                    SET 
                        FirstName = @FirstName,
                        SecondName = @SecondName,
                        ThirdName = @ThirdName,
                        LastName = @LastName,
                        DateOfBirth = @DateOfBirth,
                        Gender = @Gender,
                        CountryID = @CountryID,
                        PhoneNumber = @PhoneNumber,
                        Email = @Email,
                        Address = @Address,
                        ImagePath = @ImagePath
                    WHERE PersonID = @PersonID";

            using (SqlConnection sqlConnection = new SqlConnection(ClinicSettings.ConnectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.Add("@PersonID", SqlDbType.Int).Value = personModel.PersonID;
                sqlCommand.Parameters.Add("@FirstName", SqlDbType.NVarChar, 50).Value = personModel.FirstName;
                sqlCommand.Parameters.Add("@SecondName", SqlDbType.NVarChar, 50).Value = personModel.SecondName;
                sqlCommand.Parameters.Add("@ThirdName", SqlDbType.NVarChar, 50).Value = (object)personModel.ThirdName ?? DBNull.Value;
                sqlCommand.Parameters.Add("@LastName", SqlDbType.NVarChar, 50).Value = personModel.LastName;
                sqlCommand.Parameters.Add("@DateOfBirth", SqlDbType.Date).Value = personModel.DateOfBirth;
                sqlCommand.Parameters.Add("@Gender", SqlDbType.Char, 1).Value = personModel.Gender;
                sqlCommand.Parameters.Add("@CountryID", SqlDbType.Int).Value = personModel.CountryID;
                sqlCommand.Parameters.Add("@PhoneNumber", SqlDbType.NVarChar, 20).Value = personModel.PhoneNumber;
                sqlCommand.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = (object)personModel.Email ?? DBNull.Value;
                sqlCommand.Parameters.Add("@Address", SqlDbType.NVarChar, 200).Value = (object)personModel.Address ?? DBNull.Value;
                sqlCommand.Parameters.Add("@ImagePath", SqlDbType.NVarChar, 300).Value = (object)personModel.ImagePath ?? DBNull.Value;

                try
                {
                    sqlConnection.Open();
                    isAffected = (sqlCommand.ExecuteNonQuery() > 0);
                    return isAffected;
                }
                catch (Exception ex)
                {
                    throw new clsDataAccessException($"Error in {nameof(clsPersonDataAccess)}.{nameof(UpdatePerson)}", ex); 
                }

            }
        }

        /// <summary>
        /// Retrieves a person record from the database using the specified PersonID.
        /// </summary>
        /// <param name="personID">The ID of the person to find.</param>
        /// <returns>The person's data (as a personModel) if found successfully; otherwise, null.</returns>
        /// <exception cref="Exception">Thrown if a database error occurs.</exception>
        public static clsPersonModel FindPerson(int personID)
        {
            clsPersonModel personModel = null;

            string query = @"
                        SELECT PersonID, FirstName, SecondName, ThirdName, LastName, 
                               DateOfBirth, Gender, CountryID, PhoneNumber, Email, Address, ImagePath
                        FROM Persons
                        WHERE PersonID = @PersonID";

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
                            personModel = new clsPersonModel
                            {
                                PersonID = Convert.ToInt32(reader["PersonID"]),
                                FirstName = reader["FirstName"].ToString(),
                                SecondName = reader["SecondName"].ToString(),
                                ThirdName = reader["ThirdName"] == DBNull.Value ?
                                        null : reader["ThirdName"].ToString(),
                                LastName = reader["LastName"].ToString(),
                                DateOfBirth = Convert.ToDateTime(reader["DateOfBirth"]),
                                Gender = Convert.ToChar(reader["Gender"]),
                                CountryID = Convert.ToInt32(reader["CountryID"]),
                                PhoneNumber = reader["PhoneNumber"].ToString(),
                                Email = reader["Email"] == DBNull.Value ?
                                        null : reader["Email"].ToString(),
                                Address = reader["Address"] == DBNull.Value ?
                                        null : reader["Address"].ToString(),
                                ImagePath = reader["ImagePath"] == DBNull.Value ?
                                        null : reader["ImagePath"].ToString()
                            };
                        }
                        return personModel;
                    }
                }
                catch (Exception ex)
                {
                    throw new clsDataAccessException($"Error in {nameof(clsPersonDataAccess)}.{nameof(FindPerson)}", ex);
                }

            }
            
        }

        /// <summary>
        /// Retrieves all person records from the database.
        /// </summary>
        /// <returns>
        /// A DataTable containing all person records if any exist in the database; otherwise, an empty DataTable.
        /// </returns>
        /// <exception cref="Exception">Thrown if a database error occurs.</exception>
        public static DataTable GetAllPersons()
        {
            DataTable dtAllPersons = new DataTable();

            string query = @"
                        SELECT 
                            p.PersonID,
                            CASE 
                                WHEN p.ThirdName IS NULL OR p.ThirdName = '' THEN 
                                    (p.FirstName + ' ' + p.SecondName + ' ' + p.LastName)
                                ELSE 
                                    (p.FirstName + ' ' + p.SecondName + ' ' + p.ThirdName + ' ' + p.LastName)
                            END AS FullName,
                            p.DateOfBirth,
                            p.Gender,
                            c.CountryName,
                            p.PhoneNumber,
                            p.Email,
                            p.Address
                        FROM Persons p
                        INNER JOIN Countries c 
                            ON p.CountryID = c.CountryID;";

            try
            {
                using (SqlConnection sqlconnection = new SqlConnection(ClinicSettings.ConnectionString))
                using (SqlCommand sqlcommand = new SqlCommand(query, sqlconnection))
                {
                    sqlconnection.Open();
                    using (SqlDataReader reader = sqlcommand.ExecuteReader())
                    {
                        if (reader.HasRows)
                            dtAllPersons.Load(reader);

                        return dtAllPersons;
                    }

                }
            }
            catch (Exception ex)
            {
                throw new clsDataAccessException($"Error in {nameof(clsPersonDataAccess)}.{nameof(GetAllPersons)}", ex);
            }

        }

    }
}
