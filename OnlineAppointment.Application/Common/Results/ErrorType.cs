using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.Common.Results
{
    public enum ErrorType
    {
        Validation,
        Unauthorized,
        NotFound,
        Conflict,
        NoChange,
        Internal,
        Unknown
    }
}
