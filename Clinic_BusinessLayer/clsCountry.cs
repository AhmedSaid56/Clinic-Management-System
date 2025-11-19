using Clinic_DataAccessLayer.DataAccess;
using System;
using System.Collections.Generic;

namespace ClinicBusinessLayer
{
    /// <summary>
    /// Provides business logic methods related to countries, 
    /// including retrieving the list of all countries available in the system.
    /// </summary>
    public class clsCountry
    {
        /// <summary>
        /// Retrieves a list of all countries from the data access layer.
        /// </summary>
        /// <returns>
        /// A list of country names as <see cref="List{String}"/>.
        /// </returns>
        public static List<string> GetAllCountries()
        {
            try
            {
                return clsCountryDataAccess.GetAllCountries();
            }
            catch
            {
                throw;
            }
        }
    }
}
