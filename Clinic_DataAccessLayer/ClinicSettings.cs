using System;

namespace Clinic_DataAccessLayer
{
    /// <summary>
    ///  Represents the connection settings used to connect to the database.
    /// </summary>
    public class ClinicSettings
    {
        /// <summary>
        /// Contains the connection string used to connect to the Clinic database.
        /// </summary>
        public static string ConnectionString = "Data Source=.;Initial Catalog=ClinicDB;Integrated Security=True;";
    }
}
