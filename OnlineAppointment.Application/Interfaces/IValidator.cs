using OnlineAppointment.Application.Common.Validations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.Interfaces
{
    public interface IValidator<T>
    {
        ValidationResult Validate(T instance);
    }

}
