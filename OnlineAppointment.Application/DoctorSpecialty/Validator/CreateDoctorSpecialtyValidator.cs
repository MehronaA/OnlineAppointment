using OnlineAppointment.Application.Common.Validations;
using OnlineAppointment.Application.DoctorSpecialty.Commands;
using OnlineAppointment.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.DoctorSpecialty.Validator
{
    public class CreateDoctorSpecialtyValidator : IValidator<CreateDoctorSpecialtyCommand>
    {
        public ValidationResult Validate(CreateDoctorSpecialtyCommand instance)
        {
            var validationResult = new ValidationResult();
            if (instance.SpecialtyId <= 0)
                validationResult.AddError("Incorrect id");
            return validationResult;
        }
    }
}
