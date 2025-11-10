using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Clinic_DataAccessLayer.DataAccess
{
    /// <summary>
    /// Provides data access methods for managing country in the database.
    /// </summary>
    public class clsCountryDataAccess
    {
        /// <summary>
        /// Retrieves a list of all country names from the database.
        /// </summary>
        /// <returns>A list of country names if found; otherwise, an empty list.</returns>
        /// <exception cref="Exception">Thrown if a database error occurs.</exception>
        static public List<string> GetAllCountries()
        {
            List<string> lstAllCountries = new List<string>();

            string query = @"Select CountryID, CountryName From Countries";

            using(SqlConnection connection = new SqlConnection(ClinicSettings.ConnectionString))
            using(SqlCommand command = new SqlCommand(query, connection))
            {
                try
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string countryName = Convert.ToString(reader["CountryName"]);
                            lstAllCountries.Add(countryName);
                        }

                        return lstAllCountries;
                    }

                }
                catch (Exception ex)
                {
                    throw new Exception("Error Getting All Countries.", ex);
                }
                
            }

        }
    }
}
