using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic_DataAccessLayer.DataAccess
{
    public class clsDataAccessException : Exception
    {
        public clsDataAccessException(string message, Exception innerException)
            : base(message, innerException)
        { }
    }

}
